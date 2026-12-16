using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Common.Application.Auth;
using Common.Tests;

namespace Host.Tests;

// Each test boots its own host with the modules that Configurations/modules.json enables, the set that is deployed.
// The template's "all modules" set is not what runs: a product that adds modules of its own registers routes that
// collide with the template's, and the document of that deployed set is the contract.
// Must run in the "Host" collection to avoid a parallel factory boot (static state corruption).
[Collection("Host")]
public class SwaggerContractTests
{
    private static readonly HashSet<string> OperationMethods =
        ["get", "put", "post", "delete", "options", "head", "patch", "trace"];

    private static readonly Lazy<Task<string>> DocumentBody = new(FetchDocumentBodyAsync);

    [Fact]
    public async Task SwaggerDocument_Request_IsGenerated()
    {
        using var document = await GetDocumentAsync();

        Assert.True(document.RootElement.GetProperty("paths").EnumerateObject().Any());
    }

    [Fact]
    public async Task SwaggerDocument_SchemaIds_ContainNoAssemblyQualifiedNames()
    {
        using var document = await GetDocumentAsync();

        var offenders = document.RootElement.GetProperty("components").GetProperty("schemas").EnumerateObject()
            .Select(schema => schema.Name)
            .Where(id => id.Contains("Culture=", StringComparison.Ordinal))
            .ToList();

        Assert.True(
            offenders.Count == 0,
            $"{offenders.Count} schema ids carry an assembly name, for example: {string.Join(" | ", offenders.Take(3))}");
    }

    [Fact]
    public async Task SwaggerDocument_Enums_AreDescribedAsStrings()
    {
        using var document = await GetDocumentAsync();

        var offenders = document.RootElement.GetProperty("components").GetProperty("schemas").EnumerateObject()
            .Where(schema => schema.Value.TryGetProperty("enum", out _)
                             && !(schema.Value.TryGetProperty("type", out var type) && type.GetString() == "string"))
            .Select(schema => schema.Name)
            .ToList();

        Assert.True(
            offenders.Count == 0,
            $"{offenders.Count} enum schemas are not strings, for example: {string.Join(" | ", offenders.Take(3))}");
    }

    [Fact]
    public async Task SwaggerDocument_Operations_HaveUniqueOperationIds()
    {
        using var document = await GetDocumentAsync();

        var ids = document.RootElement.GetProperty("paths").EnumerateObject()
            .SelectMany(path => path.Value.EnumerateObject().Where(method => OperationMethods.Contains(method.Name)))
            .Select(operation => operation.Value.TryGetProperty("operationId", out var id) ? id.GetString() : null)
            .ToList();

        Assert.DoesNotContain(null, ids);
        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());
    }

    // The result transformers unwrap Result<T> into the HTTP body, so the wrapper is never what a caller receives.
    [Fact]
    public async Task SwaggerDocument_Schemas_ContainNoResultWrapper()
    {
        using var document = await GetDocumentAsync();

        var offenders = document.RootElement.GetProperty("components").GetProperty("schemas").EnumerateObject()
            .Select(schema => schema.Name)
            .Where(id => id.StartsWith("Common.Domain.ResultMonad.", StringComparison.Ordinal))
            .ToList();

        Assert.True(
            offenders.Count == 0,
            $"{offenders.Count} schemas describe the Result wrapper instead of the response body, for example: {string.Join(" | ", offenders.Take(3))}");
    }

    [Fact]
    public async Task SwaggerDocument_NonNullableProperties_AreRequiredAndNotNullable()
    {
        using var document = await GetDocumentAsync();

        // Captcha.ClientKey.Get.Response is "record Response(string ClientKey)" under enabled nullable reference types.
        var schema = document.RootElement.GetProperty("components").GetProperty("schemas")
            .GetProperty("Captcha.VersionNeutral.ClientKey.Get.Response");
        var clientKey = schema.GetProperty("properties").GetProperty("clientKey");

        Assert.False(clientKey.TryGetProperty("nullable", out _));
        Assert.Contains("clientKey", schema.GetProperty("required").EnumerateArray().Select(name => name.GetString()));
    }

    // A nullable property that points to another schema cannot carry `nullable` in OpenAPI 3.0 without an allOf
    // wrapper. Without it the document says null is never sent while the server writes it.
    [Fact]
    public async Task SwaggerDocument_NullableReference_IsWrappedAndANonNullableOneIsNot()
    {
        using var document = await GetDocumentAsync();

        // ApiKeyResponse is "record ApiKeyResponse(ApplicationUserId CreatedBy, ApplicationUserId? ActsForUserId, ...)".
        var properties = document.RootElement.GetProperty("components").GetProperty("schemas")
            .GetProperty("ApiKeys.ApiKeyResponse").GetProperty("properties");

        var nullable = properties.GetProperty("actsForUserId");
        Assert.True(nullable.GetProperty("nullable").GetBoolean());
        Assert.Single(nullable.GetProperty("allOf").EnumerateArray());
        Assert.True(properties.GetProperty("createdBy").TryGetProperty("$ref", out _));
    }

    // The error response carries the payload of an error under "detail", which is no string for every error.
    [Fact]
    public async Task SwaggerDocument_ProblemDetailDetail_AcceptsAnyValue()
    {
        using var document = await GetDocumentAsync();

        var detail = document.RootElement.GetProperty("components").GetProperty("schemas")
            .GetProperty("Microsoft.AspNetCore.Mvc.ProblemDetails").GetProperty("properties").GetProperty("detail");

        Assert.False(detail.TryGetProperty("type", out _));
    }

    // A strongly typed id is documented as a uuid string. Object keywords on a string schema make generators stop.
    [Fact]
    public async Task SwaggerDocument_StringSchemas_CarryNoObjectKeywords()
    {
        using var document = await GetDocumentAsync();

        var offenders = document.RootElement.GetProperty("components").GetProperty("schemas").EnumerateObject()
            .Where(schema => schema.Value.TryGetProperty("type", out var type) && type.GetString() == "string")
            .Where(schema => schema.Value.TryGetProperty("required", out _)
                             || schema.Value.TryGetProperty("properties", out _)
                             || (schema.Value.TryGetProperty("additionalProperties", out var extra)
                                 && extra.ValueKind == JsonValueKind.False))
            .Select(schema => schema.Name)
            .ToList();

        Assert.True(
            offenders.Count == 0,
            $"{offenders.Count} string schemas carry object keywords, for example: {string.Join(" | ", offenders.Take(3))}");
    }

    [Fact]
    public async Task SwaggerDocument_AnonymousOperation_DeclaresNoSecurity()
    {
        using var document = await GetDocumentAsync();

        var security = Operation(document, "/otp/login", "post").GetProperty("security");

        Assert.Equal(JsonValueKind.Array, security.ValueKind);
        Assert.Equal(0, security.GetArrayLength());
    }

    [Fact]
    public async Task SwaggerDocument_ScopedOperation_DeclaresItsScope()
    {
        using var document = await GetDocumentAsync();

        var requirements = Operation(document, "/v1/api-keys/{id}", "get").GetProperty("security");

        var requirement = Assert.Single(requirements.EnumerateArray());
        var scopes = requirement.GetProperty("Bearer").EnumerateArray().Select(scope => scope.GetString());
        Assert.Equal([KeycloakScopes.ApiKeys.View], scopes);
    }

    [Fact]
    public async Task SwaggerDocument_Operations_AllDeclareTheirAuthorization()
    {
        using var document = await GetDocumentAsync();

        var offenders = document.RootElement.GetProperty("paths").EnumerateObject()
            .SelectMany(path => path.Value.EnumerateObject()
                .Where(method => OperationMethods.Contains(method.Name))
                .Where(method => !method.Value.TryGetProperty("security", out _))
                .Select(method => $"{method.Name.ToUpperInvariant()} {path.Name}"))
            .ToList();

        Assert.True(
            offenders.Count == 0,
            $"{offenders.Count} operations declare neither a scope nor anonymous access, for example: {string.Join(" | ", offenders.Take(3))}");
    }

    // The committed document is what the generated clients are built from. An API change that is not followed by
    // `make openapi` fails here, so the file never lags the code. OPENAPI_UPDATE=1 rewrites it instead of comparing.
    [Fact]
    public async Task OpenApiDocument_MatchesTheCommittedFile()
    {
        var generated = Canonicalize(await DocumentBody.Value);
        var path = Path.Combine(TestPaths.RepositoryRoot, "openapi", "openapi.json");

        if (Environment.GetEnvironmentVariable("OPENAPI_UPDATE") == "1")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, generated);
            return;
        }

        Assert.True(File.Exists(path), "openapi/openapi.json is missing. Run `make openapi` and commit it.");
        var committed = (await File.ReadAllTextAsync(path)).Replace("\r\n", "\n", StringComparison.Ordinal);
        Assert.True(
            committed == generated,
            $"openapi/openapi.json is out of date ({FirstDifference(committed, generated)}). Run `make openapi` and commit the result.");
    }

    private static async Task<JsonDocument> GetDocumentAsync()
    {
        return JsonDocument.Parse(await DocumentBody.Value);
    }

    private static JsonElement Operation(JsonDocument document, string path, string method)
    {
        return document.RootElement.GetProperty("paths").GetProperty(path).GetProperty(method);
    }

    // One layout for every machine: indented, LF line ends, no escaping of non-ASCII text, a final newline.
    private static string Canonicalize(string body)
    {
        using var document = JsonDocument.Parse(body);
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions
               {
                   Indented = true,
                   NewLine = "\n",
                   Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
               }))
        {
            document.WriteTo(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray()) + "\n";
    }

    private static string FirstDifference(string committed, string generated)
    {
        var committedLines = committed.Split('\n');
        var generatedLines = generated.Split('\n');
        var shared = Math.Min(committedLines.Length, generatedLines.Length);
        var index = Enumerable.Range(0, shared).FirstOrDefault(i => committedLines[i] != generatedLines[i], shared);

        static string At(string[] lines, int index) => index < lines.Length ? lines[index].Trim() : "<end of file>";

        return $"first difference at line {index + 1}: committed '{At(committedLines, index)}', generated '{At(generatedLines, index)}'";
    }

    // The document is the same for every test, so one host serves all of them. Every extra boot is one more
    // shutdown that can lose the race inside MassTransit's receive endpoint stop, which fails the test that owns it.
    private static async Task<string> FetchDocumentBodyAsync()
    {
        // An empty module list leaves TestModuleOverride unset, so the host reads the enabled modules from configuration.
        await using var factory = new HostTestFactory().WithModules(string.Empty);
        await factory.InitializeAsync();
        var client = factory.CreateClient();

        var response = await client.GetAsync(new Uri("/swagger/v1/swagger.json", UriKind.Relative));
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"{(int)response.StatusCode}: {body[..Math.Min(body.Length, 300)]}");

        return body;
    }
}
