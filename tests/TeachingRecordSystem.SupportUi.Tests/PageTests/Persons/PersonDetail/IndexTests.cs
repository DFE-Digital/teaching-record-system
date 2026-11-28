using System.Diagnostics;
using AngleSharp.Html.Dom;
using Optional;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.PersonDetail;

public class IndexTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task Get_WithPersonIdForNonExistentPerson_ReturnsNotFound()
    {
        // Arrange
        var nonExistentPersonId = Guid.NewGuid().ToString();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{nonExistentPersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, (int)response.StatusCode);
    }

    [Fact]
    public async Task Get_WithPersonIdForExistingPersonWithAllPropertiesSet_ReturnsExpectedContent()
    {
        // Arrange
        var randomEmail = TestData.GenerateUniqueEmail();
        if (!EmailAddress.TryParse(randomEmail, out var email))
        {
            Assert.Fail($"""Randomly generated email address "{randomEmail}" is invalid.""");
        }

        var person = await TestData.CreatePersonAsync(b => b
            .WithEmailAddress((string?)email)
            .WithNationalInsuranceNumber()
            .WithGender());

        var previousFirstName1 = TestData.GenerateChangedFirstName(person.FirstName);
        var previousMiddleName1 = TestData.GenerateChangedMiddleName(person.MiddleName);
        var previousLastName1 = TestData.GenerateChangedLastName(person.LastName);

        var previousFirstName2 = TestData.GenerateChangedFirstName(person.FirstName);
        var previousMiddleName2 = TestData.GenerateChangedMiddleName(person.MiddleName);
        var previousLastName2 = TestData.GenerateChangedLastName(person.LastName);

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.PreviousNames.Add(new PreviousName
            {
                PreviousNameId = Guid.NewGuid(),
                PersonId = person.PersonId,
                CreatedOn = TimeProvider.UtcNow.AddDays(-1),
                UpdatedOn = TimeProvider.UtcNow.AddDays(-1),
                FirstName = previousFirstName1,
                MiddleName = previousMiddleName1,
                LastName = previousLastName1
            });

            dbContext.PreviousNames.Add(new PreviousName
            {
                PreviousNameId = Guid.NewGuid(),
                PersonId = person.PersonId,
                CreatedOn = TimeProvider.UtcNow.AddDays(-2),
                UpdatedOn = TimeProvider.UtcNow.AddDays(-2),
                FirstName = previousFirstName2,
                MiddleName = previousMiddleName2,
                LastName = previousLastName2
            });

            await dbContext.SaveChangesAsync();
        });

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.Equal($"{person.FirstName} {person.MiddleName} {person.LastName}", doc.GetElementByTestId("page-title").TrimmedText());
        Assert.SummaryListHasRow(doc, "Name", $"{person.FirstName} {person.MiddleName} {person.LastName}");
        var previousNames = doc.FindSummaryListValueElementByKey("Previous name(s)")?.QuerySelectorAll("li");
        Assert.Equal($"{previousFirstName1} {previousMiddleName1} {previousLastName1}", previousNames?.First().TrimmedText());
        Assert.Equal($"{previousFirstName2} {previousMiddleName2} {previousLastName2}", previousNames?.Last().TrimmedText());
        Assert.SummaryListHasRow(doc, "Date of birth", person.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(doc, "TRN", person.Trn);
        Assert.SummaryListHasRow(doc, "National Insurance number", person.NationalInsuranceNumber);
        Assert.SummaryListHasRow(doc, "Email address", person.EmailAddress);
        Assert.SummaryListHasRow(doc, "Gender", person.Gender?.GetDisplayName());
    }

    [Fact]
    public async Task Get_WithPersonIdForExistingPersonWithMissingProperties_ReturnsExpectedContent()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.Equal($"{person.FirstName} {person.MiddleName} {person.LastName}", doc.GetElementByTestId("page-title").TrimmedText());
        Assert.SummaryListHasRow(doc, "Name", $"{person.FirstName} {person.MiddleName} {person.LastName}");
        Assert.SummaryListHasRow(doc, "Date of birth", person.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(doc, "Email address", WebConstants.EmptyFallbackContent);
        Assert.SummaryListHasRow(doc, "National Insurance number", WebConstants.EmptyFallbackContent);
        Assert.SummaryListHasRow(doc, "Gender", WebConstants.EmptyFallbackContent);
    }

    [Fact]
    public async Task Get_PersonHasOpenAlert_ShowsAlertNotification()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p

            .WithAlert(a => a.WithEndDate(null)));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("open-alert-notification"));
    }

    [Fact]
    public async Task Get_PersonHasNoAlert_DoesNotShowAlertNotification()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        Debug.Assert(person.Alerts!.Count == 0);

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Null(doc.FindElementByTestId("open-alert-notification"));
    }

    [Fact]
    public async Task Get_PersonHasClosedAlertButNoOpenAlert_DoesNotShowAlertNotification()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p

            .WithAlert(a => a.WithStartDate(new DateOnly(2024, 1, 1)).WithEndDate(new DateOnly(2024, 10, 1))));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Null(doc.FindElementByTestId("open-alert-notification"));
    }

    [Fact]
    public async Task Get_NotesTab_IsRendered()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var notes = doc.GetElementByTestId("notes-tab");
    }

    [Fact]
    public async Task Get_PersonHasNoProfessionalStatusDetails_NoSummaryCardShown()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Empty(doc.GetElementsByTestId("professional-status-details"));
    }

    [Fact]
    public async Task Get_PersonHasQts_ShowsDetails()
    {
        // Arrange
        var awardDate = TimeProvider.Today;

        var person = await TestData.CreatePersonAsync(p => p

            .WithQts(awardDate));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("professional-status-details"));
        Assert.SummaryListHasRow(doc, "Qualified teacher status (QTS)", "Holds");
        Assert.SummaryListHasRow(doc, "QTS held since", awardDate.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(doc, "Qualified teacher learning and skills status (QTLS)", "No");
        Assert.SummaryListHasRow(doc, "Induction status", "Required to complete");
        Assert.SummaryListHasRow(doc, "Early years teacher status (EYTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("EYTS held since"));
        Assert.SummaryListHasRow(doc, "Early years professional status (EYPS)", "No");
        Assert.SummaryListHasRow(doc, "Partial qualified teacher status (PQTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("PQTS held since"));
    }

    [Fact]
    public async Task Get_PersonHasQtls_ShowsDetails()
    {
        // Arrange
        var awardDate = TimeProvider.Today;

        var person = await TestData.CreatePersonAsync(p => p

            .WithQtls(awardDate));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("professional-status-details"));
        Assert.SummaryListHasRow(doc, "Qualified teacher status (QTS)", "Holds");
        Assert.SummaryListHasRow(doc, "QTS held since", awardDate.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(doc, "Qualified teacher learning and skills status (QTLS)", "Active");
        Assert.SummaryListHasRow(doc, "Induction status", "Required to complete");
        Assert.SummaryListHasRow(doc, "Early years teacher status (EYTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("EYTS held since"));
        Assert.SummaryListHasRow(doc, "Early years professional status (EYPS)", "No");
        Assert.SummaryListHasRow(doc, "Partial qualified teacher status (PQTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("PQTS held since"));
    }

    [Fact]
    public async Task Get_PersonHasEyts_ShowsDetails()
    {
        // Arrange
        var awardDate = TimeProvider.Today;

        var person = await TestData.CreatePersonAsync(p => p

            .WithHoldsRouteToProfessionalStatus(ProfessionalStatusType.EarlyYearsTeacherStatus, awardDate));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("professional-status-details"));
        Assert.SummaryListHasRow(doc, "Qualified teacher status (QTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("QTS held since"));
        Assert.SummaryListHasRow(doc, "Qualified teacher learning and skills status (QTLS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("Induction status"));
        Assert.SummaryListHasRow(doc, "Early years teacher status (EYTS)", "Holds");
        Assert.SummaryListHasRow(doc, "EYTS held since", awardDate.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(doc, "Early years professional status (EYPS)", "No");
        Assert.SummaryListHasRow(doc, "Partial qualified teacher status (PQTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("PQTS held since"));
    }

    [Fact]
    public async Task Get_PersonHasEyps_ShowsDetails()
    {
        // Arrange
        var awardDate = TimeProvider.Today;

        var person = await TestData.CreatePersonAsync(p => p

            .WithHoldsRouteToProfessionalStatus(ProfessionalStatusType.EarlyYearsProfessionalStatus));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("professional-status-details"));
        Assert.SummaryListHasRow(doc, "Qualified teacher status (QTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("QTS held since"));
        Assert.SummaryListHasRow(doc, "Qualified teacher learning and skills status (QTLS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("Induction status"));
        Assert.SummaryListHasRow(doc, "Early years teacher status (EYTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("EYTS held since"));
        Assert.SummaryListHasRow(doc, "Early years professional status (EYPS)", "Holds");
        Assert.SummaryListHasRow(doc, "Partial qualified teacher status (PQTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("PQTS held since"));
    }

    [Fact]
    public async Task Get_PersonHasPqts_ShowsDetails()
    {
        // Arrange
        var awardDate = TimeProvider.Today;

        var person = await TestData.CreatePersonAsync(p => p

            .WithHoldsRouteToProfessionalStatus(ProfessionalStatusType.PartialQualifiedTeacherStatus, awardDate));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("professional-status-details"));
        Assert.SummaryListHasRow(doc, "Qualified teacher status (QTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("QTS held since"));
        Assert.SummaryListHasRow(doc, "Qualified teacher learning and skills status (QTLS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("Induction status"));
        Assert.SummaryListHasRow(doc, "Early years teacher status (EYTS)", "No");
        Assert.Null(doc.FindSummaryListRowByKey("EYTS held since"));
        Assert.SummaryListHasRow(doc, "Early years professional status (EYPS)", "No");
        Assert.SummaryListHasRow(doc, "Partial qualified teacher status (PQTS)", "Holds");
        Assert.SummaryListHasRow(doc, "PQTS held since", awardDate.ToString(WebConstants.DateDisplayFormat));
    }

    [Theory]
    [InlineData(UserRoles.Viewer, false)]
    [InlineData(UserRoles.RecordManager, true)]
    [InlineData(UserRoles.AlertsManagerTra, true)]
    [InlineData(UserRoles.AlertsManagerTraDbs, true)]
    [InlineData(UserRoles.AccessManager, true)]
    public async Task Get_UserRolesWithViewOrEditPersonDataPermissions_ChangeDetailsLinkShownAsExpected(string userRole, bool canSeeChangeDetailsLink)
    {
        // Arrange
        var user = await TestData.CreateUserAsync(role: userRole);
        SetCurrentUser(user);

        var person = await TestData.CreatePersonAsync(p => p.WithQts());

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var changeDetailsLink = doc.FindElementByTestId("change-details-link");
        if (canSeeChangeDetailsLink)
        {
            Assert.NotNull(changeDetailsLink);
        }
        else
        {
            Assert.Null(changeDetailsLink);
        }
    }

    [Fact]
    public async Task Get_PersonIsDeactivated_ChangeDetailsLinkIsHidden()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p.WithQts());

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(person);
            person.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var changeDetailsLink = doc.FindElementByTestId("change-details-link");
        Assert.Null(changeDetailsLink);
    }

    // TODO: test user permission

    [Fact]
    public async Task Get_PersonIsDeactivated_DoesNotShowMergeButton()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(person);
            person.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Null(doc.FindElementByTestId("merge-button"));
    }

    [Fact]
    public async Task Get_PersonHasOpenAlert_ShowsMergeButton()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p
            .WithAlert(a => a.WithEndDate(null)));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("merge-button"));
    }

    [Fact]
    public async Task Get_PersonDoesNotHaveOpenAlert_ShowsMergeButton()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("merge-button"));
    }

    [Theory]
    [InlineData(InductionStatus.InProgress)]
    [InlineData(InductionStatus.Passed)]
    [InlineData(InductionStatus.Failed)]
    [InlineData(InductionStatus.None)]
    [InlineData(InductionStatus.Exempt)]
    [InlineData(InductionStatus.FailedInWales)]
    [InlineData(InductionStatus.RequiredToComplete)]
    public async Task Get_PersonWithInductionStatus_ShowsMergeButton(InductionStatus status)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p
            .WithInductionStatus(i => i
                .WithStatus(status)
                .WithStartDate(new DateOnly(2024, 1, 1))
                .WithCompletedDate(new DateOnly(2024, 1, 1))));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.NotNull(doc.FindElementByTestId("merge-button"));
    }

    [Theory]
    [InlineData(PersonStatus.Active, true)]
    [InlineData(PersonStatus.Deactivated, false)]
    public async Task Get_PersonStatus_ShowsMergeButtonAsExpected(PersonStatus currentStatus, bool expectMergeButtonToBeShown)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        if (currentStatus == PersonStatus.Deactivated)
        {
            await WithDbContextAsync(async dbContext =>
            {
                dbContext.Attach(person);
                person.Status = PersonStatus.Deactivated;
                await dbContext.SaveChangesAsync();
            });
        }

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var mergeButton = doc.FindElementByTestId("merge-button");
        if (expectMergeButtonToBeShown)
        {
            Assert.NotNull(mergeButton);
        }
        else
        {
            Assert.Null(mergeButton);
        }
    }

    [Theory]
    [InlineData(PersonStatus.Active, false)]
    [InlineData(PersonStatus.Deactivated, true)]
    public async Task Get_ShowsPersonStatusAsExpected(PersonStatus currentStatus, bool expectPersonToBeMarkedAsDeactivated)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Lily")
            .WithMiddleName("The")
            .WithLastName("Pink"));

        if (currentStatus == PersonStatus.Deactivated)
        {
            await WithDbContextAsync(async dbContext =>
            {
                dbContext.Attach(person);
                person.Status = PersonStatus.Deactivated;
                await dbContext.SaveChangesAsync();
            });
        }

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var pageTitle = doc.GetElementByTestId("page-title");
        if (expectPersonToBeMarkedAsDeactivated)
        {
            Assert.Equal("Lily The Pink (deactivated)", pageTitle.TrimmedText());
            Assert.SummaryListHasRow(doc, "Status", "Deactivated");
        }
        else
        {
            Assert.Equal("Lily The Pink", pageTitle.TrimmedText());
            Assert.SummaryListHasRow(doc, "Status", "Active");
        }
    }

    [Theory]
    [InlineData(UserRoles.Viewer, false)]
    [InlineData(UserRoles.RecordManager, true)]
    [InlineData(UserRoles.AlertsManagerTra, false)]
    [InlineData(UserRoles.AlertsManagerTraDbs, false)]
    [InlineData(UserRoles.AccessManager, true)]
    [InlineData(UserRoles.Administrator, true)]
    [InlineData(null, false)]
    public async Task Get_UserDoesNotHavePermission_DoesNotShowSetStatusButton(string? role, bool expectButtonToBeVisible)
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: role));

        var person = await TestData.CreatePersonAsync();

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var setStatusButton = doc.FindElementByTestId("set-status-button") as IHtmlAnchorElement;

        if (expectButtonToBeVisible)
        {
            Assert.NotNull(setStatusButton);
        }
        else
        {
            Assert.Null(setStatusButton);
        }
    }

    [Theory]
    [InlineData(PersonStatus.Active, "Deactivate record", "Deactivated")]
    [InlineData(PersonStatus.Deactivated, "Reactivate record", "Active")]
    public async Task Get_PersonStatus_RendersSetStatusButtonAsExpected(PersonStatus currentStatus, string expectedButtonText, string expectedTargetStatus)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        if (currentStatus == PersonStatus.Deactivated)
        {
            await WithDbContextAsync(async dbContext =>
            {
                dbContext.Attach(person);
                person.Status = PersonStatus.Deactivated;
                await dbContext.SaveChangesAsync();
            });
        }

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var setStatusButton = doc.FindElementByTestId("set-status-button") as IHtmlAnchorElement;
        Assert.NotNull(setStatusButton);
        Assert.Equal(expectedButtonText, setStatusButton.TrimmedText());
        Assert.Contains($"/persons/{person.PersonId}/set-status/{expectedTargetStatus}", setStatusButton.Href);
    }

    [Fact]
    public async Task Get_PersonWasDeactivatedAsPartOfAMerge_DoesNotShowSetStatusButton()
    {
        // Arrange
        var primaryPerson = await TestData.CreatePersonAsync();
        var secondaryPerson = await TestData.CreatePersonAsync(p => p
            .WithMergedWithPersonId(primaryPerson.PersonId));

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(secondaryPerson);
            secondaryPerson.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });

        // Act
        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{secondaryPerson.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var setStatusButton = doc.FindElementByTestId("set-status-button") as IHtmlAnchorElement;
        Assert.Null(setStatusButton);
    }

    [Theory]
    [InlineData(PersonStatus.Deactivated, true)]
    [InlineData(PersonStatus.Deactivated, false)]
    [InlineData(PersonStatus.Active, false)]
    public async Task Get_PersonStatusAndMerge_ShowsActiveMergedRecordLinkAsExpected(PersonStatus status, bool merged)
    {
        // Arrange
        var retainedPerson = await TestData.CreatePersonAsync();
        var person = await TestData.CreatePersonAsync();

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(person);
            person.Status = status;
            person.MergedWithPersonId = merged ? retainedPerson.PersonId : null;
            await dbContext.SaveChangesAsync();
        });

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var message = doc.FindElementByTestId("deactivated-message");
        var link = doc.FindElementByTestId("active-merged-record-link") as IHtmlAnchorElement;

        if (status == PersonStatus.Deactivated)
        {
            Assert.NotNull(message);
            Assert.Contains("This record has been deactivated", Assert.Single(message.WarningTexts).Text);
            Assert.Equal(doc.FindElementByTestId("page-title"), message.PreviousElementSibling);
        }
        else
        {
            Assert.Null(message);
        }

        if (merged)
        {
            Assert.NotNull(link);
            Assert.Equal($"/persons/{retainedPerson.PersonId}", link.GetAttribute("href"));
            Assert.Equal("View active merged record (opens in a new tab)", link.TrimmedText());
            Assert.Equal("_blank", link.Target);
            Assert.Equal(message, link.ParentElement!.PreviousElementSibling);
        }
        else
        {
            Assert.Null(link);
        }
    }

    [Theory]
    [InlineData(PersonStatus.Active, true)]
    [InlineData(PersonStatus.Deactivated, false)]
    public async Task Get_PersonStatus_ShowsConnectOneLoginButtonAsExpected(PersonStatus currentStatus, bool expectConnectButtonToBeShown)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        if (currentStatus == PersonStatus.Deactivated)
        {
            await WithDbContextAsync(async dbContext =>
            {
                dbContext.Attach(person);
                person.Status = PersonStatus.Deactivated;
                await dbContext.SaveChangesAsync();
            });
        }

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var connectButton = doc.FindElementByTestId("connect-one-login-button");
        if (expectConnectButtonToBeShown)
        {
            Assert.NotNull(connectButton);
        }
        else
        {
            Assert.Null(connectButton);
        }
    }

    [Theory]
    [InlineData(PersonStatus.Active, true)]
    [InlineData(PersonStatus.Deactivated, false)]
    public async Task Get_PersonWithConnectedOneLoginUser_ShowsDisconnectLinkAsExpected(PersonStatus currentStatus, bool expectDisconnectLinkToBeShown)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(b => b.WithDateOfBirth(new DateOnly(1990, 1, 1)).WithEmailAddress());
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(personId: person.PersonId, email: Option.Some(person.EmailAddress), verifiedInfo: ([person.FirstName, person.LastName], person.DateOfBirth!.Value));

        if (currentStatus == PersonStatus.Deactivated)
        {
            await WithDbContextAsync(async dbContext =>
            {
                dbContext.Attach(person);
                person.Status = PersonStatus.Deactivated;
                await dbContext.SaveChangesAsync();
            });
        }

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var disconnectLink = doc.QuerySelector($"a[href*='disconnect-one-login']");
        if (expectDisconnectLinkToBeShown)
        {
            Assert.NotNull(disconnectLink);
            Assert.Equal($"/persons/{person.PersonId}/disconnect-one-login/{oneLoginUser.Subject}", disconnectLink.GetAttribute("href"));
        }
        else
        {
            Assert.Null(disconnectLink);
        }
    }

    [Fact]
    public async Task Get_WithoutOneLoginUser_DoesNotDisplayOneLoginSummaryCard()
    {
        // Arrange
        var dateOfBirth = new DateOnly(1990, 1, 1);
        var person = await TestData.CreatePersonAsync(b => b.WithDateOfBirth(dateOfBirth).WithEmailAddress());
        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var oneLoginSummary = doc.FindElementByTestId("associated-one-login-users");
        Assert.Null(oneLoginSummary);
    }

    [Fact]
    public async Task Get_WithoutOneLoginUser_DisplaysOneLoginSummaryCard()
    {
        // Arrange
        var dateOfBirth = new DateOnly(1990, 1, 1);
        var person = await TestData.CreatePersonAsync(b => b.WithDateOfBirth(dateOfBirth).WithEmailAddress());
        var user = await TestData.CreateOneLoginUserAsync(personId: person.PersonId, email: Option.Some(person.EmailAddress), verifiedInfo: ([person.FirstName, person.LastName], person.DateOfBirth!.Value));
        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var oneLoginSummary = doc.GetElementByTestId("associated-one-login-users");
        Assert.SummaryListHasRow(oneLoginSummary, "Email address", person.EmailAddress);
    }

    [Fact]
    public async Task Get_WithMultipleOneLoginUsers_DisplaysAllOneLoginSummaryRows()
    {
        // Arrange
        var dateOfBirth = new DateOnly(1990, 1, 1);
        var person = await TestData.CreatePersonAsync(b => b.WithDateOfBirth(dateOfBirth).WithEmailAddress());
        var email2 = TestData.GenerateUniqueEmail();
        await TestData.CreateOneLoginUserAsync(personId: person.PersonId, email: Option.Some(person.EmailAddress), verifiedInfo: ([person.FirstName, person.LastName], person.DateOfBirth!.Value));
        TimeProvider.Advance(TimeSpan.FromDays(1));
        await TestData.CreateOneLoginUserAsync(personId: person.PersonId, email: Option.Some<string?>(email2), verifiedInfo: ([person.FirstName, person.LastName], person.DateOfBirth!.Value));
        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var oneLoginSummary = doc.GetElementByTestId("associated-one-login-users");
        Assert.SummaryListHasRows(
            oneLoginSummary,
            ("Email address", person.EmailAddress),
            ("Email address", email2));
    }
}
