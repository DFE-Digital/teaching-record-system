using System.Security.Cryptography;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Users;

public class ApplicationUserTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task AddApplicationUser()
    {
        var applicationUserName = TestData.GenerateApplicationUserName();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToApplicationUsersPageAsync();

        await page.AssertOnApplicationUsersPageAsync();

        await page.GetButtonByText("Add application user").ClickAsync();

        await page.AssertOnAddApplicationUserPageAsync();

        await page.FillFieldByLabelAsync("Name", applicationUserName);

        await page.GetButtonByText("Save").ClickAsync();

        var applicationUserId = await WithDbContextAsync(async dbContext =>
        {
            var applicationUser = await dbContext.ApplicationUsers.Where(u => u.Name == applicationUserName).SingleOrDefaultAsync();
            return applicationUser!.UserId;
        });

        await page.AssertOnEditApplicationUserPageAsync(applicationUserId);

        await page.AssertFlashMessageAsync("Application user added");
    }

    [Fact]
    public async Task EditApplicationUser()
    {
        var applicationUser = await TestData.CreateApplicationUserAsync();
        var applicationUserId = applicationUser.UserId;
        var newApplicationUserName = TestData.GenerateChangedApplicationUserName(applicationUser.Name);
        var newClientId = Guid.NewGuid().ToString();
        var newClientSecret = Guid.NewGuid().ToString();
        var newRedirectUris = "https://localhost/callback";
        var newPostLogoutRedirectUris = "https://localhost/logout-callback";
        var newAuthenticationSchemeName = Guid.NewGuid().ToString();
        var newOneLoginClientId = Guid.NewGuid().ToString();
        var newOneLoginPrivateKeyPem = TestData.GeneratePrivateKeyPem();
        var newOneLoginRedirectUri = $"/_onelogin/{newAuthenticationSchemeName}/callback";
        var newOneLoginPostLogoutRedirectUri = $"/_onelogin/{newAuthenticationSchemeName}/logout-callback";

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToApplicationUsersPageAsync();

        await page.AssertOnApplicationUsersPageAsync();

        await page.GetByRole(AriaRole.Link, new() { Name = applicationUser.Name, Exact = true }).ClickAsync();

        await page.AssertOnEditApplicationUserPageAsync(applicationUserId);

        await page.FillFieldByLabelAsync("Name", newApplicationUserName);
        await page.GetByLabel(ApiRoles.GetPerson, new() { Exact = true }).CheckAsync();
        await page.GetByLabel(ApiRoles.UpdatePerson, new() { Exact = true }).CheckAsync();
        await page.GetByLabel("OIDC client", new() { Exact = true }).CheckAsync();
        await page.FillFieldByLabelAsync("Client ID", newClientId);
        await page.FillFieldByLabelAsync("Client secret", newClientSecret);
        await page.FillFieldByLabelAsync("Redirect URIs", newRedirectUris);
        await page.FillFieldByLabelAsync("Post logout redirect URIs", newPostLogoutRedirectUris);
        await page.FillFieldByLabelAsync("Authentication scheme name", newAuthenticationSchemeName);
        await page.FillFieldByLabelAsync("One Login client ID", newOneLoginClientId);
        await page.GetFieldByName<RadiosLocator>("UseSharedOneLoginSigningKeys").GetItemByValue("False").Input.CheckAsync();
        await page.FillFieldByLabelAsync("One Login private key", newOneLoginPrivateKeyPem);
        await page.FillFieldByLabelAsync("One Login redirect URI path", newOneLoginRedirectUri);
        await page.FillFieldByLabelAsync("One Login post logout redirect URI path", newOneLoginPostLogoutRedirectUri);
        await page.GetFieldByName<RadiosLocator>("RecordMatchingPolicy").GetItemByValue("Deferred").Input.CheckAsync();

        await page.GetButtonByText("Save changes").ClickAsync();

        await page.AssertOnApplicationUsersPageAsync();

        await page.AssertFlashMessageAsync("Application user updated");
    }

    [Fact]
    public async Task AddApiKey()
    {
        var applicationUser = await TestData.CreateApplicationUserAsync();
        var applicationUserId = applicationUser.UserId;
        var apiKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToApplicationUsersPageAsync();

        await page.AssertOnApplicationUsersPageAsync();

        await page.GetByRole(AriaRole.Link, new() { Name = applicationUser.Name, Exact = true }).ClickAsync();

        await page.AssertOnEditApplicationUserPageAsync(applicationUserId);

        await page.GetButtonByText("Add API key").ClickAsync();

        await page.AssertOnAddApiKeyPageAsync();

        await page.FillFieldByLabelAsync("Key", apiKey);

        await page.GetButtonByText("Save").ClickAsync();

        await page.AssertOnEditApplicationUserPageAsync(applicationUserId);

        await page.AssertFlashMessageAsync("API key added");
    }

    [Fact]
    public async Task EditApiKey()
    {
        var applicationUser = await TestData.CreateApplicationUserAsync();
        var applicationUserId = applicationUser.UserId;
        var apiKey = await TestData.CreateApiKeyAsync(applicationUser.UserId);

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToApplicationUsersPageAsync();

        await page.AssertOnApplicationUsersPageAsync();

        await page.GetByRole(AriaRole.Link, new() { Name = applicationUser.Name, Exact = true }).ClickAsync();

        await page.AssertOnEditApplicationUserPageAsync(applicationUserId);

        await page.GetByRole(AriaRole.Link, new() { Name = apiKey.ApiKeyId.ToString(), Exact = true }).ClickAsync();

        await page.AssertOnEditApiKeyPageAsync(apiKey.ApiKeyId);

        await page.GetButtonByText("Expire").ClickAsync();

        await page.AssertOnEditApplicationUserPageAsync(applicationUserId);

        await page.AssertFlashMessageAsync("API key expired");
    }
}
