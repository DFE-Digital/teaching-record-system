using TeachingRecordSystem.Core.Services.Persons;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;

public class EditDetailsTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task EditDetails_ChangeName()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetSummaryCardByTitle("Personal details").GetActionByText("Change").ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonNameChangeReason.CorrectingAnError);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetButtonByText("Confirm changes").ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
        await page.AssertFlashMessageAsync(expectedHeader: "Personal details have been updated");
    }

    [Fact]
    public async Task EditDetails_ChangeOtherDetails()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetSummaryCardByTitle("Personal details").GetActionByText("Change").ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonDetailsChangeReason.AnotherReason, "Some reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetButtonByText("Confirm changes").ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
        await page.AssertFlashMessageAsync(expectedHeader: "Personal details have been updated");
    }

    [Fact]
    public async Task EditDetails_ChangeNameAndOtherDetails()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetSummaryCardByTitle("Personal details").GetActionByText("Change").ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonNameChangeReason.CorrectingAnError);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonDetailsChangeReason.AnotherReason, "Some reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetButtonByText("Confirm changes").ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
        await page.AssertFlashMessageAsync(expectedHeader: "Personal details have been updated");
    }

    [Fact]
    public async Task EditDetails_ChangeName_NavigateBack()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetSummaryCardByTitle("Personal details").GetActionByText("Change").ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonNameChangeReason.CorrectingAnError);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.AssertNameInputAsync("Alfred", "The", "Great");
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditDetails_ChangeOtherDetails_NavigateBack()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetSummaryCardByTitle("Personal details").GetActionByText("Change").ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonDetailsChangeReason.AnotherReason, "Some reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.AssertDateInputAsync("DateOfBirth", DateOnly.Parse("1 Nov 1990"));
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditDetails_ChangeNameAndOtherDetails_NavigateBack()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetSummaryCardByTitle("Personal details").GetActionByText("Change").ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonNameChangeReason.CorrectingAnError);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonDetailsChangeReason.AnotherReason, "Some reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.AssertNameInputAsync("Alfred", "The", "Great");
        await page.AssertDateInputAsync("DateOfBirth", DateOnly.Parse("1 Nov 1990"));
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditDetails_CYA_ChangeNameOrReason_WhenNameAndOtherDetailsPreviouslyChanged_ContinuesToCYA()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetSummaryCardByTitle("Personal details").GetActionByText("Change").ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonNameChangeReason.CorrectingAnError);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonDetailsChangeReason.AnotherReason, "Some reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Full name").ChangeLink.ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Reason for name change").ChangeLink.ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Other personal details change").ChangeLink.ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditDetails_CYA_ChangeNameOrReason_WhenNameAndOtherDetailsPreviouslyChanged_NavigatesBackToCYA()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetSummaryCardByTitle("Personal details").GetActionByText("Change").ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonNameChangeReason.CorrectingAnError);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonDetailsChangeReason.AnotherReason, "Some reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Full name").ChangeLink.ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Reason for name change").ChangeLink.ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Other personal details change").ChangeLink.ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditDetails_CYA_ChangeName_WhenNameNotPreviouslyChanged_ContinuesToNameChangeReasonAndThenCYA()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetSummaryCardByTitle("Personal details").GetActionByText("Change").ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonDetailsChangeReason.AnotherReason, "Some reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Full name").ChangeLink.ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonNameChangeReason.CorrectingAnError);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Reason for name change").ChangeLink.ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditDetails_CYA_ChangeOtherDetails_WhenOtherDetailsNotPreviouslyChanged_ContinuesToOtherDetailsChangeReasonAndThenCYA()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetSummaryCardByTitle("Personal details").GetActionByText("Change").ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsNameChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonNameChangeReason.CorrectingAnError);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Full name").ChangeLink.ClickAsync();

        await page.AssertOnPersonEditDetailsPageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("Reason", PersonDetailsChangeReason.AnotherReason, "Some reason");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Other personal details change").ChangeLink.ClickAsync();

        await page.AssertOnPersonEditDetailsOtherDetailsChangeReasonPageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonEditDetailsCheckAnswersPageAsync(person.PersonId);
    }
}
