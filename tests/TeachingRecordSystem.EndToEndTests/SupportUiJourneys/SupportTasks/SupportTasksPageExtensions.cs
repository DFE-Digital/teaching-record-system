using System.Text.RegularExpressions;
namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.SupportTasks;

public static class SupportTasksPageExtensions
{
    public static Task AssertOnChangeRequestsPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync("/support-tasks/change-requests");

    public static Task AssertOnChangeRequestDetailPageAsync(this IPage page, string caseReference) =>
        page.WaitForUrlPathAsync($"/support-tasks/change-requests/{caseReference}");

    public static Task AssertOnAcceptChangeRequestPageAsync(this IPage page, string caseReference) =>
        page.WaitForUrlPathAsync($"/support-tasks/change-requests/{caseReference}/accept");

    public static Task AssertOnRejectChangeRequestPageAsync(this IPage page, string caseReference) =>
        page.WaitForUrlPathAsync($"/support-tasks/change-requests/{caseReference}/reject");

    // Clicks the checkbox for the first task shown, which ticks it or, if it's already ticked, unticks it, and returns
    // the task's reference
    public static async Task<string> SelectFirstTaskAsync(this IPage page)
    {
        var checkbox = page.Table.Rows.GetByRole(AriaRole.Checkbox).First;
        var supportTaskReference = await checkbox.GetAttributeAsync("value");

        await checkbox.ClickAsync();

        return supportTaskReference!;
    }

    public static Task ToggleSelectAllAsync(this IPage page) =>
        page.GetByLabel("Select all tasks on this page").ClickAsync();

    // A task's link is named by its subject followed by its reference
    public static ILocator GetTaskLinkBySubject(this IPage page, string subject) =>
        page.GetByRole(AriaRole.Link).Filter(new() { Has = page.GetByText(subject, new() { Exact = true }) });

    public static Task AssertSelectedTaskCountAsync(this IPage page, int count) =>
        Expect(page.GetByText(new Regex($@"(?<!\d){count} task{(count == 1 ? "" : "s")} selected"))).ToBeVisibleAsync();

    public static Task AssertNoTasksSelectedAsync(this IPage page) =>
        Expect(page.GetByText(new Regex(@"\d+ tasks? selected"))).Not.ToBeAttachedAsync();
}
