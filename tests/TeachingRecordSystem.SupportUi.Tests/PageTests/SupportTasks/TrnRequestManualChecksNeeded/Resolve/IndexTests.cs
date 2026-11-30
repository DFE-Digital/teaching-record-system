using TeachingRecordSystem.Core.DataStore.Postgres.Models;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.SupportTasks.TrnRequestManualChecksNeeded.Resolve;

public class IndexTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task Get_TaskDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var supportTaskReference = "TASK-123";
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/manual-checks-needed/{supportTaskReference}/resolve");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, (int)response.StatusCode);
    }

    [Fact]
    public async Task Get_TaskIsClosed_ReturnsNotFound()
    {
        // Arrange
        var supportTask = await CreateSupportTaskAsync(SupportTaskStatus.Closed);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/manual-checks-needed/{supportTask.SupportTaskReference}/resolve");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, (int)response.StatusCode);
    }

    [Fact]
    public async Task Get_ValidRequest_ShowsRequestDetails()
    {
        // Arrange
        var supportTask = await CreateSupportTaskAsync();
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/manual-checks-needed/{supportTask.SupportTaskReference}/resolve");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Equal("an alert, QTS and EYTS", doc.FindElementByTestId("flags-description")?.TextContent);
        var trnRequestMetadata = supportTask.TrnRequestMetadata!;
        Assert.Single(doc.SummaryCards.SelectMany(c => c.Actions));
        Assert.SummaryListHasRow(doc, "Name", string.JoinNonEmpty(' ', trnRequestMetadata.FirstName, trnRequestMetadata.MiddleName, trnRequestMetadata.LastName));
        Assert.SummaryListHasRow(doc, "Date of birth", trnRequestMetadata.DateOfBirth.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(doc, "Email address", trnRequestMetadata.EmailAddress);
        Assert.SummaryListHasRowOrFallback(doc, "National Insurance number", trnRequestMetadata.NationalInsuranceNumber);
        Assert.Collection(
            doc.GetSummaryListRowByKey("Flags").ValueLines,
            f => Assert.Equal("1 open alert", f),
            f => Assert.Equal("Holds QTS", f),
            f => Assert.Equal("Holds EYTS", f));
    }

    [Fact]
    public async Task Post_TaskDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var supportTaskReference = "TASK-123";
        var request = new HttpRequestMessage(HttpMethod.Post, $"/support-tasks/manual-checks-needed/{supportTaskReference}/resolve");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, (int)response.StatusCode);
    }

    [Fact]
    public async Task Post_TaskIsClosed_ReturnsNotFound()
    {
        // Arrange
        var supportTask = await CreateSupportTaskAsync(SupportTaskStatus.Closed);
        var request = new HttpRequestMessage(HttpMethod.Post, $"/support-tasks/manual-checks-needed/{supportTask.SupportTaskReference}/resolve");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, (int)response.StatusCode);
    }

    [Fact]
    public async Task Post_ChecksCompletedAnsweredYes_RedirectsToConfirmPage()
    {
        // Arrange
        var supportTask = await CreateSupportTaskAsync();

        var request = new FormSubmission($"/support-tasks/manual-checks-needed/{supportTask.SupportTaskReference}/resolve")
        {
            { "ChecksCompleted", "true" }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        Assert.Equal($"/support-tasks/manual-checks-needed/{supportTask.SupportTaskReference}/resolve/confirm", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Post_ChecksCompletedNotAnswered_RendersError()
    {
        // Arrange
        var supportTask = await CreateSupportTaskAsync();

        var request = new FormSubmission($"/support-tasks/manual-checks-needed/{supportTask.SupportTaskReference}/resolve").ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, "ChecksCompleted", "You must complete all checks before confirming");
    }

    [Fact]
    public async Task Post_ChecksCompletedAnsweredNo_RedirectsToListPage()
    {
        // Arrange
        var supportTask = await CreateSupportTaskAsync();

        var request = new FormSubmission($"/support-tasks/manual-checks-needed/{supportTask.SupportTaskReference}/resolve")
        {
            { "ChecksCompleted", "false" }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        Assert.Equal("/support-tasks/manual-checks-needed", response.Headers.Location?.ToString());
    }

    private async Task<SupportTask> CreateSupportTaskAsync(SupportTaskStatus status = SupportTaskStatus.Open)
    {
        var matchedPerson = await TestData.CreatePersonAsync(p => p.WithEmailAddress(TestData.GenerateUniqueEmail()).WithAlert().WithQts().WithEyts());

        var applicationUser = await TestData.CreateApplicationUserAsync();

        var (apiSupportTask, _, _) = await TestData.CreateResolvedApiTrnRequestSupportTaskAsync(
            applicationUser.UserId,
            matchedPerson,
            t => t.WithTrnRequestStatus(TrnRequestStatus.Pending));

        return await TestData.CreateTrnRequestManualChecksNeededSupportTaskAsync(
            apiSupportTask.TrnRequestMetadata!.ApplicationUserId,
            apiSupportTask.TrnRequestMetadata.RequestId,
            status);
    }
}
