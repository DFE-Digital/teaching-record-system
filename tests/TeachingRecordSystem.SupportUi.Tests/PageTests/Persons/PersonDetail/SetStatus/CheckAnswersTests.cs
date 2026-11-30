using System.Text.Encodings.Web;
using AngleSharp.Html.Dom;
using TeachingRecordSystem.Core.DataStore.Postgres;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.Core.Events.ChangeReasons;
using TeachingRecordSystem.Core.Services.Persons;
using TeachingRecordSystem.SupportUi.Pages.Persons.PersonDetail.SetStatus;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.PersonDetail.SetStatus;

public class CheckAnswersTests(HostFixture hostFixture) : SetStatusTestBase(hostFixture)
{
    private const string ChangeReasonDetails = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat.";

    [Theory]
    [MemberData(nameof(GetAllStatuses))]
    public async Task Get_WhenFieldChanged_ShowsReasonAndEvidenceFile_AsExpected(PersonStatus targetStatus)
    {
        // Arrange
        var evidenceFileId = Guid.NewGuid();

        var person = await CreatePersonToBecomeStatus(targetStatus);

        var additionalInformation = "this is some additional information";
        var state = new SetStatusState();
        state.Evidence = new()
        {
            UploadEvidence = true,
            UploadedEvidenceFile = new()
            {
                FileId = evidenceFileId,
                FileName = "evidence.pdf",
                FileSizeDescription = "1.2 MB"
            }
        };

        if (targetStatus == PersonStatus.Deactivated)
        {
            state.DeactivateReason = PersonDeactivateReason.AnotherReason;
            state.DeactivateReasonDetail = ChangeReasonDetails;
            state.ProvideMoreInformation = ProvideMoreInformationOption.Yes;
            state.DeactivateAdditionalInformation = additionalInformation;
        }
        else
        {
            state.ReactivateReason = PersonReactivateReason.AnotherReason;
            state.ReactivateReasonDetail = ChangeReasonDetails;
            state.ProvideMoreInformation = ProvideMoreInformationOption.Yes;
            state.ReactivateAdditionalInformation = additionalInformation;

        }

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            targetStatus,
            state);

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, targetStatus, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Reason", "Another reason");
        Assert.SummaryListHasRow(doc, "Reason details", ChangeReasonDetails);
        Assert.SummaryListHasRow(doc, "Additional information", additionalInformation);
        var urlEncoder = UrlEncoder.Default;
        var expectedBlobStorageFileUrl = urlEncoder.Encode($"{TestScopedServices.FakeBlobStorageFileUrlBase}{evidenceFileId}");
        var expectedFileUrl = $"http://localhost/files/evidence.pdf?fileUrl={expectedBlobStorageFileUrl}";
        var link = Assert.IsAssignableFrom<IHtmlAnchorElement>(doc.GetSummaryListRowByKey("Evidence").ValueElement?.QuerySelector("a"));
        Assert.Equal("evidence.pdf (opens in new tab)", link.TrimmedText());
        Assert.Equal(expectedFileUrl, link.Href);
    }

    [Theory]
    [MemberData(nameof(GetAllStatuses))]
    public async Task Get_RendersPersonInformationSummaryList(PersonStatus targetStatus)
    {
        // Arrange
        var evidenceFileId = Guid.NewGuid();

        var person = await CreatePersonToBecomeStatus(targetStatus, p => p
            .WithGender(Gender.Female)
            .WithNationalInsuranceNumber()
            .WithEmailAddress());

        var state = new SetStatusState();
        state.Evidence = new()
        {
            UploadEvidence = true,
            UploadedEvidenceFile = new()
            {
                FileId = evidenceFileId,
                FileName = "evidence.pdf",
                FileSizeDescription = "1.2 MB"
            }
        };

        if (targetStatus == PersonStatus.Deactivated)
        {
            state.DeactivateReason = PersonDeactivateReason.AnotherReason;
            state.DeactivateReasonDetail = ChangeReasonDetails;
            state.ProvideMoreInformation = ProvideMoreInformationOption.No;
            state.DeactivateAdditionalInformation = null;
        }
        else
        {
            state.ReactivateReason = PersonReactivateReason.AnotherReason;
            state.ReactivateReasonDetail = ChangeReasonDetails;
            state.ProvideMoreInformation = ProvideMoreInformationOption.No;
            state.ReactivateAdditionalInformation = null;
        }

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            targetStatus,
            state);

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, targetStatus, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Name", $"{person.FirstName} {person.MiddleName} {person.LastName}");
        Assert.SummaryListHasRow(doc, "Date of birth", person.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(doc, "Gender", person.Gender!.GetDisplayName());
        Assert.SummaryListHasRow(doc, "Status", person.Status.GetDisplayName());
        Assert.SummaryListHasRow(doc, "National insurance number", person.NationalInsuranceNumber);
        Assert.SummaryListHasRow(doc, "Email address", person.EmailAddress);
    }

    [Theory]
    [MemberData(nameof(GetAllStatuses))]
    public async Task Get_WhenFieldChanged_ShowsMissingAdditionalDetailAndEvidenceFile_AsNotProvided(PersonStatus targetStatus)
    {
        // Arrange
        var person = await CreatePersonToBecomeStatus(targetStatus);

        var state = new SetStatusState();
        state.Evidence = new()
        {
            UploadEvidence = false
        };

        if (targetStatus == PersonStatus.Deactivated)
        {
            state.DeactivateReason = PersonDeactivateReason.RecordHolderDied;
            state.DeactivateReasonDetail = null;
            state.ProvideMoreInformation = ProvideMoreInformationOption.No;
            state.DeactivateAdditionalInformation = null;
        }
        else
        {
            state.ReactivateReason = PersonReactivateReason.DeactivatedByMistake;
            state.ReactivateReasonDetail = null;
            state.ProvideMoreInformation = ProvideMoreInformationOption.No;
            state.ReactivateAdditionalInformation = null;
        }

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            targetStatus,
            state);

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(person, targetStatus, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        if (targetStatus == PersonStatus.Deactivated)
        {
            Assert.SummaryListHasRow(doc, "Reason", "The record holder died");
        }
        else
        {
            Assert.SummaryListHasRow(doc, "Reason", "The record was deactivated by mistake");
        }
        Assert.SummaryListHasRow(doc, "Additional information", "Not provided");
        Assert.SummaryListHasRow(doc, "Evidence", "Not provided");
    }

    [Theory]
    [MemberData(nameof(GetAllStatuses))]
    public async Task Post_Confirm_UpdatesPersonStatusCreatesEventCompletesJourneyAndRedirectsWithFlashMessage(PersonStatus targetStatus)
    {
        // Arrange
        var evidenceFileId = Guid.NewGuid();

        var person = await CreatePersonToBecomeStatus(targetStatus, p => p
            .WithFirstName("Lily")
            .WithMiddleName("The")
            .WithLastName("Pink"));

        var state = new SetStatusState();
        state.Evidence = new()
        {
            UploadEvidence = true,
            UploadedEvidenceFile = new()
            {
                FileId = evidenceFileId,
                FileName = "evidence.pdf",
                FileSizeDescription = "1.2 MB"
            }
        };

        if (targetStatus == PersonStatus.Deactivated)
        {
            state.DeactivateReason = PersonDeactivateReason.AnotherReason;
            state.DeactivateReasonDetail = ChangeReasonDetails;
            state.ProvideMoreInformation = ProvideMoreInformationOption.No;
            state.DeactivateAdditionalInformation = null;
        }
        else
        {
            state.ReactivateReason = PersonReactivateReason.AnotherReason;
            state.ReactivateReasonDetail = ChangeReasonDetails;
            state.ProvideMoreInformation = ProvideMoreInformationOption.No;
            state.DeactivateAdditionalInformation = null;
        }

        var journeyInstance = await CreateJourneyInstanceAsync(
            person.PersonId,
            targetStatus,
            state);

        EventObserver.Clear();

        var request = new HttpRequestMessage(HttpMethod.Post, GetRequestPath(person, targetStatus, journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/persons/{person.PersonId}");

        var redirectResponse = await response.FollowRedirectAsync(HttpClient);
        var redirectDoc = await Assert.HtmlResponseAsync(redirectResponse);
        var expectedMessage = targetStatus == PersonStatus.Deactivated
            ? "Lily The Pink\u2019s record has been deactivated"
            : "Lily The Pink\u2019s record has been reactivated";
        Assert.NotificationBannerContains(redirectDoc, expectedMessage);

        await WithDbContextAsync(async dbContext =>
        {
            var updatedPersonRecord = await dbContext.Persons
                .IgnoreQueryFilters([QueryFilterNames.Person.Deactivated])
                .SingleAsync(p => p.PersonId == person.PersonId);
            Assert.Equal(TimeProvider.UtcNow, updatedPersonRecord.UpdatedOn);
            Assert.Equal(targetStatus, updatedPersonRecord.Status);
        });

        EventObserver.AssertNoEventsSaved();

        Events.AssertProcessesCreated(p =>
        {
            if (targetStatus == PersonStatus.Deactivated)
            {
                Assert.Equal(ProcessType.PersonDeactivating, p.ProcessContext.ProcessType);
                p.AssertProcessHasEvents<PersonDeactivatedEvent>();
            }
            else
            {
                Assert.Equal(ProcessType.PersonReactivating, p.ProcessContext.ProcessType);
                p.AssertProcessHasEvents<PersonReactivatedEvent>();
            }

            var changeReasonInfo = Assert.IsType<ChangeReasonWithDetailsAndEvidence>(p.ProcessContext.Process.ChangeReason);
            Assert.Equal("Another reason", changeReasonInfo.Reason);
            Assert.Equal(ChangeReasonDetails, changeReasonInfo.Details);
            Assert.Equal(evidenceFileId, changeReasonInfo.EvidenceFile?.FileId);
            Assert.Equal("evidence.pdf", changeReasonInfo.EvidenceFile?.Name);
        });

        Assert.Null(GetJourneyInstanceState(journeyInstance));
    }

    private string GetRequestPath(Person person, PersonStatus targetStatus, SetStatusJourneyCoordinator journeyInstance) =>
        $"/persons/{person.PersonId}/set-status/{targetStatus}/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}";

}
