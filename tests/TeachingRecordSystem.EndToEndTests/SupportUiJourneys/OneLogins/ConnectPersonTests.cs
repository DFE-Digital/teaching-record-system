using Optional;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.OneLogins;

public class ConnectPersonTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ConnectPerson_Success(bool isVerified)
    {
        var person = await TestData.CreatePersonAsync();
        var email = $"test-{Guid.NewGuid()}@example.com";
        var oneLoginUser = isVerified
            ? await TestData.CreateOneLoginUserAsync(
                personId: null,
                email: Option.Some<string?>(email),
                verifiedInfo: (["John", "Doe"], new DateOnly(1990, 1, 15)))
            : await TestData.CreateOneLoginUserAsync(
                personId: null,
                email: Option.Some<string?>(email),
                verifiedInfo: null);

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToOneLoginDetailPageAsync(oneLoginUser.Subject);
        await page.GetButtonByText("Connect to a record").ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person");
        await page.FillFieldByNameAsync("Trn", person.Trn);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person/match");
        await page.GetButtonByText("Connect record to GOV.UK One Login").ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person/reason");
        await page.GetFieldByName<RadiosLocator>("ConnectReason").GetItemByValue("DataLossOrIncompleteInformation").Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person/check-answers");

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
    public async Task ConnectPerson_NavigateBack()
    {
        var person = await TestData.CreatePersonAsync();
        var email = $"test-{Guid.NewGuid()}@example.com";
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(
            personId: null,
            email: Option.Some<string?>(email),
            verifiedInfo: null);

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToOneLoginDetailPageAsync(oneLoginUser.Subject);
        await page.GetButtonByText("Connect to a record").ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person");
        await page.FillFieldByNameAsync("Trn", person.Trn);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person/match");
        await page.GetButtonByText("Connect record to GOV.UK One Login").ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person/reason");
        await page.GetFieldByName<RadiosLocator>("ConnectReason").GetItemByValue("DataLossOrIncompleteInformation").Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person/check-answers");
        await page.BackLink.ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person/reason");
        await page.BackLink.ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person/match");
        await page.BackLink.ClickAsync();

        await page.WaitForUrlPathAsync($"/one-logins/{oneLoginUser.Subject}/connect-person");
        await Expect(page.GetFieldByName<TextInputLocator>("Trn").Input).ToHaveValueAsync(person.Trn);
    }
}
