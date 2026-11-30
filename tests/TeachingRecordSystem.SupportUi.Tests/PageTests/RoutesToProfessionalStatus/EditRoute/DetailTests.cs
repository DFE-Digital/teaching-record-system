using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.SupportUi.Pages.RoutesToProfessionalStatus.EditRoute;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.RoutesToProfessionalStatus.EditRoute;

public class DetailTests(HostFixture hostFixture) : EditRouteTestBase(hostFixture)
{
    [Fact]
    public async Task Post_Cancel_DeletesJourneyAndRedirectsToQualifications()
    {
        // Arrange
        var route = (await ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync()).SingleRandom();
        var person = await TestData.CreatePersonAsync(p => p
            .WithRouteToProfessionalStatus(r => r
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(RouteToProfessionalStatusStatus.Deferred)));
        var qualificationid = person.Qualifications!.OfType<RouteToProfessionalStatus>().First().QualificationId;
        var editRouteState = new EditRouteState
        {
            RouteToProfessionalStatusId = route.RouteToProfessionalStatusTypeId,
            Status = RouteToProfessionalStatusStatus.Deferred,
            CurrentStatus = RouteToProfessionalStatusStatus.Deferred,
            ChangeReason = ChangeReasonOption.AnotherReason,
            ChangeReasonDetail = CreateChangeReasonDetail()
        };

        var journeyInstance = await CreateJourneyInstanceAsync(
            qualificationid,
            editRouteState
            );

        var request = new FormSubmission($"/routes/{qualificationid}/edit/detail?{journeyInstance.GetUniqueIdQueryParameter()}").Add("Cancel", bool.TrueString).ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, (int)response.StatusCode);
        var location = response.Headers.Location?.OriginalString;
        Assert.Equal($"/persons/{person.PersonId}/qualifications", location);
        Assert.Null(GetJourneyInstanceState(journeyInstance));
    }

    [Fact]
    public async Task Post_ContinuesToCheckAnswers()
    {
        // Arrange
        var route = (await ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync()).SingleRandom();
        var person = await TestData.CreatePersonAsync(p => p
            .WithRouteToProfessionalStatus(r => r
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(RouteToProfessionalStatusStatus.Deferred)));
        var qualificationid = person.Qualifications!.OfType<RouteToProfessionalStatus>().First().QualificationId;
        var editRouteState = new EditRouteState
        {
            RouteToProfessionalStatusId = route.RouteToProfessionalStatusTypeId,
            Status = RouteToProfessionalStatusStatus.Deferred,
            CurrentStatus = RouteToProfessionalStatusStatus.Deferred,
            ChangeReason = ChangeReasonOption.AnotherReason,
            ChangeReasonDetail = CreateChangeReasonDetail()
        };

        var journeyInstance = await CreateJourneyInstanceAsync(
            qualificationid,
            editRouteState
            );

        var request = new HttpRequestMessage(HttpMethod.Post, $"/routes/{qualificationid}/edit/detail?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/routes/{qualificationid}/edit/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}");
    }

    [Fact]
    public async Task Get_RouteAndStatusWithAllFieldsApplicable_AllFieldsShown()
    {
        // Arrange
        var startDate = TimeProvider.Today.AddYears(-1);
        var endDate = TimeProvider.Today;
        var awardDate = TimeProvider.Today;
        var route = await ReferenceDataCache.GetRouteWhereAllFieldsApplyAsync();
        var status = TestDataHelper.GetRouteStatusWhereAllFieldsApply();
        var trainingProvider = (await ReferenceDataCache.GetTrainingProvidersAsync()).Where(s => !s.Name.Contains('\'')).First();
        var subjects = (await ReferenceDataCache.GetTrainingSubjectsAsync()).Where(s => !s.Name.Contains('\'')).Take(1);
        var country = (await ReferenceDataCache.GetTrainingCountriesAsync()).SingleRandom();
        var degreeType = (await ReferenceDataCache.GetDegreeTypesAsync()).SingleRandom();
        var ageRange = TrainingAgeSpecialismType.KeyStage3;

        var person = await TestData.CreatePersonAsync(p => p
            .WithRouteToProfessionalStatus(r => r
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(status)
                .WithHoldsFrom(awardDate)));

        var qualificationid = person.Qualifications!.OfType<RouteToProfessionalStatus>().First().QualificationId;
        var editRouteState = new EditRouteState
        {
            RouteToProfessionalStatusId = route.RouteToProfessionalStatusTypeId,
            Status = status,
            CurrentStatus = status,
            TrainingStartDate = startDate,
            TrainingEndDate = endDate,
            HoldsFrom = awardDate,
            TrainingProviderId = trainingProvider.TrainingProviderId,
            TrainingSubjectIds = subjects.Select(s => s.TrainingSubjectId).ToArray(),
            TrainingCountryId = country.CountryId,
            TrainingAgeSpecialismType = ageRange,
            ChangeReason = ChangeReasonOption.AnotherReason,
            ChangeReasonDetail = CreateChangeReasonDetail(),
            DegreeTypeId = degreeType.DegreeTypeId
        };

        var journeyInstance = await CreateJourneyInstanceAsync(
            qualificationid,
            editRouteState
            );

        var request = new HttpRequestMessage(HttpMethod.Get, $"/routes/{qualificationid}/edit/detail?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Route", route.Name);
        Assert.SummaryListHasRow(doc, "Status", status.GetDisplayName());
        Assert.SummaryListHasRow(doc, "Start date", startDate.ToString(WebConstants.DateDisplayFormat));
        Assert.NotEmpty(doc.GetSummaryListRowByKey("Start date").Actions);
        Assert.SummaryListHasRow(doc, "End date", endDate.ToString(WebConstants.DateDisplayFormat));
        Assert.NotEmpty(doc.GetSummaryListRowByKey("End date").Actions);
        Assert.SummaryListHasRow(doc, "Held since", awardDate.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(doc, "Induction exemption", "Not provided");
        Assert.SummaryListHasRow(doc, "Training provider", trainingProvider.Name);
        Assert.NotEmpty(doc.GetSummaryListRowByKey("Training provider").Actions);
        Assert.SummaryListHasRow(doc, "Degree type", degreeType.Name);
        Assert.NotEmpty(doc.GetSummaryListRowByKey("Degree type").Actions);
        Assert.SummaryListHasRow(doc, "Country of training", country.Name);
        Assert.SummaryListHasRow(doc, "Age range", ageRange.GetDisplayName());
        Assert.Equal(subjects.Select(s => $"{s.Reference} - {s.Name}"), doc.GetSummaryListRowByKey("Subjects").ValueLines);
    }

    [Fact]
    public async Task Get_ShowsOptionalAnswers_AsExpected()
    {
        // Arrange
        var startDate = TimeProvider.Today.AddYears(-1);
        var endDate = TimeProvider.Today;
        var route = await ReferenceDataCache.GetRouteWhereAllFieldsHaveFieldRequirementAsync(FieldRequirement.Optional);
        var status = ProfessionalStatusStatusRegistry.All.Where(s => s.Value == RouteToProfessionalStatusStatus.InTraining).SingleRandom();
        var person = await TestData.CreatePersonAsync(p => p
            .WithRouteToProfessionalStatus(r => r
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(status.Value)
                .WithTrainingStartDate(startDate)
                .WithTrainingEndDate(endDate)
                 ));

        var qualificationid = person.Qualifications!.OfType<RouteToProfessionalStatus>().First().QualificationId;

        var journeyInstance = await CreateJourneyInstanceAsync(
            qualificationid,
            new EditRouteState()
            );

        var request = new HttpRequestMessage(HttpMethod.Get, $"/routes/{qualificationid}/edit/detail?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Route", route.Name);
        Assert.SummaryListHasRow(doc, "Status", status.Title);
        Assert.SummaryListHasRow(doc, "Start date", startDate.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(doc, "End date", endDate.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(doc, "Training provider", "Not provided");
        Assert.SummaryListHasRow(doc, "Degree type", "Not provided");
        Assert.SummaryListHasRow(doc, "Country of training", "Not provided");
        Assert.SummaryListHasRow(doc, "Age range", "Not provided");
        Assert.SummaryListHasRow(doc, "Subjects", "Not provided");
    }

    [Theory]
    [InlineData("Awarded date", "HoldsFromRequired")]
    [InlineData("Induction exemption", "InductionExemptionRequired")]
    public async Task Get_FieldNotApplicable_FieldNotShown(string elementText, string propertySelector)
    {
        // Arrange
        var applicableRoutes = (await ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(TestDataHelper.PropertyHasFieldRequirement<RouteToProfessionalStatusType>(propertySelector, FieldRequirement.NotApplicable));
        var route = applicableRoutes.Any() ? applicableRoutes.SingleRandom() : (await ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync()).SingleRandom();

        var status = ProfessionalStatusStatusRegistry.All
            .Where(TestDataHelper.PropertyHasFieldRequirement<ProfessionalStatusStatusInfo>(propertySelector, FieldRequirement.NotApplicable))
            .SingleRandom();

        var person = await TestData.CreatePersonAsync(p => p
            .WithRouteToProfessionalStatus(r => r
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(RouteToProfessionalStatusStatus.InTraining)));

        var qualificationid = person.Qualifications!.OfType<RouteToProfessionalStatus>().First().QualificationId;
        var editRouteState = new EditRouteState
        {
            RouteToProfessionalStatusId = route.RouteToProfessionalStatusTypeId,
            Status = status.Value
        };

        var journeyInstance = await CreateJourneyInstanceAsync(
            qualificationid,
            editRouteState
            );

        var request = new HttpRequestMessage(HttpMethod.Get, $"/routes/{qualificationid}/edit/detail?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);
        Assert.Null(doc.FindSummaryListRowByKey(elementText));
    }

    [Theory]
    [InlineData(RouteToProfessionalStatusStatus.Holds, true, "Yes")]
    [InlineData(RouteToProfessionalStatusStatus.Holds, false, "No")]
    public async Task Get_RouteAndStatusWithExemptionInduction_ShowsFieldAndChangeLink(RouteToProfessionalStatusStatus status, bool? hasExemption, string expectedContent)
    {
        // Arrange
        var startDate = TimeProvider.Today.AddYears(-1);
        var endDate = TimeProvider.Today;
        var awardDate = TimeProvider.Today;
        var route = (await ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.Name == "Northern Irish Recognition")
            .SingleRandom();

        var person = await TestData.CreatePersonAsync(p => p
            .WithRouteToProfessionalStatus(r => r
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(status)
                .WithHoldsFrom(awardDate)));

        var qualificationid = person.Qualifications!.OfType<RouteToProfessionalStatus>().First().QualificationId;
        var editRouteState = new EditRouteState
        {
            RouteToProfessionalStatusId = route.RouteToProfessionalStatusTypeId,
            Status = status,
            CurrentStatus = status,
            TrainingStartDate = startDate,
            TrainingEndDate = endDate,
            HoldsFrom = awardDate,
            IsExemptFromInduction = hasExemption
        };

        var journeyInstance = await CreateJourneyInstanceAsync(
            qualificationid,
            editRouteState
            );

        var request = new HttpRequestMessage(HttpMethod.Get, $"/routes/{qualificationid}/edit/detail?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Induction exemption", expectedContent);
        Assert.NotEmpty(doc.GetSummaryListRowByKey("Induction exemption").Actions);
    }

    [Fact]
    public async Task Get_RouteAndStatusWithImplictExemptionInduction_ShowsFieldButNoChangeLink()
    {
        // Arrange
        var startDate = TimeProvider.Today.AddYears(-1);
        var endDate = TimeProvider.Today;
        var awardDate = TimeProvider.Today;
        var route = (await ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.InductionExemptionReason is not null && r.InductionExemptionReason.RouteImplicitExemption)
            .SingleRandom();
        var status = ProfessionalStatusStatusRegistry.All
            .Where(s => s.InductionExemptionRequired == FieldRequirement.Mandatory)
            .SingleRandom()
            .Value;

        var person = await TestData.CreatePersonAsync(p => p
            .WithRouteToProfessionalStatus(r => r
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(status)
                .WithHoldsFrom(awardDate)));

        var qualificationid = person.Qualifications!.OfType<RouteToProfessionalStatus>().First().QualificationId;
        var editRouteState = new EditRouteState
        {
            RouteToProfessionalStatusId = route.RouteToProfessionalStatusTypeId,
            Status = status,
            CurrentStatus = status,
            TrainingStartDate = startDate,
            TrainingEndDate = endDate,
            HoldsFrom = awardDate,
            IsExemptFromInduction = true
        };

        var journeyInstance = await CreateJourneyInstanceAsync(
            qualificationid,
            editRouteState
            );

        var request = new HttpRequestMessage(HttpMethod.Get, $"/routes/{qualificationid}/edit/detail?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.SummaryListHasRow(doc, "Induction exemption", "Yes");
        Assert.Empty(doc.GetSummaryListRowByKey("Induction exemption").Actions);
    }

    [Theory]
    [HttpMethods(TestHttpMethods.GetAndPost)]
    public async Task PersonIsDeactivated_ReturnsBadRequest(HttpMethod httpMethod)
    {
        // Arrange
        var route = (await ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync()).SingleRandom();
        var person = await TestData.CreatePersonAsync(p => p
            .WithRouteToProfessionalStatus(r => r
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(RouteToProfessionalStatusStatus.Deferred)));
        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(person);
            person.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });
        var qualificationid = person.Qualifications!.OfType<RouteToProfessionalStatus>().First().QualificationId;
        var editRouteState = new EditRouteState
        {
            RouteToProfessionalStatusId = route.RouteToProfessionalStatusTypeId,
            Status = RouteToProfessionalStatusStatus.Deferred,
            CurrentStatus = RouteToProfessionalStatusStatus.Deferred,
            ChangeReason = ChangeReasonOption.AnotherReason,
            ChangeReasonDetail = CreateChangeReasonDetail()
        };

        var journeyInstance = await CreateJourneyInstanceAsync(
            qualificationid,
            editRouteState
            );

        var request = new HttpRequestMessage(httpMethod, $"/routes/{qualificationid}/edit/detail?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, (int)response.StatusCode);
    }
}
