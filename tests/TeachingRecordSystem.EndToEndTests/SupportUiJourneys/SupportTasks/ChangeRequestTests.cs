namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.SupportTasks;

public class ChangeRequestTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SelectChangeRequestAndApprove(bool isNameChange)
    {
        var person = await TestData.CreatePersonAsync();
        string supportTaskReference;
        if (isNameChange)
        {
            var supportTask = await TestData.CreateChangeNameRequestSupportTaskAsync(
                person.PersonId,
                b => b.WithLastName(TestData.GenerateChangedLastName([person.FirstName, person.MiddleName, person.LastName])));
            supportTaskReference = supportTask.SupportTaskReference;
        }
        else
        {
            var supportTask = await TestData.CreateChangeDateOfBirthRequestSupportTaskAsync(
                person.PersonId,
                b => b.WithDateOfBirth(TestData.GenerateChangedDateOfBirth(person.DateOfBirth!.Value)));
            supportTaskReference = supportTask.SupportTaskReference;
        }

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GotoAsync("/support-tasks/change-requests");

        await page.AssertOnChangeRequestsPageAsync();

        await page.GetByRole(AriaRole.Link, new() { Name = $"{person.FirstName} {person.MiddleName} {person.LastName}", Exact = true }).ClickAsync();

        await page.AssertOnChangeRequestDetailPageAsync(supportTaskReference);

        await page.GetButtonByText("Accept change").ClickAsync();

        await page.AssertOnAcceptChangeRequestPageAsync(supportTaskReference);

        await page.GetButtonByText("Confirm").ClickAsync();

        await page.AssertOnChangeRequestsPageAsync();

        await page.AssertFlashMessageAsync("The request has been accepted");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SelectChangeRequestAndReject(bool isNameChange)
    {
        var person = await TestData.CreatePersonAsync();
        string supportTaskReference;
        if (isNameChange)
        {
            var supportTask = await TestData.CreateChangeNameRequestSupportTaskAsync(
                person.PersonId,
                b => b.WithLastName(TestData.GenerateChangedLastName([person.FirstName, person.MiddleName, person.LastName])));
            supportTaskReference = supportTask.SupportTaskReference;
        }
        else
        {
            var supportTask = await TestData.CreateChangeDateOfBirthRequestSupportTaskAsync(
                person.PersonId,
                b => b.WithDateOfBirth(TestData.GenerateChangedDateOfBirth(person.DateOfBirth!.Value)));
            supportTaskReference = supportTask.SupportTaskReference;
        }

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GotoAsync("/support-tasks/change-requests");

        await page.AssertOnChangeRequestsPageAsync();

        await page.GetByRole(AriaRole.Link, new() { Name = $"{person.FirstName} {person.MiddleName} {person.LastName}", Exact = true }).ClickAsync();

        await page.AssertOnChangeRequestDetailPageAsync(supportTaskReference);

        await page.GetButtonByText("Reject change").ClickAsync();

        await page.AssertOnRejectChangeRequestPageAsync(supportTaskReference);

        await page.ClickRadioByLabelAsync("Request and proof don’t match");

        await page.GetButtonByText("Reject").ClickAsync();

        await page.AssertOnChangeRequestsPageAsync();

        await page.AssertFlashMessageAsync("The request has been rejected");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SelectChangeRequestAndCancel(bool isNameChange)
    {
        var person = await TestData.CreatePersonAsync();
        string supportTaskReference;
        if (isNameChange)
        {
            var supportTask = await TestData.CreateChangeNameRequestSupportTaskAsync(
                person.PersonId,
                b => b.WithLastName(TestData.GenerateChangedLastName([person.FirstName, person.MiddleName, person.LastName])));
            supportTaskReference = supportTask.SupportTaskReference;
        }
        else
        {
            var supportTask = await TestData.CreateChangeDateOfBirthRequestSupportTaskAsync(
                person.PersonId,
                b => b.WithDateOfBirth(TestData.GenerateChangedDateOfBirth(person.DateOfBirth!.Value)));
            supportTaskReference = supportTask.SupportTaskReference;
        }

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GotoAsync("/support-tasks/change-requests");

        await page.GetByRole(AriaRole.Link, new() { Name = $"{person.FirstName} {person.MiddleName} {person.LastName}", Exact = true }).ClickAsync();

        await page.AssertOnChangeRequestDetailPageAsync(supportTaskReference);

        await page.GetButtonByText("Reject change").ClickAsync();

        await page.AssertOnRejectChangeRequestPageAsync(supportTaskReference);

        await page.ClickRadioByLabelAsync("Change no longer required");

        await page.GetButtonByText("Reject").ClickAsync();

        await page.AssertOnChangeRequestsPageAsync();

        await page.AssertFlashMessageAsync("The request has been cancelled");
    }
}
