using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;

namespace TeachingRecordSystem.AuthorizeAccess.Tests;

public class OidcConfigurationTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    private const string ValidCodeChallenge = "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM";

    // OpenIddict rejects requests that aren't made over HTTPS
    private readonly HttpClient _httpsClient = hostFixture.CreateClient(new()
    {
        AllowAutoRedirect = false,
        BaseAddress = new Uri("https://localhost")
    });

    [Fact]
    public async Task Get_DiscoveryDocument_AdvertisesSupportedConfiguration()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, "/.well-known/openid-configuration");

        // Act
        var response = await _httpsClient.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;

        Assert.False(root.TryGetProperty("prompt_values_supported", out _));
        Assert.Equal(["S256"], GetStringArray(root, "code_challenge_methods_supported"));
        Assert.Equivalent(new[] { "client_secret_basic", "client_secret_post" }, GetStringArray(root, "token_endpoint_auth_methods_supported"), strict: true);
        Assert.Equivalent(new[] { "query", "form_post" }, GetStringArray(root, "response_modes_supported"), strict: true);
        Assert.Subset(
            GetStringArray(root, "claims_supported").ToHashSet(),
            new HashSet<string> { "sub", "trn", "email", "verified_name", "verified_date_of_birth" });
    }

    [Theory]
    [InlineData("none")]
    [InlineData("login")]
    [InlineData("consent")]
    [InlineData("select_account")]
    public async Task Authorize_WithPrompt_ReturnsInvalidRequestError(string prompt)
    {
        // Arrange
        var application = await TestData.CreateApplicationUserAsync(isOidcClient: true);
        var request = CreateAuthorizeRequest(application, new() { ["prompt"] = prompt });

        // Act
        var response = await _httpsClient.SendAsync(request);

        // Assert
        await AssertInvalidRequestErrorAsync(response, "The specified 'prompt' is not supported.");
    }

    [Fact]
    public async Task Authorize_WithPlainCodeChallengeMethod_ReturnsInvalidRequestError()
    {
        // Arrange
        var application = await TestData.CreateApplicationUserAsync(isOidcClient: true);
        var request = CreateAuthorizeRequest(application, new() { ["code_challenge_method"] = "plain" });

        // Act
        var response = await _httpsClient.SendAsync(request);

        // Assert
        await AssertInvalidRequestErrorAsync(response, "The specified 'code_challenge_method' is not supported.");
    }

    [Fact]
    public async Task Authorize_WithoutCodeChallenge_ReturnsInvalidRequestError()
    {
        // Arrange
        var application = await TestData.CreateApplicationUserAsync(isOidcClient: true);
        var request = CreateAuthorizeRequest(application, new() { ["code_challenge"] = null, ["code_challenge_method"] = null });

        // Act
        var response = await _httpsClient.SendAsync(request);

        // Assert
        await AssertInvalidRequestErrorAsync(response, "The mandatory 'code_challenge' parameter is missing.");
    }

    private static HttpRequestMessage CreateAuthorizeRequest(ApplicationUser application, Dictionary<string, string?> overrides)
    {
        var parameters = new Dictionary<string, string?>
        {
            ["client_id"] = application.ClientId,
            ["response_type"] = "code",
            ["scope"] = "openid teaching_record",
            ["redirect_uri"] = application.RedirectUris!.First(),
            ["state"] = "state",
            ["nonce"] = "nonce",
            ["code_challenge"] = ValidCodeChallenge,
            ["code_challenge_method"] = "S256"
        };

        foreach (var (key, value) in overrides)
        {
            parameters[key] = value;
        }

        var query = parameters.Where(p => p.Value is not null).ToDictionary(p => p.Key, p => p.Value);

        return new HttpRequestMessage(HttpMethod.Get, QueryHelpers.AddQueryString("/oauth2/authorize", query));
    }

    // These parameters are validated before the redirect_uri so OpenIddict renders the error itself rather than
    // redirecting back to the client
    private static async Task AssertInvalidRequestErrorAsync(HttpResponseMessage response, string expectedErrorDescription)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("error:invalid_request", body);
        Assert.Contains($"error_description:{expectedErrorDescription}", body);
    }

    private static string[] GetStringArray(JsonElement root, string propertyName) =>
        root.GetProperty(propertyName).EnumerateArray().Select(e => e.GetString()!).ToArray();
}
