using Optional;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;

namespace TeachingRecordSystem.EndToEndTests.AuthorizeAccessJourneys;

public partial class SignInTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task SignIn_UnknownUserNotVerified()
    {
        var subject = TestData.CreateOneLoginUserSubject();
        var email = Faker.Internet.Email();
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(subject, email));

        await using var context = await HostFixture.CreateBrowserContext(javascriptEnabled: false);
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync();

        await page.WaitForUrlPathAsync("/not-verified");
    }

    [Fact]
    public async Task SignIn_UnknownVerifiedUser_MatchesWithNino()
    {
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber());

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
        await page.CheckRadioByLabelAsync("Do you have a National Insurance number?", "Yes");
        await page.GetTextInputByLabel("National Insurance number").Input.FillAsync(person.NationalInsuranceNumber!);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/found");
        await page.GetByRole(AriaRole.Link, new() { Name = "access your teaching record", Exact = true }).ClickAsync();

        await page.AssertSignedInAsync(person.Trn);
    }

    [Fact]
    public async Task SignIn_UnknownVerifiedUserWithUnmatchedNino_MatchesWithTrn()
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
        await page.CheckRadioByLabelAsync("Do you have a National Insurance number?", "Yes");
        await page.GetTextInputByLabel("National Insurance number").Input.FillAsync(TestData.GenerateNationalInsuranceNumber());
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/trn");
        await page.GetFieldByName<RadiosLocator>("HaveTrn").GetItemByLabel("Yes").Input.CheckAsync();
        await page.GetTextInputByLabel("Teacher reference number").Input.FillAsync(person.Trn);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/found");
        await page.GetByRole(AriaRole.Link, new() { Name = "access your teaching record", Exact = true }).ClickAsync();

        await page.AssertSignedInAsync(person.Trn);
    }

    [Fact]
    public async Task SignIn_UnknownVerifiedUserWithoutNino_MatchesWithTrn()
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
        await page.GetFieldByName<RadiosLocator>("HaveTrn").GetItemByLabel("Yes").Input.CheckAsync();
        await page.GetTextInputByLabel("Teacher reference number").Input.FillAsync(person.Trn);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/found");
        await page.GetByRole(AriaRole.Link, new() { Name = "access your teaching record", Exact = true }).ClickAsync();

        await page.AssertSignedInAsync(person.Trn);
    }

    [Fact]
    public async Task SignIn_UnknownVerifiedUser_DoesNotMatchWithNinoOrTrn()
    {
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber(false));

        var subject = TestData.CreateOneLoginUserSubject();
        var email = Faker.Internet.Email();
        var coreIdentityVc = TestData.CreateOneLoginCoreIdentityVc(person.FirstName, person.LastName, person.DateOfBirth!.Value);
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(subject, email, coreIdentityVc));

        await using var context = await HostFixture.CreateBrowserContext(false);
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync();

        await page.WaitForUrlPathAsync("/connect");
        await page.GetButtonByText("Find your teaching record").ClickAsync();

        await page.WaitForUrlPathAsync("/national-insurance-number");
        await page.CheckRadioByLabelAsync("Do you have a National Insurance number?", "Yes");
        await page.GetTextInputByLabel("National Insurance number").Input.FillAsync(TestData.GenerateNationalInsuranceNumber());
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/trn");
        await page.GetFieldByName<RadiosLocator>("HaveTrn").GetItemByLabel("Yes").Input.CheckAsync();
        await page.GetTextInputByLabel("Teacher reference number").Input.FillAsync("9999999");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/not-found");
        await page.GetButtonByText("Next").ClickAsync();

        var trainingProvider = (await TestData.ReferenceDataCache.GetTrainingProvidersAsync())
            .First(x => !x.Name.Contains('\''));
        var qtsSubject = (await TestData.ReferenceDataCache.GetTrainingSubjectsAsync())
            .First(x => !x.Name.Contains('\''));

        await page.WaitForUrlPathAsync("/qts-status");
        await page.CheckRadioByLabelAsync("Do you have qualified teacher status (QTS)", "Yes");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/qts-details");
        // With few options, the selects aren't enhanced into autocompletes, which would hide them
        await Expect(page.GetFieldByName<SelectLocator>("TrainingProviderId").Select).ToBeVisibleAsync();
        await Expect(page.GetFieldByName<SelectLocator>("SubjectId").Select).ToBeVisibleAsync();
        await page.FillFieldByNameAsync("YearQtsReceived", TimeProvider.UtcNow.Year.ToString());
        await page.GetFieldByName<SelectLocator>("TrainingProviderId").Select.SelectOptionAsync(trainingProvider.TrainingProviderId.ToString());
        await page.GetFieldByName<SelectLocator>("SubjectId").Select.SelectOptionAsync(qtsSubject.TrainingSubjectId.ToString());
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/check-answers");
        await page.GetButtonByText("Submit support request").ClickAsync();

        await page.WaitForUrlPathAsync("/request-submitted");
    }

    [Fact]
    public async Task SignIn_UnknownVerifiedUserWithTrnTokenAndMatchingDetails_MatchesWithTrn()
    {
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber(false));

        var subject = TestData.CreateOneLoginUserSubject();
        var email = Faker.Internet.Email();
        var coreIdentityVc = TestData.CreateOneLoginCoreIdentityVc(person.FirstName, person.LastName, person.DateOfBirth!.Value);
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(subject, email, coreIdentityVc));

        var trnToken = Guid.NewGuid().ToString();

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.AuthzRegistrationTokens.Add(new AuthzRegistrationToken()
            {
                Token = trnToken,
                Trn = person.Trn,
                CreatedUtc = TimeProvider.UtcNow,
                ExpiresUtc = TimeProvider.UtcNow.AddDays(1),
                EmailAddress = email,
                IsActive = true
            });
            await dbContext.SaveChangesAsync();
        });

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync(trnToken: trnToken);

        await page.AssertSignedInAsync(person.Trn);
    }

    [Fact]
    public async Task SignIn_KnownUser()
    {
        var person = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(person);

        SetCurrentOneLoginUser(OneLoginUserInfo.Create(oneLoginUser.Subject, oneLoginUser.EmailAddress!));

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync();

        await page.AssertSignedInAsync(person.Trn);
    }

    [Fact]
    public async Task SignIn_UnknownUser_OneLoginUserIsAttachedToTrnRequest()
    {
        var applicationUser = await TestData.CreateApplicationUserAsync();
        var trnRequestId = Guid.NewGuid().ToString();

        var subject = TestData.CreateOneLoginUserSubject();

        var person = await TestData.CreatePersonAsync(p => p
            .WithTrnRequest(applicationUser.UserId, trnRequestId, identityVerified: true, oneLoginUserSubject: subject));

        var oneLoginUser = await TestData.CreateOneLoginUserAsync(subject: Option.Some(subject));

        SetCurrentOneLoginUser(OneLoginUserInfo.Create(oneLoginUser.Subject, oneLoginUser.EmailAddress!));

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync();

        await page.AssertSignedInAsync(person.Trn);
    }

    [Fact]
    public async Task SignIn_UnknownUnverifiedUser()
    {
        var subject = TestData.CreateOneLoginUserSubject();
        var email = Faker.Internet.Email();
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(subject, email));

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync();

        await page.WaitForUrlPathAsync("/not-verified");
        await page.GetByRole(AriaRole.Button, new() { Name = "Verify using my personal details", Exact = true }).ClickAsync();

        await page.WaitForUrlPathAsync("/name");
        await page.FillFieldByLabelAsync("First name", TestData.GenerateFirstName());
        await page.FillFieldByLabelAsync("Last name", TestData.GenerateLastName());
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/date-of-birth");
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync("15", "06", "1990");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/national-insurance-number");
        await page.CheckRadioByLabelAsync("Do you have a National Insurance number?", "Yes");
        await page.GetTextInputByLabel("National Insurance number").Input.FillAsync(TestData.GenerateNationalInsuranceNumber());
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/trn");
        await page.GetFieldByName<RadiosLocator>("HaveTrn").GetItemByLabel("Yes").Input.CheckAsync();
        await page.GetTextInputByLabel("Teacher reference number").Input.FillAsync("9999999");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/proof-of-identity");
        await page
            .GetFieldByName<FileUploadLocator>("File").Input
            .SetInputFilesAsync(
                new FilePayload
                {
                    Name = "identity.jpg",
                    MimeType = "image/jpeg",
                    Buffer = TestData.JpegImage
                });
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/check-answers");
        await page.GetButtonByText("Submit support request").ClickAsync();

        await page.WaitForUrlPathAsync("/request-submitted");
    }
}
