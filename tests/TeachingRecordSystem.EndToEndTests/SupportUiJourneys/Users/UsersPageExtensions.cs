namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Users;

public static class UsersPageExtensions
{
    public static Task GoToApplicationUsersPageAsync(this IPage page) =>
        page.GotoAsync($"/application-users");

    public static Task GoToUsersPageAsync(this IPage page) =>
        page.GotoAsync($"/users");

    public static Task GoToUsersPageAsync(this IPage page, string keywords) =>
        page.GotoAsync($"/users?keywords={Uri.EscapeDataString(keywords)}");

    public static Task AssertOnUsersPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync($"/users");

    public static Task AssertOnAddUserPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync($"/users/add");

    public static Task AssertOnAddUserConfirmPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync($"/users/add/confirm");

    public static Task AssertOnEditUserPageAsync(this IPage page, Guid userId) =>
        page.WaitForUrlPathAsync($"/users/{userId}");

    public static Task AssertOnEditUserDeactivatePageAsync(this IPage page, Guid userId) =>
        page.WaitForUrlPathAsync($"/users/{userId}/deactivate");

    public static Task AssertOnApplicationUsersPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync($"/application-users");

    public static Task AssertOnAddApplicationUserPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync($"/application-users/add");

    public static Task AssertOnEditApplicationUserPageAsync(this IPage page, Guid applicationUserId) =>
        page.WaitForUrlPathAsync($"/application-users/{applicationUserId}");

    public static Task AssertOnAddApiKeyPageAsync(this IPage page) =>
        page.WaitForUrlPathAsync($"/api-keys/add");

    public static Task AssertOnEditApiKeyPageAsync(this IPage page, Guid apiKeyId) =>
        page.WaitForUrlPathAsync($"/api-keys/{apiKeyId}");
}
