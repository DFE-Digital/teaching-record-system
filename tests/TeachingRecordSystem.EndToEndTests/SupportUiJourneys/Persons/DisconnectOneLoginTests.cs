using TeachingRecordSystem.Core.Services.Persons;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;

public class DisconnectOneLoginTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Theory]
    [InlineData(DisconnectOneLoginStayVerified.Yes)]
    [InlineData(DisconnectOneLoginStayVerified.No)]
    public async Task DisconnectOneLogin_FromPersonDetailPage_Success(DisconnectOneLoginStayVerified stayVerified)
    {
        var person = await TestData.CreatePersonAsync();
        var oneLogin = await TestData.CreateOneLoginUserAsync(person);
        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.ClickDisconnectOneLoginLinkAsync(oneLogin.EmailAddress!);

        await page.AssertOnDisconnectOneLoginIndexPageAsync(person.PersonId, oneLogin.Subject);
        await page.GetFieldByName<RadiosLocator>("Reason").GetItemByValue(nameof(DisconnectOneLoginReason.NewInformation)).Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDisconnectOneLoginVerifiedPageAsync(person.PersonId, oneLogin.Subject);
        await page.GetFieldByName<RadiosLocator>("StayVerified").GetItemByValue(stayVerified.ToString()).Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDisconnectOneLoginCheckYourAnswersPageAsync(person.PersonId, oneLogin.Subject);
        await page.GetButtonByText("Confirm and disconnect").ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
        await page.AssertFlashMessageAsync($"GOV.UK One Login disconnected from {person.FirstName} {person.LastName}’s record");

        await WithDbContextAsync(async dbContext =>
        {
            var updated = await dbContext.OneLoginUsers.SingleAsync(u => u.Subject == oneLogin.Subject);
            Assert.Null(updated.PersonId);
            Assert.Equal(stayVerified == DisconnectOneLoginStayVerified.Yes, updated.VerifiedOn is not null);
        });
    }

    [Fact]
    public async Task DisconnectOneLogin_Cancel_ReturnsToPersonDetailPage()
    {
        var person = await TestData.CreatePersonAsync();
        var oneLogin = await TestData.CreateOneLoginUserAsync(person);
        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.ClickDisconnectOneLoginLinkAsync(oneLogin.EmailAddress!);

        await page.AssertOnDisconnectOneLoginIndexPageAsync(person.PersonId, oneLogin.Subject);
        await page.GetFieldByName<RadiosLocator>("Reason").GetItemByValue(nameof(DisconnectOneLoginReason.NewInformation)).Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDisconnectOneLoginVerifiedPageAsync(person.PersonId, oneLogin.Subject);
        await page.GetButtonByText("Cancel").ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);

        await WithDbContextAsync(async dbContext =>
        {
            var updated = await dbContext.OneLoginUsers.SingleAsync(u => u.Subject == oneLogin.Subject);
            Assert.Equal(person.PersonId, updated.PersonId);
        });
    }

    [Fact]
    public async Task DisconnectOneLogin_NavigateBack()
    {
        var person = await TestData.CreatePersonAsync();
        var oneLogin = await TestData.CreateOneLoginUserAsync(person);
        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.ClickDisconnectOneLoginLinkAsync(oneLogin.EmailAddress!);

        await page.AssertOnDisconnectOneLoginIndexPageAsync(person.PersonId, oneLogin.Subject);
        await page.GetFieldByName<RadiosLocator>("Reason").GetItemByValue(nameof(DisconnectOneLoginReason.ConnectedIncorrectly)).Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDisconnectOneLoginVerifiedPageAsync(person.PersonId, oneLogin.Subject);
        await page.GetFieldByName<RadiosLocator>("StayVerified").GetItemByValue(nameof(DisconnectOneLoginStayVerified.Yes)).Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDisconnectOneLoginCheckYourAnswersPageAsync(person.PersonId, oneLogin.Subject);
        await page.BackLink.ClickAsync();

        await page.AssertOnDisconnectOneLoginVerifiedPageAsync(person.PersonId, oneLogin.Subject);
        await Expect(page.GetFieldByName<RadiosLocator>("StayVerified").GetItemByValue(nameof(DisconnectOneLoginStayVerified.Yes)).Input).ToBeCheckedAsync();

        await page.BackLink.ClickAsync();

        await page.AssertOnDisconnectOneLoginIndexPageAsync(person.PersonId, oneLogin.Subject);
        await Expect(page.GetFieldByName<RadiosLocator>("Reason").GetItemByValue(nameof(DisconnectOneLoginReason.ConnectedIncorrectly)).Input).ToBeCheckedAsync();

        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
    }
}
