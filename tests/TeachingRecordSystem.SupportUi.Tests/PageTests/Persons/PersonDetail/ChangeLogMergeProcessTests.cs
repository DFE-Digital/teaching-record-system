using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.Core.Events.ChangeReasons;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.PersonDetail;

public class ChangeLogMergeProcessTests(HostFixture hostFixture) : TestBase(hostFixture), IAsyncLifetime
{
    private readonly string _oldFirstName = "Alfred";
    private readonly string _oldMiddleName = "The";
    private readonly string _oldLastName = "Great";
    private DateOnly _oldDob;
    private readonly string _oldEmail = "old@email-address.com";
    private readonly string _oldNino = "AB 12 34 56 D";
    private readonly Gender _oldGender = Gender.Male;

    private readonly string _firstName = "Megan";
    private readonly string _middleName = "Thee";
    private readonly string _lastName = "Stallion";
    private DateOnly _dob;
    private readonly string _email = "new@email-address.com";
    private readonly string _nino = "XY 98 76 54 A";
    private readonly Gender _gender = Gender.Female;

    private Core.DataStore.Postgres.Models.User? _createdByUser;
    private Person? _person;
    private Person? _secondaryPerson;

    async ValueTask IAsyncLifetime.InitializeAsync()
    {
        // Toggle between GMT and BST to ensure we're testing rendering dates in local time
        var nows = new[]
        {
            new DateTime(2024, 1, 1, 12, 13, 14, DateTimeKind.Utc),  // GMT
            new DateTime(2024, 7, 5, 19, 20, 21, DateTimeKind.Utc)   // BST
        };
        TimeProvider.SetUtcNow(new DateTimeOffset(nows.SingleRandom(), TimeSpan.Zero));

        _oldDob = TimeProvider.Today.AddYears(-30);
        _dob = TimeProvider.Today.AddYears(-20);

        _createdByUser = await TestData.CreateUserAsync();
        _person = await TestData.CreatePersonAsync();
        _secondaryPerson = await TestData.CreatePersonAsync();

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(_secondaryPerson);
            _secondaryPerson.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });
    }

    ValueTask IAsyncDisposable.DisposeAsync() => ValueTask.CompletedTask;

    [Theory]
    [InlineData(PersonDetailsUpdatedEventChanges.FirstName, false, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.MiddleName, false, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.LastName, false, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.DateOfBirth, false, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.EmailAddress, false, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.EmailAddress, true, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.EmailAddress, false, true)]
    [InlineData(PersonDetailsUpdatedEventChanges.NationalInsuranceNumber, false, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.NationalInsuranceNumber, false, true)]
    [InlineData(PersonDetailsUpdatedEventChanges.NationalInsuranceNumber, true, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.Gender, false, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.Gender, false, true)]
    [InlineData(PersonDetailsUpdatedEventChanges.Gender, true, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange | PersonDetailsUpdatedEventChanges.OtherThanNameChange, false, false)]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange | PersonDetailsUpdatedEventChanges.OtherThanNameChange, false, true)]
    [InlineData(PersonDetailsUpdatedEventChanges.NameChange | PersonDetailsUpdatedEventChanges.OtherThanNameChange, true, false)]
    public async Task Person_WithPersonMergingProcess_AsRetainedPerson_RendersExpectedContent(
        PersonDetailsUpdatedEventChanges changes,
        bool previousValueIsDefault,
        bool newValueIsDefault)
    {
        // Arrange
        string? oldEmail = previousValueIsDefault ? null : _oldEmail;
        string? oldNino = previousValueIsDefault ? null : _oldNino;
        Gender? oldGender = previousValueIsDefault ? null : _oldGender;

        string? email = newValueIsDefault ? null : _email;
        string? nino = newValueIsDefault ? null : _nino;
        Gender? gender = newValueIsDefault ? null : _gender;

        var newFirstName = changes.HasFlag(PersonDetailsUpdatedEventChanges.FirstName) ? _firstName : _oldFirstName;
        var newMiddleName = changes.HasFlag(PersonDetailsUpdatedEventChanges.MiddleName) ? _middleName : _oldMiddleName;
        var newLastName = changes.HasFlag(PersonDetailsUpdatedEventChanges.LastName) ? _lastName : _oldLastName;
        var newDob = changes.HasFlag(PersonDetailsUpdatedEventChanges.DateOfBirth) ? _dob : _oldDob;
        var newEmail = changes.HasFlag(PersonDetailsUpdatedEventChanges.EmailAddress) ? email : oldEmail;
        var newNino = changes.HasFlag(PersonDetailsUpdatedEventChanges.NationalInsuranceNumber) ? nino : oldNino;
        var newGender = changes.HasFlag(PersonDetailsUpdatedEventChanges.Gender) ? gender : oldGender;

        var process = await CreateProcessAsync(
            newFirstName, _oldFirstName,
            newMiddleName, _oldMiddleName,
            newLastName, _oldLastName,
            newDob, _oldDob,
            newEmail, oldEmail,
            newNino, oldNino,
            newGender, oldGender,
            changes, comments: null, evidenceFile: null);

        // Act
        var response = await HttpClient.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, $"/persons/{_person!.PersonId}/change-history"));

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        doc.AssertHasChangeHistoryEntry(
            process.ProcessId,
            $"Record merged with TRN {_secondaryPerson!.Trn}",
            _createdByUser!.Name,
            process.CreatedOn);

        var item = doc.FindElementByDataAttribute("data-process-id", process.ProcessId.ToString());
        Assert.NotNull(item);
        var detailsSection = item.GetElementByTestId("details");
        var previousDetailsSection = item.GetElementByTestId("previous-details");

        if (changes.HasAnyFlag(PersonDetailsUpdatedEventChanges.NameChange))
        {
            Assert.SummaryListHasRow(detailsSection, "Name", $"{newFirstName} {newMiddleName} {newLastName}");
            Assert.SummaryListHasRow(previousDetailsSection, "Name", $"{_oldFirstName} {_oldMiddleName} {_oldLastName}");
        }
        else
        {
            Assert.Null(detailsSection.FindSummaryListRowByKey("Name"));
            Assert.Null(previousDetailsSection.FindSummaryListRowByKey("Name"));
        }

        if (changes.HasFlag(PersonDetailsUpdatedEventChanges.DateOfBirth))
        {
            Assert.SummaryListHasRow(detailsSection, "Date of birth", newDob.ToString(WebConstants.DateDisplayFormat));
            Assert.SummaryListHasRow(previousDetailsSection, "Date of birth", _oldDob.ToString(WebConstants.DateDisplayFormat));
        }
        else
        {
            Assert.Null(detailsSection.FindSummaryListRowByKey("Date of birth"));
            Assert.Null(previousDetailsSection.FindSummaryListRowByKey("Date of birth"));
        }

        if (changes.HasFlag(PersonDetailsUpdatedEventChanges.EmailAddress))
        {
            Assert.SummaryListHasRowOrFallback(detailsSection, "Email address", newEmail);
            Assert.SummaryListHasRowOrFallback(previousDetailsSection, "Email address", oldEmail);
        }
        else
        {
            Assert.Null(detailsSection.FindSummaryListRowByKey("Email address"));
            Assert.Null(previousDetailsSection.FindSummaryListRowByKey("Email address"));
        }

        if (changes.HasFlag(PersonDetailsUpdatedEventChanges.NationalInsuranceNumber))
        {
            Assert.SummaryListHasRowOrFallback(detailsSection, "National Insurance number", newNino);
            Assert.SummaryListHasRowOrFallback(previousDetailsSection, "National Insurance number", oldNino);
        }
        else
        {
            Assert.Null(detailsSection.FindSummaryListRowByKey("National Insurance number"));
            Assert.Null(previousDetailsSection.FindSummaryListRowByKey("National Insurance number"));
        }

        if (changes.HasFlag(PersonDetailsUpdatedEventChanges.Gender))
        {
            Assert.SummaryListHasRowOrFallback(detailsSection, "Gender", newGender?.GetDisplayName());
            Assert.SummaryListHasRowOrFallback(previousDetailsSection, "Gender", oldGender?.GetDisplayName());
        }
        else
        {
            Assert.Null(detailsSection.FindSummaryListRowByKey("Gender"));
            Assert.Null(previousDetailsSection.FindSummaryListRowByKey("Gender"));
        }
    }

    [Fact]
    public async Task Person_WithPersonMergingProcess_AsRetainedPerson_RendersChangeReason()
    {
        // Arrange
        var comments = "Some comments";
        var evidenceFile = new EventModels.File { FileId = Guid.NewGuid(), Name = "evidence.jpg" };

        var process = await CreateProcessAsync(
            PersonDetailsUpdatedEventChanges.NameChange, comments, evidenceFile);

        // Act
        var response = await HttpClient.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, $"/persons/{_person!.PersonId}/change-history"));

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var item = doc.FindElementByDataAttribute("data-process-id", process.ProcessId.ToString());
        Assert.NotNull(item);
        var changeReasonSection = item.GetElementByTestId("change-reason");
        Assert.SummaryListHasRow(changeReasonSection, "Reason", comments);
        Assert.SummaryListHasRow(changeReasonSection, "Evidence", $"{evidenceFile.Name} (opens in new tab)");
    }

    [Fact]
    public async Task Person_WithPersonMergingProcess_AsDeactivatedPerson_RendersExpectedContent()
    {
        // Arrange
        var comments = "Some comments";
        var evidenceFile = new EventModels.File { FileId = Guid.NewGuid(), Name = "evidence.jpg" };

        var process = await CreateProcessAsync(
            PersonDetailsUpdatedEventChanges.NameChange, comments, evidenceFile);

        // Act
        var response = await HttpClient.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, $"/persons/{_secondaryPerson!.PersonId}/change-history"));

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        doc.AssertHasChangeHistoryEntry(
            process.ProcessId,
            $"Record merged into TRN {_person!.Trn} and deactivated",
            _createdByUser!.Name,
            process.CreatedOn);

        var item = doc.FindElementByDataAttribute("data-process-id", process.ProcessId.ToString());
        Assert.NotNull(item);

        // The attribute changes belong to the retained record, so they aren't shown here.
        Assert.Null(item.FindElementByTestId("details"));
        Assert.Null(item.FindElementByTestId("previous-details"));

        Assert.SummaryListHasRow(item.GetElementByTestId("change-reason"), "Reason", comments);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Person_WithPersonMergingProcess_WhenCommentsAndEvidenceEmpty_DoesNotRenderReasonForChangeSection(bool asRetainedPerson)
    {
        // Arrange
        var process = await CreateProcessAsync(
            PersonDetailsUpdatedEventChanges.NameChange, comments: null, evidenceFile: null);

        var personId = asRetainedPerson ? _person!.PersonId : _secondaryPerson!.PersonId;

        // Act
        var response = await HttpClient.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, $"/persons/{personId}/change-history"));

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var item = doc.FindElementByDataAttribute("data-process-id", process.ProcessId.ToString());
        Assert.NotNull(item);
        Assert.Null(item.FindElementByTestId("change-reason"));
    }

    [Fact]
    public async Task Person_WithPersonMergingProcess_ThatChangedNothing_RendersNoDetails()
    {
        // Arrange
        var process = await TestData.CreateProcessAsync(
            ProcessType.PersonMerging,
            _createdByUser!.UserId,
            CreateChangeReason(comments: null, evidenceFile: null),
            CreatePersonDeactivatedEvent());

        // Act
        var response = await HttpClient.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, $"/persons/{_person!.PersonId}/change-history"));

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        doc.AssertHasChangeHistoryEntry(
            process.ProcessId,
            $"Record merged with TRN {_secondaryPerson!.Trn}",
            _createdByUser!.Name,
            process.CreatedOn);

        var item = doc.FindElementByDataAttribute("data-process-id", process.ProcessId.ToString());
        Assert.NotNull(item);
        Assert.Null(item.FindElementByTestId("details"));
        Assert.Null(item.FindElementByTestId("previous-details"));
    }

    private Task<Process> CreateProcessAsync(
        PersonDetailsUpdatedEventChanges changes, string? comments, EventModels.File? evidenceFile) =>
        CreateProcessAsync(
            _firstName, _oldFirstName, _middleName, _oldMiddleName, _lastName, _oldLastName,
            null, null, null, null, null, null, null, null,
            changes, comments, evidenceFile);

    private Task<Process> CreateProcessAsync(
        string firstName, string oldFirstName,
        string middleName, string oldMiddleName,
        string lastName, string oldLastName,
        DateOnly? dob, DateOnly? oldDob,
        string? email, string? oldEmail,
        string? nino, string? oldNino,
        Gender? gender, Gender? oldGender,
        PersonDetailsUpdatedEventChanges changes, string? comments, EventModels.File? evidenceFile) =>
        TestData.CreateProcessAsync(
            ProcessType.PersonMerging,
            _createdByUser!.UserId,
            CreateChangeReason(comments, evidenceFile),
            CreatePersonDeactivatedEvent(),
            new PersonDetailsUpdatedEvent
            {
                EventId = Guid.NewGuid(),
                PersonId = _person!.PersonId,
                PersonDetails = new EventModels.PersonDetails
                {
                    FirstName = firstName,
                    MiddleName = middleName,
                    LastName = lastName,
                    DateOfBirth = dob,
                    EmailAddress = email,
                    NationalInsuranceNumber = nino,
                    Gender = gender
                },
                OldPersonDetails = new EventModels.PersonDetails
                {
                    FirstName = oldFirstName,
                    MiddleName = oldMiddleName,
                    LastName = oldLastName,
                    DateOfBirth = oldDob,
                    EmailAddress = oldEmail,
                    NationalInsuranceNumber = oldNino,
                    Gender = oldGender
                },
                Changes = changes
            });

    private PersonDeactivatedEvent CreatePersonDeactivatedEvent() => new()
    {
        EventId = Guid.NewGuid(),
        PersonId = _secondaryPerson!.PersonId,
        MergedWithPersonId = _person!.PersonId,
        Changes = PersonDeactivatedEventChanges.MergedWithPersonId,
        DateOfDeath = null
    };

    private static ChangeReasonWithDetailsAndEvidence CreateChangeReason(string? comments, EventModels.File? evidenceFile) => new()
    {
        Reason = null,
        Details = comments,
        EvidenceFile = evidenceFile,
        AdditionalInformation = null
    };
}
