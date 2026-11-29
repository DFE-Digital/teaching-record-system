using TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;
using TeachingRecordSystem.SupportUi.Pages.Persons.PersonDetail.SetStatus;
using TeachingRecordSystem.SupportUi.Pages.RoutesToProfessionalStatus.AddRoute;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.RoutesToProfessionalStatus;

public class AddRouteToProfessionalStatusTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task Route_AddJourneyToCyaPageAndBack()
    {
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync(true))
            .Single(r => r.Name == "Postgraduate Teaching Apprenticeship");
        var status = RouteToProfessionalStatusStatus.InTraining;
        var startDate = new DateOnly(2021, 1, 1);
        var endDate = startDate.AddMonths(1);
        var setDegreeType = "BSc (Hons) with Intercalated PGCE";
        var setProviderName = (await TestData.ReferenceDataCache.GetTrainingProvidersAsync(true))
            .SingleRandom()
            .Name;
        var setCountry = (await TestData.ReferenceDataCache.GetTrainingCountriesAsync())
            .SingleRandom()
            .Name;

        var person = await TestData.CreatePersonAsync();
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetButtonByText("Add a route").ClickAsync();

        await page.AssertOnRouteAddRoutePageAsync();
        await page.GetByLabel("Enter the route type", new() { Exact = true }).FillAsync(route.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddStatusPageAsync();
        await page.SelectStatusAsync(status);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddStartAndEndDatePageAsync();
        await page.GetFieldByName<DateInputLocator>("TrainingStartDate").FillAsync(startDate);
        await page.GetFieldByName<DateInputLocator>("TrainingEndDate").FillAsync(endDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddTrainingProviderAsync();
        await page.EnterTrainingProviderAsync(setProviderName);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddDegreeTypePageAsync();
        await page.EnterDegreeTypeAsync(setDegreeType);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCountryAsync();
        await page.EnterCountryAsync(setCountry);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddAgeRangeAsync();
        await page.SelectAgeRangeAsync(TrainingAgeSpecialismType.FoundationStage);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddSubjectsPageAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddChangeReasonPage();
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "some reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddChangeReasonPage();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddSubjectsPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddAgeRangeAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddCountryAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddDegreeTypePageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddTrainingProviderAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddStartAndEndDatePageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddStatusPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddRoutePageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
    }

    [Fact]
    public async Task Route_AddJourney()
    {
        var setRoute = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync(true))
            .Single(r => r.Name == "Postgraduate Teaching Apprenticeship");
        var status = RouteToProfessionalStatusStatus.InTraining;
        var startDate = new DateOnly(2021, 1, 1);
        var endDate = startDate.AddMonths(1);
        var setDegreeType = "BSc (Hons) with Intercalated PGCE";
        var setProviderName = (await TestData.ReferenceDataCache.GetTrainingProvidersAsync(true))
            .SingleRandom()
            .Name;
        var setCountry = (await TestData.ReferenceDataCache.GetTrainingCountriesAsync())
            .SingleRandom()
            .Name;
        var person = await TestData.CreatePersonAsync();
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetButtonByText("Add a route").ClickAsync();

        await page.AssertOnRouteAddRoutePageAsync();
        await page.GetByLabel("Enter the route type", new() { Exact = true }).FillAsync(setRoute.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddStatusPageAsync();
        await page.SelectStatusAsync(status);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddStartAndEndDatePageAsync();
        await page.GetFieldByName<DateInputLocator>("TrainingStartDate").FillAsync(startDate);
        await page.GetFieldByName<DateInputLocator>("TrainingEndDate").FillAsync(endDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddTrainingProviderAsync();
        await page.EnterTrainingProviderAsync(setProviderName);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddDegreeTypePageAsync();
        await page.EnterDegreeTypeAsync(setDegreeType);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCountryAsync();
        await page.EnterCountryAsync(setCountry);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddAgeRangeAsync();
        await page.SelectAgeRangeAsync(TrainingAgeSpecialismType.KeyStage1);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddSubjectsPageAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddChangeReasonPage();
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "some reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.Yes, "This is an additional reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetButtonByText("Confirm and add route").ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);
    }

    [Fact]
    public async Task Route_AddJourney_OnlyCountryApplicable()
    {
        var setRoute = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync(true))
            .Single(r => r.Name == "Postgraduate Teaching Apprenticeship");
        var status = RouteToProfessionalStatusStatus.Deferred;
        var setCountry = (await TestData.ReferenceDataCache.GetTrainingCountriesAsync())
            .SingleRandom()
            .Name;
        var person = await TestData.CreatePersonAsync();
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetButtonByText("Add a route").ClickAsync();

        await page.AssertOnRouteAddRoutePageAsync();
        await page.GetByLabel("Enter the route type", new() { Exact = true }).FillAsync(setRoute.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddStatusPageAsync();
        await page.SelectStatusAsync(status);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCountryAsync();
        await page.EnterCountryAsync(setCountry);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddChangeReasonPage();
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "some reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddChangeReasonPage();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddCountryAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddStatusPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddRoutePageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
    }

    [Fact]
    public async Task Route_Add_HoldsJourney()
    {
        var setRoute = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync(true))
            .Where(r => r.InductionExemptionRequired == FieldRequirement.Mandatory
                && r.InductionExemptionReason is not null
                && r.InductionExemptionReason.RouteImplicitExemption == false
                && r.TrainingProviderRequired == FieldRequirement.NotApplicable
                && r.DegreeTypeRequired == FieldRequirement.NotApplicable
                && r.TrainingCountryRequired == FieldRequirement.Mandatory)
            .SingleRandom();
        var status = RouteToProfessionalStatusStatus.Holds;
        var holdsFrom = new DateOnly(2021, 1, 1);
        var setCountry = (await TestData.ReferenceDataCache.GetTrainingCountriesAsync())
            .SingleRandom()
            .Name;

        var person = await TestData.CreatePersonAsync();
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetButtonByText("Add a route").ClickAsync();

        await page.AssertOnRouteAddRoutePageAsync();
        await page.GetByLabel("Enter the route type", new() { Exact = true }).FillAsync(setRoute.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddStatusPageAsync();
        await page.SelectStatusAsync(status);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddHoldsFromPageAsync();
        await page.GetFieldByName<DateInputLocator>("HoldsFrom").FillAsync(holdsFrom);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddInductionExemptionPageAsync();
        await page.CheckRadioByLabelAsync("Does this route provide them with an induction exemption?", "Yes");
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCountryAsync();
        await page.EnterCountryAsync(setCountry);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddAgeRangeAsync();
        await page.SelectAgeRangeAsync(TrainingAgeSpecialismType.KeyStage1);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddSubjectsPageAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddChangeReasonPage();
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "this is the change reason detail");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.Yes, "This is an additional reason");

        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetButtonByText("Confirm and add route").ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);
    }

    [Fact]
    public async Task Route_AddAwardedJourneyToCyaPageAndBack()
    {
        var setRoute = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync(true))
            .Where(r => r.InductionExemptionRequired == FieldRequirement.Mandatory
                && r.InductionExemptionReason is not null
                && r.InductionExemptionReason.RouteImplicitExemption == false
                && r.TrainingProviderRequired == FieldRequirement.NotApplicable
                && r.DegreeTypeRequired == FieldRequirement.NotApplicable
                && r.TrainingCountryRequired == FieldRequirement.Mandatory)
            .SingleRandom();
        var status = RouteToProfessionalStatusStatus.Holds;
        var holdsFrom = new DateOnly(2021, 1, 1);
        var setCountry = (await TestData.ReferenceDataCache.GetTrainingCountriesAsync())
            .SingleRandom()
            .Name;

        var person = await TestData.CreatePersonAsync();
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetButtonByText("Add a route").ClickAsync();

        await page.AssertOnRouteAddRoutePageAsync();
        await page.GetByLabel("Enter the route type", new() { Exact = true }).FillAsync(setRoute.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddStatusPageAsync();
        await page.SelectStatusAsync(status);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddHoldsFromPageAsync();
        await page.GetFieldByName<DateInputLocator>("HoldsFrom").FillAsync(holdsFrom);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddInductionExemptionPageAsync();
        await page.CheckRadioByLabelAsync("Does this route provide them with an induction exemption?", "Yes");
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCountryAsync();
        await page.EnterCountryAsync(setCountry);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddAgeRangeAsync();
        await page.SelectAgeRangeAsync(TrainingAgeSpecialismType.KeyStage1);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddSubjectsPageAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddChangeReasonPage();
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "some change reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.Yes, "This is an additional reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddChangeReasonPage();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddSubjectsPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddAgeRangeAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddCountryAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddInductionExemptionPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddHoldsFromPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddStatusPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddRoutePageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);
    }

    [Fact]
    public async Task Route_AddJourneyToCyaPage_EditFields_BackToCyaPage()
    {
        var setRoute = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync(true))
            .Single(r => r.Name == "Postgraduate Teaching Apprenticeship");
        var status = RouteToProfessionalStatusStatus.InTraining;
        var startDate = new DateOnly(2021, 1, 1);
        var endDate = startDate.AddMonths(1);
        var setDegreeType = "BSc (Hons) with Intercalated PGCE";
        var setProviderName = (await TestData.ReferenceDataCache.GetTrainingProvidersAsync(true))
            .SingleRandom()
            .Name;
        var setCountry = (await TestData.ReferenceDataCache.GetTrainingCountriesAsync())
            .SingleRandom()
            .Name;
        var person = await TestData.CreatePersonAsync();
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetButtonByText("Add a route").ClickAsync();

        await page.AssertOnRouteAddRoutePageAsync();
        await page.GetByLabel("Enter the route type", new() { Exact = true }).FillAsync(setRoute.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddStatusPageAsync();
        await page.SelectStatusAsync(status);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddStartAndEndDatePageAsync();
        await page.GetFieldByName<DateInputLocator>("TrainingStartDate").FillAsync(startDate);
        await page.GetFieldByName<DateInputLocator>("TrainingEndDate").FillAsync(endDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddTrainingProviderAsync();
        await page.EnterTrainingProviderAsync(setProviderName);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddDegreeTypePageAsync();
        await page.EnterDegreeTypeAsync(setDegreeType);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCountryAsync();
        await page.EnterCountryAsync(setCountry);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddAgeRangeAsync();
        await page.SelectAgeRangeAsync(TrainingAgeSpecialismType.KeyStage1);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddSubjectsPageAsync();
        // test that page is optional so don't fill it in
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddChangeReasonPage();
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "reason 1");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();

        // check each edit link from cya page
        var editEndDate = endDate.AddDays(1);
        var editStartDate = startDate.AddDays(1);
        var editAwardDate = editEndDate.AddDays(1);
        var editDegreeType = await TestData.ReferenceDataCache.GetDegreeTypeByIdAsync(new Guid("c584eb2f-1419-4870-a230-5d81ae9b5f77"));
        var editAgeRange = TrainingAgeSpecialismType.KeyStage2;
        var editCountry = await TestData.ReferenceDataCache.GetTrainingCountryByIdAsync("XQZ");
        var editSubject = await TestData.ReferenceDataCache.GetTrainingSubjectByIdAsync(new Guid("4b574f13-25c8-4d72-9bcb-1b36dca347e3"));
        var editTrainingProvider = (await TestData.ReferenceDataCache.GetTrainingProvidersAsync())
            .SingleRandom();

        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddStartAndEndDatePageAsync();
        await page.GetFieldByName<DateInputLocator>("TrainingStartDate").FillAsync(editStartDate);
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddStartAndEndDatePageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("End date").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddStartAndEndDatePageAsync();
        await page.GetFieldByName<DateInputLocator>("TrainingEndDate").FillAsync(editEndDate);
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("End date").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddStartAndEndDatePageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Training provider").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddTrainingProviderAsync();
        await page.EnterTrainingProviderAsync(editTrainingProvider.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Training provider").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddTrainingProviderAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Degree type").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddDegreeTypePageAsync();
        await page.EnterDegreeTypeAsync(editDegreeType.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Degree type").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddDegreeTypePageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Country of training").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddCountryAsync();
        await page.EnterCountryAsync(editCountry.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Country of training").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddCountryAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Age range").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddAgeRangeAsync();
        await page.SelectAgeRangeAsync(editAgeRange);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Age range").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddAgeRangeAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Subjects").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddSubjectsPageAsync();
        await page.EnterSubjectAsync(editSubject.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteAddCheckYourAnswersPage();
        await page.GetSummaryListRowByKey("Subjects").ChangeLink.ClickAsync();
        await page.AssertOnRouteAddSubjectsPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteAddCheckYourAnswersPage();

        await Expect(page.GetSummaryListRowByKey("Start date").Value).ToHaveTextAsync(editStartDate.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("End date").Value).ToHaveTextAsync(editEndDate.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("Degree type").Value).ToContainTextAsync(editDegreeType.Name);
        await Expect(page.GetSummaryListRowByKey("Age range").Value).ToHaveTextAsync(editAgeRange.GetDisplayName()!);
        await Expect(page.GetSummaryListRowByKey("Country of training").Value).ToContainTextAsync(editCountry.Name);
        await Expect(page.GetSummaryListRowByKey("Subjects").Value).ToContainTextAsync(editSubject.Name);
        await Expect(page.GetSummaryListRowByKey("Training provider").Value).ToContainTextAsync(editTrainingProvider.Name);
    }
}
