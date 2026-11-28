namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;

public static class InductionsPageExtensions
{
    public static Task GoToPersonInductionPageAsync(this IPage page, Guid personId)
    {
        return page.GotoAsync($"/persons/{personId}/induction");
    }

    public static Task ClickEditInductionStatusPageAsync(this IPage page)
    {
        return page.GetSummaryListRowByKey("Status").ChangeLink.ClickAsync();
    }

    public static Task ClickEditInductionStartDatePageAsync(this IPage page)
    {
        return page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();
    }
    public static Task ClickEditInductionCompletedDatePageAsync(this IPage page)
    {
        return page.GetSummaryListRowByKey("Completion date").ChangeLink.ClickAsync();
    }
    public static Task ClickEditInductionExemptionReasonPageAsync(this IPage page)
    {
        return page.GetSummaryListRowByKey("Exemption reason").ChangeLink.ClickAsync();
    }

    public static Task AssertOnPersonInductionPageAsync(this IPage page, Guid personId)
    {
        return page.WaitForUrlPathAsync($"/persons/{personId}/induction");
    }

    public static Task AssertOnEditInductionStatusPageAsync(this IPage page, Guid personId)
    {
        return page.WaitForUrlPathAsync($"/persons/{personId}/edit-induction/status");
    }

    public static Task AssertOnEditInductionExemptionReasonPageAsync(this IPage page, Guid personId)
    {
        return page.WaitForUrlPathAsync($"/persons/{personId}/edit-induction/exemption-reasons");
    }

    public static Task AssertOnEditInductionStartDatePageAsync(this IPage page, Guid personId)
    {
        return page.WaitForUrlPathAsync($"/persons/{personId}/edit-induction/start-date");
    }

    public static Task AssertOnEditInductionCompletedDatePageAsync(this IPage page, Guid personId)
    {
        return page.WaitForUrlPathAsync($"/persons/{personId}/edit-induction/date-completed");
    }

    public static Task AssertOnEditInductionChangeReasonPageAsync(this IPage page, Guid personId)
    {
        return page.WaitForUrlPathAsync($"/persons/{personId}/edit-induction/reason");
    }

    public static Task AssertOnEditInductionCheckYourAnswersPageAsync(this IPage page, Guid personId)
    {
        return page.WaitForUrlPathAsync($"/persons/{personId}/edit-induction/check-answers");
    }

    public static Task AssertInductionStatusSelectedAsync(this IPage page, InductionStatus status) =>
        Expect(page.GetFieldByName<RadiosLocator>("InductionStatus").GetItemByValue(status.ToString()).Input).ToBeCheckedAsync();

    public static Task SelectStatusAsync(this IPage page, InductionStatus status) =>
        page.GetFieldByName<RadiosLocator>("InductionStatus").GetItemByValue(status.ToString()).Input.CheckAsync();

    public static Task SelectExemptionReasonAsync(this IPage page, Guid exemptionReasonId) =>
        page.GetFieldByName<CheckboxesLocator>("ExemptionReasonIds").GetItemByValue(exemptionReasonId.ToString()).Input.CheckAsync();
}
