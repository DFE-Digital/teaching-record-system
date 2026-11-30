using System.Globalization;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.SupportTasks;

public class TeacherPensionsSupportTasks(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task KeepAsSeparateRecord()
    {
        var fileName = "SomeFileName.txt";
        long integrationTransactionId = 1;
        var now = DateTime.UtcNow;

        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber());
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x
            .WithFirstName(person.FirstName)
            .WithLastName(person.LastName)
            .WithNationalInsuranceNumber(person.NationalInsuranceNumber!)
            .WithPreviousNames((TestData.GenerateFirstName(), TestData.GenerateMiddleName(), TestData.GenerateLastName(), new DateTime(2020, 1, 10).ToUniversalTime())));
        var duplicatePerson2 = await TestData.CreatePersonAsync(x => x.WithFirstName(person.FirstName).WithLastName(person.LastName).WithNationalInsuranceNumber(person.NationalInsuranceNumber!));
        var request = new HttpRequestMessage(HttpMethod.Get, "/support-tasks/teacher-pensions?_f=1");
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId, duplicatePerson2.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData(fileName, integrationTransactionId);
                s.WithCreatedOn(now);
            });

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();
        await page.GoToTeacherPensionsSupportTasks();
        await page.AssertOnTeachersPensionsSupportTasksPageAsync();

        await page.GetByRole(AriaRole.Link, new() { Name = $"{person.FirstName} {person.MiddleName} {person.LastName}", Exact = true }).ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskMatchesPageAsync(supportTask.SupportTaskReference);

        await page.ClickRadioByLabelAsync("Keep it as a separate record");
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskKeepSeparatePageAsync(supportTask.SupportTaskReference);

        await page.ClickRadioByLabelAsync("The records do not match");
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskConfirmKeepSeparatePageAsync(supportTask.SupportTaskReference);

        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTasksPageAsync();
        await page.AssertFlashMessageAsync("Teachers’ Pensions duplicate task completed", "The records were not merged.");
    }

    [Fact]
    public async Task CancelConfirmKeepAsSeparateRecord()
    {
        var fileName = "SomeFileName.txt";
        long integrationTransactionId = 1;
        var now = DateTime.UtcNow;

        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber());
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x.WithFirstName(person.FirstName).WithLastName(person.LastName).WithNationalInsuranceNumber(person.NationalInsuranceNumber!));
        var duplicatePerson2 = await TestData.CreatePersonAsync(x => x.WithFirstName(person.FirstName).WithLastName(person.LastName).WithNationalInsuranceNumber(person.NationalInsuranceNumber!));
        var request = new HttpRequestMessage(HttpMethod.Get, "/support-tasks/teacher-pensions?_f=1");
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId, duplicatePerson2.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData(fileName, integrationTransactionId);
                s.WithCreatedOn(now);
            });

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();
        await page.GoToTeacherPensionsSupportTasks();
        await page.AssertOnTeachersPensionsSupportTasksPageAsync();

        await page.GetByRole(AriaRole.Link, new() { Name = $"{person.FirstName} {person.MiddleName} {person.LastName}", Exact = true }).ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskMatchesPageAsync(supportTask.SupportTaskReference);

        await page.ClickRadioByLabelAsync("Keep it as a separate record");
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskKeepSeparatePageAsync(supportTask.SupportTaskReference);

        await page.ClickRadioByLabelAsync("The records do not match");
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskConfirmKeepSeparatePageAsync(supportTask.SupportTaskReference);

        await page.GetButtonByText("Cancel").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTasksPageAsync();
    }

    [Fact]
    public async Task MergeRecord()
    {
        var fileName = "SomeFileName.txt";
        long integrationTransactionId = 1;
        var now = DateTime.UtcNow;

        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber());
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x.WithFirstName(person.FirstName).WithLastName(person.LastName).WithNationalInsuranceNumber(person.NationalInsuranceNumber!));

        var request = new HttpRequestMessage(HttpMethod.Get, "/support-tasks/teacher-pensions?_f=1");
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData(fileName, integrationTransactionId);
                s.WithCreatedOn(now);
            });

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();
        await page.GoToTeacherPensionsSupportTasks();
        await page.AssertOnTeachersPensionsSupportTasksPageAsync();

        await page.GetByRole(AriaRole.Link, new() { Name = $"{person.FirstName} {person.MiddleName} {person.LastName}", Exact = true }).ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskMatchesPageAsync(supportTask.SupportTaskReference);

        await page.ClickRadioByLabelAsync("Merge it with Record A");
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskMergePageAsync(supportTask.SupportTaskReference);

        await page.ClickRadioByLabelAsync($"{duplicatePerson1.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat, CultureInfo.InvariantCulture)}");
        await page.SelectUploadEvidenceAsync(false); //no evidence
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskResolveCheckAnswersPageAsync(supportTask.SupportTaskReference);

        await page.GetButtonByText("Confirm and merge records").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTasksPageAsync();
        await page.AssertFlashMessageAsync("Teachers’ Pensions duplicate task completed");
    }

    [Fact]
    public async Task CancelCheckAnswersMergeRecord()
    {
        var fileName = "SomeFileName.txt";
        long integrationTransactionId = 1;
        var now = DateTime.UtcNow;

        var person = await TestData.CreatePersonAsync(x => x.WithNationalInsuranceNumber());
        var duplicatePerson1 = await TestData.CreatePersonAsync(x => x.WithFirstName(person.FirstName).WithLastName(person.LastName).WithNationalInsuranceNumber(person.NationalInsuranceNumber!));

        var request = new HttpRequestMessage(HttpMethod.Get, "/support-tasks/teacher-pensions?_f=1");
        var user = await TestData.CreateUserAsync();
        var supportTask = await TestData.CreateTeacherPensionsPotentialDuplicateTaskAsync(
            person.PersonId,
            user.UserId,
            s =>
            {
                s.WithMatchedPersons(duplicatePerson1.PersonId);
                s.WithLastName(person.LastName);
                s.WithFirstName(person.FirstName);
                s.WithMiddleName(person.MiddleName);
                s.WithNationalInsuranceNumber(person.NationalInsuranceNumber);
                s.WithGender(person.Gender);
                s.WithDateOfBirth(person.DateOfBirth!.Value);
                s.WithSupportTaskData(fileName, integrationTransactionId);
                s.WithCreatedOn(now);
            });

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();
        await page.GoToTeacherPensionsSupportTasks();
        await page.AssertOnTeachersPensionsSupportTasksPageAsync();

        await page.GetByRole(AriaRole.Link, new() { Name = $"{person.FirstName} {person.MiddleName} {person.LastName}", Exact = true }).ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskMatchesPageAsync(supportTask.SupportTaskReference);

        await page.ClickRadioByLabelAsync("Merge it with Record A");
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskMergePageAsync(supportTask.SupportTaskReference);

        await page.ClickRadioByLabelAsync($"{duplicatePerson1.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat, CultureInfo.InvariantCulture)}");
        await page.SelectUploadEvidenceAsync(false); //no evidence
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTaskResolveCheckAnswersPageAsync(supportTask.SupportTaskReference);

        await page.GetButtonByText("Cancel").ClickAsync();
        await page.AssertOnTeachersPensionsSupportTasksPageAsync();
    }
}
