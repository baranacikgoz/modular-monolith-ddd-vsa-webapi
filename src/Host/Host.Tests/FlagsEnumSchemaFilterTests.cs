using System.Text.Json.Nodes;
using Host.Swagger;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Host.Tests;

#pragma warning disable CA1707 // Remove the underscores from member name

public class FlagsEnumSchemaFilterTests
{
    private const string Channels = "Channels";

    [Flags]
    private enum ChannelKind
    {
        None = 0,
        Sms = 1,
        Push = 2
    }

    private enum Mode
    {
        Fast,
        Slow
    }

    [Fact]
    public void Apply_PropertyOfAFlagsEnum_IsDocumentedAsAStringOfNames()
    {
        var document = Document(owner =>
        {
            owner.Properties!["channels"] = Reference(Channels);
            owner.Properties["maybe"] = new OpenApiSchema { Type = JsonSchemaType.Null, AllOf = [Reference(Channels)] };
            owner.Properties["modes"] = new OpenApiSchema { Type = JsonSchemaType.Array, Items = Reference(Channels) };
        });

        new FlagsEnumDocumentFilter().Apply(document, Context());

        var properties = Owner(document).Properties!;
        var channels = Assert.IsType<OpenApiSchema>(properties["channels"]);
        Assert.Equal(JsonSchemaType.String, channels.Type);
        Assert.Contains("Sms, Push", channels.Description, StringComparison.Ordinal);
        Assert.DoesNotContain("None", channels.Description, StringComparison.Ordinal);

        var maybe = Assert.IsType<OpenApiSchema>(properties["maybe"]);
        Assert.Equal(JsonSchemaType.String | JsonSchemaType.Null, maybe.Type);
    }

    [Fact]
    public void Apply_ListOfAFlagsEnum_KeepsTheListOfSingleNames()
    {
        var document = Document(owner =>
        {
            owner.Properties!["channels"] = Reference(Channels);
            owner.Properties["list"] = new OpenApiSchema { Type = JsonSchemaType.Array, Items = Reference(Channels) };
        });

        new FlagsEnumDocumentFilter().Apply(document, Context());

        var list = Assert.IsType<OpenApiSchema>(Owner(document).Properties!["list"]);
        Assert.IsType<OpenApiSchemaReference>(list.Items);
        var enumSchema = Assert.IsType<OpenApiSchema>(document.Components!.Schemas![Channels]);
        Assert.Equal(3, enumSchema.Enum!.Count);
        Assert.False(enumSchema.Extensions?.ContainsKey(FlagsEnumSchemaFilter.MembersExtension) ?? false);
    }

    [Fact]
    public void Apply_FlagsEnumNothingRefersToAnyMore_IsDroppedFromTheDocument()
    {
        var document = Document(owner => owner.Properties!["channels"] = Reference(Channels));

        new FlagsEnumDocumentFilter().Apply(document, Context());

        Assert.DoesNotContain(Channels, document.Components!.Schemas!.Keys);
    }

    [Fact]
    public void Apply_PlainEnum_IsLeftAlone()
    {
        var schema = new OpenApiSchema { Type = JsonSchemaType.String, Enum = [] };

        new FlagsEnumSchemaFilter().Apply(schema, new SchemaFilterContext(typeof(Mode), null!, new SchemaRepository()));

        Assert.Null(schema.Extensions);
    }

    private static OpenApiDocument Document(Action<OpenApiSchema> shapeOwner)
    {
        var enumSchema = new OpenApiSchema
        {
            Type = JsonSchemaType.String,
            Enum = [JsonValue.Create("None"), JsonValue.Create("Sms"), JsonValue.Create("Push")]
        };
        new FlagsEnumSchemaFilter().Apply(enumSchema, new SchemaFilterContext(typeof(ChannelKind), null!, new SchemaRepository()));

        var owner = new OpenApiSchema { Type = JsonSchemaType.Object, Properties = new Dictionary<string, IOpenApiSchema>() };
        shapeOwner(owner);

        return new OpenApiDocument
        {
            Components = new OpenApiComponents
            {
                Schemas = new Dictionary<string, IOpenApiSchema> { [Channels] = enumSchema, ["Owner"] = owner }
            }
        };
    }

    private static OpenApiSchemaReference Reference(string id)
    {
        return new OpenApiSchemaReference(id);
    }

    private static OpenApiSchema Owner(OpenApiDocument document)
    {
        return (OpenApiSchema)document.Components!.Schemas!["Owner"];
    }

    private static DocumentFilterContext Context()
    {
        return new DocumentFilterContext([], null!, new SchemaRepository());
    }
}
