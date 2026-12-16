using Host.Swagger;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Nodes;

namespace Host.Tests;

public class FlagsEnumSchemaFilterTests
{
    [Flags]
    private enum Channels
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
    public void Apply_FlagsEnum_BecomesAStringThatNamesItsMembers()
    {
        var schema = EnumSchema("None", "Sms", "Push");

        new FlagsEnumSchemaFilter().Apply(schema, Context(typeof(Channels)));

        Assert.Equal(JsonSchemaType.String, schema.Type);
        Assert.Empty(schema.Enum ?? []);
        Assert.Contains("Sms, Push", schema.Description, StringComparison.Ordinal);
        Assert.DoesNotContain("None", schema.Description, StringComparison.Ordinal);
    }

    [Fact]
    public void Apply_NullableFlagsEnum_IsHandledLikeTheEnum()
    {
        var schema = EnumSchema("Sms", "Push");

        new FlagsEnumSchemaFilter().Apply(schema, Context(typeof(Channels?)));

        Assert.Empty(schema.Enum ?? []);
    }

    [Fact]
    public void Apply_PlainEnum_KeepsItsListOfNames()
    {
        var schema = EnumSchema("Fast", "Slow");

        new FlagsEnumSchemaFilter().Apply(schema, Context(typeof(Mode)));

        Assert.Equal(2, schema.Enum!.Count);
        Assert.Null(schema.Description);
    }

    private static OpenApiSchema EnumSchema(params string[] names)
    {
        return new OpenApiSchema
        {
            Type = JsonSchemaType.String,
            Enum = names.Select(name => (JsonNode)JsonValue.Create(name)).ToList()
        };
    }

    private static SchemaFilterContext Context(Type type)
    {
        return new SchemaFilterContext(type, null!, new SchemaRepository());
    }
}
