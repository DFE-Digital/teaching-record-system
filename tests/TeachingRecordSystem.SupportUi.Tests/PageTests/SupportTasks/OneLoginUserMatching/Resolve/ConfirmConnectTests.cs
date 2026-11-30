using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.Core.Models.SupportTasks;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.SupportTasks.OneLoginUserMatching.Resolve;

public class ConfirmConnectTests(HostFixture hostFixture) : ResolveOneLoginUserMatchingTestBase(hostFixture)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Get_ValidRequest_ShowsExpectedData(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var (oneLoginUser, supportTask, matchedPerson) = await CreateUserSupportTaskAndMatchingPerson(isRecordMatchingOnlySupportTask);

        var journeyInstance = await CreateJourneyInstanceAsync(
            supportTask,
            state =>
            {
                state.Verified = true;
                state.MatchedPersonId = matchedPerson.PersonId;
            });

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-connect?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var oneLoginUserSummaryList = doc.GetElementByTestId("one-login-user-details");
        Assert.SummaryListHasRow(oneLoginUserSummaryList, "Email address", oneLoginUser.EmailAddress);

        var matchedPersonSummaryList = doc.GetElementByTestId("matched-person-details");
        Assert.SummaryListHasRow(matchedPersonSummaryList, "Name", $"{matchedPerson.FirstName} {matchedPerson.MiddleName} {matchedPerson.LastName}");
        Assert.SummaryListHasRow(matchedPersonSummaryList, "Email address", matchedPerson.EmailAddress);
        Assert.SummaryListHasRow(matchedPersonSummaryList, "Date of birth", matchedPerson.DateOfBirth?.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(matchedPersonSummaryList, "TRN", matchedPerson.Trn);
        Assert.SummaryListHasRow(matchedPersonSummaryList, "National Insurance number", matchedPerson.NationalInsuranceNumber);
    }

    [Fact]
    public async Task Post_IdVerificationSupportTaskMarksUserVerifiedAndMatchedClosesSupportTaskAndRedirectsToListPageWithFlashMessage()
    {
        // Arrange
        var (oneLoginUser, supportTask, matchedPerson) = await CreateUserSupportTaskAndMatchingPerson(isRecordMatchingOnlySupportTask: false);

        var journeyInstance = await CreateJourneyInstanceAsync(
            supportTask,
            state =>
            {
                state.Verified = true;
                state.MatchedPersonId = matchedPerson.PersonId;
            });

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-connect?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        await WithDbContextAsync(async dbContext =>
        {
            var updatedSupportTask = await
                dbContext.SupportTasks.SingleAsync(t => t.SupportTaskReference == supportTask.SupportTaskReference);
            Assert.Equal(SupportTaskStatus.Closed, updatedSupportTask.Status);
            var updatedSupportTaskData = updatedSupportTask.GetData<OneLoginUserIdVerificationData>();
            Assert.True(updatedSupportTaskData.Verified);
            Assert.Equal(OneLoginUserIdVerificationOutcome.VerifiedAndConnected, updatedSupportTaskData.Outcome);

            var updatedOneLoginUser = await dbContext.OneLoginUsers.SingleAsync(o => o.Subject == oneLoginUser.Subject);
            Assert.Equal(TimeProvider.UtcNow, updatedOneLoginUser.VerifiedOn);
            Assert.Equal(matchedPerson.PersonId, updatedOneLoginUser.PersonId);
        });

        Events.AssertProcessesCreated(p => Assert.Equal(ProcessType.OneLoginUserIdVerificationSupportTaskCompleting, p.ProcessContext.ProcessType));

        var nextPage = await response.FollowRedirectAsync(HttpClient);
        var nextPageDoc = await Assert.HtmlResponseAsync(nextPage);
        Assert.NotificationBannerContains(nextPageDoc, $"GOV.UK One Login connected to {matchedPerson.FirstName} {matchedPerson.MiddleName} {matchedPerson.LastName}’s record");

        Assert.RedirectsTo(response, "/support-tasks/one-login-user-matching/id-verification");
    }

    [Fact]
    public async Task Post_RecordMatchingSupportTaskMarksUserVerifiedAndMatchedClosesSupportTaskAndRedirectsToListPageWithFlashMessage()
    {
        // Arrange
        var (oneLoginUser, supportTask, matchedPerson) = await CreateUserSupportTaskAndMatchingPerson(isRecordMatchingOnlySupportTask: true);

        var journeyInstance = await CreateJourneyInstanceAsync(
            supportTask,
            state =>
            {
                state.Verified = true;
                state.MatchedPersonId = matchedPerson.PersonId;
            });

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-connect?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        await WithDbContextAsync(async dbContext =>
        {
            var updatedSupportTask = await
                dbContext.SupportTasks.SingleAsync(t => t.SupportTaskReference == supportTask.SupportTaskReference);
            Assert.Equal(SupportTaskStatus.Closed, updatedSupportTask.Status);
            var updatedSupportTaskData = updatedSupportTask.GetData<OneLoginUserRecordMatchingData>();
            Assert.Equal(OneLoginUserRecordMatchingOutcome.Connected, updatedSupportTaskData.Outcome);

            var updatedOneLoginUser = await dbContext.OneLoginUsers.SingleAsync(o => o.Subject == oneLoginUser.Subject);
            Assert.Equal(matchedPerson.PersonId, updatedOneLoginUser.PersonId);
        });

        Events.AssertProcessesCreated(p => Assert.Equal(ProcessType.OneLoginUserRecordMatchingSupportTaskCompleting, p.ProcessContext.ProcessType));

        var nextPage = await response.FollowRedirectAsync(HttpClient);
        var nextPageDoc = await Assert.HtmlResponseAsync(nextPage);
        Assert.NotificationBannerContains(nextPageDoc, $"GOV.UK One Login connected to {matchedPerson.FirstName} {matchedPerson.MiddleName} {matchedPerson.LastName}’s record");

        Assert.RedirectsTo(response, "/support-tasks/one-login-user-matching/record-matching");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Post_Cancel_DeletesJourneyAndRedirectToListPage(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var (oneLoginUser, supportTask, matchedPerson) = await CreateUserSupportTaskAndMatchingPerson(isRecordMatchingOnlySupportTask);

        var journeyInstance = await CreateJourneyInstanceAsync(
            supportTask,
            state =>
            {
                state.Verified = true;
                state.MatchedPersonId = matchedPerson.PersonId;
            });

        var request = new FormSubmission($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-connect?{journeyInstance.GetUniqueIdQueryParameter()}") { { "Cancel", "true" } }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        if (isRecordMatchingOnlySupportTask)
        {
            Assert.Equal("/support-tasks/one-login-user-matching/record-matching", response.Headers.Location?.OriginalString);
        }
        else
        {
            Assert.Equal("/support-tasks/one-login-user-matching/id-verification", response.Headers.Location?.OriginalString);
        }

        Assert.Null(GetJourneyInstanceState(journeyInstance));
    }

    private async Task<(OneLoginUser User, SupportTask SupportTask, Person MatchedPerson)> CreateUserSupportTaskAndMatchingPerson(bool isRecordMatchingOnlySupportTask)
    {
        var matchedPerson = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber().WithEmailAddress());
        var applicationUser = await TestData.CreateApplicationUserAsync();

        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: isRecordMatchingOnlySupportTask);

        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithVerifiedNames([matchedPerson.FirstName, matchedPerson.LastName])
                    .WithVerifiedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!)
                    .WithClientApplicationUserId(applicationUser.UserId)) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithStatedFirstName(matchedPerson.FirstName)
                    .WithStatedLastName(matchedPerson.LastName)
                    .WithStatedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!)
                    .WithClientApplicationUserId(applicationUser.UserId));

        return (oneLoginUser, supportTask, matchedPerson);
    }
}
