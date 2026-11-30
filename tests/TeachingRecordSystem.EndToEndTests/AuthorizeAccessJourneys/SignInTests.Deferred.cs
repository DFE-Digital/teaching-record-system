using TeachingRecordSystem.Core.Models.SupportTasks;

namespace TeachingRecordSystem.EndToEndTests.AuthorizeAccessJourneys;

public partial class SignInTests
{
    [Fact]
    public async Task SignIn_DeferredRecordMatchingPolicy_UserHasPendingIdVerificationTask()
    {
        var oneLoginUser = await TestData.CreateOneLoginUserAsync();
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(oneLoginUser.Subject, oneLoginUser.EmailAddress!));

        await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(oneLoginUser.Subject);

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync(deferred: true);

        await page.WaitForUrlPathAsync("/pending-support-request");
    }

    [Fact]
    public async Task SignIn_DeferredRecordMatchingPolicy_UserHasPendingMatchingTask_ReturnsExistingTrnRequestIdAndSignsIn()
    {
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(oneLoginUser.Subject, oneLoginUser.EmailAddress!));

        var applicationUserId = HostFixture.DeferredRecordMatchingPolicyApplicationUserId;
        var trnRequestId = Guid.NewGuid().ToString();

        await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
            oneLoginUser.Subject,
            t => t.WithClientApplicationUserId(applicationUserId).WithTrnRequestId(trnRequestId));

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync(deferred: true);

        await page.AssertSignedInWithDormantTrnRequestAsync(trnRequestId);

        await page.CloseAsync();
    }

    [Fact]
    public async Task SignIn_DeferredRecordMatchingPolicy_UserWasVerifiedViaSupportTaskButNotMatched_ReturnsExistingTrnRequestIdAndSignsIn()
    {
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(oneLoginUser.Subject, oneLoginUser.EmailAddress!));

        var applicationUserId = HostFixture.DeferredRecordMatchingPolicyApplicationUserId;
        var trnRequestId = Guid.NewGuid().ToString();

        var supportTask = await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
            oneLoginUser.Subject,
            t => t.WithClientApplicationUserId(applicationUserId).WithTrnRequestId(trnRequestId));

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(supportTask);

            supportTask.Status = SupportTaskStatus.Closed;
            supportTask.Data = (OneLoginUserIdVerificationData)supportTask.Data with
            {
                Outcome = OneLoginUserIdVerificationOutcome.VerifiedOnlyWithoutMatches
            };

            await dbContext.SaveChangesAsync();
        });

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync(deferred: true);

        await page.AssertSignedInWithDormantTrnRequestAsync(trnRequestId);

        await page.CloseAsync();
    }

    [Fact]
    public async Task SignIn_DeferredRecordMatchingPolicy_VerifiedUserWithNoTrn_CreatesDormantTrnRequestAndSignsIn()
    {
        var subject = TestData.CreateOneLoginUserSubject();
        var email = Faker.Internet.Email();
        var coreIdentityVc = TestData.CreateOneLoginCoreIdentityVc(
            TestData.GenerateFirstName(),
            TestData.GenerateLastName(),
            TestData.GenerateDateOfBirth());
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(subject, email, coreIdentityVc));

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync(deferred: true);

        await page.WaitForUrlPathAsync("/connect");
        await page.GetButtonByText("Find your teaching record").ClickAsync();

        await page.WaitForUrlPathAsync("/national-insurance-number");
        await page.CheckRadioByLabelAsync("Do you have a National Insurance number?", "Yes");
        await page.GetTextInputByLabel("National Insurance number").Input.FillAsync(TestData.GenerateNationalInsuranceNumber());
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/trn");
        await page.GetFieldByName<RadiosLocator>("HaveTrn").GetItemByLabel("No").Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/trn-deferred");

        await page.GetButtonByText("Continue").ClickAsync();

        var trnRequestId = await WithDbContextAsync(async dbContext =>
        {
            var trnRequest = await dbContext.TrnRequestMetadata
                .Where(r => r.OneLoginUserSubject == subject)
                .OrderByDescending(r => r.CreatedOn)
                .SingleOrDefaultAsync();

            Assert.NotNull(trnRequest);

            return trnRequest.RequestId;
        });

        await page.AssertSignedInWithDormantTrnRequestAsync(trnRequestId);

        await page.CloseAsync();
    }

    [Fact]
    public async Task SignIn_DeferredRecordMatchingPolicy_VerifiedUserWithUnmatchedTrn_CreatesSupportTaskWithDormantTrnRequestAndSignsIn()
    {
        var subject = TestData.CreateOneLoginUserSubject();
        var email = Faker.Internet.Email();
        var coreIdentityVc = TestData.CreateOneLoginCoreIdentityVc(
            TestData.GenerateFirstName(),
            TestData.GenerateLastName(),
            TestData.GenerateDateOfBirth());
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(subject, email, coreIdentityVc));

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync(deferred: true);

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
            .Where(x => !x.Name.Contains('\''))
            .First();
        var qtsSubject = (await TestData.ReferenceDataCache.GetTrainingSubjectsAsync())
            .Where(x => !x.Name.Contains('\''))
            .First();

        await page.WaitForUrlPathAsync("/qts-status");
        await page.CheckRadioByLabelAsync("Do you have qualified teacher status (QTS)", "Yes");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/qts-details");
        await page.FillFieldByNameAsync("YearQtsReceived", TimeProvider.UtcNow.Year.ToString());
        await page.FillAutocompleteAsync("Training provider", trainingProvider.Name);
        await page.FillAutocompleteAsync("Subject", qtsSubject.Name);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/check-answers");
        await page.GetButtonByText("Submit support request").ClickAsync();

        await page.WaitForUrlPathAsync("/request-submitted");

        var (trnRequestId, supportTaskReference) = await WithDbContextAsync(async dbContext =>
        {
            var trnRequest = await dbContext.TrnRequestMetadata
                .Where(r => r.OneLoginUserSubject == subject)
                .OrderByDescending(r => r.CreatedOn)
                .SingleOrDefaultAsync();

            Assert.NotNull(trnRequest);
            Assert.Equal(TrnRequestStatus.Dormant, trnRequest.Status);

            var supportTask = await dbContext.SupportTasks
                .Where(st => st.OneLoginUserSubject == subject)
                .OrderByDescending(st => st.CreatedOn)
                .SingleOrDefaultAsync();

            Assert.NotNull(supportTask);
            Assert.Equal(SupportTaskType.OneLoginUserRecordMatching, supportTask.SupportTaskType);
            Assert.Equal(SupportTaskStatus.Open, supportTask.Status);
            Assert.Equal(trnRequest.RequestId, supportTask.TrnRequestId);
            Assert.Equal(trnRequest.ApplicationUserId, supportTask.TrnRequestApplicationUserId);

            return (trnRequest.RequestId, supportTask.SupportTaskReference);
        });

        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertSignedInWithDormantTrnRequestAsync(trnRequestId);

        await page.CloseAsync();
    }

    [Fact]
    public async Task SignIn_DeferredRecordMatchingPolicy_VerifiedUserWithUnmatchedTrn_ChoosesNoQts_GoesToCheckAnswers()
    {
        var subject = TestData.CreateOneLoginUserSubject();
        var email = Faker.Internet.Email();
        var coreIdentityVc = TestData.CreateOneLoginCoreIdentityVc(
            TestData.GenerateFirstName(),
            TestData.GenerateLastName(),
            TestData.GenerateDateOfBirth());
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(subject, email, coreIdentityVc));

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync(deferred: true);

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

        await page.WaitForUrlPathAsync("/qts-status");
        await page.CheckRadioByLabelAsync("Do you have qualified teacher status (QTS)", "No");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/check-answers");
    }

    [Fact]
    public async Task SignIn_DeferredRecordMatchingPolicy_VerifiedUserWithUnmatchedTrn_CanChangeQtsDetailsFromCheckAnswers()
    {
        var subject = TestData.CreateOneLoginUserSubject();
        var email = Faker.Internet.Email();
        var coreIdentityVc = TestData.CreateOneLoginCoreIdentityVc(
            TestData.GenerateFirstName(),
            TestData.GenerateLastName(),
            TestData.GenerateDateOfBirth());
        SetCurrentOneLoginUser(OneLoginUserInfo.Create(subject, email, coreIdentityVc));

        var trainingProviders = (await TestData.ReferenceDataCache.GetTrainingProvidersAsync())
            .Where(x => !x.Name.Contains('\''))
            .Take(2)
            .ToArray();
        Assert.Equal(2, trainingProviders.Length);

        var subjects = (await TestData.ReferenceDataCache.GetTrainingSubjectsAsync())
            .Where(x => !x.Name.Contains('\''))
            .Take(2)
            .ToArray();
        Assert.Equal(2, subjects.Length);

        var currentYear = TimeProvider.UtcNow.Year.ToString();
        var previousYear = (TimeProvider.UtcNow.Year - 1).ToString();

        await using var context = await HostFixture.CreateBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToAuthorizeAccessTestStartPageAsync(deferred: true);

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

        await page.WaitForUrlPathAsync("/qts-status");
        await page.CheckRadioByLabelAsync("Do you have qualified teacher status (QTS)", "Yes");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/qts-details");
        await page.FillFieldByNameAsync("YearQtsReceived", currentYear);
        await page.FillAutocompleteAsync("Training provider", trainingProviders[0].Name);
        await page.FillAutocompleteAsync("Subject", subjects[0].Name);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/check-answers");
        await Expect(page.GetSummaryListRowByKey("Year received").Value).ToContainTextAsync(currentYear);
        await Expect(page.GetSummaryListRowByKey("Provider").Value).ToContainTextAsync(trainingProviders[0].Name);
        await Expect(page.GetSummaryListRowByKey("Subject").Value).ToContainTextAsync(subjects[0].Name);

        await page.GetSummaryListRowByKey("Year received").ChangeLink.ClickAsync();
        await page.WaitForUrlPathAsync("/qts-details");
        await page.FillFieldByNameAsync("YearQtsReceived", previousYear);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/check-answers");
        await Expect(page.GetSummaryListRowByKey("Year received").Value).ToContainTextAsync(previousYear);
        await Expect(page.GetSummaryListRowByKey("Provider").Value).ToContainTextAsync(trainingProviders[0].Name);
        await Expect(page.GetSummaryListRowByKey("Subject").Value).ToContainTextAsync(subjects[0].Name);

        await page.GetSummaryListRowByKey("Provider").ChangeLink.ClickAsync();
        await page.WaitForUrlPathAsync("/qts-details");
        await page.FillAutocompleteAsync("Training provider", trainingProviders[1].Name);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/check-answers");
        await Expect(page.GetSummaryListRowByKey("Year received").Value).ToContainTextAsync(previousYear);
        await Expect(page.GetSummaryListRowByKey("Provider").Value).ToContainTextAsync(trainingProviders[1].Name);
        await Expect(page.GetSummaryListRowByKey("Subject").Value).ToContainTextAsync(subjects[0].Name);

        await page.GetSummaryListRowByKey("Subject").ChangeLink.ClickAsync();
        await page.WaitForUrlPathAsync("/qts-details");
        await page.FillAutocompleteAsync("Subject", subjects[1].Name);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync("/check-answers");
        await Expect(page.GetSummaryListRowByKey("Year received").Value).ToContainTextAsync(previousYear);
        await Expect(page.GetSummaryListRowByKey("Provider").Value).ToContainTextAsync(trainingProviders[1].Name);
        await Expect(page.GetSummaryListRowByKey("Subject").Value).ToContainTextAsync(subjects[1].Name);
    }
}
