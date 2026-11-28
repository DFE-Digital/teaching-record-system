using TeachingRecordSystem.Core.Services.OneLogin;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.OneLogins;

public class DisconnectPersonTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Theory]
    [InlineData(DisconnectPersonReason.NewInformation, null, DisconnectPersonStayVerified.Yes)]
    [InlineData(DisconnectPersonReason.AnotherReason, "Test disconnection reason details", DisconnectPersonStayVerified.No)]
    public async Task DisconnectPerson_FromOneLoginDetailPage_Success(
        DisconnectPersonReason reason,
        string? reasonDetail,
        DisconnectPersonStayVerified stayVerified)
    {
        var person = await TestData.CreatePersonAsync();
        var oneLogin = await TestData.CreateOneLoginUserAsync(person);
        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToOneLoginDetailPageAsync(oneLogin.Subject);
        await page.ClickDisconnectRecordButtonAsync();

        await page.AssertOnDisconnectPersonIndexPageAsync(oneLogin.Subject, person.PersonId);
        await page.GetFieldByName<RadiosLocator>("Reason").GetItemByValue(reason.ToString()).Input.CheckAsync();

        if (reasonDetail is not null)
        {
            await page.FillAsync("textarea[name='ReasonDetail']", reasonDetail);
        }

        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDisconnectPersonVerifiedPageAsync(oneLogin.Subject, person.PersonId);
        await page.GetFieldByName<RadiosLocator>("StayVerified").GetItemByValue(stayVerified.ToString()).Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDisconnectPersonCheckYourAnswersPageAsync(oneLogin.Subject, person.PersonId);
        await page.GetButtonByText("Confirm and disconnect").ClickAsync();

        await page.AssertOnOneLoginDetailPageAsync(oneLogin.Subject);
        await page.AssertFlashMessageAsync($"{person.FirstName} {person.LastName}’s record disconnected from GOV.UK One Login");

        await WithDbContextAsync(async dbContext =>
        {
            var updated = await dbContext.OneLoginUsers.SingleAsync(u => u.Subject == oneLogin.Subject);
            Assert.Null(updated.PersonId);
            Assert.Equal(stayVerified == DisconnectPersonStayVerified.Yes, updated.VerifiedOn is not null);
        });
    }

    [Fact]
    public async Task DisconnectPerson_Cancel_ReturnsToOneLoginDetailPage()
    {
        var person = await TestData.CreatePersonAsync();
        var oneLogin = await TestData.CreateOneLoginUserAsync(person);
        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToOneLoginDetailPageAsync(oneLogin.Subject);
        await page.ClickDisconnectRecordButtonAsync();

        await page.AssertOnDisconnectPersonIndexPageAsync(oneLogin.Subject, person.PersonId);
        await page.GetFieldByName<RadiosLocator>("Reason").GetItemByValue(nameof(DisconnectPersonReason.NewInformation)).Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDisconnectPersonVerifiedPageAsync(oneLogin.Subject, person.PersonId);
        await page.GetButtonByText("Cancel").ClickAsync();

        await page.AssertOnOneLoginDetailPageAsync(oneLogin.Subject);

        await WithDbContextAsync(async dbContext =>
        {
            var updated = await dbContext.OneLoginUsers.SingleAsync(u => u.Subject == oneLogin.Subject);
            Assert.Equal(person.PersonId, updated.PersonId);
        });
    }

    [Fact]
    public async Task DisconnectPerson_NavigateBack()
    {
        var person = await TestData.CreatePersonAsync();
        var oneLogin = await TestData.CreateOneLoginUserAsync(person);
        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToOneLoginDetailPageAsync(oneLogin.Subject);
        await page.ClickDisconnectRecordButtonAsync();

        await page.AssertOnDisconnectPersonIndexPageAsync(oneLogin.Subject, person.PersonId);
        await page.GetFieldByName<RadiosLocator>("Reason").GetItemByValue(nameof(DisconnectPersonReason.ConnectedIncorrectly)).Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDisconnectPersonVerifiedPageAsync(oneLogin.Subject, person.PersonId);
        await page.GetFieldByName<RadiosLocator>("StayVerified").GetItemByValue(nameof(DisconnectPersonStayVerified.Yes)).Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDisconnectPersonCheckYourAnswersPageAsync(oneLogin.Subject, person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnDisconnectPersonVerifiedPageAsync(oneLogin.Subject, person.PersonId);
        await Expect(page.GetFieldByName<RadiosLocator>("StayVerified").GetItemByValue(nameof(DisconnectPersonStayVerified.Yes)).Input).ToBeCheckedAsync();

        await page.BackLink.ClickAsync();

        await page.AssertOnDisconnectPersonIndexPageAsync(oneLogin.Subject, person.PersonId);
        await Expect(page.GetFieldByName<RadiosLocator>("Reason").GetItemByValue(nameof(DisconnectPersonReason.ConnectedIncorrectly)).Input).ToBeCheckedAsync();

        await page.BackLink.ClickAsync();

        await page.AssertOnOneLoginDetailPageAsync(oneLogin.Subject);
    }
}
