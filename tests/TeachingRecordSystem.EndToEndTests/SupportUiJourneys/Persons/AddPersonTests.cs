using System.Text.RegularExpressions;
using TeachingRecordSystem.Core.Services.Persons;
using TeachingRecordSystem.SupportUi.Pages.Persons.PersonDetail.SetStatus;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;

public class AddPersonTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task AddPerson_Success()
    {
        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonAddPersonPageAsync();

        await page.AssertOnAddPersonPersonalDetailsPageAsync();
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddPersonReasonPageAsync();
        await page.SelectChangeReasonAsync("Reason", PersonCreateReason.MandatoryQualification);

        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.Yes, "this is a test");

        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddPersonCheckAnswersPageAsync();
        await page.GetButtonByText("Confirm and create record").ClickAsync();

        await page.WaitForURLAsync(new Regex(@"/persons/[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}"));
        await page.AssertFlashMessageAsync(expectedHeader: "Record created for Alfred The Great");
    }

    [Fact]
    public async Task AddPerson_NavigateBack()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonAddPersonPageAsync();

        await page.AssertOnAddPersonPersonalDetailsPageAsync();
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddPersonReasonPageAsync();
        await page.SelectChangeReasonAsync("Reason", PersonCreateReason.MandatoryQualification);
        await page.SelectUploadEvidenceAsync(false);
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);

        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddPersonCheckAnswersPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnAddPersonReasonPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnAddPersonPersonalDetailsPageAsync();
        await page.AssertNameInputAsync("Alfred", "The", "Great");
    }

    [Fact]
    public async Task AddPerson_CYA_ChangeDetailsOrReason_ContinuesToCYA()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonAddPersonPageAsync();

        await page.AssertOnAddPersonPersonalDetailsPageAsync();
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddPersonReasonPageAsync();
        await page.SelectChangeReasonAsync("Reason", PersonCreateReason.MandatoryQualification);
        await page.SelectUploadEvidenceAsync(false);
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddPersonCheckAnswersPageAsync();
        await page.GetSummaryListRowByKey("Full name").ChangeLink.ClickAsync();

        await page.AssertOnAddPersonPersonalDetailsPageAsync();
        await page.FillNameInputsAsync("Megan", "Thee", "Stallion");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddPersonCheckAnswersPageAsync();
        await page.GetSummaryListRowByKey("Reason").ChangeLink.ClickAsync();

        await page.AssertOnAddPersonReasonPageAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddPersonCheckAnswersPageAsync();
    }

    [Fact]
    public async Task AddPerson_CYA_ChangeDetailsOrReason_NavigatesBackToCYA()
    {
        var person = await TestData.CreatePersonAsync();

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonAddPersonPageAsync();

        await page.AssertOnAddPersonPersonalDetailsPageAsync();
        await page.FillNameInputsAsync("Alfred", "The", "Great");
        await page.GetFieldByName<DateInputLocator>("DateOfBirth").FillAsync(DateOnly.Parse("1 Nov 1990"));
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddPersonReasonPageAsync();
        await page.SelectChangeReasonAsync("Reason", PersonCreateReason.MandatoryQualification);
        await page.SelectUploadEvidenceAsync(false);
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddPersonCheckAnswersPageAsync();
        await page.GetSummaryListRowByKey("Full name").ChangeLink.ClickAsync();

        await page.AssertOnAddPersonPersonalDetailsPageAsync();
        await page.FillNameInputsAsync("Megan", "Thee", "Stallion");
        await page.BackLink.ClickAsync();

        await page.AssertOnAddPersonCheckAnswersPageAsync();
        await page.GetSummaryListRowByKey("Reason").ChangeLink.ClickAsync();

        await page.AssertOnAddPersonReasonPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnAddPersonCheckAnswersPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnAddPersonReasonPageAsync();
        await page.BackLink.ClickAsync();

        await page.AssertOnAddPersonPersonalDetailsPageAsync();
        await page.AssertNameInputAsync("Alfred", "The", "Great");
    }
}
