using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using NJsonSchema;
using NJsonSchema.Validation;

namespace Common.Tests.OpenApi;

/// <summary>
///     Checks a response of the running host against the committed API document (<c>openapi/openapi.json</c>), the
///     file the generated clients are built from. A response whose operation or status the document does not describe
///     is not checked, only a described one is.
/// </summary>
public sealed partial class OpenApiResponseValidator
{
    private const string ComponentsPrefix = "#/components/schemas/";
    private const string DefinitionsPrefix = "#/definitions/";

    private static readonly Lazy<Task<OpenApiResponseValidator>> SharedInstance = new(() => LoadAsync(
        Path.Combine(TestPaths.RepositoryRoot, "openapi", "openapi.json")));

    // (VERB path, status) to the schema key of each documented content type.
    private readonly Dictionary<(string Operation, int Status), Dictionary<string, string>> _responses;
    private readonly JsonSchema _definitions;

    private OpenApiResponseValidator(JsonSchema definitions, Dictionary<(string, int), Dictionary<string, string>> responses)
    {
        _definitions = definitions;
        _responses = responses;
    }

    /// <summary>The validator of the committed document, loaded once for the whole test run.</summary>
    public static Task<OpenApiResponseValidator> SharedAsync()
    {
        return SharedInstance.Value;
    }

    public static async Task<OpenApiResponseValidator> LoadAsync(string documentPath)
    {
        return FromDocument(await File.ReadAllTextAsync(documentPath));
    }

    /// <summary>Reads an API document written as JSON text (OpenAPI 3.0).</summary>
    public static OpenApiResponseValidator FromDocument(string documentJson)
    {
        var document = JsonNode.Parse(documentJson)!;
        var definitions = new JsonObject();

        foreach (var (name, schema) in document["components"]!["schemas"]!.AsObject())
        {
            definitions[name] = Localise(schema!.DeepClone());
        }

        var responses = new Dictionary<(string, int), Dictionary<string, string>>();

        foreach (var (path, item) in document["paths"]!.AsObject())
        {
            foreach (var (method, operation) in item!.AsObject())
            {
                foreach (var (status, response) in operation!["responses"]?.AsObject() ?? [])
                {
                    foreach (var (contentType, media) in response!["content"]?.AsObject() ?? [])
                    {
                        var schema = media?["schema"];
                        if (schema is null || !int.TryParse(status, out var code))
                        {
                            continue;
                        }

                        var key = $"response:{method}:{path}:{status}:{contentType}";
                        definitions[key] = Localise(schema.DeepClone());

                        var operationKey = OperationKey(method, path);
                        if (!responses.TryGetValue((operationKey, code), out var byType))
                        {
                            responses[(operationKey, code)] = byType = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        }

                        byType[contentType] = key;
                    }
                }
            }
        }

        var root = new JsonObject { ["definitions"] = definitions };
        var schemas = JsonSchema.FromJsonAsync(root.ToJsonString()).GetAwaiter().GetResult();

        return new OpenApiResponseValidator(schemas, responses);
    }

    /// <summary>
    ///     The path the document uses for a route the host matched. The host writes the version as a route parameter
    ///     (<c>/v{version:apiVersion}/stores</c>), the document with the version in it (<c>/v1/stores</c>).
    /// </summary>
    public static string DocumentPath(string routeTemplate, string? apiVersion)
    {
        var path = apiVersion is null
            ? routeTemplate
            : routeTemplate.Replace("{version:apiVersion}", apiVersion, StringComparison.Ordinal);

        // A group mapped without a leading slash serves its routes under one all the same.
        return path.StartsWith('/') ? path : $"/{path}";
    }

    /// <summary>Whether the document describes the response of this operation with this status.</summary>
    public bool Describes(string method, string path, int status)
    {
        return _responses.ContainsKey((OperationKey(method, path), status));
    }

    /// <summary>
    ///     The problems of one response, empty when it fits. <paramref name="routeTemplate" /> is the route the host
    ///     matched, as <see cref="DocumentPath" /> gives it, for example <c>/v1/api-keys/{id:guid}</c>.
    /// </summary>
    public IReadOnlyList<string> Validate(string method, string routeTemplate, int status, string? contentType, string body)
    {
        if (!_responses.TryGetValue((OperationKey(method, routeTemplate), status), out var byType))
        {
            return [];
        }

        var mediaType = contentType?.Split(';')[0].Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(mediaType) && string.IsNullOrEmpty(body))
        {
            // The authentication and authorization middleware refuse a call with a bare status, before an endpoint runs.
            return status is 401 or 403
                ? []
                : [$"the document describes a body ({string.Join(", ", byType.Keys)}), the response has none"];
        }

        if (!byType.TryGetValue(mediaType, out var schemaKey))
        {
            return [$"the response is '{mediaType}', the document describes {string.Join(", ", byType.Keys)}"];
        }

        if (!mediaType.Contains("json", StringComparison.OrdinalIgnoreCase))
        {
            return [];
        }

        return _definitions.Definitions[schemaKey].Validate(body, SchemaType.OpenApi3)
            .SelectMany(Describe)
            .ToList();
    }

    // An item of an array or a branch of allOf reports its reason one level down.
    private static IEnumerable<string> Describe(ValidationError error)
    {
        if (error is ChildSchemaValidationError child)
        {
            foreach (var reason in child.Errors.Values.SelectMany(errors => errors).SelectMany(Describe))
            {
                yield return reason;
            }

            yield break;
        }

        var location = string.IsNullOrEmpty(error.Path) ? "body" : error.Path;
        yield return $"{location}: {error.Kind}";
    }

    // A route and a document path are equal when their parameters are, whatever the parameters are called.
    private static string OperationKey(string method, string path)
    {
        var withoutQuery = path.Split('?')[0];
        var normalised = "/" + RouteParameter().Replace(withoutQuery, "{}").Trim('/');
        return $"{method.ToUpperInvariant()} {normalised}";
    }

    // The schemas of the document are components, the validator reads them as definitions.
    private static JsonNode Localise(JsonNode node)
    {
        switch (node)
        {
            case JsonObject obj:
                foreach (var (key, value) in obj.ToList())
                {
                    if (key == "$ref" && value is JsonValue reference
                                      && reference.TryGetValue<string>(out var target)
                                      && target.StartsWith(ComponentsPrefix, StringComparison.Ordinal))
                    {
                        obj[key] = DefinitionsPrefix + target[ComponentsPrefix.Length..];
                    }
                    else if (value is not null)
                    {
                        Localise(value);
                    }
                }

                break;
            case JsonArray array:
                foreach (var item in array.Where(item => item is not null))
                {
                    Localise(item!);
                }

                break;
        }

        return node;
    }

    [GeneratedRegex(@"\{[^}]*\}")]
    private static partial Regex RouteParameter();
}
