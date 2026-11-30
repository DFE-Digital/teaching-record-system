using TeachingRecordSystem.Core.DataStore.Postgres.Models;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.PersonDetail;

public class AlertsTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task Get_PersonDoesNotExists_ReturnsNotFound()
    {
        // Arrange
        var personId = Guid.NewGuid();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{personId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, (int)response.StatusCode);
    }

    [Fact]
    public async Task Get_PersonWithNoOpenAlerts_ShowsNoOpenAlertsMessage()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(b => b
            .WithAlert(a => a.WithStartDate(new(2024, 1, 1)).WithEndDate(new(2024, 10, 10))));  // Closed alert

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("no-open-alerts"));
    }

    [Fact]
    public async Task Get_PersonWithOpenAlert_ShowsCardWithExpectedContent()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(b => b
            .WithAlert(a => a.WithEndDate(null)));

        var alert = person.Alerts!.Single();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.Collection(
            doc.GetElementsByTestId("open-alert"),
            card =>
            {
                Assert.Equal(alert.AlertType!.Name, Assert.Single(card.SummaryCards).Title);

                Assert.SummaryListHasRow(card, "Details", alert.Details);
                Assert.Equal(alert.ExternalLink, card.FindSummaryListValueElementByKey("Link")?.GetElementsByTagName("a").FirstOrDefault()?.TrimmedText());
                Assert.SummaryListHasRow(card, "Start date", alert.StartDate?.ToString(WebConstants.DateDisplayFormat));
                Assert.SummaryListHasRow(card, "End date", WebConstants.EmptyFallbackContent);
            });
    }

    [Fact]
    public async Task Get_PersonWithNoClosedAlerts_ShowsNoClosedAlertsMessage()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(b => b
            .WithAlert(a => a.WithEndDate(null)));  // Open alert

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("no-closed-alerts"));
    }

    [Fact]
    public async Task Get_PersonWithClosedAlert_ShowsTableRowWithExpectedContent()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(b => b
            .WithAlert(a => a.WithStartDate(new(2024, 1, 1)).WithEndDate(new(2024, 10, 10))));

        var alert = person.Alerts!.Single();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var closedAlertsTable = doc.GetElementByTestId("closed-alerts");

        Assert.Collection(
            closedAlertsTable.GetElementsByTagName("tbody").Single().GetElementsByTagName("tr"),
            row => Assert.Collection(
                row.GetElementsByTagName("td"),
                column => Assert.Equal(alert.AlertType!.Name, column.TrimmedText()),
                column => Assert.Equal(alert.StartDate?.ToString(WebConstants.DateDisplayFormat), column.TrimmedText()),
                column => Assert.Equal(alert.EndDate?.ToString(WebConstants.DateDisplayFormat), column.TrimmedText()),
                column => { }));
    }

    [Fact]
    public async Task Get_UserDoesNotHaveAddAlertPermission_DoesNotShowAddAnAlertButton()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.RecordManager));

        var person = await TestData.CreatePersonAsync();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Null(doc.FindElementByTestId("AddAnAlertBtn"));
    }

    [Fact]
    public async Task Get_UserHasAddDbsAlertPermission_DoesShowAddAnAlertButton()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTra));

        var person = await TestData.CreatePersonAsync();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("AddAnAlertBtn"));
    }

    [Fact]
    public async Task Get_UserHasAddNonDbsAlertPermission_DoesShowAddAnAlertButton()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTraDbs));

        var person = await TestData.CreatePersonAsync();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("AddAnAlertBtn"));
    }

    [Fact]
    public async Task Get_UserDoesNotHaveReadPermissionToOpenDbsAlert_DoesNotShowAlertCard()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.RecordManager));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithEndDate(null)));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Null(doc.FindElementByTestId("open-alert"));
    }

    [Fact]
    public async Task Get_UserDoesHaveReadPermissionToOpenDbsAlert_DoesShowAlertCard()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTra));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithEndDate(null)));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("open-alert"));
    }

    [Fact]
    public async Task Get_UserHasReadButNotWritePermissionToOpenDbsAlert_DoesNotShowActions()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTra));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithEndDate(null)));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var card = doc.GetElementByTestId("open-alert");
        var cardActions = Assert.Single(card.SummaryCards).Actions;
        Assert.Empty(cardActions);
        var changeActions = card.SummaryLists.SelectMany(l => l.Rows).SelectMany(r => r.Actions);
        Assert.Empty(changeActions);
    }

    [Fact]
    public async Task Get_UserHasReadAndWritePermissionsToOpenDbsAlert_DoesShowActions()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTraDbs));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithEndDate(null)));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var card = doc.GetElementByTestId("open-alert");
        var cardActions = Assert.Single(card.SummaryCards).Actions;
        Assert.NotEmpty(cardActions);
        var changeActions = card.SummaryLists.SelectMany(l => l.Rows).SelectMany(r => r.Actions);
        Assert.NotEmpty(changeActions);
    }

    [Fact]
    public async Task Get_UserHasReadButNotWritePermissionToOpenNonDbsAlert_DoesNotShowActions()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.RecordManager));

        var alertType = (await TestData.ReferenceDataCache.GetAlertTypesAsync(activeOnly: true)).SingleRandom(at => at.AlertTypeId != AlertType.DbsAlertTypeId);
        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(alertType.AlertTypeId).WithEndDate(null)));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var card = doc.GetElementByTestId("open-alert");
        var cardActions = Assert.Single(card.SummaryCards).Actions;
        Assert.Empty(cardActions);
        var changeActions = card.SummaryLists.SelectMany(l => l.Rows).SelectMany(r => r.Actions);
        Assert.Empty(changeActions);
    }

    [Fact]
    public async Task Get_UserHasReadAndWritePermissionsToOpenNonDbsAlert_DoesShowActions()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTra));

        var alertType = (await TestData.ReferenceDataCache.GetAlertTypesAsync(activeOnly: true)).SingleRandom(at => at.AlertTypeId != AlertType.DbsAlertTypeId);
        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(alertType.AlertTypeId).WithEndDate(null)));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var card = doc.GetElementByTestId("open-alert");
        var cardActions = Assert.Single(card.SummaryCards).Actions;
        Assert.NotEmpty(cardActions);
        var changeActions = card.SummaryLists.SelectMany(l => l.Rows).SelectMany(r => r.Actions);
        Assert.NotEmpty(changeActions);
    }

    [Fact]
    public async Task Get_UserDoesNotHaveReadPermissionToClosedDbsAlert_DoesNotShowAlertRow()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.RecordManager));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithStartDate(new DateOnly(2024, 1, 1)).WithEndDate(new DateOnly(2024, 10, 1))));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Null(doc.FindElementByTestId("closed-alerts"));
    }

    [Fact]
    public async Task Get_UserDoesHaveReadPermissionToClosedDbsAlert_DoesShowAlertRow()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTra));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithStartDate(new DateOnly(2024, 1, 1)).WithEndDate(new DateOnly(2024, 10, 1))));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("closed-alerts"));
    }

    [Fact]
    public async Task Get_UserHasReadButNotWritePermissionToClosedDbsAlert_DoesNotShowActions()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTra));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithStartDate(new DateOnly(2024, 1, 1)).WithEndDate(new DateOnly(2024, 10, 1))));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var closedAlerts = doc.GetElementByTestId("closed-alerts");
        var row = closedAlerts.QuerySelectorAll("tbody>tr").First();
        var actionColumn = row.QuerySelectorAll("td").Last();
        Assert.Equal("", actionColumn.TrimmedText());
    }

    [Fact]
    public async Task Get_UserHasReadAndWritePermissionsToClosedDbsAlert_DoesShowActions()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTraDbs));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithStartDate(new DateOnly(2024, 1, 1)).WithEndDate(new DateOnly(2024, 10, 1))));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var closedAlerts = doc.GetElementByTestId("closed-alerts");
        var row = closedAlerts.QuerySelectorAll("tbody>tr").First();
        var actionColumn = row.QuerySelectorAll("td").Last();
        Assert.Equal("Delete alert", actionColumn.TrimmedText());
    }

    [Fact]
    public async Task Get_UserHasReadButNotWritePermissionToClosedNonDbsAlert_DoesNotShowActions()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.RecordManager));

        var alertType = (await TestData.ReferenceDataCache.GetAlertTypesAsync(activeOnly: true)).SingleRandom(at => at.AlertTypeId != AlertType.DbsAlertTypeId);
        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(alertType.AlertTypeId).WithStartDate(new DateOnly(2024, 1, 1)).WithEndDate(new DateOnly(2024, 10, 1))));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var closedAlerts = doc.GetElementByTestId("closed-alerts");
        var row = closedAlerts.QuerySelectorAll("tbody>tr").First();
        var actionColumn = row.QuerySelectorAll("td").Last();
        Assert.Equal("", actionColumn.TrimmedText());
    }

    [Fact]
    public async Task Get_UserHasReadAndWritePermissionsToClosedNonDbsAlert_DoesShowActions()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTra));

        var alertType = (await TestData.ReferenceDataCache.GetAlertTypesAsync(activeOnly: true)).SingleRandom(at => at.AlertTypeId != AlertType.DbsAlertTypeId);
        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(alertType.AlertTypeId).WithStartDate(new DateOnly(2024, 1, 1)).WithEndDate(new DateOnly(2024, 10, 1))));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var closedAlerts = doc.GetElementByTestId("closed-alerts");
        var row = closedAlerts.QuerySelectorAll("tbody>tr").First();
        var actionColumn = row.QuerySelectorAll("td").Last();
        Assert.Equal("Delete alert", actionColumn.TrimmedText());
    }

    [Fact]
    public async Task Get_PersonHasOpenDbsAlertButUserCannotRead_ShowsFlagMessage()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.RecordManager));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithEndDate(null)));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("OpenAlertFlag"));
    }

    [Fact]
    public async Task Get_PersonHasClosedDbsAlertAndUserCannotRead_DoesNotShowFlagMessage()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.RecordManager));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithStartDate(new DateOnly(2024, 1, 1)).WithEndDate(new DateOnly(2024, 10, 1))));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Null(doc.FindElementByTestId("OpenAlertFlag"));
    }

    [Fact]
    public async Task Get_PersonHasOpenDbsAlertAndUserCanRead_DoesNotShowFlagMessage()
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: UserRoles.AlertsManagerTra));

        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithStartDate(new DateOnly(2024, 1, 1)).WithEndDate(new DateOnly(2024, 10, 1))));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Null(doc.FindElementByTestId("OpenAlertFlag"));
    }

    [Theory]
    [InlineData(PersonStatus.Active, true)]
    [InlineData(PersonStatus.Deactivated, false)]
    public async Task Get_PersonStatus_EditLinksShownAsExpected(PersonStatus personStatus, bool canSeeEditLinks)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithEndDate(null))
            .WithAlert(a => a.WithAlertTypeId(AlertType.DbsAlertTypeId).WithStartDate(new DateOnly(2024, 1, 1)).WithEndDate(new DateOnly(2024, 10, 1))));

        if (personStatus == PersonStatus.Deactivated)
        {
            await WithDbContextAsync(async dbContext =>
            {
                dbContext.Attach(person);
                person.Status = PersonStatus.Deactivated;
                await dbContext.SaveChangesAsync();
            });
        }

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/alerts");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var openAlert = doc.GetElementByTestId("open-alert");
        var openAlertCardActions = Assert.Single(openAlert.SummaryCards).Actions;
        var openAlertChangeActions = openAlert.SummaryLists.SelectMany(l => l.Rows).SelectMany(r => r.Actions);

        var closedAlerts = doc.GetElementByTestId("closed-alerts");
        var closedAlertActions = closedAlerts.QuerySelectorAll("tbody>tr>td:last-child>a");

        if (canSeeEditLinks)
        {
            Assert.NotEmpty(openAlertCardActions);
            Assert.NotEmpty(openAlertChangeActions);
            Assert.NotEmpty(closedAlertActions);
        }
        else
        {
            Assert.Empty(openAlertCardActions);
            Assert.Empty(openAlertChangeActions);
            Assert.Empty(closedAlertActions);
        }
    }
}
