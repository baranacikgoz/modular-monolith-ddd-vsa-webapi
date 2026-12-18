using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Common.Application.JsonConverters;
using Xunit;

namespace Common.Tests;

#pragma warning disable CA1515, CA1707

public class NullListElementRefusalTests
{
    private sealed record Line(string Name);

    private sealed record Body(IReadOnlyList<Line>? Lines, string[]? Keys, IReadOnlyList<string?>? Notes, IReadOnlyList<Body>? Nested);

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { NullListElementRefusal.Apply } }
    };

    [Theory]
    [InlineData("""{"lines":[null]}""")]
    [InlineData("""{"lines":[{"name":"a"},null]}""")]
    [InlineData("""{"keys":[null]}""")]
    [InlineData("""{"nested":[{"keys":["a",null]}]}""")]
    public void ANullInAListThatDoesNotAllowOne_IsRefused(string json) =>
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Body>(json, Options));

    [Theory]
    [InlineData("""{"notes":[null]}""")]
    [InlineData("""{"lines":null,"keys":[]}""")]
    [InlineData("""{"lines":[{"name":"a"}],"keys":["b"]}""")]
    public void ANullTheDeclarationAllows_OrNoNullAtAll_IsRead(string json) =>
        Assert.NotNull(JsonSerializer.Deserialize<Body>(json, Options));
}
