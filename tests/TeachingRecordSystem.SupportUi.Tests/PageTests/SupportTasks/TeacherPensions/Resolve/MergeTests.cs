using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.Core.Models.SupportTasks;
using TeachingRecordSystem.Core.Services.TrnRequests;
using TeachingRecordSystem.SupportUi.Pages.SupportTasks.TeacherPensions.Resolve;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.SupportTasks.TeacherPensions.Resolve;

public class MergeTests(HostFixture hostFixture) : ResolveTeacherPensionsPotentialDuplicateTestBase(hostFixture)
{
    [Fact]
    public async Task Get_PotentialDuplicateTaskDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var taskReference = "1234567";
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber().WithGender(Gender.Female));
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber(Faker.Identification.UkNationalInsuranceNumber()!).WithGender(Gender.Male));
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData("fileName.csv", 1);
                s.WithCreatedOn(TimeProvider.UtcNow);
                s.WithStatus(SupportTaskStatus.Open);
            });
        var journeyInstance = await CreateJourneyInstance(supportTask, null);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/teacher-pensions/{taskReference}/resolve/merge?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, (int)response.StatusCode);
    }

    [Fact]
    public async Task Get_AttributesDifferent_ReturnsHighlightedDifferences()
    {
        // Arrange
        var fileName = "test.txt";
        long integrationTransactionId = 1;
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber().WithGender(Gender.Female));
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber(Faker.Identification.UkNationalInsuranceNumber()!).WithGender(Gender.Male));
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData(fileName, integrationTransactionId);
                s.WithCreatedOn(TimeProvider.UtcNow);
                s.WithStatus(SupportTaskStatus.Open);
            });

        var state = new ResolveTeacherPensionsPotentialDuplicateState
        {
            CompletionUrl = DefaultCompletionUrl,
            MatchedPersons = [new MatchPersonsResultPerson(duplicatePerson1.PersonId, [])],
            PersonId = duplicatePerson1.PersonId
        };

        var journeyInstance = await CreateJourneyInstanceAsync(supportTask.SupportTaskReference, state);

        var request = new HttpRequestMessage(HttpMethod.Get, $"/support-tasks/teacher-pensions/{supportTask.SupportTaskReference}/resolve/merge?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var firstName = doc.GetElementsByName("FirstNameSource");
        var lastName = doc.GetElementsByName("LastNameSource");
        var niNumber = doc.GetElementsByName("NationalInsuranceNumberSource");
        var dob = doc.GetElementsByName("GenderSource");
        var trn = doc.GetElementsByName("TRNSource");
        Assert.Collection(
            firstName,
            fromRequestRadio =>
            {
                Assert.False(fromRequestRadio.IsDisabled());
            },
            fromExistingRecordRadio =>
            {
                Assert.False(fromExistingRecordRadio.IsDisabled());
                Assert.NotEmpty(
                    fromExistingRecordRadio.GetAncestor<IHtmlDivElement>()!.GetElementsByClassName("hods-highlight"));
            });
        Assert.Collection(
            lastName,
            fromRequestRadio =>
            {
                Assert.False(fromRequestRadio.IsDisabled());
            },
            fromExistingRecordRadio =>
            {
                Assert.False(fromExistingRecordRadio.IsDisabled());
                Assert.NotEmpty(
                    fromExistingRecordRadio.GetAncestor<IHtmlDivElement>()!.GetElementsByClassName("hods-highlight"));
            });
        Assert.Collection(
            niNumber,
            fromRequestRadio =>
            {
                Assert.False(fromRequestRadio.IsDisabled());
            },
            fromExistingRecordRadio =>
            {
                Assert.False(fromExistingRecordRadio.IsDisabled());
                Assert.NotEmpty(
                    fromExistingRecordRadio.GetAncestor<IHtmlDivElement>()!.GetElementsByClassName("hods-highlight"));
            });
        Assert.Collection(
            trn,
            fromRequestRadio =>
            {
                Assert.True(fromRequestRadio.IsDisabled());
            },
            fromExistingRecordRadio =>
            {
                Assert.True(fromExistingRecordRadio.IsDisabled());
                Assert.True(trn[1].IsChecked());
            });
    }

    [Fact]
    public async Task Post_Cancel_DeletesJourneyAndRedirects()
    {
        // Arrange
        var fileName = "test.txt";
        long integrationTransactionId = 1;
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber());
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x.WithFirstName(person.FirstName).WithLastName(person.LastName).WithNationalInsuranceNumber(person.NationalInsuranceNumber!));
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData(fileName, integrationTransactionId);
                s.WithCreatedOn(TimeProvider.UtcNow);
                s.WithStatus(SupportTaskStatus.Open);
            });

        var state = new ResolveTeacherPensionsPotentialDuplicateState
        {
            CompletionUrl = DefaultCompletionUrl,
            MatchedPersons = [new MatchPersonsResultPerson(duplicatePerson1.PersonId, [])],
            PersonId = duplicatePerson1.PersonId
        };
        var journeyInstance = await CreateJourneyInstanceAsync(supportTask.SupportTaskReference, state);
        var request = new FormSubmission($"/support-tasks/teacher-pensions/{supportTask.SupportTaskReference}/resolve/merge?{journeyInstance.GetUniqueIdQueryParameter()}") { { "Cancel", "True" } }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        Assert.StartsWith($"/support-tasks/teacher-pensions", response.Headers.Location?.OriginalString);

        Assert.Null(GetJourneyInstanceState(journeyInstance));
    }

    [Fact]
    public async Task Post_WithoutSelectingAnswerToUploadEvidence_ReturnsError()
    {
        // Arrange
        var fileName = "test.txt";
        long integrationTransactionId = 1;
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber());
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x.WithFirstName(person.FirstName).WithLastName(person.LastName).WithNationalInsuranceNumber(person.NationalInsuranceNumber!));
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData(fileName, integrationTransactionId);
                s.WithCreatedOn(TimeProvider.UtcNow);
                s.WithStatus(SupportTaskStatus.Open);
            });

        var state = new ResolveTeacherPensionsPotentialDuplicateState
        {
            CompletionUrl = DefaultCompletionUrl,
            MatchedPersons = [new MatchPersonsResultPerson(duplicatePerson1.PersonId, [])],
            PersonId = duplicatePerson1.PersonId
        };
        var journeyInstance = await CreateJourneyInstanceAsync(supportTask.SupportTaskReference, state);
        var request = new FormSubmission($"/support-tasks/teacher-pensions/{supportTask.SupportTaskReference}/resolve/merge?{journeyInstance.GetUniqueIdQueryParameter()}")
        {
            { "Evidence.UploadEvidence", "" }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, "Evidence.UploadEvidence", "Select yes if you want to upload evidence");
    }

    [Fact]
    public async Task Post_WithoutSelectingAnyRadioButtons_ReturnsErrors()
    {
        // Arrange
        var fileName = "test.txt";
        long integrationTransactionId = 1;
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber().WithGender(Gender.Male));
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber().WithGender(Gender.Female));
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData(fileName, integrationTransactionId);
                s.WithCreatedOn(TimeProvider.UtcNow);
                s.WithStatus(SupportTaskStatus.Open);
            });

        var state = new ResolveTeacherPensionsPotentialDuplicateState
        {
            CompletionUrl = DefaultCompletionUrl,
            MatchedPersons = [new MatchPersonsResultPerson(duplicatePerson1.PersonId, [])],
            PersonId = duplicatePerson1.PersonId
        };
        var journeyInstance = await CreateJourneyInstanceAsync(supportTask.SupportTaskReference, state);
        var request = new HttpRequestMessage(HttpMethod.Post, $"/support-tasks/teacher-pensions/{supportTask.SupportTaskReference}/resolve/merge?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, "FirstNameSource", "Select a First name");
        Assert.FieldHasError(doc, "LastNameSource", "Select a Last name");
        Assert.FieldHasError(doc, "DateOfBirthSource", "Select a date of birth");
        Assert.FieldHasError(doc, "NationalInsuranceNumberSource", "Select a National Insurance number");
        Assert.FieldHasError(doc, "GenderSource", "Select a gender");
    }

    [Fact]
    public async Task Post_ValidRequest_UpdatesStateAndRedirectsToCheckAnswers()
    {
        // Arrange
        var mergeComments = "this is being merged because it's incorrect";
        var fileName = "test.txt";
        long integrationTransactionId = 1;
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber().WithGender(Gender.Male));
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber().WithGender(Gender.Female));
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData(fileName, integrationTransactionId);
                s.WithCreatedOn(TimeProvider.UtcNow);
                s.WithStatus(SupportTaskStatus.Open);
            });

        var state = new ResolveTeacherPensionsPotentialDuplicateState
        {
            CompletionUrl = DefaultCompletionUrl,
            MatchedPersons = [new MatchPersonsResultPerson(duplicatePerson1.PersonId, [])],
            PersonId = duplicatePerson1.PersonId
        };
        var journeyInstance = await CreateJourneyInstanceAsync(supportTask.SupportTaskReference, state);
        var request = new FormSubmission($"/support-tasks/teacher-pensions/{supportTask.SupportTaskReference}/resolve/merge?{journeyInstance.GetUniqueIdQueryParameter()}")
        {
            { "DateOfBirthSource", PersonAttributeSource.ExistingRecord },
            { "NationalInsuranceNumberSource", PersonAttributeSource.ExistingRecord },
            { "GenderSource", PersonAttributeSource.ExistingRecord },
            { "FirstNameSource", PersonAttributeSource.ExistingRecord },
            { "LastNameSource", PersonAttributeSource.ExistingRecord },
            { "Evidence.UploadEvidence", false },
            { "MergeComments", mergeComments }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        Assert.StartsWith($"/support-tasks/teacher-pensions/{supportTask.SupportTaskReference}/resolve/check-answers", response.Headers.Location?.OriginalString);

        var journeyState = GetJourneyInstanceState(journeyInstance);
        Assert.Equal(PersonAttributeSource.ExistingRecord, journeyState!.FirstNameSource);
        Assert.Equal(PersonAttributeSource.ExistingRecord, journeyState!.LastNameSource);
        Assert.Equal(PersonAttributeSource.ExistingRecord, journeyState!.DateOfBirthSource);
        Assert.Equal(PersonAttributeSource.ExistingRecord, journeyState!.NationalInsuranceNumberSource);
        Assert.Equal(PersonAttributeSource.ExistingRecord, journeyState!.GenderSource);
        Assert.Equal(mergeComments, journeyState!.MergeComments);
        Assert.Equal(false, journeyState!.Evidence.UploadEvidence);
    }

    [Fact]
    public async Task Post_ValidRequestWithEvidenceAttachment_UpdatesStateAndRedirectsToCheckAnswers()
    {
        // Arrange
        var mergeComments = "this is being merged because it's incorrect";
        var fileName = "test.txt";
        var evidenceFile = "evidence.png";
        long integrationTransactionId = 1;
        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber().WithGender(Gender.Male));
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber().WithGender(Gender.Female));
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData(fileName, integrationTransactionId);
                s.WithCreatedOn(TimeProvider.UtcNow);
                s.WithStatus(SupportTaskStatus.Open);
            });

        var state = new ResolveTeacherPensionsPotentialDuplicateState
        {
            CompletionUrl = DefaultCompletionUrl,
            MatchedPersons = [new MatchPersonsResultPerson(duplicatePerson1.PersonId, [])],
            PersonId = duplicatePerson1.PersonId
        };
        var journeyInstance = await CreateJourneyInstanceAsync(supportTask.SupportTaskReference, state);
        var request = CreatePostRequest(
            $"/support-tasks/teacher-pensions/{supportTask.SupportTaskReference}/resolve/merge?{journeyInstance.GetUniqueIdQueryParameter()}",
            uploadEvidence: true,
            dateOfBirthSource: PersonAttributeSource.TrnRequest,
            NationalInsuranceNumberSource: PersonAttributeSource.TrnRequest,
            FirstNameSource: PersonAttributeSource.TrnRequest,
            LastNameSource: PersonAttributeSource.ExistingRecord,
            GenderSource: PersonAttributeSource.TrnRequest,
            MergeComments: mergeComments,
            evidenceFile: (CreateEvidenceFileBinaryContent(), evidenceFile));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        Assert.StartsWith($"/support-tasks/teacher-pensions/{supportTask.SupportTaskReference}/resolve/check-answers", response.Headers.Location?.OriginalString);

        var journeyState = GetJourneyInstanceState(journeyInstance);
        Assert.Equal(PersonAttributeSource.TrnRequest, journeyState!.FirstNameSource);
        Assert.Equal(PersonAttributeSource.ExistingRecord, journeyState!.LastNameSource);
        Assert.Equal(PersonAttributeSource.TrnRequest, journeyState!.DateOfBirthSource);
        Assert.Equal(PersonAttributeSource.TrnRequest, journeyState!.NationalInsuranceNumberSource);
        Assert.Equal(PersonAttributeSource.TrnRequest, journeyState!.GenderSource);
        Assert.Equal(mergeComments, journeyState!.MergeComments);
        Assert.Equal(true, journeyState!.Evidence.UploadEvidence);
        Assert.Equal(evidenceFile, journeyState!.Evidence.UploadedEvidenceFile!.FileName);
    }

    private static HttpRequestMessage CreatePostRequest(
            string url,
            bool? uploadEvidence = null,
            PersonAttributeSource? dateOfBirthSource = null,
            PersonAttributeSource? NationalInsuranceNumberSource = null,
            PersonAttributeSource? FirstNameSource = null,
            PersonAttributeSource? LastNameSource = null,
            PersonAttributeSource? GenderSource = null,
            string? MergeComments = null,
            (HttpContent Content, string FileName)? evidenceFile = null)
    {
        var submission = new FormSubmission(url)
        {
            { "dateOfBirthSource", dateOfBirthSource },
            { "NationalInsuranceNumberSource", NationalInsuranceNumberSource },
            { "FirstNameSource", FirstNameSource },
            { "LastNameSource", LastNameSource },
            { "GenderSource", GenderSource },
            { "MergeComments", MergeComments },
            { "Evidence.UploadEvidence", uploadEvidence }
        };

        if (evidenceFile is { } file)
        {
            submission.AddFile("Evidence.EvidenceFile", file.Content, file.FileName);
        }

        return submission.ToRequest();
    }

    private async Task<ResolveTeacherPensionsPotentialDuplicateJourneyCoordinator> CreateJourneyInstance(SupportTask supportTask, Guid? personId)
    {
        var state = await CreateStateAsync(supportTask);
        state.PersonId = personId;

        return await CreateJourneyInstanceAsync(supportTask.SupportTaskReference, state);
    }


}
