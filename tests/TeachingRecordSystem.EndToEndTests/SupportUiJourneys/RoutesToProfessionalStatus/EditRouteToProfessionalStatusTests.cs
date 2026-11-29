using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;
using TeachingRecordSystem.SupportUi.Pages.Persons.PersonDetail.SetStatus;
using TeachingRecordSystem.SupportUi.Pages.RoutesToProfessionalStatus.EditRoute;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.RoutesToProfessionalStatus;

public class EditRouteToProfessionalStatusTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    private static string _countryCode = "AG";

    [Fact]
    public async Task EditEachField_Cya_ShowsEditedContent()
    {
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r =>
                r.TrainingStartDateRequired != FieldRequirement.NotApplicable
                && r.TrainingEndDateRequired != FieldRequirement.NotApplicable
                && r.TrainingCountryRequired != FieldRequirement.NotApplicable
                && r.HoldsFromRequired != FieldRequirement.NotApplicable
                && r.InductionExemptionRequired != FieldRequirement.NotApplicable
                && r.DegreeTypeRequired != FieldRequirement.NotApplicable
                && r.TrainingSubjectsRequired != FieldRequirement.NotApplicable
                && r.TrainingProviderRequired != FieldRequirement.NotApplicable
                && r.TrainingAgeSpecialismTypeRequired != FieldRequirement.NotApplicable)
            .First();
        var status = RouteToProfessionalStatusStatus.Holds;
        var startDate = new DateOnly(2021, 1, 1);
        var endDate = startDate.AddDays(30);
        var setEndDate = endDate.AddDays(1);
        var setStartDate = startDate.AddDays(1);
        var setHoldsFrom = setEndDate.AddDays(1);
        var setDegreeType = await TestData.ReferenceDataCache.GetDegreeTypeByIdAsync(new Guid("2f7a914f-f95f-421a-a55e-60ed88074cf2"));
        var setAgeRange = TrainingAgeSpecialismType.KeyStage1;
        var setCountry = await TestData.ReferenceDataCache.GetTrainingCountryByIdAsync(_countryCode);
        var setSubject = await TestData.ReferenceDataCache.GetTrainingSubjectByIdAsync(new Guid("015d862e-2aed-49df-9e5f-d17b0d426972"));
        var setTrainingProvider = (await TestData.ReferenceDataCache.GetTrainingProvidersAsync())
            .SingleRandom();

        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                    .WithTrainingStartDate(startDate)
                    .WithTrainingEndDate(endDate)
                    .WithTrainingCountryId(setCountry.CountryId)
                    .WithHoldsFrom(endDate)
                    .WithInductionExemption(true)
                ));

        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("TrainingStartDate").FillAsync(setStartDate);
        await page.GetFieldByName<DateInputLocator>("TrainingEndDate").FillAsync(setEndDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("End date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Held since").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditHoldsFromPageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("HoldsFrom").FillAsync(setHoldsFrom);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Degree type").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditDegreeTypePageAsync(qualificationId);
        await page.EnterDegreeTypeAsync(setDegreeType.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Age range").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditAgeRangePageAsync(qualificationId);
        await page.SelectAgeRangeAsync(setAgeRange);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Country of training").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditCountryPageAsync(qualificationId);
        await page.EnterCountryAsync(setCountry.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Subjects").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditSubjectsPageAsync(qualificationId);
        await page.EnterSubjectAsync(setSubject.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Training provider").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditTrainingProviderPageAsync(qualificationId);
        await page.EnterTrainingProviderAsync(setTrainingProvider.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteChangeReasonPageAsync(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "Some change reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await Expect(page.GetSummaryListRowByKey("Start date").Value).ToHaveTextAsync(setStartDate.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("End date").Value).ToHaveTextAsync(setEndDate.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("Degree type").Value).ToContainTextAsync(setDegreeType.Name);
        await Expect(page.GetSummaryListRowByKey("Age range").Value).ToHaveTextAsync(setAgeRange.GetDisplayName()!);
        await Expect(page.GetSummaryListRowByKey("Country of training").Value).ToContainTextAsync(setCountry.Name);
        await Expect(page.GetSummaryListRowByKey("Subjects").Value).ToContainTextAsync(setSubject.Name);
        await Expect(page.GetSummaryListRowByKey("Training provider").Value).ToContainTextAsync(setTrainingProvider.Name);

        // check each edit link from cya page
        var editEndDate = setEndDate.AddDays(1);
        var editStartDate = setStartDate.AddDays(1);
        var editHoldDate = editEndDate.AddDays(1);
        var editDegreeType = await TestData.ReferenceDataCache.GetDegreeTypeByIdAsync(new Guid("c584eb2f-1419-4870-a230-5d81ae9b5f77"));
        var editAgeRange = TrainingAgeSpecialismType.KeyStage2;
        var editCountry = await TestData.ReferenceDataCache.GetTrainingCountryByIdAsync("XQZ");
        var editSubject = await TestData.ReferenceDataCache.GetTrainingSubjectByIdAsync(new Guid("4b574f13-25c8-4d72-9bcb-1b36dca347e3"));
        var editTrainingProvider = (await TestData.ReferenceDataCache.GetTrainingProvidersAsync())
            .SingleRandom();

        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("TrainingStartDate").FillAsync(editStartDate);
        await page.GetFieldByName<DateInputLocator>("TrainingEndDate").FillAsync(editEndDate);
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("End date").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("End date").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Training provider").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditTrainingProviderPageAsync(qualificationId);
        await page.EnterTrainingProviderAsync(editTrainingProvider.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Training provider").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditTrainingProviderPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Degree type").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditDegreeTypePageAsync(qualificationId);
        await page.EnterDegreeTypeAsync(editDegreeType.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Degree type").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditDegreeTypePageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Country of training").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditCountryPageAsync(qualificationId);
        await page.EnterCountryAsync(editCountry.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Country of training").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditCountryPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Age range").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditAgeRangePageAsync(qualificationId);
        await page.SelectAgeRangeAsync(editAgeRange);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Age range").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditAgeRangePageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Subjects").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditSubjectsPageAsync(qualificationId);
        await page.EnterSubjectAsync(editSubject.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Subjects").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditSubjectsPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await Expect(page.GetSummaryListRowByKey("Start date").Value).ToHaveTextAsync(editStartDate.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("End date").Value).ToHaveTextAsync(editEndDate.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("Degree type").Value).ToContainTextAsync(editDegreeType.Name);
        await Expect(page.GetSummaryListRowByKey("Age range").Value).ToHaveTextAsync(editAgeRange.GetDisplayName()!);
        await Expect(page.GetSummaryListRowByKey("Country of training").Value).ToContainTextAsync(editCountry.Name);
        await Expect(page.GetSummaryListRowByKey("Subjects").Value).ToContainTextAsync(editSubject.Name);
        await Expect(page.GetSummaryListRowByKey("Training provider").Value).ToContainTextAsync(editTrainingProvider.Name);

        await page.GetButtonByText("Confirm and update route").ClickAsync();
        await page.AssertOnPersonQualificationsPageAsync(personId);
    }

    [Fact]
    public async Task Details_BackLink_QualificationPage()
    {
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.ProfessionalStatusType == ProfessionalStatusType.QualifiedTeacherStatus)
            .First();
        var status = RouteToProfessionalStatusStatus.InTraining;
        var startDate = new DateOnly(2021, 1, 1);
        var endDate = startDate.AddDays(1);
        var setEndDate = startDate.AddDays(2);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                    .WithTrainingStartDate(startDate)
                    .WithTrainingEndDate(endDate)
                ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditEndDate_ToCya_EditEndDate_Continue()
    {
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r =>
                r.TrainingEndDateRequired != FieldRequirement.NotApplicable
                && r.TrainingProviderRequired == FieldRequirement.Optional
                && r.DegreeTypeRequired == FieldRequirement.Optional
                && r.TrainingAgeSpecialismTypeRequired == FieldRequirement.Optional
                && r.TrainingSubjectsRequired == FieldRequirement.Optional)
            .First();
        var status = RouteToProfessionalStatusStatus.InTraining;
        var country = await TestData.ReferenceDataCache.GetTrainingCountryByIdAsync(_countryCode);
        var startDate = new DateOnly(2021, 1, 1);
        var endDate = startDate.AddDays(1);
        var setEndDate = startDate.AddDays(2);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                    .WithTrainingStartDate(startDate)
                    .WithTrainingEndDate(endDate)
                    .WithTrainingCountryId(country.CountryId)
                ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("End date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("TrainingEndDate").FillAsync(setEndDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteChangeReasonPageAsync(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "Some reason for change");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.Yes, "some additional reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("End date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("TrainingEndDate").FillAsync(setEndDate.AddDays(1));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetButtonByText("Confirm and update route").ClickAsync();
    }

    [Fact]
    public async Task EditStartDate_ToCya_EditStartDate_Continue()
    {
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r =>
                r.TrainingEndDateRequired != FieldRequirement.NotApplicable
                && r.TrainingProviderRequired == FieldRequirement.Optional
                && r.DegreeTypeRequired == FieldRequirement.Optional
                && r.TrainingAgeSpecialismTypeRequired == FieldRequirement.Optional
                && r.TrainingSubjectsRequired == FieldRequirement.Optional)
            .First();
        var status = RouteToProfessionalStatusStatus.InTraining;
        var startDate = new DateOnly(2021, 1, 1);
        var endDate = startDate.AddDays(30);
        var setStartDate = startDate.AddDays(2);
        var country = await TestData.ReferenceDataCache.GetTrainingCountryByIdAsync(_countryCode);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                    .WithTrainingStartDate(startDate)
                    .WithTrainingEndDate(endDate)
                    .WithTrainingCountryId(country.CountryId)
                ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("TrainingStartDate").FillAsync(setStartDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteChangeReasonPageAsync(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "some reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.Yes, "some additional reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("TrainingStartDate").FillAsync(setStartDate.AddDays(1));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetButtonByText("Confirm and update route").ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);
    }

    [Fact]
    public async Task EditEndDate_BackLinks()
    {
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r =>
                r.TrainingEndDateRequired != FieldRequirement.NotApplicable
                && r.TrainingProviderRequired == FieldRequirement.Optional
                && r.DegreeTypeRequired == FieldRequirement.Optional
                && r.TrainingAgeSpecialismTypeRequired == FieldRequirement.Optional
                && r.TrainingSubjectsRequired == FieldRequirement.Optional)
            .First();
        var status = RouteToProfessionalStatusStatus.InTraining;
        var startDate = new DateOnly(2021, 1, 1);
        var endDate = startDate.AddDays(1);
        var country = await TestData.ReferenceDataCache.GetTrainingCountryByIdAsync(_countryCode);
        var setEndDate = startDate.AddDays(2);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                    .WithTrainingStartDate(startDate)
                    .WithTrainingEndDate(endDate)
                    .WithTrainingCountryId(country.CountryId)
                ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("End date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("End date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("TrainingEndDate").FillAsync(setEndDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteChangeReasonPageAsync(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "Some reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.Yes, "some additional reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("End date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetButtonByText("Confirm and update route").ClickAsync();
    }

    [Fact]
    public async Task EditStartDate_BackLinks()
    {
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r =>
                r.TrainingEndDateRequired != FieldRequirement.NotApplicable
                && r.TrainingProviderRequired == FieldRequirement.Optional
                && r.DegreeTypeRequired == FieldRequirement.Optional
                && r.TrainingAgeSpecialismTypeRequired == FieldRequirement.Optional
                && r.TrainingSubjectsRequired == FieldRequirement.Optional)
            .First();
        var status = RouteToProfessionalStatusStatus.InTraining;
        var startDate = new DateOnly(2021, 1, 1);
        var endDate = startDate.AddDays(30);
        var setStartDate = startDate.AddDays(2);
        var country = await TestData.ReferenceDataCache.GetTrainingCountryByIdAsync(_countryCode);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                    .WithTrainingStartDate(startDate)
                    .WithTrainingEndDate(endDate)
                    .WithTrainingCountryId(country.CountryId)
                ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("TrainingStartDate").FillAsync(setStartDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteChangeReasonPageAsync(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "Some reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStartAndEndDatePageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetButtonByText("Confirm and update route").ClickAsync();
    }

    [Fact]
    public async Task EditHoldsFrom_BackLinks()
    {
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.ProfessionalStatusType == ProfessionalStatusType.QualifiedTeacherStatus)
            .First();
        var status = RouteToProfessionalStatusStatus.Holds;
        var startDate = new DateOnly(2021, 1, 1);
        var endDate = startDate.AddDays(30);
        var setHoldsFrom = endDate.AddDays(1);
        var country = await TestData.ReferenceDataCache.GetTrainingCountryByIdAsync(_countryCode);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                    .WithTrainingStartDate(startDate)
                    .WithTrainingEndDate(endDate)
                    .WithHoldsFrom(setHoldsFrom)
                    .WithTrainingCountryId(country.CountryId)
                    .WithInductionExemption(false)
                ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Held since").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditHoldsFromPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Held since").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditHoldsFromPageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("HoldsFrom").FillAsync(setHoldsFrom);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteChangeReasonPageAsync(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "Some reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Held since").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditHoldsFromPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetButtonByText("Confirm and update route").ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);
    }

    [Fact]
    public async Task EditDegreeType_CanClearField_BackLinkReturnsToDetails()
    {
        // this route-status combo makes the degree type field mandatory
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.DegreeTypeRequired == FieldRequirement.Mandatory)
            .First();
        var status = RouteToProfessionalStatusStatus.InTraining;
        var setDegreeType = "BSc (Hons) with Intercalated PGCE";
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Degree type").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditDegreeTypePageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Degree type").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditDegreeTypePageAsync(qualificationId);
        await page.EnterDegreeTypeAsync(setDegreeType);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await Expect(page.GetSummaryListRowByKey("Degree type").Value).ToContainTextAsync(setDegreeType);
        await page.GetSummaryListRowByKey("Degree type").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditDegreeTypePageAsync(qualificationId);
        await page.EnterDegreeTypeAsync("");
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await Expect(page.ErrorSummary.Locator).ToBeVisibleAsync();
        await page.EnterDegreeTypeAsync(setDegreeType);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
    }

    [Fact]
    public async Task EditCountry_CanClearField_BackLinkReturnsToDetails()
    {
        // this route - status combo makes the country field mandatory
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.TrainingCountryRequired == FieldRequirement.Mandatory)
            .First();
        var status = RouteToProfessionalStatusStatus.InTraining;
        var setCountry = (await TestData.ReferenceDataCache.GetTrainingCountriesAsync())
            .SingleRandom();
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Country of training").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditCountryPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Country of training").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditCountryPageAsync(qualificationId);
        await page.EnterCountryAsync(setCountry.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await Expect(page.GetSummaryListRowByKey("Country of training").Value).ToContainTextAsync(setCountry.Name);
        await page.GetSummaryListRowByKey("Country of training").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditCountryPageAsync(qualificationId);
        await page.EnterCountryAsync("");
        await page.GetButtonByText("Continue").ClickAsync();
        await Expect(page.ErrorSummary.Locator).ToBeVisibleAsync();
        await page.EnterCountryAsync(setCountry.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await Expect(page.GetSummaryListRowByKey("Country of training").Value).ToContainTextAsync(setCountry.Name);
    }

    [Fact]
    public async Task EditAgeRangeSpecialism_IncompleteInformation_ShowsError()
    {
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Single(r => r.Name == "Early Years Teacher Degree Apprenticeship");
        var status = RouteToProfessionalStatusStatus.InTraining;
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Age range").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditAgeRangePageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteEditAgeRangePageAsync(qualificationId);
        await Expect(page.ErrorSummary.Locator).ToBeVisibleAsync();
        await page.SelectAgeRangeAsync(TrainingAgeSpecialismType.Range);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteEditAgeRangePageAsync(qualificationId);
        await Expect(page.ErrorSummary.Locator).ToBeVisibleAsync();
        await page.GetByLabel("From", new() { Exact = true }).FillAsync("6");
        await page.GetByLabel("To", new() { Exact = true }).FillAsync("1");
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteEditAgeRangePageAsync(qualificationId);
        await Expect(page.ErrorSummary.Locator).ToBeVisibleAsync();
        await page.GetByLabel("To", new() { Exact = true }).FillAsync("11");
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
    }

    [Fact]
    public async Task EditTrainingProvider_CanClearField_BackLinkReturnsToDetails()
    {
        // this route - status combo makes the provider field optional
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.TrainingProviderRequired == FieldRequirement.Optional)
            .First();
        var status = RouteToProfessionalStatusStatus.InTraining;
        var newTrainingProvider = (await TestData.ReferenceDataCache.GetTrainingProvidersAsync()).SingleRandom();
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                    .WithRouteType(route.RouteToProfessionalStatusTypeId)
                    .WithStatus(status)
                ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Training provider").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditTrainingProviderPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Training provider").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditTrainingProviderPageAsync(qualificationId);
        await page.EnterTrainingProviderAsync(newTrainingProvider.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await Expect(page.GetSummaryListRowByKey("Training provider").Value).ToContainTextAsync(newTrainingProvider.Name);
        await page.GetSummaryListRowByKey("Training provider").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditTrainingProviderPageAsync(qualificationId);
        await page.EnterTrainingProviderAsync("");
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await Expect(page.GetSummaryListRowByKey("Training provider").Value).ToContainTextAsync("Not provided");
    }

    [Fact]
    public async Task EditSubjectSpecialisms_CanClearField_BackLinkReturnsToDetails()
    {
        // this route-status combo makes the subjects field optional
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.TrainingSubjectsRequired == FieldRequirement.Optional)
            .First();
        var status = RouteToProfessionalStatusStatus.InTraining;
        var country = (await TestData.ReferenceDataCache.GetTrainingCountriesAsync())
            .SingleRandom();
        var newSubject = (await TestData.ReferenceDataCache.GetTrainingSubjectsAsync()).SingleRandom();
        var person = await TestData.CreatePersonAsync(
            personBuilder => personBuilder
            .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(status)
                .WithTrainingStartDate(new DateOnly(2021, 2, 1))
                .WithTrainingEndDate(new DateOnly(2021, 2, 2))
                .WithHoldsFrom(new DateOnly(2021, 2, 2))
                .WithTrainingCountryId(country.CountryId)
            ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Subjects").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditSubjectsPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Subjects").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditSubjectsPageAsync(qualificationId);
        await page.EnterSubjectAsync(newSubject.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();
        await page.GetSummaryListRowByKey("Subjects").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditSubjectsPageAsync(qualificationId);
        await page.EnterSubjectAsync("");
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteChangeReasonPageAsync(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "Some change reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Subjects").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditSubjectsPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
    }

    [Fact]
    public async Task EditInductionExemption_BackLinks()
    {
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.Name == "Northern Irish Recognition")
            .First();
        var country = (await TestData.ReferenceDataCache.GetTrainingCountriesAsync())
            .SingleRandom();
        var status = RouteToProfessionalStatusStatus.Holds;
        var newSubject = (await TestData.ReferenceDataCache.GetTrainingSubjectsAsync()).SingleRandom();
        var person = await TestData.CreatePersonAsync(
            personBuilder => personBuilder
            .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(status)
                .WithTrainingStartDate(new DateOnly(2021, 2, 1))
                .WithTrainingEndDate(new DateOnly(2021, 2, 2))
                .WithHoldsFrom(new DateOnly(2021, 2, 2))
                .WithTrainingCountryId(country.CountryId)
            ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Induction exemption").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditInductionExemptionPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Induction exemption").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditInductionExemptionPageAsync(qualificationId);
        await page.CheckRadioByLabelAsync("Does this route provide them with an induction exemption?", "Yes");
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteChangeReasonPageAsync(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "Some change reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Induction exemption").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditInductionExemptionPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await page.GetButtonByText("Confirm and update route").ClickAsync();
    }

    [Fact]
    public async Task EditStatus_Holds_Continue_Exemption_Continue()
    {
        var holdsFrom = new DateOnly(2021, 1, 1);
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.InductionExemptionReasonId.HasValue)
            .Join(
                (await TestData.ReferenceDataCache.GetInductionExemptionReasonsAsync()).Where(e => e.RouteImplicitExemption == false),
                r => r.InductionExemptionReasonId,
                e => e.InductionExemptionReasonId,
                (r, e) => r
            )
            .SingleRandom();

        var status = RouteToProfessionalStatusStatus.InTraining;
        var newSubject = (await TestData.ReferenceDataCache.GetTrainingSubjectsAsync()).SingleRandom();
        var person = await TestData.CreatePersonAsync(
            personBuilder => personBuilder
            .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(status)
            ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Status").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStatusPageAsync(qualificationId);
        await page.GetFieldByName<RadiosLocator>("Status").GetItemByValue("Holds").Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteEditHoldsFromPageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("HoldsFrom").FillAsync(holdsFrom);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteEditInductionExemptionPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteEditHoldsFromPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteEditStatusPageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteEditHoldsFromPageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("HoldsFrom").FillAsync(holdsFrom);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteEditInductionExemptionPageAsync(qualificationId);
        await page.CheckRadioByLabelAsync("Does this route provide them with an induction exemption?", "Yes");
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
    }

    [Fact]
    public async Task EditStatusRouteWithImplicitExemption_Holds_Continue_Cya_EditStatus_Continue_Cya()
    {
        var holdsFrom = new DateOnly(2021, 1, 1);
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.InductionExemptionReason is not null && r.InductionExemptionReason.RouteImplicitExemption)
            .SingleRandom();
        var country = (await TestData.ReferenceDataCache.GetTrainingCountriesAsync())
            .SingleRandom();
        var status = RouteToProfessionalStatusStatus.InTraining;
        var newSubject = (await TestData.ReferenceDataCache.GetTrainingSubjectsAsync()).SingleRandom();
        var provider = (await TestData.ReferenceDataCache.GetTrainingProvidersAsync()).SingleRandom();
        var person = await TestData.CreatePersonAsync(
            personBuilder => personBuilder
            .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(status)
                .WithTrainingStartDate(new DateOnly(2021, 2, 1))
                .WithTrainingEndDate(new DateOnly(2021, 2, 2))
                .WithHoldsFrom(new DateOnly(2021, 2, 2))
                .WithTrainingCountryId(country.CountryId)
                .WithTrainingProviderId(provider.TrainingProviderId)
            ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Status").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStatusPageAsync(qualificationId);
        await page.GetFieldByName<RadiosLocator>("Status").GetItemByValue("Holds").Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteEditHoldsFromPageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("HoldsFrom").FillAsync(holdsFrom);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteChangeReasonPageAsync(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", ChangeReasonOption.AnotherReason, "Reason for change");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await Expect(page.GetSummaryListRowByKey("Held since").Value).ToHaveTextAsync(holdsFrom.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("Induction exemption").Value).ToHaveTextAsync("Yes");

        await page.GetSummaryListRowByKey("Status").ChangeLink.ClickAsync();
        await page.AssertOnRouteEditStatusPageAsync(qualificationId);
        await page.GetFieldByName<RadiosLocator>("Status").GetItemByValue("Deferred").Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteCheckYourAnswersPageAsync(qualificationId);
        await Expect(page.GetSummaryListRowByKey("Status").Value).ToHaveTextAsync("Deferred");
        await page.GetButtonByText("Confirm and update route").ClickAsync();
    }

    [Theory]
    [InlineData("Deferred")]
    [InlineData("Holds")]
    public async Task EditStatus_StatusAlreadyHolds_Continue_Details(string status)
    {
        var holdsFrom = new DateOnly(2021, 1, 1);
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.InductionExemptionRequired == FieldRequirement.NotApplicable)
            .SingleRandom();
        var person = await TestData.CreatePersonAsync(
            personBuilder => personBuilder
            .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(RouteToProfessionalStatusStatus.Holds)
                .WithHoldsFrom(holdsFrom)
            ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Status").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStatusPageAsync(qualificationId);
        await page.GetFieldByName<RadiosLocator>("Status").GetItemByValue(status).Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
    }

    [Fact]
    public async Task EditStatus_Holds_Continue_Exemption_Back()
    {
        var holdsFrom = new DateOnly(2021, 1, 1);
        var route = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.InductionExemptionReasonId.HasValue)
            .Join(
                (await TestData.ReferenceDataCache.GetInductionExemptionReasonsAsync()).Where(e => e.RouteImplicitExemption == false),
                r => r.InductionExemptionReasonId,
                e => e.InductionExemptionReasonId,
                (r, e) => r
            )
            .SingleRandom();

        var status = RouteToProfessionalStatusStatus.InTraining;
        var newSubject = (await TestData.ReferenceDataCache.GetTrainingSubjectsAsync()).SingleRandom();
        var person = await TestData.CreatePersonAsync(
            personBuilder => personBuilder
            .WithRouteToProfessionalStatus(professionalStatusBuilder => professionalStatusBuilder
                .WithRouteType(route.RouteToProfessionalStatusTypeId)
                .WithStatus(status)
            ));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
        await page.GetByRole(AriaRole.Link, new() { Name = "Edit route" }).ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.GetSummaryListRowByKey("Status").ChangeLink.ClickAsync();

        await page.AssertOnRouteEditStatusPageAsync(qualificationId);
        await page.GetFieldByName<RadiosLocator>("Status").GetItemByValue("Holds").Input.CheckAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteEditHoldsFromPageAsync(qualificationId);
        await page.GetFieldByName<DateInputLocator>("HoldsFrom").FillAsync(holdsFrom);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteEditInductionExemptionPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteEditHoldsFromPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteEditStatusPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnRouteDetailPageAsync(qualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
    }
}
