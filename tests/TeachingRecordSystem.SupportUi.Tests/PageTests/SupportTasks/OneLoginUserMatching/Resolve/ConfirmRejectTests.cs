using TeachingRecordSystem.Core.Models.SupportTasks;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.SupportTasks.OneLoginUserMatching.Resolve;

public class ConfirmRejectTests(HostFixture hostFixture) : ResolveOneLoginUserMatchingTestBase(hostFixture)
{
    [Fact]
    public async Task Get_ShowsExpectedData()
    {
        // Arrange
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(oneLoginUser.Subject);

        var rejectReason = OneLoginIdVerificationRejectReason.AnotherReason;
        var additionalDetails = Faker.Lorem.Paragraph();

        var journeyInstance = await CreateJourneyInstanceAsync(
            supportTask,
            s =>
            {
                s.Verified = false;
                s.RejectReason = rejectReason;
                s.RejectionAdditionalDetails = additionalDetails;
            });

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-reject?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.SummaryListHasRow(doc, "Email address", oneLoginUser.EmailAddress);
        Assert.SummaryListHasRow(doc, "Reason", rejectReason.GetDisplayName());
        Assert.SummaryListHasRow(doc, "Additional details", additionalDetails);
    }

    [Fact]
    public async Task Post_LeavesUserUnverifiedClosesSupportTaskAndRedirectsToListPageWithFlashMessage()
    {
        // Arrange
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(oneLoginUser.Subject);
        var supportTaskData = supportTask.GetData<OneLoginUserIdVerificationData>();

        var rejectReason = OneLoginIdVerificationRejectReason.AnotherReason;
        var additionalDetails = Faker.Lorem.Paragraph();

        var journeyInstance = await CreateJourneyInstanceAsync(
            supportTask,
            s =>
            {
                s.Verified = false;
                s.RejectReason = rejectReason;
                s.RejectionAdditionalDetails = additionalDetails;
            });

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-reject?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        await WithDbContextAsync(async dbContext =>
        {
            var updatedSupportTask = await
                dbContext.SupportTasks.SingleAsync(t => t.SupportTaskReference == supportTask.SupportTaskReference);
            Assert.Equal(SupportTaskStatus.Closed, updatedSupportTask.Status);
            var updatedSupportTaskData = updatedSupportTask.GetData<OneLoginUserIdVerificationData>();
            Assert.Equal(OneLoginUserIdVerificationOutcome.NotVerified, updatedSupportTaskData.Outcome);
        });

        Events.AssertProcessesCreated(p => Assert.Equal(ProcessType.OneLoginUserIdVerificationSupportTaskCompleting, p.ProcessContext.ProcessType));

        var nextPage = await response.FollowRedirectAsync(HttpClient);
        var nextPageDoc = await Assert.HtmlResponseAsync(nextPage);
        Assert.NotificationBannerContains(nextPageDoc, "GOV.UK One Login verification request rejected");
        Assert.NotificationBannerContains(nextPageDoc, $"Request closed for {supportTaskData.StatedFirstName} {supportTaskData.StatedLastName}. We’ve sent them an email confirming we could not verify their identity.");

        Assert.RedirectsTo(response, "/support-tasks/one-login-user-matching/id-verification");
    }

    [Fact]
    public async Task Post_Cancel_DeletesJourneyAndRedirectToListPage()
    {
        // Arrange
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(oneLoginUser.Subject);

        var rejectReason = OneLoginIdVerificationRejectReason.AnotherReason;
        var additionalDetails = Faker.Lorem.Paragraph();

        var journeyInstance = await CreateJourneyInstanceAsync(
            supportTask,
            s =>
            {
                s.Verified = false;
                s.RejectReason = rejectReason;
                s.RejectionAdditionalDetails = additionalDetails;
            });

        var request = new FormSubmission($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-reject?{journeyInstance.GetUniqueIdQueryParameter()}")
        {
            { "cancel", "true" }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, "/support-tasks/one-login-user-matching/id-verification");

        Assert.Null(GetJourneyInstanceState(journeyInstance));
    }
}
