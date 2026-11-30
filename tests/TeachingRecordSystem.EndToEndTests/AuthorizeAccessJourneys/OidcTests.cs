using System.Text.Json;

namespace TeachingRecordSystem.EndToEndTests.AuthorizeAccessJourneys;

public class OidcTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task SignInAndOut_ReturnsClaimsAndTokenAsExpected()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(person);
        var coreIdentityVc = TestData.CreateOneLoginCoreIdentityVc(person.FirstName, person.LastName, person.DateOfBirth!.Value);
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(oneLoginUser.Subject, oneLoginUser.EmailAddress!, coreIdentityVc));

        string[] expectedVerifiedName = [person.FirstName, person.LastName];
        DateOnly expectedVerifiedDateOfBirth = person.DateOfBirth!.Value;

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        // Act
        await page.GotoAsync($"{AuthorizeAccessBaseUrl}/oidc-test");
        await page.GetButtonByText("Start").ClickAsync();
        await page.WaitForUrlPathAsync("/oidc-test/signed-in");

        // Assert
        await Expect(page.GetByLabel("Access token")).Not.ToHaveValueAsync("");
        await Expect(page.GetByLabel("Refresh token")).Not.ToHaveValueAsync("");

        var claims = JsonSerializer.Deserialize<Dictionary<string, string>>(await page.GetByLabel("Claims").InputValueAsync()) ?? [];
        Assert.Equal(oneLoginUser.Subject, claims.GetValueOrDefault("sub"));
        Assert.Equal(person.Trn, claims.GetValueOrDefault("trn"));
        Assert.Equal(oneLoginUser.EmailAddress, claims.GetValueOrDefault("email"));
        Assert.NotEmpty(claims.GetValueOrDefault("_ta_olidt") ?? "");
        Assert.Equal(expectedVerifiedName, JsonSerializer.Deserialize<string[]>(claims.GetValueOrDefault("verified_name") ?? "[]"));
        Assert.Equal(expectedVerifiedDateOfBirth, DateOnly.Parse(claims.GetValueOrDefault("verified_date_of_birth") ?? "0001-01-01"));

        await page.GetByRole(AriaRole.Link, new() { Name = "Sign out", Exact = true }).ClickAsync();
        await page.WaitForUrlPathAsync("/oidc-test");
    }

    [Fact]
    public async Task RefreshToken_ExchangeForNewAccessToken_ReturnsNewTokens()
    {
        var person = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(person);

        var coreIdentityVc = TestData.CreateOneLoginCoreIdentityVc(person.FirstName, person.LastName, person.DateOfBirth!.Value);
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(oneLoginUser.Subject, oneLoginUser.EmailAddress!, coreIdentityVc));

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GotoAsync($"{AuthorizeAccessBaseUrl}/oidc-test");
        await page.GetButtonByText("Start").ClickAsync();
        await page.WaitForUrlPathAsync("/oidc-test/signed-in");

        await Expect(page.GetByLabel("Access token")).Not.ToHaveValueAsync("");
        await Expect(page.GetByLabel("Refresh token")).Not.ToHaveValueAsync("");

        var initialAccessToken = await page.GetByLabel("Access token").InputValueAsync();
        var initialRefreshToken = await page.GetByLabel("Refresh token").InputValueAsync();

        await page.GetByRole(AriaRole.Link, new() { Name = "Test refresh token", Exact = true }).ClickAsync();
        await page.WaitForUrlPathAsync("/oidc-test/refresh-token");

        await page.GetButtonByText("Exchange refresh token for new access token").ClickAsync();
        await Expect(page.GetByLabel("Old access token")).Not.ToHaveValueAsync("", new() { Timeout = 10000 });

        await Expect(page.GetByLabel("Old access token")).ToHaveValueAsync(initialAccessToken);
        await Expect(page.GetByLabel("Old refresh token")).ToHaveValueAsync(initialRefreshToken);

        var currentAccessToken = page.GetByLabel("Current access token");
        await Expect(currentAccessToken).Not.ToHaveValueAsync("");
        await Expect(currentAccessToken).Not.ToHaveValueAsync(initialAccessToken);

        var currentRefreshToken = page.GetByLabel("Current refresh token");
        await Expect(currentRefreshToken).Not.ToHaveValueAsync("");
        await Expect(currentRefreshToken).Not.ToHaveValueAsync(initialRefreshToken);
    }
}
