using System.Text.Encodings.Web;
using AngleSharp.Html.Dom;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.Core.Events.ChangeReasons;
using TeachingRecordSystem.Core.Services.Persons;
using TeachingRecordSystem.SupportUi.Pages.Persons.PersonDetail.EditDetails;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.PersonDetail.EditDetails;

public class CheckAnswersTests(HostFixture hostFixture) : EditDetailsTestBase(hostFixture)
{
    private const string ChangeReasonDetails = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat.";

    [Fact]
    public async Task Get_PageLegend_PopulatedFromOriginalPersonName()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great"));

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "A";
                s.MiddleName = "New";
                s.LastName = "Name";
                s.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = false
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var caption = doc.FindElementByTestId("edit-details-caption");
        Assert.Equal("Change personal details - Alfred The Great", caption!.TrimmedText());
    }

    [Fact]
    public async Task Get_ConfirmAndCancelButtons_ExistOnPage()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "A";
                s.MiddleName = "New";
                s.LastName = "Name";
                s.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = false
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var form = doc.FindElementByTestId("submit-form") as IHtmlFormElement;
        Assert.NotNull(form);
        var buttons = form.GetElementsByTagName("button").OfType<IHtmlButtonElement>();
        Assert.Collection(buttons,
            b => Assert.Equal("Confirm changes", b.TrimmedText()),
            b => Assert.Equal("Cancel and return to record", b.TrimmedText()));
    }

    [Fact]
    public async Task Get_ShowsPersonalDetails_AsExpected()
    {
        // Arrange

        var person = await TestData.CreatePersonAsync();

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Alfred";
                s.MiddleName = "The";
                s.LastName = "Great";
                s.DateOfBirth = DateOnly.Parse("1 Feb 1980");
                s.EmailAddress = EditDetailsFieldState<EmailAddress>.FromRawValue("test@test.com");
                s.NationalInsuranceNumber = EditDetailsFieldState<NationalInsuranceNumber>.FromRawValue("AB 12 34 56 C");
                s.Gender = Gender.Male;
                s.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = false
                };
                s.OtherDetailsChangeReason = PersonDetailsChangeReason.IncompleteDetails;
                s.OtherDetailsChangeEvidence = new()
                {
                    UploadEvidence = false
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Full name", "Alfred The Great");
        Assert.SummaryListHasRow(doc, "Date of birth", "1 February 1980");
        Assert.SummaryListHasRow(doc, "Email address", "test@test.com");
        Assert.SummaryListHasRow(doc, "National Insurance number", "AB 12 34 56 C");
        Assert.SummaryListHasRow(doc, "Gender", "Male");
    }

    [Fact]
    public async Task Get_ShowsMissingOptionalPersonalDetails_AsNotProvided()
    {
        // Arrange

        var person = await TestData.CreatePersonAsync();

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Alfred";
                s.MiddleName = "";
                s.LastName = "Great";
                s.DateOfBirth = DateOnly.Parse("1 Feb 1980");
                s.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = false
                };
                s.OtherDetailsChangeReason = PersonDetailsChangeReason.IncompleteDetails;
                s.OtherDetailsChangeEvidence = new()
                {
                    UploadEvidence = false
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Full name", "Alfred Great");
        Assert.SummaryListHasRow(doc, "Email address", "Not provided");
        Assert.SummaryListHasRow(doc, "National Insurance number", "Not provided");
        Assert.SummaryListHasRow(doc, "Gender", "Not provided");
    }

    [Fact]
    public async Task Get_WhenNameFieldChanged_ShowsNameChangeReasonAndEvidenceFile_AsExpected()
    {
        // Arrange
        var evidenceFileId = Guid.NewGuid();

        var person = await TestData.CreatePersonAsync();

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Alfred";
                s.MiddleName = "The";
                s.LastName = "Great";
                s.NameChangeReason = PersonNameChangeReason.DeedPollOrOtherLegalProcess;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = true,
                    UploadedEvidenceFile = new()
                    {
                        FileId = evidenceFileId,
                        FileName = "evidence.pdf",
                        FileSizeDescription = "1.2 MB"
                    }
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Reason for name change", "Name has changed by deed poll or another legal process");
        var urlEncoder = UrlEncoder.Default;
        var expectedBlobStorageFileUrl = urlEncoder.Encode($"{TestScopedServices.FakeBlobStorageFileUrlBase}{evidenceFileId}");
        var expectedFileUrl = $"http://localhost/files/evidence.pdf?fileUrl={expectedBlobStorageFileUrl}";
        var link = Assert.IsAssignableFrom<IHtmlAnchorElement>(doc.GetSummaryListRowByKey("Evidence uploaded").ValueElement?.QuerySelector("a"));
        Assert.Equal("evidence.pdf (opens in new tab)", link.TrimmedText());
        Assert.Equal(expectedFileUrl, link.Href);

        Assert.Null(doc.FindSummaryListRowByKey("Personal details change"));
        Assert.Null(doc.FindSummaryListRowByKey("Other personal details change"));
        Assert.Null(doc.FindSummaryListRowByKey("Reason details"));
        Assert.Null(doc.FindSummaryListRowByKey("Evidence"));
    }

    [Fact]
    public async Task Get_WhenOtherDetailsFieldChanged_ShowsDetailsChangeReasonAndEvidenceFile_AsExpected()
    {
        // Arrange
        var evidenceFileId = Guid.NewGuid();

        var person = await TestData.CreatePersonAsync();

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.DateOfBirth = DateOnly.Parse("1 Feb 1980");
                s.OtherDetailsChangeReason = PersonDetailsChangeReason.AnotherReason;
                s.OtherDetailsChangeReasonDetail = ChangeReasonDetails;
                s.OtherDetailsChangeEvidence = new()
                {
                    UploadEvidence = true,
                    UploadedEvidenceFile = new()
                    {
                        FileId = evidenceFileId,
                        FileName = "evidence.pdf",
                        FileSizeDescription = "1.2 MB"
                    }
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Reason for personal details change", "Another reason");
        Assert.SummaryListHasRow(doc, "Reason details", ChangeReasonDetails);
        var urlEncoder = UrlEncoder.Default;
        var expectedBlobStorageFileUrl = urlEncoder.Encode($"{TestScopedServices.FakeBlobStorageFileUrlBase}{evidenceFileId}");
        var expectedFileUrl = $"http://localhost/files/evidence.pdf?fileUrl={expectedBlobStorageFileUrl}";
        var link = Assert.IsAssignableFrom<IHtmlAnchorElement>(doc.GetSummaryListRowByKey("Evidence uploaded").ValueElement?.QuerySelector("a"));
        Assert.Equal("evidence.pdf (opens in new tab)", link.TrimmedText());
        Assert.Equal(expectedFileUrl, link.Href);

        Assert.Null(doc.FindSummaryListRowByKey("Reason for name change"));
        Assert.Null(doc.FindSummaryListRowByKey("Other personal details change"));
        Assert.Null(doc.FindSummaryListRowByKey("Evidence"));
    }

    [Fact]
    public async Task Get_WhenNameAndOtherFieldsChanged_ShowsNameChangeReasonAndOtherChangeReasonAndEvidenceFiles_AsExpected()
    {
        // Arrange
        var evidenceFileId = Guid.NewGuid();

        var person = await TestData.CreatePersonAsync();

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Alfred";
                s.MiddleName = "The";
                s.LastName = "Great";
                s.DateOfBirth = DateOnly.Parse("1 Feb 1980");
                s.NameChangeReason = PersonNameChangeReason.DeedPollOrOtherLegalProcess;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = true,
                    UploadedEvidenceFile = new()
                    {
                        FileId = evidenceFileId,
                        FileName = "name-evidence.pdf",
                        FileSizeDescription = "2.4 MB"
                    }
                };
                s.OtherDetailsChangeReason = PersonDetailsChangeReason.AnotherReason;
                s.OtherDetailsChangeReasonDetail = ChangeReasonDetails;
                s.OtherDetailsChangeEvidence = new()
                {
                    UploadEvidence = true,
                    UploadedEvidenceFile = new()
                    {
                        FileId = evidenceFileId,
                        FileName = "other-evidence.pdf",
                        FileSizeDescription = "1.2 MB"
                    }
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Reason for name change", "Name has changed by deed poll or another legal process");
        Assert.SummaryListHasRow(doc, "Other personal details change", "Another reason");
        Assert.SummaryListHasRow(doc, "Reason details", ChangeReasonDetails);
        var urlEncoder = UrlEncoder.Default;
        var expectedBlobStorageFileUrl = urlEncoder.Encode($"{TestScopedServices.FakeBlobStorageFileUrlBase}{evidenceFileId}");
        var evidenceRows = Assert.Single(doc.SummaryLists, l => l.GetRowsByKey("Evidence").Count > 0).GetRowsByKey("Evidence");
        Assert.Collection(
            evidenceRows,
            row =>
            {
                var expectedFileUrl = $"http://localhost/files/name-evidence.pdf?fileUrl={expectedBlobStorageFileUrl}";
                var link = Assert.IsAssignableFrom<IHtmlAnchorElement>(row.ValueElement?.QuerySelector("a"));
                Assert.Equal("name-evidence.pdf (opens in new tab)", link.TrimmedText());
                Assert.Equal(expectedFileUrl, link.Href);
            },
            row =>
            {
                var expectedFileUrl = $"http://localhost/files/other-evidence.pdf?fileUrl={expectedBlobStorageFileUrl}";
                var link = Assert.IsAssignableFrom<IHtmlAnchorElement>(row.ValueElement?.QuerySelector("a"));
                Assert.Equal("other-evidence.pdf (opens in new tab)", link.TrimmedText());
                Assert.Equal(expectedFileUrl, link.Href);
            });

        Assert.Null(doc.FindSummaryListRowByKey("Reason for personal details change"));
    }

    [Fact]
    public async Task Get_WhenNameFieldChanged_ShowsMissingAdditionalDetailAndEvidenceFile_AsNotProvided()
    {
        // Arrange
        var evidenceFileId = Guid.NewGuid();

        var person = await TestData.CreatePersonAsync();

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Alfred";
                s.MiddleName = "The";
                s.LastName = "Great";
                s.NameChangeReason = PersonNameChangeReason.DeedPollOrOtherLegalProcess;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = false
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Reason for name change", "Name has changed by deed poll or another legal process");
        Assert.SummaryListHasRow(doc, "Evidence uploaded", "Not provided");

        Assert.Null(doc.FindSummaryListRowByKey("Other personal details change"));
        Assert.Null(doc.FindSummaryListRowByKey("Reason for personal details change"));
        Assert.Null(doc.FindSummaryListRowByKey("Reason details"));
        Assert.Null(doc.FindSummaryListRowByKey("Evidence"));
    }

    [Fact]
    public async Task Get_WhenOtherDetailsFieldChanged_ShowsMissingAdditionalDetailAndEvidenceFile_AsNotProvided()
    {
        // Arrange
        var evidenceFileId = Guid.NewGuid();

        var person = await TestData.CreatePersonAsync();

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.DateOfBirth = DateOnly.Parse("1 Feb 1980");
                s.OtherDetailsChangeReason = PersonDetailsChangeReason.IncompleteDetails;
                s.OtherDetailsChangeEvidence = new()
                {
                    UploadEvidence = false
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Reason for personal details change", "Data loss or incomplete information");
        Assert.SummaryListHasRow(doc, "Reason details", "Not provided");
        Assert.SummaryListHasRow(doc, "Evidence uploaded", "Not provided");

        Assert.Null(doc.FindSummaryListRowByKey("Other personal details change"));
        Assert.Null(doc.FindSummaryListRowByKey("Reason for name change"));
        Assert.Null(doc.FindSummaryListRowByKey("Evidence"));
    }

    [Theory]
    [InlineData(PersonDetailsUpdatedEventChanges.FirstName)]
    [InlineData(PersonDetailsUpdatedEventChanges.MiddleName)]
    [InlineData(PersonDetailsUpdatedEventChanges.LastName)]
    [InlineData(PersonDetailsUpdatedEventChanges.DateOfBirth)]
    [InlineData(PersonDetailsUpdatedEventChanges.EmailAddress)]
    [InlineData(PersonDetailsUpdatedEventChanges.NationalInsuranceNumber)]
    [InlineData(PersonDetailsUpdatedEventChanges.Gender)]
    [InlineData(PersonDetailsUpdatedEventChanges.FirstName | PersonDetailsUpdatedEventChanges.MiddleName | PersonDetailsUpdatedEventChanges.LastName | PersonDetailsUpdatedEventChanges.DateOfBirth | PersonDetailsUpdatedEventChanges.EmailAddress | PersonDetailsUpdatedEventChanges.NationalInsuranceNumber | PersonDetailsUpdatedEventChanges.Gender)]
    public async Task Post_Confirm_UpdatesPersonEditDetailsCreatesEventCompletesJourneyAndRedirectsWithFlashMessage(PersonDetailsUpdatedEventChanges changes)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithEmailAddress("test@test.com")
            .WithNationalInsuranceNumber("AB123456C")
            .WithGender(Gender.Other));

        var firstName = changes.HasFlag(PersonDetailsUpdatedEventChanges.FirstName) ? "Jim" : person.FirstName;
        var middleName = changes.HasFlag(PersonDetailsUpdatedEventChanges.MiddleName) ? "A" : person.MiddleName;
        var lastName = changes.HasFlag(PersonDetailsUpdatedEventChanges.LastName) ? "Person" : person.LastName;
        var dateOfBirth = changes.HasFlag(PersonDetailsUpdatedEventChanges.DateOfBirth) ? DateOnly.Parse("3 July 1990") : person.DateOfBirth;
        var emailAddress = changes.HasFlag(PersonDetailsUpdatedEventChanges.EmailAddress) ? "new@email.com" : person.EmailAddress;
        var nationalInsuranceNumber = changes.HasFlag(PersonDetailsUpdatedEventChanges.NationalInsuranceNumber) ? "JK987654D" : person.NationalInsuranceNumber;
        var gender = changes.HasFlag(PersonDetailsUpdatedEventChanges.Gender) ? Gender.Female : person.Gender;

        var nameEvidenceFileId = Guid.NewGuid();
        var otherEvidenceFileId = Guid.NewGuid();

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = firstName;
                s.MiddleName = middleName;
                s.LastName = lastName;
                s.DateOfBirth = dateOfBirth;
                s.EmailAddress = EditDetailsFieldState<EmailAddress>.FromRawValue(emailAddress);
                s.NationalInsuranceNumber = EditDetailsFieldState<NationalInsuranceNumber>.FromRawValue(nationalInsuranceNumber);
                s.Gender = gender;
                s.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = false,
                    UploadedEvidenceFile = new()
                    {
                        FileId = nameEvidenceFileId,
                        FileName = "name-evidence.pdf",
                        FileSizeDescription = "2.4 MB"
                    }
                };
                s.OtherDetailsChangeReason = PersonDetailsChangeReason.AnotherReason;
                s.OtherDetailsChangeReasonDetail = ChangeReasonDetails;
                s.OtherDetailsChangeEvidence = new()
                {
                    UploadEvidence = true,
                    UploadedEvidenceFile = new()
                    {
                        FileId = otherEvidenceFileId,
                        FileName = "other-evidence.png",
                        FileSizeDescription = "5MB"
                    }
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Post, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/persons/{person.PersonId}");

        var redirectResponse = await response.FollowRedirectAsync(HttpClient);
        var redirectDoc = await Assert.HtmlResponseAsync(redirectResponse);
        Assert.NotificationBannerContains(redirectDoc, "Personal details have been updated");

        await WithDbContextAsync(async dbContext =>
        {
            var updatedPersonRecord = await dbContext.Persons.SingleAsync(p => p.PersonId == person.PersonId);
            Assert.Equal(TimeProvider.UtcNow, updatedPersonRecord.UpdatedOn);
            Assert.Equal(firstName, updatedPersonRecord.FirstName);
            Assert.Equal(middleName, updatedPersonRecord.MiddleName);
            Assert.Equal(lastName, updatedPersonRecord.LastName);
            Assert.Equal(dateOfBirth, updatedPersonRecord.DateOfBirth);
            Assert.Equal(emailAddress, updatedPersonRecord.EmailAddress);
            Assert.Equal(nationalInsuranceNumber, updatedPersonRecord.NationalInsuranceNumber);
            Assert.Equal(gender, updatedPersonRecord.Gender);
        });

        Events.AssertProcessesCreated(p =>
        {
            Assert.Equal(ProcessType.PersonDetailsUpdating, p.ProcessContext.ProcessType);
            p.AssertProcessHasEvents<PersonDetailsUpdatedEvent>(e =>
            {
                Assert.Equal(person.PersonId, e.PersonId);
                Assert.Equal(firstName, e.PersonDetails.FirstName);
                Assert.Equal(middleName, e.PersonDetails.MiddleName);
                Assert.Equal(lastName, e.PersonDetails.LastName);
                Assert.Equal(dateOfBirth, e.PersonDetails.DateOfBirth);
                Assert.Equal(emailAddress, e.PersonDetails.EmailAddress);
                Assert.Equal(nationalInsuranceNumber, e.PersonDetails.NationalInsuranceNumber);
                Assert.Equal(gender, e.PersonDetails.Gender);
                Assert.Equal(changes, e.Changes);
            });

            var changeReasonInfo = Assert.IsType<PersonDetailsChangeReasonInfo>(p.ProcessContext.Process.ChangeReason);
            Assert.Equal("Another reason", changeReasonInfo.Reason);
            Assert.Equal(ChangeReasonDetails, changeReasonInfo.Details);
            Assert.Equal(otherEvidenceFileId, changeReasonInfo.EvidenceFile?.FileId);
            Assert.Equal("other-evidence.png", changeReasonInfo.EvidenceFile?.Name);
            Assert.Equal("Correcting an error", changeReasonInfo.NameChangeReason);
            Assert.Equal(nameEvidenceFileId, changeReasonInfo.NameChangeEvidenceFile?.FileId);
            Assert.Equal("name-evidence.pdf", changeReasonInfo.NameChangeEvidenceFile?.Name);
        });

        Assert.Null(GetJourneyInstanceState(journeyInstance));
    }

    [Fact]
    public async Task Post_Confirm_WhenAnyNameFieldChanged_AndNameChangeReasonIsCorrectingAnError_DoesNotUpdatePersonPreviousNames()
    {
        // Arrange
        var ethelredDate = DateTime.Parse("1 Jan 1990").ToUniversalTime();
        var conanDate = DateTime.Parse("1 Jan 1991").ToUniversalTime();
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithPreviousNames(("Ethelred", "The", "Unready", ethelredDate), ("Conan", "The", "Barbarian", conanDate))
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980")));

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Alfrede";
                s.MiddleName = "Thee";
                s.LastName = "Greate";
                s.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = false
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Post, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/persons/{person.PersonId}");

        var redirectResponse = await response.FollowRedirectAsync(HttpClient);
        var redirectDoc = await Assert.HtmlResponseAsync(redirectResponse);
        Assert.NotificationBannerContains(redirectDoc, "Personal details have been updated");

        await WithDbContextAsync(async dbContext =>
        {
            var updatedPersonRecord = await dbContext.Persons
                .Include(p => p.PreviousNames)
                .SingleAsync(p => p.PersonId == person.PersonId);

            Assert.Equal(TimeProvider.UtcNow, updatedPersonRecord.UpdatedOn);
            Assert.Equal("Alfrede", updatedPersonRecord.FirstName);
            Assert.Equal("Thee", updatedPersonRecord.MiddleName);
            Assert.Equal("Greate", updatedPersonRecord.LastName);

            Assert.Collection(updatedPersonRecord.PreviousNames!.OrderByDescending(pn => pn.CreatedOn),
                pn => Assert.Equal(("Conan", "The", "Barbarian", conanDate, conanDate), (pn.FirstName, pn.MiddleName, pn.LastName, pn.CreatedOn, pn.UpdatedOn)),
                pn => Assert.Equal(("Ethelred", "The", "Unready", ethelredDate, ethelredDate), (pn.FirstName, pn.MiddleName, pn.LastName, pn.CreatedOn, pn.UpdatedOn)));
        });
    }

    [Theory]
    [InlineData(PersonNameChangeReason.DeedPollOrOtherLegalProcess)]
    [InlineData(PersonNameChangeReason.MarriageOrCivilPartnership)]
    public async Task Post_Confirm_WhenAnyNameFieldChanged_AndNameChangeReasonIsFormalNameChange_UpdatesPersonPreviousNames(PersonNameChangeReason reason)
    {
        // Arrange
        var ethelredDate = DateTime.Parse("1 Jan 1990").ToUniversalTime();
        var conanDate = DateTime.Parse("1 Jan 1991").ToUniversalTime();
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithPreviousNames(("Ethelred", "The", "Unready", ethelredDate), ("Conan", "The", "Barbarian", conanDate))
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980")));

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Megan";
                s.MiddleName = "Thee";
                s.LastName = "Stallion";
                s.NameChangeReason = reason;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = false
                };
            }));

        var request = new HttpRequestMessage(HttpMethod.Post, GetRequestPath(person, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/persons/{person.PersonId}");

        var redirectResponse = await response.FollowRedirectAsync(HttpClient);
        var redirectDoc = await Assert.HtmlResponseAsync(redirectResponse);
        Assert.NotificationBannerContains(redirectDoc, "Personal details have been updated");

        await WithDbContextAsync(async dbContext =>
        {
            var updatedPersonRecord = await dbContext.Persons
                .Include(p => p.PreviousNames)
                .SingleAsync(p => p.PersonId == person.PersonId);

            Assert.Equal(TimeProvider.UtcNow, updatedPersonRecord.UpdatedOn);
            Assert.Equal("Megan", updatedPersonRecord.FirstName);
            Assert.Equal("Thee", updatedPersonRecord.MiddleName);
            Assert.Equal("Stallion", updatedPersonRecord.LastName);

            Assert.Collection(updatedPersonRecord.PreviousNames!.OrderByDescending(pn => pn.CreatedOn),
                pn => Assert.Equal(("Alfred", "The", "Great", TimeProvider.UtcNow, TimeProvider.UtcNow), (pn.FirstName, pn.MiddleName, pn.LastName, pn.CreatedOn, pn.UpdatedOn)),
                pn => Assert.Equal(("Conan", "The", "Barbarian", conanDate, conanDate), (pn.FirstName, pn.MiddleName, pn.LastName, pn.CreatedOn, pn.UpdatedOn)),
                pn => Assert.Equal(("Ethelred", "The", "Unready", ethelredDate, ethelredDate), (pn.FirstName, pn.MiddleName, pn.LastName, pn.CreatedOn, pn.UpdatedOn)));
        });
    }

    private string GetRequestPath(Person person, EditDetailsJourneyCoordinator journeyInstance) =>
        $"/persons/{person.PersonId}/edit-details/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}";

    public static TheoryData<string?, HttpMethod> UserDoesNotHavePermission_ReturnsForbiddenData =>
        new MatrixTheoryData<string?, HttpMethod>(
            [UserRoles.Viewer, null],
            TestHttpMethods.GetAndPost.SplitTestMethods().ToArray());

    [Theory]
    [MemberData(nameof(UserDoesNotHavePermission_ReturnsForbiddenData))]
    public async Task UserDoesNotHavePermission_ReturnsForbidden(string? role, HttpMethod httpMethod)
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: role));

        var person = await TestData.CreatePersonAsync();

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Alfred";
                s.MiddleName = "The";
                s.LastName = "Great";
                s.DateOfBirth = DateOnly.Parse("1 Feb 1980");
            }));

        var request = new HttpRequestMessage(httpMethod,
            $"/persons/{person.PersonId}/edit-details/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status403Forbidden, (int)response.StatusCode);
    }

    [Theory]
    [HttpMethods(TestHttpMethods.GetAndPost)]
    public async Task PersonIsDeactivated_ReturnsBadRequest(HttpMethod httpMethod)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(person);
            person.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Alfred";
                s.MiddleName = "The";
                s.LastName = "Great";
                s.DateOfBirth = DateOnly.Parse("1 Feb 1980");
            }));

        var request = new HttpRequestMessage(httpMethod,
            $"/persons/{person.PersonId}/edit-details/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, (int)response.StatusCode);
    }

    [Theory]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange, false, false, "/edit-details/name-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange, false, true, "/edit-details/name-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange | PersonDetailsUpdatedEventChanges.OtherThanNameChange, false, false, "/edit-details/name-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange | PersonDetailsUpdatedEventChanges.OtherThanNameChange, false, true, "/edit-details/name-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.OtherThanNameChange, false, false, "/edit-details/other-details-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.OtherThanNameChange, true, false, "/edit-details/other-details-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange | PersonDetailsUpdatedEventChanges.OtherThanNameChange, true, false, "/edit-details/other-details-change-reason")]
    public async Task Get_CheckAnswersWithUnansweredReason_RedirectsToReasonPage(PersonDetailsUpdatedEventChanges changes, bool hasNameChangeReason, bool hasOtherDetailsChangeReason, string expectedPage)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithEmailAddress("some@email-address.com")
            .WithNationalInsuranceNumber("AB123456D")
            .WithGender(Gender.Other));

        var firstName = changes.HasFlag(PersonDetailsUpdatedEventChanges.FirstName) ? "Megan" : person.FirstName;
        var middleName = changes.HasFlag(PersonDetailsUpdatedEventChanges.MiddleName) ? "Thee" : person.MiddleName;
        var lastName = changes.HasFlag(PersonDetailsUpdatedEventChanges.LastName) ? "Stallion" : person.LastName;
        var dateOfBirth = changes.HasFlag(PersonDetailsUpdatedEventChanges.DateOfBirth) ? DateOnly.Parse("2 Mar 1981") : person.DateOfBirth;
        var emailAddress = changes.HasFlag(PersonDetailsUpdatedEventChanges.EmailAddress) ? "new@email-address.com" : person.EmailAddress;
        var nationalInsuranceNumber = changes.HasFlag(PersonDetailsUpdatedEventChanges.NationalInsuranceNumber) ? "XY987654A" : person.NationalInsuranceNumber;
        var gender = changes.HasFlag(PersonDetailsUpdatedEventChanges.Gender) ? Gender.Female : person.Gender;

        var state = CreateState(person, s =>
                    {
                        s.FirstName = firstName;
                        s.MiddleName = middleName;
                        s.LastName = lastName;
                        s.DateOfBirth = dateOfBirth;
                        s.EmailAddress = EditDetailsFieldState<EmailAddress>.FromRawValue(emailAddress);
                        s.NationalInsuranceNumber = EditDetailsFieldState<NationalInsuranceNumber>.FromRawValue(nationalInsuranceNumber);
                        s.Gender = gender;
                    });

        if (hasNameChangeReason)
        {
            state.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
            state.NameChangeEvidence = new() { UploadEvidence = false };
        }

        if (hasOtherDetailsChangeReason)
        {
            state.OtherDetailsChangeReason = PersonDetailsChangeReason.IncompleteDetails;
            state.OtherDetailsChangeEvidence = new() { UploadEvidence = false };
        }

        var journeyInstance = await CreateJourneyInstanceAsync(person.PersonId, state);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/edit-details/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        var location = response.Headers.Location?.OriginalString;
        var expectedUrl = $"/persons/{person.PersonId}{expectedPage}?{journeyInstance.GetUniqueIdQueryParameter()}";
        Assert.Equal(expectedUrl, location);
    }

    [Theory]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange, "/edit-details/name-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.OtherThanNameChange, "/edit-details/other-details-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange | PersonDetailsUpdatedEventChanges.OtherThanNameChange, "/edit-details/other-details-change-reason")]
    public async Task Get_BacklinkContainsExpected(PersonDetailsUpdatedEventChanges changes, string expectedBackPage)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithEmailAddress("some@email-address.com")
            .WithNationalInsuranceNumber("AB123456D")
            .WithGender(Gender.Male));

        var firstName = changes.HasFlag(PersonDetailsUpdatedEventChanges.FirstName) ? "Megan" : person.FirstName;
        var middleName = changes.HasFlag(PersonDetailsUpdatedEventChanges.MiddleName) ? "Thee" : person.MiddleName;
        var lastName = changes.HasFlag(PersonDetailsUpdatedEventChanges.LastName) ? "Stallion" : person.LastName;
        var dateOfBirth = changes.HasFlag(PersonDetailsUpdatedEventChanges.DateOfBirth) ? DateOnly.Parse("2 Mar 1981") : person.DateOfBirth;
        var emailAddress = changes.HasFlag(PersonDetailsUpdatedEventChanges.EmailAddress) ? "new@email-address.com" : person.EmailAddress;
        var nationalInsuranceNumber = changes.HasFlag(PersonDetailsUpdatedEventChanges.NationalInsuranceNumber) ? "XY987654A" : person.NationalInsuranceNumber;
        var gender = changes.HasFlag(PersonDetailsUpdatedEventChanges.Gender) ? Gender.Female : person.Gender;

        var state = CreateState(person, s =>
                    {
                        s.FirstName = firstName;
                        s.MiddleName = middleName;
                        s.LastName = lastName;
                        s.DateOfBirth = dateOfBirth;
                        s.EmailAddress = EditDetailsFieldState<EmailAddress>.FromRawValue(emailAddress);
                        s.NationalInsuranceNumber = EditDetailsFieldState<NationalInsuranceNumber>.FromRawValue(nationalInsuranceNumber);
                    });

        if (changes.HasAnyFlag(PersonDetailsUpdatedEventChanges.NameChange))
        {
            state.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
            state.NameChangeEvidence = new() { UploadEvidence = false };
        }

        if (changes.HasAnyFlag(PersonDetailsUpdatedEventChanges.OtherThanNameChange))
        {
            state.OtherDetailsChangeReason = PersonDetailsChangeReason.IncompleteDetails;
            state.OtherDetailsChangeEvidence = new() { UploadEvidence = false };
        }

        var journeyInstance = await CreateJourneyInstanceAsync(person.PersonId, state);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/edit-details/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var document = await Assert.HtmlResponseAsync(response);
        var backlink = document.FindElementByTestId("back-link") as IHtmlAnchorElement;
        Assert.NotNull(backlink);
        Assert.Contains($"/persons/{person.PersonId}{expectedBackPage}", backlink.Href);
    }

    [Theory]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange, false, false, "/edit-details/name-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange, false, true, "/edit-details/name-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange | PersonDetailsUpdatedEventChanges.OtherThanNameChange, false, false, "/edit-details/name-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange | PersonDetailsUpdatedEventChanges.OtherThanNameChange, false, true, "/edit-details/name-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.OtherThanNameChange, false, false, "/edit-details/other-details-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.OtherThanNameChange, true, false, "/edit-details/other-details-change-reason")]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange | PersonDetailsUpdatedEventChanges.OtherThanNameChange, true, false, "/edit-details/other-details-change-reason")]
    public async Task Post_CheckAnswersWithUnansweredReason_RedirectsToReasonPage(PersonDetailsUpdatedEventChanges changes, bool hasNameChangeReason, bool hasOtherDetailsChangeReason, string expectedPage)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithEmailAddress("some@email-address.com")
            .WithNationalInsuranceNumber("AB123456D")
            .WithGender(Gender.Other));

        var firstName = changes.HasFlag(PersonDetailsUpdatedEventChanges.FirstName) ? "Megan" : person.FirstName;
        var middleName = changes.HasFlag(PersonDetailsUpdatedEventChanges.MiddleName) ? "Thee" : person.MiddleName;
        var lastName = changes.HasFlag(PersonDetailsUpdatedEventChanges.LastName) ? "Stallion" : person.LastName;
        var dateOfBirth = changes.HasFlag(PersonDetailsUpdatedEventChanges.DateOfBirth) ? DateOnly.Parse("2 Mar 1981") : person.DateOfBirth;
        var emailAddress = changes.HasFlag(PersonDetailsUpdatedEventChanges.EmailAddress) ? "new@email-address.com" : person.EmailAddress;
        var nationalInsuranceNumber = changes.HasFlag(PersonDetailsUpdatedEventChanges.NationalInsuranceNumber) ? "XY987654A" : person.NationalInsuranceNumber;
        var gender = changes.HasFlag(PersonDetailsUpdatedEventChanges.Gender) ? Gender.Female : person.Gender;

        var state = CreateState(person, s =>
                    {
                        s.FirstName = firstName;
                        s.MiddleName = middleName;
                        s.LastName = lastName;
                        s.DateOfBirth = dateOfBirth;
                        s.EmailAddress = EditDetailsFieldState<EmailAddress>.FromRawValue(emailAddress);
                        s.NationalInsuranceNumber = EditDetailsFieldState<NationalInsuranceNumber>.FromRawValue(nationalInsuranceNumber);
                        s.Gender = gender;
                    });

        var content = new EditDetailsPostRequestSubmissionBuilder()
            .WithFirstName(firstName)
            .WithMiddleName(middleName)
            .WithLastName(lastName)
            .WithDateOfBirth(dateOfBirth)
            .WithEmailAddress(emailAddress)
            .WithNationalInsuranceNumber(nationalInsuranceNumber)
            .WithGender(gender);

        if (hasNameChangeReason)
        {
            state.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
            state.NameChangeEvidence = new() { UploadEvidence = false };

            content = content
                .WithReason(PersonNameChangeReason.CorrectingAnError)
                .WithUploadEvidence(false);
        }

        if (hasOtherDetailsChangeReason)
        {
            state.OtherDetailsChangeReason = PersonDetailsChangeReason.IncompleteDetails;
            state.OtherDetailsChangeEvidence = new() { UploadEvidence = false };

            content = content
                .WithReason(PersonDetailsChangeReason.IncompleteDetails)
                .WithUploadEvidence(false);
        }

        var journeyInstance = await CreateJourneyInstanceAsync(person.PersonId, state);
        var request = content.ToFormSubmission($"/persons/{person.PersonId}/edit-details/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}").ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        var location = response.Headers.Location?.OriginalString;
        var expectedUrl = $"/persons/{person.PersonId}{expectedPage}?{journeyInstance.GetUniqueIdQueryParameter()}";
        Assert.Equal(expectedUrl, location);
    }

    [Fact]
    public async Task Post_Cancel_DeletesJourneyAndRedirectsToPersonDetailsPage()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Alfred";
                s.MiddleName = "The";
                s.LastName = "Great";
                s.DateOfBirth = DateOnly.Parse("1 Feb 1980");
                s.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = false
                };
                s.OtherDetailsChangeReason = PersonDetailsChangeReason.IncompleteDetails;
                s.OtherDetailsChangeEvidence = new()
                {
                    UploadEvidence = false
                };
            }));

        var pageUrl = $"/persons/{person.PersonId}/edit-details/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}";
        var request = new HttpRequestMessage(HttpMethod.Get, pageUrl);

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var cancelButton = doc.FindElementByTestId("cancel-button") as IHtmlButtonElement;
        Assert.NotNull(cancelButton);
        Assert.Equal("Cancel", cancelButton.Name);

        // Act
        var redirectRequest = new FormSubmission(pageUrl).Add("Cancel", bool.TrueString).ToRequest();
        var redirectResponse = await HttpClient.SendAsync(redirectRequest);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)redirectResponse.StatusCode);
        var location = redirectResponse.Headers.Location?.OriginalString;
        Assert.Equal($"/persons/{person.PersonId}", location);

        Assert.Null(GetJourneyInstanceState(journeyInstance));
    }

    [Fact]
    public async Task Post_Cancel_EvidenceFilePreviouslyUploaded_DeletesPreviouslyUploadedFile()
    {
        // Arrange
        var evidenceFileId = Guid.NewGuid();

        var person = await TestData.CreatePersonAsync();
        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            CreateState(person, s =>
            {
                s.FirstName = "Alfred";
                s.MiddleName = "The";
                s.LastName = "Great";
                s.DateOfBirth = DateOnly.Parse("1 Feb 1980");
                s.NameChangeReason = PersonNameChangeReason.CorrectingAnError;
                s.NameChangeEvidence = new()
                {
                    UploadEvidence = false
                };
                s.OtherDetailsChangeReason = PersonDetailsChangeReason.IncompleteDetails;
                s.OtherDetailsChangeEvidence = new()
                {
                    UploadEvidence = true,
                    UploadedEvidenceFile = new()
                    {
                        FileId = evidenceFileId,
                        FileName = "evidence.jpg",
                        FileSizeDescription = "1.2 KB"
                    }
                };
            }));

        var pageUrl = $"/persons/{person.PersonId}/edit-details/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}";
        var request = new HttpRequestMessage(HttpMethod.Get, pageUrl);

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status200OK, (int)response.StatusCode);

        // Act
        var redirectRequest = new FormSubmission(pageUrl).Add("Cancel", bool.TrueString).ToRequest();
        var redirectResponse = await HttpClient.SendAsync(redirectRequest);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)redirectResponse.StatusCode);
        Assert.FileWasDeleted(FileServiceMock, evidenceFileId);
    }
}
