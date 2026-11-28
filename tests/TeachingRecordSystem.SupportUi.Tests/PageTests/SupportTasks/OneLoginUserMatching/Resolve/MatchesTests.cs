using AngleSharp.Dom;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.Core.Models.SupportTasks;
using TeachingRecordSystem.Core.Services.OneLogin;
using TeachingRecordSystem.SupportUi.Pages.SupportTasks.OneLoginUserMatching.Resolve;
using CoreNationalInsuranceNumber = TeachingRecordSystem.Core.NationalInsuranceNumber;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.SupportTasks.OneLoginUserMatching.Resolve;

public class MatchesTests(HostFixture hostFixture) : ResolveOneLoginUserMatchingTestBase(hostFixture)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Get_ValidRequest_ShowsRequestDetails(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var matchedPerson = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithVerifiedNames([matchedPerson.FirstName, matchedPerson.LastName])
                    .WithVerifiedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!)) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithStatedFirstName(matchedPerson.FirstName)
                    .WithStatedLastName(matchedPerson.LastName)
                .WithStatedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                .WithStatedTrn(matchedPerson.Trn!));
        var supportTaskData = supportTask.GetData<IOneLoginUserMatchingData>();
        var firstVerifiedOrStatedName = supportTaskData.VerifiedOrStatedNames!.First();

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson.PersonId,
                matchedPerson.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.FirstName, matchedPerson.FirstName),
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson.DateOfBirth!.Value.ToString("yyyy-MM-dd")),
                    KeyValuePair.Create(PersonMatchedAttribute.Trn, matchedPerson.Trn)
                ]));

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var requestDetails = doc.GetElementByTestId("request");
        Assert.SummaryListHasRow(requestDetails, "Name", $"{firstVerifiedOrStatedName.First()} {firstVerifiedOrStatedName.Last()}");
        Assert.SummaryListHasRow(requestDetails, "Date of birth", supportTaskData.VerifiedOrStatedDatesOfBirth!.First().ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(requestDetails, "Email address", oneLoginUser.EmailAddress);
        Assert.SummaryListHasRow(requestDetails, "National Insurance number", CoreNationalInsuranceNumber.Normalize(supportTaskData.StatedNationalInsuranceNumber));
        Assert.SummaryListHasRow(requestDetails, "TRN", TrnHelper.NormalizeTrn(supportTaskData.StatedTrn));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Get_ValidRequestWithQtsDetails_ShowsRequestQtsDetails(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var matchedPerson = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var trainingProvider = (await ReferenceDataCache.GetTrainingProvidersAsync()).SingleRandom();
        var subject = (await ReferenceDataCache.GetTrainingSubjectsAsync()).SingleRandom();
        var yearQtsReceived = TimeProvider.UtcNow.Year.ToString();
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithVerifiedNames([matchedPerson.FirstName, matchedPerson.LastName])
                    .WithVerifiedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!)
                    .WithYearQtsReceived(yearQtsReceived)
                    .WithTrainingProviderId(trainingProvider.TrainingProviderId)
                    .WithSubjectId(subject.TrainingSubjectId)) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithStatedFirstName(matchedPerson.FirstName)
                    .WithStatedLastName(matchedPerson.LastName)
                    .WithStatedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!)
                    .WithYearQtsReceived(yearQtsReceived)
                    .WithTrainingProviderId(trainingProvider.TrainingProviderId)
                    .WithSubjectId(subject.TrainingSubjectId));

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson.PersonId,
                matchedPerson.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.FirstName, matchedPerson.FirstName),
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson.DateOfBirth!.Value.ToString("yyyy-MM-dd")),
                    KeyValuePair.Create(PersonMatchedAttribute.Trn, matchedPerson.Trn)
                ]));

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var requestDetails = doc.GetElementByTestId("request");
        Assert.SummaryListHasRow(requestDetails, "Year received", yearQtsReceived);
        Assert.SummaryListHasRow(requestDetails, "Provider", trainingProvider.Name);
        Assert.SummaryListHasRow(requestDetails, "Subject", subject.Name);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Get_MatchingQtsDetails_DoesNotHighlightProviderOrSubject(bool multipleSubjects)
    {
        // Arrange
        var provider = (await ReferenceDataCache.GetTrainingProvidersAsync()).SingleRandom();
        var subjects = (await ReferenceDataCache.GetTrainingSubjectsAsync()).Take(2).ToArray();
        var route = (await ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .First(r => r.ProfessionalStatusType == ProfessionalStatusType.QualifiedTeacherStatus &&
                r.RouteToProfessionalStatusTypeId != RouteToProfessionalStatusType.QtlsAndSetMembershipId);
        var matchedPerson = await TestData.CreatePersonAsync(p => p
            .WithRouteToProfessionalStatus(r => r
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(RouteToProfessionalStatusStatus.Holds)
                .WithHoldsFrom(new DateOnly(2024, 1, 1))
                .WithTrainingProviderId(provider.TrainingProviderId)
                .WithTrainingSubjectIds(multipleSubjects ? subjects.Select(s => s.TrainingSubjectId).ToArray() : [subjects[0].TrainingSubjectId])));
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
            oneLoginUser.Subject, t => t
                .WithTrainingProviderId(null)
                .WithTrainingProviderName(provider.Name.ToLowerInvariant())
                .WithSubjectId(null)
                .WithSubjectName(subjects[0].Name.ToLowerInvariant()));
        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(matchedPerson.PersonId, matchedPerson.Trn, []));
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var matchDetails = doc.GetElementsByTestId("match").Single();
        AssertMatchRowNotHighlighted(matchDetails, "Provider");
        var subjectValue = matchDetails.FindSummaryListValueElementByKey("Subject");
        Assert.NotNull(subjectValue);
        var firstSubject = multipleSubjects ? subjectValue.QuerySelector("li") : subjectValue;
        Assert.NotNull(firstSubject);
        Assert.Empty(firstSubject.GetElementsByClassName("hods-highlight"));
        if (multipleSubjects)
        {
            Assert.Single(subjectValue.GetElementsByClassName("hods-highlight"));
        }
        else
        {
            AssertMatchRowNotHighlighted(matchDetails, "Subject");
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Get_ValidRequest_WithNonNormalizedTrnAndNino_ShowsNormalizedValues(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var matchedPerson = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: isRecordMatchingOnlySupportTask);
        var nonNormalizedTrn = "01/23456";
        var normalizedTrn = "0123456";
        var nonNormalizedNino = "ab 12 34 56 c";
        var normalizedNino = "AB123456C";
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithVerifiedNames([matchedPerson.FirstName, matchedPerson.LastName])
                    .WithVerifiedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(nonNormalizedTrn)
                    .WithStatedNationalInsuranceNumber(nonNormalizedNino)) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithStatedFirstName(matchedPerson.FirstName)
                    .WithStatedLastName(matchedPerson.LastName)
                    .WithStatedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(nonNormalizedTrn)
                    .WithStatedNationalInsuranceNumber(nonNormalizedNino));

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson.PersonId,
                matchedPerson.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.FirstName, matchedPerson.FirstName),
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson.DateOfBirth!.Value.ToString("yyyy-MM-dd"))
                ]));

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var requestDetails = doc.GetElementByTestId("request");
        Assert.SummaryListHasRow(requestDetails, "National Insurance number", normalizedNino);
        Assert.SummaryListHasRow(requestDetails, "TRN", normalizedTrn);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Get_MatchedRecords_HighlightsNotMatchedFields(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(oneLoginUser.Subject) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(oneLoginUser.Subject);

        var supportTaskData = supportTask.GetData<IOneLoginUserMatchingData>();
        var firstVerifiedOrStatedName = supportTaskData.VerifiedOrStatedNames!.First();
        var firstVerifiedOrStatedDateOfBirth = supportTaskData.VerifiedOrStatedDatesOfBirth!.First();

        // Person who matches on NINO
        var matchedPerson1 = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber(supportTaskData.StatedNationalInsuranceNumber!));

        // Person who matches on first name, last name & DOB
        var matchedPerson2 = await TestData.CreatePersonAsync(p => p
            .WithFirstName(firstVerifiedOrStatedName.First())
            .WithLastName(firstVerifiedOrStatedName.Last())
            .WithDateOfBirth(firstVerifiedOrStatedDateOfBirth));

        // Person who matches on previous surname & DOB
        var matchedPerson3 = await TestData.CreatePersonAsync(p => p
            .WithFirstName(firstVerifiedOrStatedName.First())
            .WithLastName(TestData.GenerateChangedLastName(firstVerifiedOrStatedName.Last()))
            .WithPreviousNames((TestData.GenerateChangedFirstName(firstVerifiedOrStatedName.First()), TestData.GenerateMiddleName(), firstVerifiedOrStatedName.Last(), TimeProvider.UtcNow))
            .WithDateOfBirth(firstVerifiedOrStatedDateOfBirth));

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson1.PersonId,
                matchedPerson1.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.NationalInsuranceNumber, matchedPerson1.NationalInsuranceNumber!)
                ]),
            new MatchPersonResult(
                matchedPerson2.PersonId,
                matchedPerson2.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.FirstName, matchedPerson2.FirstName),
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson2.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson2.DateOfBirth!.Value.ToString("yyyy-MM-dd"))
                ]),
            new MatchPersonResult(
                matchedPerson3.PersonId,
                matchedPerson3.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.FirstName, matchedPerson3.FirstName),
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson3.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson3.DateOfBirth!.Value.ToString("yyyy-MM-dd"))
                ]));

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        // match on National Insurance number appears first
        var matchDetails = doc.GetElementsByTestId("match")[0];
        Assert.NotNull(matchDetails);
        Assert.SummaryListHasRow(matchDetails, "Name", $"{matchedPerson1.FirstName} {matchedPerson1.MiddleName} {matchedPerson1.LastName}");
        Assert.SummaryListHasRow(matchDetails, "National Insurance number", matchedPerson1.NationalInsuranceNumber);
        Assert.SummaryListHasRow(matchDetails, "Date of birth", matchedPerson1.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        AssertMatchRowIsHighlighted(matchDetails, "Name");
        AssertMatchRowIsHighlighted(matchDetails, "Date of birth");

        // match on first name, surname and DOB appears second
        matchDetails = doc.GetElementsByTestId("match")[1];
        Assert.NotNull(matchDetails);
        Assert.SummaryListHasRow(matchDetails, "Name", $"{matchedPerson2.FirstName} {matchedPerson2.MiddleName} {matchedPerson2.LastName}");
        Assert.SummaryListHasRow(matchDetails, "National Insurance number", WebConstants.EmptyFallbackContent);
        AssertMatchRowNotHighlighted(matchDetails, "Name");
        AssertMatchRowIsHighlighted(matchDetails, "National Insurance number");

        // match on previous surname and DOB
        matchDetails = doc.GetElementsByTestId("match")[2];
        Assert.NotNull(matchDetails);
        Assert.SummaryListHasRow(matchDetails, "Name", $"{matchedPerson3.FirstName} {matchedPerson3.MiddleName} {matchedPerson3.LastName}");
        Assert.SummaryListHasRow(matchDetails, "Previous names", $"{matchedPerson3.PreviousNames!.First().FirstName} {matchedPerson3.PreviousNames!.First().MiddleName} {matchedPerson3.PreviousNames!.First().LastName}");
        Assert.SummaryListHasRow(matchDetails, "National Insurance number", WebConstants.EmptyFallbackContent);
        AssertMatchRowNotHighlighted(matchDetails, "Name");
        AssertMatchRowIsHighlighted(matchDetails, "National Insurance number");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Get_MatchedRecords_NullableFieldsEmptyInRecordAndEmptyInRequest_ShowsNotProvidedNotHighlighted(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(oneLoginUser.Subject, b => b.WithStatedNationalInsuranceNumber(null)) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(oneLoginUser.Subject, b => b.WithStatedNationalInsuranceNumber(null));

        var supportTaskData = supportTask.GetData<IOneLoginUserMatchingData>();
        var firstVerifiedOrStatedName = supportTaskData.VerifiedOrStatedNames!.First();
        var firstVerifiedOrStatedDateOfBirth = supportTaskData.VerifiedOrStatedDatesOfBirth!.First();

        // Person who matches on last name and DOB
        var matchedPerson = await TestData.CreatePersonAsync(p => p
            .WithLastName(firstVerifiedOrStatedName.Last())
            .WithDateOfBirth(firstVerifiedOrStatedDateOfBirth));

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson.PersonId,
                matchedPerson.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson.DateOfBirth!.Value.ToString("yyyy-MM-dd"))
                ]));

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var firstMatchDetails = doc.GetElementsByTestId("match")[0];
        Assert.NotNull(firstMatchDetails);
        Assert.SummaryListHasRow(firstMatchDetails, "Name", $"{matchedPerson.FirstName} {matchedPerson.MiddleName} {matchedPerson.LastName}");
        Assert.SummaryListHasRow(firstMatchDetails, "National Insurance number", WebConstants.EmptyFallbackContent);
        AssertMatchRowNotHighlighted(firstMatchDetails, "National Insurance number");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Get_ShowsExpectedMergeOptions(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(oneLoginUser.Subject) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(oneLoginUser.Subject);

        var supportTaskData = supportTask.GetData<IOneLoginUserMatchingData>();
        var firstVerifiedOrStatedName = supportTaskData.VerifiedOrStatedNames!.First();
        var firstVerifiedOrStatedDateOfBirth = supportTaskData.VerifiedOrStatedDatesOfBirth!.First();

        // Person who matches on last name and DOB
        var matchedPerson1 = await TestData.CreatePersonAsync(p => p
            .WithLastName(firstVerifiedOrStatedName.Last())
            .WithDateOfBirth(firstVerifiedOrStatedDateOfBirth));

        // Person who matches on NINO
        var matchedPerson2 = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber(supportTaskData.StatedNationalInsuranceNumber!));

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson1.PersonId,
                matchedPerson1.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.LastName,  matchedPerson1.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson1.DateOfBirth!.Value.ToString("yyyy-MM-dd"))
                ]),
            new MatchPersonResult(
                matchedPerson2.PersonId,
                matchedPerson2.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.NationalInsuranceNumber, matchedPerson2.NationalInsuranceNumber!)
                ]));

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        var radioInputs = doc.QuerySelectorAll("input[type='radio']");
        Assert.Equal(3, radioInputs.Length);
        Assert.Equal($"Connect it to Record A (TRN {matchedPerson1.Trn})", radioInputs[0].NextElementSibling?.TextContent.Trim());
        Assert.Equal($"Connect it to Record B (TRN {matchedPerson2.Trn})", radioInputs[1].NextElementSibling?.TextContent.Trim());
        Assert.Equal("Do not connect it to a record", radioInputs[2].NextElementSibling?.TextContent.Trim());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Post_NoChosenOption_ReturnsError(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var matchedPerson = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithVerifiedNames([matchedPerson.FirstName, matchedPerson.LastName])
                    .WithVerifiedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!)) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithStatedFirstName(matchedPerson.FirstName)
                    .WithStatedLastName(matchedPerson.LastName)
                    .WithStatedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!));

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson.PersonId,
                matchedPerson.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.FirstName, matchedPerson.FirstName),
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson.DateOfBirth!.Value.ToString("yyyy-MM-dd")),
                    KeyValuePair.Create(PersonMatchedAttribute.Trn, matchedPerson.Trn)
                ]));

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, "MatchedPersonId", "Select what you want to do with this GOV.UK One Login");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Post_ValidPersonIdChosen_UpdatesStateAndRedirects(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var matchedPerson = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithVerifiedNames([matchedPerson.FirstName, matchedPerson.LastName])
                    .WithVerifiedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!)) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithStatedFirstName(matchedPerson.FirstName)
                    .WithStatedLastName(matchedPerson.LastName)
                    .WithStatedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!));

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson.PersonId,
                matchedPerson.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.FirstName, matchedPerson.FirstName),
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson.DateOfBirth!.Value.ToString("yyyy-MM-dd")),
                    KeyValuePair.Create(PersonMatchedAttribute.Trn, matchedPerson.Trn)
                ]));

        var request = new FormSubmission($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}") { { "MatchedPersonId", matchedPerson.PersonId } }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-connect?{journeyInstance.GetUniqueIdQueryParameter()}");

        var journeyState = GetJourneyInstanceState(journeyInstance);
        Assert.Equal(matchedPerson.PersonId, journeyState!.MatchedPersonId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Post_DoNotConnectToRecordChosen_UpdatesStateAndRedirects(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var matchedPerson = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithVerifiedNames([matchedPerson.FirstName, matchedPerson.LastName])
                    .WithVerifiedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!)) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithStatedFirstName(matchedPerson.FirstName)
                    .WithStatedLastName(matchedPerson.LastName)
                    .WithStatedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!));

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson.PersonId,
                matchedPerson.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.FirstName, matchedPerson.FirstName),
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson.DateOfBirth!.Value.ToString("yyyy-MM-dd")),
                    KeyValuePair.Create(PersonMatchedAttribute.Trn, matchedPerson.Trn)
                ]));

        var request = new FormSubmission($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}") { { "MatchedPersonId", ResolveOneLoginUserMatchingState.NotMatchedPersonIdSentinel } }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/not-connecting?{journeyInstance.GetUniqueIdQueryParameter()}");

        var journeyState = GetJourneyInstanceState(journeyInstance);
        Assert.Equal(ResolveOneLoginUserMatchingState.NotMatchedPersonIdSentinel, journeyState!.MatchedPersonId);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task Post_SaveAndComeBackLater_PersistsJourneyStateIntoTaskAndRedirectsToCorrectPage(bool isRecordMatchingOnlySupportTask, bool supportTaskDashboardEnabled)
    {
        // Arrange
        FeatureProvider.Features.Clear();
        if (supportTaskDashboardEnabled)
        {
            FeatureProvider.Features.Add("SupportTaskDashboard");
        }

        var matchedPerson = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithVerifiedNames([matchedPerson.FirstName, matchedPerson.LastName])
                    .WithVerifiedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!)) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithStatedFirstName(matchedPerson.FirstName)
                    .WithStatedLastName(matchedPerson.LastName)
                    .WithStatedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!));

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson.PersonId,
                matchedPerson.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.FirstName, matchedPerson.FirstName),
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson.DateOfBirth!.Value.ToString("yyyy-MM-dd")),
                    KeyValuePair.Create(PersonMatchedAttribute.Trn, matchedPerson.Trn)
                ]));

        var chosenPersonId = matchedPerson.PersonId;

        var request = new FormSubmission($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}")
        {
            { "Action", "SaveAndComeBackLater" },
            { "MatchedPersonId", chosenPersonId.ToString() }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);

        if (supportTaskDashboardEnabled)
        {
            Assert.Equal($"/support-tasks/{supportTask.SupportTaskReference}", response.Headers.Location?.OriginalString);
        }
        else if (isRecordMatchingOnlySupportTask)
        {
            Assert.Equal($"/support-tasks/one-login-user-matching/record-matching", response.Headers.Location?.OriginalString);
        }
        else
        {
            Assert.Equal($"/support-tasks/one-login-user-matching/id-verification", response.Headers.Location?.OriginalString);
        }

        await WithDbContextAsync(async dbContext =>
        {
            supportTask = (await dbContext.SupportTasks.FindAsync(supportTask.SupportTaskReference))!;
            Assert.NotNull(supportTask.ResolveJourneySavedState);

            Assert.Equal("Matches", supportTask.ResolveJourneySavedState.PageName);

            Assert.Collection(
                supportTask.ResolveJourneySavedState.ModelStateValues,
                kvp =>
                {
                    Assert.Equal("MatchedPersonId", kvp.Key);
                    Assert.Equal(chosenPersonId.ToString(), kvp.Value);
                });

            var savedState = supportTask.ResolveJourneySavedState.GetState<ResolveOneLoginUserMatchingState>();
            Assert.NotNull(savedState);
            Assert.True(savedState.Verified);
        });

        Assert.Null(GetJourneyInstanceState(journeyInstance));

        Events.AssertProcessesCreated(p => Assert.Equal(
            isRecordMatchingOnlySupportTask ?
                ProcessType.OneLoginUserRecordMatchingSupportTaskSaving :
                ProcessType.OneLoginUserIdVerificationSupportTaskSaving,
            p.ProcessContext.ProcessType));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Post_Cancel_DeletesJourneyAndRedirectsToListPage(bool isRecordMatchingOnlySupportTask)
    {
        // Arrange
        var matchedPerson = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);
        var supportTask = isRecordMatchingOnlySupportTask ?
            await TestData.CreateOneLoginUserRecordMatchingSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithVerifiedNames([matchedPerson.FirstName, matchedPerson.LastName])
                    .WithVerifiedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!)) :
            await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
                oneLoginUser.Subject, t => t
                    .WithStatedFirstName(matchedPerson.FirstName)
                    .WithStatedLastName(matchedPerson.LastName)
                    .WithStatedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                    .WithStatedTrn(matchedPerson.Trn!));

        var journeyInstance = await CreateJourneyInstanceWithMatchedPersonsAsync(
            supportTask,
            state => state.Verified = true,
            new MatchPersonResult(
                matchedPerson.PersonId,
                matchedPerson.Trn,
                [
                    KeyValuePair.Create(PersonMatchedAttribute.FirstName, matchedPerson.FirstName),
                    KeyValuePair.Create(PersonMatchedAttribute.LastName, matchedPerson.LastName),
                    KeyValuePair.Create(PersonMatchedAttribute.DateOfBirth, matchedPerson.DateOfBirth!.Value.ToString("yyyy-MM-dd")),
                    KeyValuePair.Create(PersonMatchedAttribute.Trn, matchedPerson.Trn)
                ]));

        var request = new FormSubmission($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches?{journeyInstance.GetUniqueIdQueryParameter()}") { { "Action", "Cancel" } }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        if (isRecordMatchingOnlySupportTask)
        {
            Assert.Equal($"/support-tasks/one-login-user-matching/record-matching", response.Headers.Location?.OriginalString);
        }
        else
        {
            Assert.Equal($"/support-tasks/one-login-user-matching/id-verification", response.Headers.Location?.OriginalString);
        }

        Assert.Null(GetJourneyInstanceState(journeyInstance));
    }

    private void AssertMatchRowIsHighlighted(IElement matchDetails, string summaryListKey)
    {
        var valueElement = matchDetails.FindSummaryListValueElementByKey(summaryListKey);
        Assert.NotNull(valueElement);
        var highlightElement = valueElement.GetElementsByClassName("hods-highlight").SingleOrDefault();

        Assert.False(highlightElement == null, $"{summaryListKey} should be highlighted");
    }

    private void AssertMatchRowNotHighlighted(IElement matchDetails, string summaryListKey)
    {
        var valueElement = matchDetails.FindSummaryListValueElementByKey(summaryListKey);
        Assert.NotNull(valueElement);
        var highlightElement = valueElement.GetElementsByClassName("hods-highlight").SingleOrDefault();

        Assert.True(highlightElement == null, $"{summaryListKey} should not be highlighted");
    }
}
