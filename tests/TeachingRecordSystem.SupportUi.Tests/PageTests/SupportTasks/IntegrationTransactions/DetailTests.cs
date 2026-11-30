using System.Net;
using AngleSharp.Html.Dom;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.SupportTasks.IntegrationTransactions;

public class DetailTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task Get_InvalidIntegrationTransactionRecordDetails_ReturnsNotFound()
    {
        // Arrange
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/integration-transactions/-1/detail");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, (int)response.StatusCode);
    }

    [Fact]
    public async Task Get_ValidIntegrationTransactionWithNoRecords_ReturnsOk()
    {
        // Arrange
        var totalCount1 = 1;
        var successCount1 = 1;
        var warningCount1 = 0;
        var failureCount1 = 0;
        var duplicateCount1 = 0;
        var fileName1 = "FileName.csv";
        var importStatus1 = IntegrationTransactionImportStatus.Success;
        var interfaceType1 = IntegrationTransactionInterfaceType.EwcWales;
        var createdOn1 = TimeProvider.UtcNow;
        var integrationTransaction1 = await TestData.CreateIntegrationTransactionAsync(p =>
        {
            p.WithTotalCount(totalCount1);
            p.WithSuccessCount(successCount1);
            p.WithWarningCount(warningCount1);
            p.WithFailureCount(failureCount1);
            p.WithDuplicateCount(duplicateCount1);
            p.WithFileName(fileName1);
            p.WithImportStatus(importStatus1);
            p.WithInterfaceType(interfaceType1);
            p.WithCreatedOn(createdOn1);
        });
        var id = integrationTransaction1.IntegrationTransactionId;
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/integration-transactions/{id}/detail?");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Equal(StatusCodes.Status200OK, (int)response.StatusCode);
        var message = doc.FindElementByTestId("no-integration-transaction-records-message");
        var interfaceType = doc.FindElementByTestId("integration-transaction-interface-type");
        Assert.NotNull(message);
        Assert.NotNull(interfaceType);
        Assert.Contains("No integration transaction records", message.TextContent);
        Assert.Equal($"{interfaceType1.GetDisplayName()} - File details", interfaceType.TextContent);
    }

    [Fact]
    public async Task Get_ValidIntegrationTransactionWithRecords_ReturnsOk()
    {
        // Arrange
        var person1 = await TestData.CreatePersonAsync();
        var totalCount1 = 1;
        var successCount1 = 1;
        var warningCount1 = 0;
        var failureCount1 = 0;
        var duplicateCount1 = 0;
        var fileName1 = "FileName.csv";
        var importStatus1 = IntegrationTransactionImportStatus.Success;
        var interfaceType1 = IntegrationTransactionInterfaceType.EwcWales;
        var createdOn1 = TimeProvider.UtcNow;
        var integrationTransaction1 = await TestData.CreateIntegrationTransactionAsync(p =>
        {
            p.WithTotalCount(totalCount1);
            p.WithSuccessCount(successCount1);
            p.WithWarningCount(warningCount1);
            p.WithFailureCount(failureCount1);
            p.WithDuplicateCount(duplicateCount1);
            p.WithFileName(fileName1);
            p.WithImportStatus(importStatus1);
            p.WithInterfaceType(interfaceType1);
            p.WithCreatedOn(createdOn1);
            p.WithRow(x =>
            {
                x.WithPersonId(person1.PersonId);
                x.WithRowData("some,random,csv,data");
                x.WithFailureMessage("Some failure message");
            });
        });

        var id = integrationTransaction1.IntegrationTransactionId;
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/integration-transactions/{id}/detail?");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Equal(StatusCodes.Status200OK, (int)response.StatusCode);
        var itr1 = integrationTransaction1.Records.First();
        doc.AssertResultsContainsIntegrationTransactionRecord(itr1.IntegrationTransactionRecordId);
    }

    [Theory]
    [InlineData(IntegrationTransactionRecordStatus.Success, "green", IntegrationTransactionImportStatus.Success)]
    [InlineData(IntegrationTransactionRecordStatus.Failure, "red", IntegrationTransactionImportStatus.Failed)]
    public async Task Get_ValidIntegrationTransactionWithRecordsWithStatus_RendersRowExpectedTagColour(IntegrationTransactionRecordStatus recordStatus, string expectedTagColour, IntegrationTransactionImportStatus importStatus)
    {
        // Arrange
        var person1 = await TestData.CreatePersonAsync();
        var totalCount1 = 1;
        var successCount1 = 1;
        var warningCount1 = 0;
        var failureCount1 = 0;
        var duplicateCount1 = 0;
        var fileName1 = "FileName.csv";
        var importStatus1 = importStatus;
        var interfaceType1 = IntegrationTransactionInterfaceType.EwcWales;
        var createdOn1 = TimeProvider.UtcNow;
        var integrationTransaction1 = await TestData.CreateIntegrationTransactionAsync(p =>
        {
            p.WithTotalCount(totalCount1);
            p.WithSuccessCount(successCount1);
            p.WithWarningCount(warningCount1);
            p.WithFailureCount(failureCount1);
            p.WithDuplicateCount(duplicateCount1);
            p.WithFileName(fileName1);
            p.WithImportStatus(importStatus1);
            p.WithInterfaceType(interfaceType1);
            p.WithCreatedOn(createdOn1);
            p.WithRow(x =>
            {
                x.WithPersonId(person1.PersonId);
                x.WithRowData("some,random,csv,data");
                x.WithFailureMessage("Some failure message");
                x.WithStatus(recordStatus);
            });
        });
        var itr1 = integrationTransaction1.Records.First();
        var id = integrationTransaction1.IntegrationTransactionId;
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/integration-transactions/{id}/detail?");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Equal(StatusCodes.Status200OK, (int)response.StatusCode);
        doc.AssertResultsContainsIntegrationTransactionRecord(itr1.IntegrationTransactionRecordId);
        var rowItrId = doc.FindElementByTestId($"integration-transaction-record:{itr1.IntegrationTransactionRecordId}:id");
        var rowContact = doc.FindElementByTestId($"integration-transaction-record:{itr1.IntegrationTransactionRecordId}:personid");
        var rowDuplicate = doc.FindElementByTestId($"integration-transaction-record:{itr1.IntegrationTransactionRecordId}:duplicate");
        var rowStatus = doc.FindElementByTestId($"integration-transaction-record:{itr1.IntegrationTransactionRecordId}:status");
        Assert.NotNull(rowItrId);
        Assert.NotNull(rowContact);
        Assert.NotNull(rowDuplicate);
        Assert.NotNull(rowStatus);
        Assert.Equal(expectedTagColour, Assert.Single(rowStatus.Tags).Colour);
    }

    [Fact]
    public async Task Get_RowForUnknownPerson_RendersCorrectPersonText()
    {
        // Arrange
        var person1 = await TestData.CreatePersonAsync();
        var totalCount1 = 0;
        var successCount1 = 0;
        var warningCount1 = 0;
        var failureCount1 = 1;
        var duplicateCount1 = 0;
        var fileName1 = "FileName.csv";
        var importStatus1 = IntegrationTransactionImportStatus.Success;
        var interfaceType1 = IntegrationTransactionInterfaceType.EwcWales;
        var createdOn1 = TimeProvider.UtcNow;
        var integrationTransaction1 = await TestData.CreateIntegrationTransactionAsync(p =>
        {
            p.WithTotalCount(totalCount1);
            p.WithSuccessCount(successCount1);
            p.WithWarningCount(warningCount1);
            p.WithFailureCount(failureCount1);
            p.WithDuplicateCount(duplicateCount1);
            p.WithFileName(fileName1);
            p.WithImportStatus(importStatus1);
            p.WithInterfaceType(interfaceType1);
            p.WithCreatedOn(createdOn1);
            p.WithRow(x =>
            {
                x.WithRowData("some,random,csv,data");
                x.WithFailureMessage("Some failure message");
                x.WithStatus(IntegrationTransactionRecordStatus.Failure);
            });
        });
        var itr1 = integrationTransaction1.Records.First();
        var id = integrationTransaction1.IntegrationTransactionId;
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/integration-transactions/{id}/detail?");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Equal(StatusCodes.Status200OK, (int)response.StatusCode);
        var unknownPerson = doc.GetElementByTestId($"integration-transaction-record:{itr1.IntegrationTransactionRecordId}:personid");
        Assert.Contains("Unknown", unknownPerson.TextContent);
        var rowStatus = doc.GetElementByTestId($"integration-transaction-record:{itr1.IntegrationTransactionRecordId}:status");
        var statusTag = Assert.Single(rowStatus.Tags);
        Assert.Equal("red", statusTag.Colour);
        Assert.Contains("Failure", statusTag.Text);
    }

    [Fact]
    public async Task Get_ExportFailedRecords_ButtonIsVisible()
    {
        // Arrange
        var person1 = await TestData.CreatePersonAsync();
        var totalCount1 = 0;
        var successCount1 = 0;
        var warningCount1 = 0;
        var failureCount1 = 1;
        var duplicateCount1 = 0;
        var fileName1 = "FileName.csv";
        var importStatus1 = IntegrationTransactionImportStatus.Success;
        var interfaceType1 = IntegrationTransactionInterfaceType.EwcWales;
        var createdOn1 = TimeProvider.UtcNow;
        var integrationTransaction1 = await TestData.CreateIntegrationTransactionAsync(p =>
        {
            p.WithTotalCount(totalCount1);
            p.WithSuccessCount(successCount1);
            p.WithWarningCount(warningCount1);
            p.WithFailureCount(failureCount1);
            p.WithDuplicateCount(duplicateCount1);
            p.WithFileName(fileName1);
            p.WithImportStatus(importStatus1);
            p.WithInterfaceType(interfaceType1);
            p.WithCreatedOn(createdOn1);
            p.WithRow(x =>
            {
                x.WithPersonId(person1.PersonId);
                x.WithRowData("some,random,csv,data");
                x.WithFailureMessage("Some failure message");
                x.WithStatus(IntegrationTransactionRecordStatus.Failure);
            });
        });
        var itr1 = integrationTransaction1.Records.First();
        var id = integrationTransaction1.IntegrationTransactionId;
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/integration-transactions/{id}/detail?");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Equal(StatusCodes.Status200OK, (int)response.StatusCode);
        var exportFailuresButton = doc.GetElementByTestId("export-integration-record-failures");
    }

    [Fact]
    public async Task Get_ExportFailedRecords_ButtonIsNotVisible()
    {
        // Arrange
        var person1 = await TestData.CreatePersonAsync();
        var totalCount1 = 0;
        var successCount1 = 1;
        var warningCount1 = 0;
        var failureCount1 = 0;
        var duplicateCount1 = 0;
        var fileName1 = "FileName.csv";
        var importStatus1 = IntegrationTransactionImportStatus.Success;
        var interfaceType1 = IntegrationTransactionInterfaceType.EwcWales;
        var createdOn1 = TimeProvider.UtcNow;
        var integrationTransaction1 = await TestData.CreateIntegrationTransactionAsync(p =>
        {
            p.WithTotalCount(totalCount1);
            p.WithSuccessCount(successCount1);
            p.WithWarningCount(warningCount1);
            p.WithFailureCount(failureCount1);
            p.WithDuplicateCount(duplicateCount1);
            p.WithFileName(fileName1);
            p.WithImportStatus(importStatus1);
            p.WithInterfaceType(interfaceType1);
            p.WithCreatedOn(createdOn1);
            p.WithRow(x =>

            {
                x.WithPersonId(person1.PersonId);
                x.WithRowData("some,random,csv,data");
                x.WithFailureMessage("Some failure message");
                x.WithStatus(IntegrationTransactionRecordStatus.Success);
            });
        });

        var itr1 = integrationTransaction1.Records.First();
        var id = integrationTransaction1.IntegrationTransactionId;
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/integration-transactions/{id}/detail?");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Equal(StatusCodes.Status200OK, (int)response.StatusCode);
        var exportFailuresButton = doc.FindElementByTestId("export-integration-record-failures");
        Assert.Null(exportFailuresButton);
    }

    [Fact]
    public async Task Get_DownloadFailures_DownloadsFailedRecords()
    {
        // Arrange
        var person1 = await TestData.CreatePersonAsync();
        var totalCount1 = 0;
        var successCount1 = 1;
        var warningCount1 = 0;
        var failureCount1 = 0;
        var duplicateCount1 = 0;
        var fileName1 = "FileName.csv";
        var importStatus1 = IntegrationTransactionImportStatus.Failed;
        var interfaceType1 = IntegrationTransactionInterfaceType.EwcWales;
        var createdOn1 = TimeProvider.UtcNow;
        var integrationTransaction1 = await TestData.CreateIntegrationTransactionAsync(p =>
        {
            p.WithTotalCount(totalCount1);
            p.WithSuccessCount(successCount1);
            p.WithWarningCount(warningCount1);
            p.WithFailureCount(failureCount1);
            p.WithDuplicateCount(duplicateCount1);
            p.WithFileName(fileName1);
            p.WithImportStatus(importStatus1);
            p.WithInterfaceType(interfaceType1);
            p.WithCreatedOn(createdOn1);
            p.WithRow(x =>
            {
                x.WithPersonId(person1.PersonId);
                x.WithRowData("some,random,csv,data");
                x.WithFailureMessage("Some failure message");
                x.WithStatus(IntegrationTransactionRecordStatus.Failure);
            });
        });
        var itr1 = integrationTransaction1.Records.First();
        var id = integrationTransaction1.IntegrationTransactionId;
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/integration-transactions/{id}/detail?handler=DownloadFailures");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal($"{integrationTransaction1.IntegrationTransactionId}.{interfaceType1}.failures.csv", response.Content.Headers.ContentDisposition!.FileName);
    }

    [Fact]
    public async Task Get_DownloadFailuresForNotExistentIntegrationTransaction_ReturnsNotFound()
    {
        // Arrange
        var person1 = await TestData.CreatePersonAsync();
        var totalCount1 = 0;
        var successCount1 = 1;
        var warningCount1 = 0;
        var failureCount1 = 0;
        var duplicateCount1 = 0;
        var fileName1 = "FileName.csv";
        var importStatus1 = IntegrationTransactionImportStatus.Failed;
        var interfaceType1 = IntegrationTransactionInterfaceType.EwcWales;
        var createdOn1 = TimeProvider.UtcNow;
        var integrationTransaction1 = await TestData.CreateIntegrationTransactionAsync(p =>
        {
            p.WithTotalCount(totalCount1);
            p.WithSuccessCount(successCount1);
            p.WithWarningCount(warningCount1);
            p.WithFailureCount(failureCount1);
            p.WithDuplicateCount(duplicateCount1);
            p.WithFileName(fileName1);
            p.WithImportStatus(importStatus1);
            p.WithInterfaceType(interfaceType1);
            p.WithCreatedOn(createdOn1);
            p.WithRow(x =>
            {
                x.WithPersonId(person1.PersonId);
                x.WithRowData("some,random,csv,data");
                x.WithFailureMessage("Some failure message");
                x.WithStatus(IntegrationTransactionRecordStatus.Success);
            });
        });
        var itr1 = integrationTransaction1.Records.First();
        var id = integrationTransaction1.IntegrationTransactionId;
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/integration-transactions/{-1}/detail?handler=DownloadFailures");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_ValidIntegrationTransaction_RendersCorrectSummaryCard()
    {
        // Arrange
        var person1 = await TestData.CreatePersonAsync();
        var totalCount1 = 1;
        var successCount1 = 1;
        var warningCount1 = 1;
        var failureCount1 = 0;
        var duplicateCount1 = 0;
        var fileName1 = "FileName.csv";
        var importStatus1 = IntegrationTransactionImportStatus.Failed;
        var interfaceType1 = IntegrationTransactionInterfaceType.EwcWales;
        var createdOn1 = TimeProvider.UtcNow;
        var integrationTransaction1 = await TestData.CreateIntegrationTransactionAsync(p =>
        {
            p.WithTotalCount(totalCount1);
            p.WithSuccessCount(successCount1);
            p.WithWarningCount(warningCount1);
            p.WithFailureCount(failureCount1);
            p.WithDuplicateCount(duplicateCount1);
            p.WithFileName(fileName1);
            p.WithImportStatus(importStatus1);
            p.WithInterfaceType(interfaceType1);
            p.WithCreatedOn(createdOn1);
            p.WithRow(x =>
            {
                x.WithPersonId(person1.PersonId);
                x.WithRowData("some,random,csv,data");
                x.WithFailureMessage("Some failure message");
                x.WithStatus(IntegrationTransactionRecordStatus.Success);
            });
        });
        var itr1 = integrationTransaction1.Records.First();
        var id = integrationTransaction1.IntegrationTransactionId;
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/integration-transactions/{integrationTransaction1.IntegrationTransactionId}/detail");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        response.EnsureSuccessStatusCode();
        var doc = await Assert.HtmlResponseAsync(response);
        var integrationSummary = doc.GetElementByTestId("integration-record");
        Assert.SummaryListHasRow(integrationSummary, "Date and time", createdOn1.ToString(WebConstants.DateAndTimeDisplayFormat));
        Assert.SummaryListHasRow(integrationSummary, "File name", fileName1);
        Assert.SummaryListHasRow(integrationSummary, "Interface ID", id.ToString());
        Assert.SummaryListHasRow(integrationSummary, "Total count", totalCount1.ToString());
        Assert.SummaryListHasRow(integrationSummary, "Successes", successCount1.ToString());
        Assert.SummaryListHasRow(integrationSummary, "Failures", failureCount1.ToString());
        Assert.SummaryListHasRow(integrationSummary, "Duplicates", duplicateCount1.ToString());
    }
}

file static class Extensions
{
    public static void AssertResultsContainsIntegrationTransactionRecord(this IHtmlDocument document, long integrationTransactionRecordId) =>
        Assert.NotNull(document.FindElementByTestId($"integration-transaction-record:{integrationTransactionRecordId}"));
}
