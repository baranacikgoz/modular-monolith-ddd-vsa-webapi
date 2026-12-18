using Common.InterModuleRequests.Notifications;
using Common.Tests.Scenarios;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Otp;
using Notifications.Infrastructure.InterModuleRequestHandlers;
using Notifications.Tests.Support;
using Xunit;

namespace Notifications.Tests.InterModuleRequestHandlers;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     The requests that only read and write the code store: verifying a code and issuing a verification token. Each test
///     uses a number or address of its own, because the cache is not emptied between tests.
/// </summary>
[Collection("IntegrationTestCollection")]
public sealed class OtpStoreRequestHandlerTests(NotificationsTestFactory factory) : NotificationsTest(factory)
{
    private const string Code = "654321";
    private const string WrongCode = "000000";

    private IOtpService Store => Root.GetRequiredService<IOtpService>();

    private Task StoreAsync(string identifier, string purpose) =>
        Store.StoreAsync(identifier, Code, purpose, TimeSpan.FromMinutes(5), null, CancellationToken.None);

    private Task<VerifyPhoneOtpResponse> VerifyPhoneAsync(string phone, string code) =>
        ScenarioActs.RequestHandlerAsync<VerifyPhoneOtpRequestHandler, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse>(
            Root, new VerifyPhoneOtpRequest(phone, code, "login"));

    private Task<VerifyEmailOtpResponse> VerifyEmailAsync(string email, string code) =>
        ScenarioActs.RequestHandlerAsync<VerifyEmailOtpRequestHandler, VerifyEmailOtpRequest, VerifyEmailOtpResponse>(
            Root, new VerifyEmailOtpRequest(email, code, "email_verification"));

    [Fact]
    public async Task VerifyPhoneOtp_RightCode_SucceedsAndBurnsTheCode()
    {
        const string phone = "905550000101";
        await StoreAsync(phone, "login");

        VerifyPhoneOtpResponse response;
        using (Act())
        {
            response = await VerifyPhoneAsync(phone, Code);
        }

        Assert.Equal(OtpVerificationFailureReason.None, response.FailureReason);
        Assert.Equal(OtpVerificationFailureReason.InvalidOtp, (await VerifyPhoneAsync(phone, Code)).FailureReason);
    }

    [Fact]
    public async Task VerifyPhoneOtp_WrongCode_IsInvalidAndKeepsTheCode()
    {
        const string phone = "905550000102";
        await StoreAsync(phone, "login");

        VerifyPhoneOtpResponse response;
        using (Act())
        {
            response = await VerifyPhoneAsync(phone, WrongCode);
        }

        Assert.Equal(OtpVerificationFailureReason.InvalidOtp, response.FailureReason);
        Assert.Equal(OtpVerificationFailureReason.None, (await VerifyPhoneAsync(phone, Code)).FailureReason);
    }

    [Fact]
    public async Task VerifyPhoneOtp_ThirdWrongCode_IsTooManyAttemptsAndBurnsTheCode()
    {
        const string phone = "905550000103";
        await StoreAsync(phone, "login");
        await VerifyPhoneAsync(phone, WrongCode);
        await VerifyPhoneAsync(phone, WrongCode);

        VerifyPhoneOtpResponse response;
        using (Act())
        {
            response = await VerifyPhoneAsync(phone, WrongCode);
        }

        Assert.Equal(OtpVerificationFailureReason.TooManyAttempts, response.FailureReason);
        Assert.Equal(OtpVerificationFailureReason.InvalidOtp, (await VerifyPhoneAsync(phone, Code)).FailureReason);
    }

    [Fact]
    public async Task VerifyEmailOtp_RightCode_SucceedsAndBurnsTheCode()
    {
        const string email = "verify-right@example.com";
        await StoreAsync(email, "email_verification");

        VerifyEmailOtpResponse response;
        using (Act())
        {
            response = await VerifyEmailAsync(email, Code);
        }

        Assert.Equal(OtpVerificationFailureReason.None, response.FailureReason);
        Assert.Equal(OtpVerificationFailureReason.InvalidOtp, (await VerifyEmailAsync(email, Code)).FailureReason);
    }

    [Fact]
    public async Task VerifyEmailOtp_WrongCode_IsInvalidAndKeepsTheCode()
    {
        const string email = "verify-wrong@example.com";
        await StoreAsync(email, "email_verification");

        VerifyEmailOtpResponse response;
        using (Act())
        {
            response = await VerifyEmailAsync(email, WrongCode);
        }

        Assert.Equal(OtpVerificationFailureReason.InvalidOtp, response.FailureReason);
        Assert.Equal(OtpVerificationFailureReason.None, (await VerifyEmailAsync(email, Code)).FailureReason);
    }

    [Fact]
    public async Task VerifyEmailOtp_ThirdWrongCode_IsTooManyAttemptsAndBurnsTheCode()
    {
        const string email = "verify-third@example.com";
        await StoreAsync(email, "email_verification");
        await VerifyEmailAsync(email, WrongCode);
        await VerifyEmailAsync(email, WrongCode);

        VerifyEmailOtpResponse response;
        using (Act())
        {
            response = await VerifyEmailAsync(email, WrongCode);
        }

        Assert.Equal(OtpVerificationFailureReason.TooManyAttempts, response.FailureReason);
        Assert.Equal(OtpVerificationFailureReason.InvalidOtp, (await VerifyEmailAsync(email, Code)).FailureReason);
    }

    [Fact]
    public async Task IssueVerificationToken_StoresAnUnguessableTokenUnderTheIdentifierAndPurpose()
    {
        const string email = "token@example.com";
        const string purpose = "email_verified_register";

        IssueVerificationTokenResponse response;
        using (Act())
        {
            response = await ScenarioActs
                .RequestHandlerAsync<IssueVerificationTokenRequestHandler, IssueVerificationTokenRequest, IssueVerificationTokenResponse>(
                    Root, new IssueVerificationTokenRequest(email, purpose));
        }

        // The host issues its dummy code for one-time codes, and a token never takes that path.
        Assert.NotEqual(Store.Generate(), response.Token);
        Assert.Equal(OtpVerificationOutcome.Success,
            await Store.VerifyThenRemoveAsync(email, response.Token, purpose, null, CancellationToken.None));
    }
}

#pragma warning restore CA1707
