using AngleSharp.Html.Dom;
using TeachingRecordSystem.Core.Services.Persons;
using TeachingRecordSystem.SupportUi.Pages.Persons.AddPerson;
using TeachingRecordSystem.SupportUi.Pages.Persons.PersonDetail.SetStatus;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.AddPerson;

public class PersonalDetailsTests(HostFixture hostFixture) : AddPersonTestBase(hostFixture)
{
    [Fact]
    public async Task Get_ContinueAndCancelButtons_ExistOnPage()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var form = doc.FindElementByTestId("submit-form") as IHtmlFormElement;
        Assert.NotNull(form);
        var buttons = form.GetElementsByTagName("button").OfType<IHtmlButtonElement>();
        Assert.Collection(buttons,
            b => Assert.Equal("Continue", b.TrimmedText()),
            b => Assert.Equal("Cancel", b.TrimmedText()));
    }

    [Fact]
    public async Task Get_PopulatesFieldsFromJourneyState()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
                FirstName = "Alfred",
                MiddleName = "The",
                LastName = "Great",
                DateOfBirth = DateOnly.Parse("1 Feb 1980"),
                EmailAddress = AddPersonFieldState<EmailAddress>.FromRawValue("test@test.com"),
                NationalInsuranceNumber = AddPersonFieldState<NationalInsuranceNumber>.FromRawValue("AB 12 34 56 C"),
                Gender = Gender.Female
            });

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var firstName = doc.GetFieldByName<TextInput>("FirstName");
        var middleName = doc.GetFieldByName<TextInput>("MiddleName");
        var lastName = doc.GetFieldByName<TextInput>("LastName");
        var dateOfBirth = doc.GetFieldByName<DateInput>("DateOfBirth");
        var emailAddress = doc.GetFieldByName<TextInput>("EmailAddress");
        var nationalInsuranceNumber = doc.GetFieldByName<TextInput>("NationalInsuranceNumber");
        var genderSelection = doc.GetFieldByName<Radios>("Gender").CheckedItem!;

        Assert.Equal("Alfred", firstName.Value.Trim());
        Assert.Equal("The", middleName.Value.Trim());
        Assert.Equal("Great", lastName.Value.Trim());
        Assert.Equal(new DateOnly(1980, 2, 1), dateOfBirth.Value);
        Assert.Equal("test@test.com", emailAddress.Value.Trim());
        Assert.Equal("AB 12 34 56 C", nationalInsuranceNumber.Value.Trim());
        Assert.Equal("Female", genderSelection.Value.Trim());
    }

    [Fact]
    public async Task Get_GenderOptionsAsExpected()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var request = new HttpRequestMessage(HttpMethod.Get, GetRequestPath(journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var genderOptions = doc.GetFieldByName<Radios>("Gender").Items.Select(i => i.Label);

        Assert.Equal(genderOptions, ["Male", "Female", "Other", "Not provided"]);
    }

    [Fact]
    public async Task Post_FirstNameMissing_ShowsPageError()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName(null)
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, nameof(PersonalDetailsModel.FirstName), "Enter the person\u2019s first name");
    }

    [Fact]
    public async Task Post_FirstNameWhiteSpace_ShowsPageError()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("   ")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, nameof(PersonalDetailsModel.FirstName), "Enter the person\u2019s first name");
    }

    [Fact]
    public async Task Post_FirstNameMoreThan100Characters_ShowsPageError()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName(string.Join("", Enumerable.Repeat('x', 101)))
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, nameof(PersonalDetailsModel.FirstName), "Person\u2019s first name must be 100 characters or less");
    }

    [Fact]
    public async Task Post_MiddleNameMoreThan100Characters_ShowsPageError()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName(string.Join("", Enumerable.Repeat('x', 101)))
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, nameof(PersonalDetailsModel.MiddleName), "Person\u2019s middle name must be 100 characters or less");
    }

    [Fact]
    public async Task Post_LastNameMissing_ShowsPageError()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName(null)
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, nameof(PersonalDetailsModel.LastName), "Enter the person\u2019s last name");
    }

    [Fact]
    public async Task Post_LastNameWhiteSpace_ShowsPageError()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("    ")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, nameof(PersonalDetailsModel.LastName), "Enter the person\u2019s last name");
    }

    [Fact]
    public async Task Post_LastNameMoreThan100Characters_ShowsPageError()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName(string.Join("", Enumerable.Repeat('x', 101)))
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, nameof(PersonalDetailsModel.LastName), "Person\u2019s last name must be 100 characters or less");
    }

    [Fact]
    public async Task Post_DateOfBirthMissing_ShowsPageError()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(null)
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, nameof(PersonalDetailsModel.DateOfBirth), "Enter the person\u2019s date of birth");
    }

    [Fact]
    public async Task Post_DateOfBirthInTheFuture_ShowsPageError()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 2030"))
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, nameof(PersonalDetailsModel.DateOfBirth), "Person\u2019s date of birth must be in the past");
    }

    [Fact]
    public async Task Post_EmailAddressMoreThan100Characters_ShowsPageError()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithEmailAddress($"test@{string.Join(".", Enumerable.Repeat("test", 20))}.com")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, nameof(PersonalDetailsModel.EmailAddress), "Person\u2019s email address must be 100 characters or less");
    }

    [Theory]
    [InlineData("test", false)]
    [InlineData("test.test.test", false)]
    [InlineData("test@test", false)]
    [InlineData("test@test.%test", false)]
    [InlineData("test@test..test", false)]
    [InlineData("test@test.t", false)]
    [InlineData("test@\"test\".test", false)]
    [InlineData("test.test.test.test@test.test.test.test", true)]
    [InlineData(".!#$%&'*+/=?^_`{|}~-@test.test", true)]
    // Ignore surrounding whitespace
    [InlineData("    test@test.test    ", true)]
    public async Task Post_ValidatesEmailAddress_ShowsPageErrorIfInvalid(string emailAddress, bool shouldBeValid)
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithEmailAddress(emailAddress)
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        if (shouldBeValid)
        {
            Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        }
        else
        {
            var doc = await Assert.HtmlResponseAsync(response, 400);
            Assert.FieldHasError(doc, nameof(PersonalDetailsModel.EmailAddress), "Enter a valid email address");
        }
    }

    [Theory]
    // https://www.gov.uk/hmrc-internal-manuals/national-insurance-manual/nim39110
    // A NINO is made up of 2 letters, 6 numbers and a final letter, which is always A, B, C, or D.
    [InlineData("test", false)]
    [InlineData("A 12 34 56 A", false)]
    [InlineData("AB 12 34 56 AB", false)]
    [InlineData("AB 12 34 5 A", false)]
    [InlineData("AB 12 34 56 7 A", false)]
    [InlineData("AB CD 34 56 A", false)]
    [InlineData("AB 12 34 56 A", true)]
    [InlineData("AB 12 34 56 B", true)]
    [InlineData("AB 12 34 56 C", true)]
    [InlineData("AB 12 34 56 D", true)]
    [InlineData("AB 12 34 56 E", false)]
    [InlineData("AB 12 34 56 X", false)]
    // 2025-07-03: F|M|U are allowed as postfixes to accomodate legacy data
    [InlineData("AB 12 34 56 F", true)]
    [InlineData("AB 12 34 56 M", true)]
    [InlineData("AB 12 34 56 U", true)]
    // The characters D, F, I, (Q), U, and V are not used as either the first or second letter of a NINO prefix.
    // 2025-07-03: Q is allowed as a prefix to accomodate legacy data
    [InlineData("DA 12 34 56 A", false)]
    [InlineData("FA 12 34 56 A", false)]
    [InlineData("IA 12 34 56 A", false)]
    [InlineData("QA 12 34 56 A", true)]
    [InlineData("UA 12 34 56 A", false)]
    [InlineData("VA 12 34 56 A", false)]
    [InlineData("AD 12 34 56 A", false)]
    [InlineData("AF 12 34 56 A", false)]
    [InlineData("AI 12 34 56 A", false)]
    [InlineData("AQ 12 34 56 A", true)]
    [InlineData("AU 12 34 56 A", false)]
    [InlineData("AV 12 34 56 A", false)]
    // The letter O is not used as the second letter of a prefix.
    [InlineData("AO 12 34 56 A", false)]
    // Prefixes BG, GB, KN, NK, NT, TN and ZZ are not to be used
    [InlineData("BG 12 34 56 A", false)]
    [InlineData("GB 12 34 56 A", false)]
    [InlineData("KN 12 34 56 A", false)]
    [InlineData("NK 12 34 56 A", false)]
    [InlineData("NT 12 34 56 A", false)]
    [InlineData("TN 12 34 56 A", false)]
    [InlineData("ZZ 12 34 56 A", false)]
    // Ignore whitespace
    [InlineData("  AB   12   34  56    D    ", true)]
    [InlineData("AB123456D", true)]
    public async Task Post_ValidatesNationalInsuranceNumber_ShowsPageErrorIfInvalid(string niNumber, bool shouldBeValid)
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithNationalInsuranceNumber(niNumber)
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        if (shouldBeValid)
        {
            Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        }
        else
        {
            var doc = await Assert.HtmlResponseAsync(response, 400);
            Assert.FieldHasError(doc, nameof(PersonalDetailsModel.NationalInsuranceNumber), "Enter a National Insurance number that is 2 letters, 6 numbers, then A, B, C or D, like QQ 12 34 56 C");
        }
    }

    [Theory]
    // https://www.gov.uk/hmrc-internal-manuals/national-insurance-manual/nim39110
    // It is sometimes necessary to use a Temporary Reference Number (TRN) for Individuals. The format of a TRN is 11 a1 11 11
    [InlineData("test", false)]
    [InlineData("1 A2 34 56", false)]
    [InlineData("12 BC 34 56", false)]
    [InlineData("12 D3 45 67", true)]
    // Ignore whitespace
    [InlineData("  98   Z 7  6  543    ", true)]
    [InlineData("45X67890", true)]
    public async Task Post_ValidatesNationalInsuranceNumber_AllowesTemporaryNino_ShowsPageErrorIfInvalid(string niNumber, bool shouldBeValid)
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithNationalInsuranceNumber(niNumber)
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        if (shouldBeValid)
        {
            Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        }
        else
        {
            var doc = await Assert.HtmlResponseAsync(response, 400);
            Assert.FieldHasError(doc, nameof(PersonalDetailsModel.NationalInsuranceNumber), "Enter a National Insurance number that is 2 letters, 6 numbers, then A, B, C or D, like QQ 12 34 56 C");
        }
    }

    [Fact]
    public async Task Post_GenderNotAvailable_ReturnsBadRequest()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithGender(Gender.NotAvailable)
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, (int)response.StatusCode);
    }

    [Fact]
    public async Task Post_GenderNotProvided_Succeeds()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithGender(null)
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);

        Assert.Null(journeyInstance.State.Gender);
    }

    [Fact]
    public async Task Post_PersistsDetails()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
            });

        var postRequest = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Jimmy")
            .WithMiddleName("A")
            .WithLastName("Person")
            .WithDateOfBirth(DateOnly.Parse("2 Mar 1981"))
            .WithEmailAddress("new@email.com")
            .WithNationalInsuranceNumber("AB 65 43 21 D")
            .WithGender(Gender.Other)
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(postRequest);

        // Assert
        Assert.Equal("Jimmy", journeyInstance.State.FirstName);
        Assert.Equal("A", journeyInstance.State.MiddleName);
        Assert.Equal("Person", journeyInstance.State.LastName);
        Assert.Equal(DateOnly.Parse("2 Mar 1981"), journeyInstance.State.DateOfBirth);
        Assert.Equal("new@email.com", journeyInstance.State.EmailAddress.Parsed?.ToString());
        Assert.Equal("AB654321D", journeyInstance.State.NationalInsuranceNumber.Parsed?.ToString());
        Assert.Equal(Gender.Other, journeyInstance.State.Gender);
    }

    private string GetRequestPath() =>
        $"/persons/add/personal-details";

    private string GetRequestPath(AddPersonJourneyCoordinator journeyInstance) =>
        $"/persons/add/personal-details?{journeyInstance.GetUniqueIdQueryParameter()}";

    [Theory]
    [InlineData(UserRoles.Viewer)]
    [InlineData(null)]
    public async Task Post_UserDoesNotHavePermission_ReturnsForbidden(string? role)
    {
        // Arrange
        SetCurrentUser(await TestData.CreateUserAsync(role: role));

        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
                FirstName = "Alfred",
                MiddleName = "The",
                LastName = "Great",
                DateOfBirth = DateOnly.Parse("1 Feb 1980"),
                EmailAddress = AddPersonFieldState<EmailAddress>.FromRawValue("some@email-address.com"),
                NationalInsuranceNumber = AddPersonFieldState<NationalInsuranceNumber>.FromRawValue("AB123456D"),
                Reason = PersonCreateReason.MandatoryQualification,
                Evidence = new()
                {
                    UploadEvidence = false
                }
            });

        var request = new HttpRequestMessage(HttpMethod.Post, GetRequestPath(journeyInstance));

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status403Forbidden, (int)response.StatusCode);
    }


    [Fact]
    public async Task Post_ValidRequest_RedirectsToReasonPage()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
                FirstName = "Alfred",
                MiddleName = "The",
                LastName = "Great",
                DateOfBirth = DateOnly.Parse("1 Feb 1980"),
                EmailAddress = AddPersonFieldState<EmailAddress>.FromRawValue("some@email-address.com"),
                NationalInsuranceNumber = AddPersonFieldState<NationalInsuranceNumber>.FromRawValue("AB123456D"),
                Reason = PersonCreateReason.MandatoryQualification,
                Evidence = new()
                {
                    UploadEvidence = false
                }
            });

        var request = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithEmailAddress("some@email-address.com")
            .WithNationalInsuranceNumber("AB123456D")
            .WithReason(PersonCreateReason.MandatoryQualification)
            .WithUploadEvidence(false)
            .WithAdditionalInformation(ProvideMoreInformationOption.Yes, "Some more information")
            .ToFormSubmission(GetRequestPath(journeyInstance)).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/persons/add/reason?{journeyInstance.GetUniqueIdQueryParameter()}");
    }


    [Fact]
    public async Task Post_Cancel_DeletesJourneyAndRedirectsToAddPersonIndexPage()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
                FirstName = "Alfred",
                MiddleName = "The",
                LastName = "Great",
                DateOfBirth = DateOnly.Parse("1 Feb 1980"),
                EmailAddress = AddPersonFieldState<EmailAddress>.FromRawValue("some@email-address.com"),
                NationalInsuranceNumber = AddPersonFieldState<NationalInsuranceNumber>.FromRawValue("AB123456D"),
                Reason = PersonCreateReason.MandatoryQualification,
                Evidence = new()
                {
                    UploadEvidence = false
                }
            });

        var pageUrl = GetRequestPath(journeyInstance);
        var request = new HttpRequestMessage(HttpMethod.Get, pageUrl);

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var cancelButton = doc.FindElementByTestId("cancel-button") as IHtmlButtonElement;
        Assert.NotNull(cancelButton);
        Assert.Equal("Cancel", cancelButton.Name);

        // Act
        var cancelRequest = new FormSubmission(pageUrl).Add("Cancel", bool.TrueString).ToRequest();
        var cancelResponse = await HttpClient.SendAsync(cancelRequest);

        // Assert
        Assert.RedirectsTo(cancelResponse, "/persons/add");

        Assert.Null(GetJourneyInstanceState(journeyInstance));
    }

    [Fact]
    public async Task Post_Cancel_EvidenceFilePreviouslyUploaded_DeletesPreviouslyUploadedFile()
    {
        // Arrange
        var evidenceFileId = Guid.NewGuid();

        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
                FirstName = "Alfred",
                MiddleName = "The",
                LastName = "Great",
                DateOfBirth = DateOnly.Parse("1 Feb 1980"),
                Reason = PersonCreateReason.MandatoryQualification,
                Evidence = new()
                {
                    UploadEvidence = true,
                    UploadedEvidenceFile = new()
                    {
                        FileId = evidenceFileId,
                        FileName = "evidence.jpg",
                        FileSizeDescription = "1.2 KB"
                    }
                }
            });

        var pageUrl = GetRequestPath(journeyInstance);
        var request = new HttpRequestMessage(HttpMethod.Get, pageUrl);

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status200OK, (int)response.StatusCode);

        // Act
        var cancelRequest = new FormSubmission(pageUrl).Add("Cancel", bool.TrueString).ToRequest();
        var cancelResponse = await HttpClient.SendAsync(cancelRequest);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)cancelResponse.StatusCode);
        Assert.FileWasDeleted(FileServiceMock, evidenceFileId);
    }


    [Fact]
    public async Task Get_WithReturnUrlToCheckAnswersPage_BacklinkLinksToCheckAnswersPage()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
                FirstName = "Alfred",
                MiddleName = "The",
                LastName = "Great",
                DateOfBirth = DateOnly.Parse("1 Feb 1980"),
                EmailAddress = AddPersonFieldState<EmailAddress>.FromRawValue("some@email-address.com"),
                NationalInsuranceNumber = AddPersonFieldState<NationalInsuranceNumber>.FromRawValue("AB123456D"),
                Reason = PersonCreateReason.MandatoryQualification,
                Evidence = new()
                {
                    UploadEvidence = false
                }
            });

        var checkAnswersUrl = $"/persons/add/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}";
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/persons/add/personal-details?returnUrl={Uri.EscapeDataString(checkAnswersUrl)}&{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var document = await Assert.HtmlResponseAsync(response);
        var backlink = document.FindElementByTestId("back-link") as IHtmlAnchorElement;
        Assert.NotNull(backlink);
        Assert.Contains("/persons/add/check-answers", backlink.Href);
    }

    [Fact]
    public async Task Post_WithReturnUrlToCheckAnswersPage_RedirectsToCheckAnswersPage()
    {
        // Arrange
        var journeyInstance = await CreateJourneyInstanceAsync(
            new AddPersonState
            {
                FirstName = "Alfred",
                MiddleName = "The",
                LastName = "Great",
                DateOfBirth = DateOnly.Parse("1 Feb 1980"),
                EmailAddress = AddPersonFieldState<EmailAddress>.FromRawValue("some@email-address.com"),
                NationalInsuranceNumber = AddPersonFieldState<NationalInsuranceNumber>.FromRawValue("AB123456D"),
                Reason = PersonCreateReason.MandatoryQualification,
                Evidence = new()
                {
                    UploadEvidence = false
                }
            });

        var checkAnswersUrl = $"/persons/add/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}";
        var request = new AddPersonPostRequestSubmissionBuilder()
            .WithFirstName("Alfred")
            .WithMiddleName("The")
            .WithLastName("Great")
            .WithDateOfBirth(DateOnly.Parse("1 Feb 1980"))
            .WithEmailAddress("some@email-address.com")
            .WithNationalInsuranceNumber("AB123456D")
            .WithReason(PersonCreateReason.MandatoryQualification)
            .WithUploadEvidence(false)
            .WithAdditionalInformation(ProvideMoreInformationOption.Yes, "Some more information")
            .ToFormSubmission($"/persons/add/personal-details?returnUrl={Uri.EscapeDataString(checkAnswersUrl)}&{journeyInstance.GetUniqueIdQueryParameter()}").ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, checkAnswersUrl);
    }
}
