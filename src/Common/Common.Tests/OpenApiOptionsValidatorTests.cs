using Common.Application.Options;
using Xunit;

#pragma warning disable CA1515, CA1707

namespace Common.Tests;

public sealed class OpenApiOptionsValidatorTests
{
    private static OpenApiOptions Options(string? licenseName, string? licenseAddress) => new()
    {
        EnableSwagger = true,
        Title = "API",
        Description = "What the API does.",
        ContactName = "Team",
        ContactEmail = "team@example.com",
        LicenseName = licenseName,
        LicenseUrl = licenseAddress
    };

    [Theory]
    [InlineData(null, null)]
    [InlineData("Apache 2.0", "https://www.apache.org/licenses/LICENSE-2.0.html")]
    public void Validate_NoLicenseOrAWholeOne_Passes(string? name, string? address)
    {
        Assert.True(new OpenApiOptionsValidator().Validate(Options(name, address)).IsValid);
    }

    [Theory]
    [InlineData("Apache 2.0", null)]
    [InlineData(null, "https://www.apache.org/licenses/LICENSE-2.0.html")]
    [InlineData("Apache 2.0", "not a url")]
    public void Validate_HalfALicense_Fails(string? name, string? address)
    {
        Assert.False(new OpenApiOptionsValidator().Validate(Options(name, address)).IsValid);
    }
}
