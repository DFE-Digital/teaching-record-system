namespace TeachingRecordSystem.EndToEndTests.AuthorizeAccessJourneys;

public partial class SignInTests
{
    [Fact]
    public async Task SignIn_RequiredRecordMatchingPolicy_UserHasPendingIdVerificationTask()
    {
        var oneLoginUser = await TestData.CreateOneLoginUserAsync();
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(oneLoginUser.Subject, oneLoginUser.EmailAddress!));

        await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(oneLoginUser.Subject);

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync();

        await page.WaitForUrlPathAsync("/pending-support-request");
    }

    [Fact]
    public async Task SignIn_RequiredRecordMatchingPolicy_UserHasPendingMatchingTask()
    {
        var oneLoginUser = await TestData.CreateOneLoginUserAsync();
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(oneLoginUser.Subject, oneLoginUser.EmailAddress!));

        await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(oneLoginUser.Subject);

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync();

        await page.WaitForUrlPathAsync("/pending-support-request");
    }

    [Fact]
    public async Task SignIn_RequiredRecordMatchingPolicy_UnknownVerifiedUserWithNeitherNinoNorTrn_DoesNotMatch()
    {
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber(false));

        var subject = TestData.CreateOneLoginUserSubject();
        var email = Faker.Internet.Email();
        var coreIdentityVc = TestData.CreateOneLoginCoreIdentityVc(person.FirstName, person.LastName, person.DateOfBirth!.Value);
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(subject, email, coreIdentityVc));

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync();

        await page.WaitForUrlPathAsync("/connect");
        await page.GetButtonByText("Find your teaching record").ClickAsync();

        await page.WaitForUrlPathAsync("/national-insurance-number");
        await page.CheckRadioByLabelAsync("Do you have a National Insurance number?", "No");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/trn");
        await page.GetFieldByName<RadiosLocator>("HaveTrn").GetItemByLabel("No").Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/no-trn");
    }
}
