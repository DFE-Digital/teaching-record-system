using TeachingRecordSystem.Core.Models.SupportTasks;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.SupportTasks;

public class OneLoginUserIdVerificationTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task VerifyAndMatch()
    {
        var matchedPerson = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber().WithEmailAddress());

        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);

        var supportTask = await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
            oneLoginUser.Subject, t => t
                .WithStatedFirstName(matchedPerson.FirstName)
                .WithStatedLastName(matchedPerson.LastName)
                .WithStatedDateOfBirth(matchedPerson.DateOfBirth!.Value)
                .WithStatedTrn(matchedPerson.Trn));
        var taskData = supportTask.GetData<OneLoginUserIdVerificationData>();
        var firstName = taskData.StatedFirstName;
        var lastName = taskData.StatedLastName;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GotoAsync("/support-tasks/one-login-user-matching/id-verification");

        await page.ClickAsync($".trs-task-link__name{TextIsSelector($"{firstName} {lastName}")}");
        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/verify");

        await page.ClickRadioByLabelAsync("Yes, verify and find a matching record (if applicable)");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-connect");
        await page.GetButtonByText("Confirm and connect account").ClickAsync();

        await page.WaitForUrlPathAsync("/support-tasks/one-login-user-matching/id-verification");
    }

    [Fact]
    public async Task VerifyAndNoMatch()
    {
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);

        var supportTask = await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(oneLoginUser.Subject);
        var taskData = supportTask.GetData<OneLoginUserIdVerificationData>();
        var firstName = taskData.StatedFirstName;
        var lastName = taskData.StatedLastName;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GotoAsync("/support-tasks/one-login-user-matching/id-verification");

        await page.ClickAsync($".trs-task-link__name{TextIsSelector($"{firstName} {lastName}")}");
        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/verify");

        await page.ClickRadioByLabelAsync("Yes, verify and find a matching record (if applicable)");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/no-matches");
        await page.GetButtonByText("Confirm").ClickAsync();

        await page.WaitForUrlPathAsync("/support-tasks/one-login-user-matching/id-verification");
    }

    [Fact]
    public async Task VerifyAndNotConnecting()
    {
        var matchedPerson1 = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber().WithEmailAddress());
        await TestData.CreatePersonAsync(p => p
            .WithFirstName(matchedPerson1.FirstName)
            .WithLastName(matchedPerson1.LastName)
            .WithDateOfBirth(matchedPerson1.DateOfBirth!.Value)
            .WithNationalInsuranceNumber(matchedPerson1.NationalInsuranceNumber!));

        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);

        var supportTask = await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
            oneLoginUser.Subject, t => t
                .WithStatedFirstName(matchedPerson1.FirstName)
                .WithStatedLastName(matchedPerson1.LastName)
                .WithStatedDateOfBirth(matchedPerson1.DateOfBirth!.Value)
                .WithStatedTrn(matchedPerson1.Trn));
        var taskData = supportTask.GetData<OneLoginUserIdVerificationData>();
        var firstName = taskData.StatedFirstName;
        var lastName = taskData.StatedLastName;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GotoAsync("/support-tasks/one-login-user-matching/id-verification");

        await page.ClickAsync($".trs-task-link__name{TextIsSelector($"{firstName} {lastName}")}");
        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/verify");

        await page.ClickRadioByLabelAsync("Yes, verify and find a matching record (if applicable)");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-connect");
        await page.GetButtonByText("Cancel").ClickAsync();
        await page.WaitForUrlPathAsync("/support-tasks/one-login-user-matching/id-verification");
    }

    [Fact]
    public async Task Reject()
    {
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);

        var supportTask = await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(oneLoginUser.Subject);
        var taskData = supportTask.GetData<OneLoginUserIdVerificationData>();
        var firstName = taskData.StatedFirstName;
        var lastName = taskData.StatedLastName;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GotoAsync("/support-tasks/one-login-user-matching/id-verification");

        await page.ClickAsync($".trs-task-link__name{TextIsSelector($"{firstName} {lastName}")}");

        await page.ClickRadioByLabelAsync("No, reject this request");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/reject");
        await page.ClickRadioByLabelAsync("The proof of identity does not match the request details");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-reject");
        await page.GetButtonByText("Confirm and reject request").ClickAsync();

        await page.WaitForUrlPathAsync("/support-tasks/one-login-user-matching/id-verification");
    }

    [Fact]
    public async Task StartVerifyAndComeBackLater()
    {
        var matchedPerson1 = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber().WithEmailAddress());
        await TestData.CreatePersonAsync(p => p.WithFirstName(matchedPerson1.FirstName).WithLastName(matchedPerson1.LastName).WithNationalInsuranceNumber(matchedPerson1.NationalInsuranceNumber!));
        await TestData.CreatePersonAsync(p => p
            .WithFirstName(matchedPerson1.FirstName)
            .WithLastName(matchedPerson1.LastName)
            .WithDateOfBirth(matchedPerson1.DateOfBirth!.Value)
            .WithNationalInsuranceNumber(matchedPerson1.NationalInsuranceNumber!));

        var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: false);

        var supportTask = await TestData.CreateOneLoginUserIdVerificationSupportTaskAsync(
            oneLoginUser.Subject, t => t
                .WithStatedFirstName(matchedPerson1.FirstName)
                .WithStatedLastName(matchedPerson1.LastName)
                .WithStatedDateOfBirth(matchedPerson1.DateOfBirth!.Value));
        var taskData = supportTask.GetData<OneLoginUserIdVerificationData>();
        var firstName = taskData.StatedFirstName;
        var lastName = taskData.StatedLastName;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GotoAsync("/support-tasks/one-login-user-matching/id-verification");

        await page.ClickAsync($".trs-task-link__name{TextIsSelector($"{firstName} {lastName}")}");
        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/verify");

        await page.ClickRadioByLabelAsync("Yes, verify and find a matching record (if applicable)");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches");
        await page.ClickRadioByLabelAsync("Connect it to Record A", exact: false);
        await page.GetButtonByText("Save and come back later").ClickAsync();

        // With SupportTaskDashboard feature flag enabled, should redirect to the Manage Task page
        await page.WaitForUrlPathAsync($"/support-tasks/{supportTask.SupportTaskReference}");

        // Navigate back to the list and re-start the journey to check the saved values were persisted
        await page.GotoAsync("/support-tasks/one-login-user-matching/id-verification");

        await page.ClickAsync($".trs-task-link__name{TextIsSelector($"{firstName} {lastName}")}");
        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/verify");

        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/matches");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.WaitForUrlPathAsync($"/support-tasks/one-login-user-matching/{supportTask.SupportTaskReference}/resolve/confirm-connect");
        await page.GetButtonByText("Confirm and connect account").ClickAsync();

        await page.WaitForUrlPathAsync("/support-tasks/one-login-user-matching/id-verification");
    }
}
