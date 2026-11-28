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

    // Ticks the checkbox for the first task shown and returns its reference
    public static async Task<string> SelectFirstTaskAsync(this IPage page)
    {
        var checkbox = page.Table.Rows.GetByRole(AriaRole.Checkbox).First;
        var supportTaskReference = await checkbox.GetAttributeAsync("value");

        // The checkbox itself sits underneath its label, which is stretched across the row
        await page.ClickAsync($"label[for='{await checkbox.GetAttributeAsync("id")}']");

        return supportTaskReference!;
    }

    // The checkbox itself sits underneath its label, which is stretched across the cell
    public static Task ToggleSelectAllAsync(this IPage page) =>
        page.ClickAsync("label[for='select-all-tasks']");

    public static Task AssertSelectedTaskCountAsync(this IPage page, int count) =>
        Expect(page.GetByText(new Regex($@"(?<!\d){count} task{(count == 1 ? "" : "s")} selected"))).ToBeVisibleAsync();

    public static Task AssertNoTasksSelectedAsync(this IPage page) =>
        Expect(page.GetByText(new Regex(@"\d+ tasks? selected"))).Not.ToBeAttachedAsync();
}
