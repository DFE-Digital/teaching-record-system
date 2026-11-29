namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.RoutesToProfessionalStatus;

public static class RoutesToProfessionalStatusPageExtensions
{
    public static Task SelectStatusAsync(this IPage page, RouteToProfessionalStatusStatus status) =>
        page.GetFieldByName<RadiosLocator>("Status").GetItemByValue(status.ToString()).Input.CheckAsync();

    public static Task SelectAgeRangeAsync(this IPage page, TrainingAgeSpecialismType ageRangeType) =>
        page.GetFieldByName<RadiosLocator>("TrainingAgeSpecialism.AgeRangeType").GetItemByValue(ageRangeType.ToString()).Input.CheckAsync();

    public static Task EnterDegreeTypeAsync(this IPage page, string name) =>
        page.FillAutocompleteAsync("Enter the degree type awarded as part of this route", name);

    public static Task EnterCountryAsync(this IPage page, string name) =>
        page.FillAutocompleteAsync("Enter the country associated with their route", name);

    public static Task EnterSubjectAsync(this IPage page, string name) =>
        page.FillAutocompleteAsync("Enter the subject they specialise in teaching", name);

    public static Task EnterTrainingProviderAsync(this IPage page, string name) =>
        page.FillAutocompleteAsync("Enter the training provider for this route", name);

    public static Task AssertOnRouteEditStatusPageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/status");

    public static Task AssertOnRouteEditStartAndEndDatePageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/start-and-end-date");

    public static Task AssertOnRouteEditHoldsFromPageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/holds-from");

    public static Task AssertOnRouteEditDegreeTypePageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/degree-type");

    public static Task AssertOnRouteEditAgeRangePageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/age-range");

    public static Task AssertOnRouteEditCountryPageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/country");

    public static Task AssertOnRouteEditTrainingProviderPageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/training-provider");

    public static Task AssertOnRouteEditSubjectsPageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/subjects");

    public static Task AssertOnRouteEditInductionExemptionPageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/induction-exemption");

    public static Task AssertOnRouteChangeReasonPageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/reason");

    public static Task AssertOnRouteCheckYourAnswersPageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/check-answers");

    public static Task AssertOnRouteAddRoutePageAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/route");

    public static Task AssertOnRouteAddStatusPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/status");

    public static Task AssertOnRouteAddStartAndEndDatePageAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/start-and-end-date");

    public static Task AssertOnRouteAddTrainingProviderAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/training-provider");

    public static Task AssertOnRouteAddHoldsFromPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/holds-from");

    public static Task AssertOnRouteAddInductionExemptionPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/induction-exemption");

    public static Task AssertOnRouteAddDegreeTypePageAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/degree-type");

    public static Task AssertOnRouteAddCountryAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/country");

    public static Task AssertOnRouteAddAgeRangeAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/age-range");

    public static Task AssertOnRouteAddSubjectsPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/subjects");

    public static Task AssertOnRouteAddChangeReasonPage(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/reason");

    public static Task AssertOnRouteAddCheckYourAnswersPage(this IPage page) =>
        page.WaitForUrlPathAsync("/routes/add/check-answers");

    public static Task AssertOnRouteDeleteChangeReasonPage(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/delete/reason");

    public static Task AssertOnRouteDeleteCheckYourAnswersPageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/delete/check-answers");

    public static Task AssertOnRouteDetailPageAsync(this IPage page, Guid qualificationId) =>
        page.WaitForUrlPathAsync($"/routes/{qualificationId}/edit/detail");
}
