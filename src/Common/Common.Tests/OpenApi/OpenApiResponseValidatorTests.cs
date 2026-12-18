using Xunit;

namespace Common.Tests.OpenApi;

public class OpenApiResponseValidatorTests
{
    private const string Document = """
    {
      "openapi": "3.0.4",
      "paths": {
        "/v1/things/{id}": {
          "get": {
            "responses": {
              "200": { "content": { "application/json": { "schema": { "$ref": "#/components/schemas/Thing" } } } },
              "401": { "content": { "application/problem+json": { "schema": { "$ref": "#/components/schemas/Problem" } } } },
              "404": { "content": { "application/problem+json": { "schema": { "$ref": "#/components/schemas/Problem" } } } }
            }
          }
        },
        "/v1/things": {
          "get": {
            "responses": {
              "200": { "content": { "application/json": { "schema": { "type": "array", "items": { "$ref": "#/components/schemas/Thing" } } } } },
              "204": { "description": "none" }
            }
          }
        }
      },
      "components": {
        "schemas": {
          "Id": { "type": "string", "format": "uuid" },
          "Mode": { "type": "string", "enum": ["Fast", "Slow"] },
          "Thing": {
            "type": "object",
            "required": ["id", "name"],
            "properties": {
              "id": { "$ref": "#/components/schemas/Id" },
              "name": { "type": "string" },
              "mode": { "allOf": [ { "$ref": "#/components/schemas/Mode" } ], "nullable": true },
              "note": { "type": "string", "nullable": true }
            },
            "additionalProperties": false
          },
          "Problem": {
            "type": "object",
            "properties": { "title": { "type": "string" }, "status": { "type": "integer", "format": "int32" } }
          }
        }
      }
    }
    """;

    private static readonly OpenApiResponseValidator Validator = OpenApiResponseValidator.FromDocument(Document);
    private const string Id = "3fa85f64-5717-4562-b3fc-2c963f66afa6";

    private static IReadOnlyList<string> Check(string body, int status = 200, string contentType = "application/json",
        string route = "/v1/things/{id:guid}")
    {
        return Validator.Validate("GET", route, status, contentType, body);
    }

    [Fact]
    public void Validate_BodyThatFits_HasNoProblems()
    {
        Assert.Empty(Check($$"""{"id":"{{Id}}","name":"a","mode":"Fast","note":"n"}"""));
    }

    [Fact]
    public void Validate_NullForANullablePropertyAndAnAbsentOptionalOne_HasNoProblems()
    {
        Assert.Empty(Check($$"""{"id":"{{Id}}","name":"a","mode":null,"note":null}"""));
        Assert.Empty(Check($$"""{"id":"{{Id}}","name":"a"}"""));
    }

    [Fact]
    public void Validate_NullForARequiredProperty_IsAProblem()
    {
        Assert.NotEmpty(Check($$"""{"id":"{{Id}}","name":null}"""));
    }

    [Fact]
    public void Validate_MissingRequiredProperty_IsAProblem()
    {
        Assert.NotEmpty(Check($$"""{"id":"{{Id}}"}"""));
    }

    [Fact]
    public void Validate_PropertyTheDocumentDoesNotHave_IsAProblem()
    {
        Assert.NotEmpty(Check($$"""{"id":"{{Id}}","name":"a","extra":1}"""));
    }

    [Fact]
    public void Validate_ValueOutsideTheEnum_IsAProblem()
    {
        Assert.NotEmpty(Check($$"""{"id":"{{Id}}","name":"a","mode":"Medium"}"""));
    }

    [Fact]
    public void Validate_WrongType_IsAProblem()
    {
        Assert.NotEmpty(Check($$"""{"id":"{{Id}}","name":5}"""));
    }

    [Fact]
    public void Validate_ArrayOfSchemas_ChecksEveryItem()
    {
        var good = $$"""{"id":"{{Id}}","name":"a"}""";

        Assert.Empty(Check($"[{good},{good}]", route: "/v1/things"));
        Assert.Contains(Check($"[{good},{{}}]", route: "/v1/things"), problem => problem.Contains("PropertyRequired", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ProblemDetailsOfADocumentedStatus_IsChecked()
    {
        Assert.Empty(Check("""{"title":"Not found","status":404}""", 404, "application/problem+json"));
        Assert.NotEmpty(Check("""{"title":"Not found","status":"404"}""", 404, "application/problem+json"));
    }

    [Fact]
    public void Validate_StatusTheDocumentDoesNotDescribe_IsNotChecked()
    {
        Assert.Empty(Check("""{"anything":true}""", 409, "application/problem+json"));
    }

    [Fact]
    public void Validate_OperationTheDocumentDoesNotHave_IsNotChecked()
    {
        Assert.Empty(Check("""{"anything":true}""", route: "/v1/other"));
    }

    [Fact]
    public void Validate_OtherContentTypeThanDocumented_IsAProblem()
    {
        Assert.NotEmpty(Check("hello", contentType: "text/plain"));
    }

    [Fact]
    public void Validate_EmptyBodyWhereOneIsDocumented_IsAProblem()
    {
        Assert.NotEmpty(Check(string.Empty, contentType: string.Empty));
    }

    [Fact]
    public void DocumentPath_RouteWithAVersionParameter_NamesTheVersion()
    {
        Assert.Equal("/v1/things/{id:guid}", OpenApiResponseValidator.DocumentPath("/v{version:apiVersion}/things/{id:guid}", "1"));
        Assert.Equal("/health", OpenApiResponseValidator.DocumentPath("/health", null));
        Assert.Equal("/account/things", OpenApiResponseValidator.DocumentPath("account/things", null));
    }

    [Fact]
    public void Describes_RouteTemplateAndDocumentPath_MeetWhateverTheParametersAreCalled()
    {
        Assert.True(Validator.Describes("get", "/v1/things/{thingId:guid}", 200));
        Assert.False(Validator.Describes("GET", "/v1/things/{thingId:guid}", 409));
        Assert.False(Validator.Describes("GET", "/{}/things/{id}", 200));
    }

    [Fact]
    public void Validate_BareRefusalFromTheAuthenticationMiddleware_IsNotAProblem()
    {
        Assert.Empty(Validator.Validate("GET", "/v1/things/{id}", 401, null, string.Empty));
        Assert.NotEmpty(Validator.Validate("GET", "/v1/things/{id}", 404, null, string.Empty));
    }

    [Fact]
    public void Validate_NoContentResponse_IsNotChecked()
    {
        Assert.Empty(Validator.Validate("GET", "/v1/things", 204, null, string.Empty));
    }
}
