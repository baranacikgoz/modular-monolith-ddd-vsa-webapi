using System.Reflection;
using Common.Application.Logging;
using Common.Domain.ResultMonad;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Template;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Host.Tests;

// The request log holds a body or a query string unless the endpoint declares that it must not. An endpoint that
// takes or returns a credential or personal data and declares nothing writes it to the log store in clear text.
[Collection("Host")]
public class LogRedactionCoverageTests(HostTestFactory factory)
{
    // Members that match by name and hold neither a credential nor personal data.
    private static readonly HashSet<string> NotPersonalData = new(StringComparer.Ordinal);

    // Secrets a member name does not give away (a one-time code, a key in a field called Key).
    public static TheoryData<string, string, LogRedaction> RoutesCarryingASecret => new()
    {
        { "POST", "/tokens", LogRedaction.RequestBody | LogRedaction.ResponseBody },
        { "POST", "/tokens/email", LogRedaction.RequestBody | LogRedaction.ResponseBody },
        { "POST", "/tokens/refresh", LogRedaction.RequestBody | LogRedaction.ResponseBody },
        { "POST", "/otp/login", LogRedaction.RequestBody },
        { "POST", "/otp/registration", LogRedaction.RequestBody },
        { "POST", "/otp/email", LogRedaction.RequestBody },
        { "POST", "/otp/email/verify", LogRedaction.RequestBody | LogRedaction.ResponseBody },
        { "POST", "/users/register/self", LogRedaction.RequestBody | LogRedaction.ResponseBody },
        { "POST", "/v1/stores/applications", LogRedaction.RequestBody },
        { "POST", "/v1/warehouse-connections", LogRedaction.RequestBody | LogRedaction.ResponseBody },
        { "POST", "/v1/warehouse-connections/my", LogRedaction.RequestBody | LogRedaction.ResponseBody },
        {
            "PUT", "/v1/warehouse-connections/0192f0aa-0000-7000-8000-000000000001/credentials",
            LogRedaction.RequestBody
        },
        {
            "POST", "/v1/warehouse-connections/0192f0aa-0000-7000-8000-000000000001/rotate-webhook-secret",
            LogRedaction.ResponseBody
        },
        { "POST", "/v1/api-keys", LogRedaction.ResponseBody },
        { "POST", "/v1/api-keys/0123456789abcdef/rotate", LogRedaction.ResponseBody },
        { "GET", "/users/check-registration", LogRedaction.QueryString },
        { "GET", "/users/search", LogRedaction.QueryString },
        { "POST", "/hubs/notifications/negotiate", LogRedaction.QueryString }
    };

    private static List<RouteEndpoint> EndpointsOf(HostTestFactory host) =>
        host.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>().ToList();

    [Theory]
    [MemberData(nameof(RoutesCarryingASecret))]
    public void RouteCarryingASecret_DeclaresItsRedaction(string method, string path, LogRedaction expected)
    {
        AssertWithholds(EndpointsOf(factory), method, path, expected);
    }

    [Fact]
    public void EndpointTakingOrReturningPersonalData_DeclaresItsRedaction()
    {
        AssertPersonalDataIsDeclared(EndpointsOf(factory));
    }

    // The identity scheme decides which self-service routes exist, so the other scheme's routes need a host of their own.
    [Fact]
    public async Task EmailSchemeRoutes_DeclareTheirRedaction()
    {
        await using var host = new EmailSchemeHostFactory();
        await host.InitializeAsync();
        var endpoints = EndpointsOf(host);

        AssertWithholds(
            endpoints, "POST", "/users/register/self/email", LogRedaction.RequestBody | LogRedaction.ResponseBody);
        AssertPersonalDataIsDeclared(endpoints);
    }

    private sealed class EmailSchemeHostFactory : HostTestFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["IdentitySchemeOptions:Scheme"] = "Email" }));
        }
    }

    private static void AssertWithholds(
        List<RouteEndpoint> endpoints, string method, string path, LogRedaction expected)
    {
        // The most specific matching route wins, as it does when a request is routed.
        var endpoint = endpoints.Where(e => Serves(e, method, path))
            .MinBy(e => e.RoutePattern.InboundPrecedence);
        Assert.True(endpoint is not null, $"No route serves {method} {path}.");

        var declared = LogRedactionMetadata.Of(endpoint);

        Assert.True((declared & expected) == expected,
            $"{method} {path} must withhold {expected} from the request log, it withholds {declared}.");
    }

    private static void AssertPersonalDataIsDeclared(List<RouteEndpoint> endpoints)
    {
        var offenders = new List<string>();

        foreach (var endpoint in endpoints)
        {
            var handler = endpoint.Metadata.GetMetadata<MethodInfo>();
            if (handler is null)
            {
                continue;
            }

            var declared = LogRedactionMetadata.Of(endpoint);
            var missing = Carried(endpoint, handler)
                .Where(c => !declared.HasFlag(c.Part))
                .GroupBy(c => c.Part)
                .Select(g => $"{g.Key} ({string.Join(", ", g.Select(c => c.Member).Distinct(StringComparer.Ordinal))})")
                .ToList();

            if (missing.Count > 0)
            {
                var methods = endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? [];
                offenders.Add(
                    $"{string.Join('|', methods)} {endpoint.RoutePattern.RawText} must redact {string.Join(" and ", missing)}");
            }
        }

        Assert.True(offenders.Count == 0,
            $"Endpoints that write personal data to the request log:{Environment.NewLine}{string.Join(Environment.NewLine, offenders.Order(StringComparer.Ordinal))}");
    }

    private static bool Serves(RouteEndpoint endpoint, string method, string path)
    {
        var methods = endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods;
        var template = TemplateParser.Parse(endpoint.RoutePattern.RawText!.TrimStart('/').TrimEnd('/'));

        // A route without HTTP method metadata (a hub) serves every method.
        return (methods is null || methods.Contains(method))
               && new TemplateMatcher(template, []).TryMatch(path, []);
    }

    private static IEnumerable<(LogRedaction Part, string Member)> Carried(RouteEndpoint endpoint, MethodInfo handler)
    {
        var sent = handler.GetParameters()
            .Where(p => !p.IsDefined(typeof(FromServicesAttribute)))
            .SelectMany(p => p.IsDefined(typeof(AsParametersAttribute))
                ? p.ParameterType.GetProperties().SelectMany(m => Sent(m, m.PropertyType, m.Name))
                : Sent(p, p.ParameterType, p.Name!));

        var returned = endpoint.Metadata.GetOrderedMetadata<IProducesResponseTypeMetadata>()
            .Where(m => m.StatusCode is >= 200 and < 300)
            .Select(m => m.Type)
            .Append(ReturnedValue(handler.ReturnType))
            .OfType<Type>()
            .SelectMany(PersonalDataMembers.In)
            .Select(m => (Part: LogRedaction.ResponseBody, Member: Name(m)));

        return sent.Concat(returned).Where(c => !NotPersonalData.Contains(c.Member));
    }

    private static IEnumerable<(LogRedaction Part, string Member)> Sent(
        ICustomAttributeProvider source, Type type, string name)
    {
        var isQuery = source.IsDefined(typeof(FromQueryAttribute), inherit: true);
        var part = isQuery ? LogRedaction.QueryString : LogRedaction.RequestBody;

        if (PersonalDataMembers.IsText(type))
        {
            return PersonalDataMembers.Matches(name) ? [(part, name)] : [];
        }

        return PersonalDataMembers.In(type).Select(m => (part, Name(m)));
    }

    private static Type? ReturnedValue(Type returnType)
    {
        var type = returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Task<>)
            ? returnType.GetGenericArguments()[0]
            : returnType;

        return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Result<>)
            ? type.GetGenericArguments()[0]
            : null;
    }

    private static string Name(PropertyInfo property)
    {
        return $"{property.DeclaringType!.FullName}.{property.Name}";
    }
}
