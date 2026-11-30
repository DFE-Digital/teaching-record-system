using Optional;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;

public class ConnectOneLoginTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ConnectOneLogin_Success(bool isVerified)
    {
        var person = await TestData.CreatePersonAsync();
        var email = $"test-{Guid.NewGuid()}@example.com";
        var oneLoginUser = isVerified
            ? await TestData.CreateOneLoginUserAsync(
                personId: null,
                email: Option.Some<string?>(email),
                verifiedInfo: (["John", "Doe"], new DateOnly(1990, 1, 15)))
            : await TestData.CreateOneLoginUserAsync(
                email: Option.Some<string?>(email),
                verified: false);

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetButtonByText("Connect record to GOV.UK One Login").ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login");
        await page.FillFieldByNameAsync("EmailAddress", oneLoginUser.EmailAddress!);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login/match");
        await page.GetButtonByText("Connect record to GOV.UK One Login").ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login/reason");
        await page.GetFieldByName<RadiosLocator>("ConnectReason").GetItemByValue("SystemCouldNotMatch").Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login/check-answers");

        if (!isVerified)
        {
            await page.GetFieldByName<CheckboxesLocator>("IdentityConfirmed").GetItemByValue("True").Input.CheckAsync();
        }

        await page.GetButtonByText("Confirm and connect").ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}");
        var expectedFlashMessage = $"Record connected to {string.JoinNonEmpty(' ', person.FirstName, person.MiddleName, person.LastName)}’s GOV.UK One Login";
        await page.AssertFlashMessageAsync(expectedHeader: expectedFlashMessage);
    }

    [Fact]
    public async Task ConnectOneLogin_NavigateBack()
    {
        var person = await TestData.CreatePersonAsync();
        var email = $"test-{Guid.NewGuid()}@example.com";
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(
            email: Option.Some<string?>(email),
            verified: false);

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetButtonByText("Connect record to GOV.UK One Login").ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login");
        await page.FillFieldByNameAsync("EmailAddress", oneLoginUser.EmailAddress!);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login/match");
        await page.GetButtonByText("Connect record to GOV.UK One Login").ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login/reason");
        await page.GetFieldByName<RadiosLocator>("ConnectReason").GetItemByValue("SystemCouldNotMatch").Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login/check-answers");
        await page.BackLink.ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login/reason");
        await page.BackLink.ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login/match");
        await page.BackLink.ClickAsync();

        await page.WaitForUrlPathAsync($"/persons/{person.PersonId}/connect-one-login");
        await Expect(page.GetFieldByName<TextInputLocator>("EmailAddress").Input).ToHaveValueAsync(oneLoginUser.EmailAddress!);
    }
}
