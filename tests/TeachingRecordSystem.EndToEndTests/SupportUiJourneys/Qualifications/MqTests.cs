using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;
using TeachingRecordSystem.SupportUi.Pages.Mqs.AddMq;
using TeachingRecordSystem.SupportUi.Pages.Mqs.DeleteMq;
using TeachingRecordSystem.SupportUi.Pages.Mqs.EditMq.Provider;
using TeachingRecordSystem.SupportUi.Pages.Mqs.EditMq.Specialism;
using TeachingRecordSystem.SupportUi.Pages.Mqs.EditMq.StartDate;
using TeachingRecordSystem.SupportUi.Pages.Mqs.EditMq.Status;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Qualifications;

public class MqTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task AddMq()
    {
        var person = await TestData.CreatePersonAsync();
        var mqEstablishment = LegacyDataCache.Instance.GetMqEstablishmentByValue("959"); // University of Leeds
        var specialism = LegacyDataCache.Instance.GetMqSpecialismByValue("Hearing");
        var startDate = new DateOnly(2021, 3, 1);
        var result = "Passed";
        var endDate = new DateOnly(2021, 11, 5);
        var personId = person.PersonId;
        var reason = AddMqReasonOption.NewInformationReceived;
        var reasonDetail = TestData.GenerateLoremIpsum();
        var evidenceFileName = "evidence.jpg";
        var evidenceFileMimeType = "image/jpeg";

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(personId);

        await page.AssertOnPersonQualificationsPageAsync(personId);

        await page.GetButtonByText("Add a mandatory qualification").ClickAsync();

        await page.AssertOnAddMqProviderPageAsync();

        await page.FillAsync($"label:text-is('Enter a training provider')", mqEstablishment.Name);

        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddMqSpecialismPageAsync();

        await page.CheckAsync($"label{TextIsSelector(specialism.Name)}");

        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddMqStartDatePageAsync();

        await page.GetFieldByName<DateInputLocator>("StartDate").FillAsync(startDate);

        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddMqStatusPageAsync();

        await page.CheckAsync($"label{TextIsSelector(result.ToString())}");

        await page.GetFieldByName<DateInputLocator>("EndDate").FillAsync(endDate);

        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddMqReasonPageAsync();

        await page.Locator($"label{TextIsSelector(reason.GetDisplayName())}").CheckAsync();
        await page.CheckRadioByLabelAsync("Do you want to provide more information?", "Yes");
        await page.GetCharacterCountByLabel("Enter details").Textarea.FillAsync(reasonDetail);
        await page.CheckRadioByLabelAsync("Do you want to upload evidence?", "Yes");
        await page
            .GetByLabel("Upload a file")
            .SetInputFilesAsync(
                new FilePayload()
                {
                    Name = evidenceFileName,
                    MimeType = evidenceFileMimeType,
                    Buffer = TestData.JpegImage
                });

        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnAddMqCheckAnswersPageAsync();

        await page.GetButtonByText("Confirm and add mandatory qualification").ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);

        await page.AssertFlashMessageAsync("Mandatory qualification added");
    }

    [Fact]
    public async Task EditMqProvider()
    {
        var oldMqEstablishment = LegacyDataCache.Instance.GetMqEstablishmentByValue("959"); // University of Leeds
        var newMqEstablishment = LegacyDataCache.Instance.GetMqEstablishmentByValue("961"); // University of Manchester
        var changeReason = MqChangeProviderReasonOption.ChangeOfTrainingProvider;
        var changeReasonDetail = "My change reason detail";
        var person = await TestData.CreatePersonAsync(b => b.WithMandatoryQualification());
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<MandatoryQualification>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);

        await page.GetSummaryListRowByKey("Training provider").ChangeLink.ClickAsync();

        await page.AssertOnEditMqProviderPageAsync(qualificationId);

        await page.FillAsync($"label:text-is('Training provider')", newMqEstablishment.Name);
        await page.GetButtonByText("Continue").FocusAsync();
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditMqProviderReasonPageAsync(qualificationId);

        await page.CheckAsync($"label{TextIsSelector(changeReason.GetDisplayName())}");
        await page.SelectReasonMoreDetailsAsync("Enter details", true, changeReasonDetail);
        await page.SelectUploadEvidenceAsync(true, "evidence.jpg");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditMqProviderConfirmPageAsync(qualificationId);

        await page.ClickConfirmEditButtonAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);

        await page.AssertFlashMessageAsync("Mandatory qualification changed");
    }

    [Fact]
    public async Task EditMqSpecialism()
    {
        var oldSpecialism = MandatoryQualificationSpecialism.Hearing;
        var newSpecialism = MandatoryQualificationSpecialism.Visual;
        var changeReason = MqChangeSpecialismReasonOption.ChangeOfSpecialism;
        var changeReasonDetail = "My change reason detail";
        var person = await TestData.CreatePersonAsync(b => b.WithMandatoryQualification());
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<MandatoryQualification>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);

        await page.GetSummaryListRowByKey("Specialism").ChangeLink.ClickAsync();

        await page.AssertOnEditMqSpecialismPageAsync(qualificationId);

        await page.IsCheckedAsync($"label{TextIsSelector(oldSpecialism.GetTitle())}");

        await page.CheckAsync($"label{TextIsSelector(newSpecialism.GetTitle())}");

        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditMqSpecialismReasonPageAsync(qualificationId);

        await page.CheckAsync($"label{TextIsSelector(changeReason.GetDisplayName())}");
        await page.SelectReasonMoreDetailsAsync("Enter details", true, changeReasonDetail);
        await page.SelectUploadEvidenceAsync(true, "evidence.jpg");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditMqSpecialismConfirmPageAsync(qualificationId);

        await page.ClickConfirmEditButtonAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);

        await page.AssertFlashMessageAsync("Mandatory qualification changed");
    }

    [Fact]
    public async Task EditMqStartDate()
    {
        var oldStartDate = new DateOnly(2021, 10, 5);
        var newStartDate = new DateOnly(2021, 10, 6);
        var changeReason = MqChangeStartDateReasonOption.ChangeOfStartDate;
        var changeReasonDetail = "My change reason detail";
        var person = await TestData.CreatePersonAsync(b => b.WithMandatoryQualification(q => q.WithStartDate(oldStartDate)));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<MandatoryQualification>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);

        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();

        await page.AssertOnEditMqStartDatePageAsync(qualificationId);

        await page.GetFieldByName<DateInputLocator>("StartDate").FillAsync(newStartDate);

        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditMqStartDateReasonPageAsync(qualificationId);

        await page.CheckAsync($"label{TextIsSelector(changeReason.GetDisplayName())}");
        await page.SelectReasonMoreDetailsAsync("Enter details", true, changeReasonDetail);
        await page.SelectUploadEvidenceAsync(true, "evidence.jpg");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditMqStartDateConfirmPageAsync(qualificationId);

        await page.ClickConfirmEditButtonAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);

        await page.AssertFlashMessageAsync("Mandatory qualification changed");
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task EditMqStatus(
        bool isStatusChange,
        bool isEndDateChange)
    {
        MandatoryQualificationStatus oldStatus;
        MandatoryQualificationStatus newStatus;
        DateOnly? oldEndDate;
        DateOnly? newEndDate;
        string changeReason = "";

        if (isStatusChange)
        {
            if (isEndDateChange)
            {
                oldStatus = MandatoryQualificationStatus.Failed;
                newStatus = MandatoryQualificationStatus.Passed;
                oldEndDate = null;
                newEndDate = new DateOnly(2021, 12, 5);
                changeReason = MqChangeStatusReasonOption.ChangeOfStatus.GetDisplayName()!;
            }
            else
            {
                oldStatus = MandatoryQualificationStatus.InProgress;
                newStatus = MandatoryQualificationStatus.Failed;
                oldEndDate = null;
                newEndDate = null;
                changeReason = MqChangeStatusReasonOption.ChangeOfStatus.GetDisplayName()!;
            }
        }
        else
        {
            oldStatus = MandatoryQualificationStatus.Passed;
            newStatus = MandatoryQualificationStatus.Passed;
            oldEndDate = new DateOnly(2021, 12, 5);
            newEndDate = new DateOnly(2021, 12, 6);
            changeReason = MqChangeEndDateReasonOption.ChangeOfEndDate.GetDisplayName()!;
        }

        var changeReasonDetail = "My change reason detail";
        var person = await TestData.CreatePersonAsync(b => b.WithMandatoryQualification(q => q.WithStatus(oldStatus, oldEndDate)));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<MandatoryQualification>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);

        await page.GetSummaryListRowByKey("Status").ChangeLink.ClickAsync();

        await page.AssertOnEditMqStatusPageAsync(qualificationId);

        if (isStatusChange)
        {
            await page.IsCheckedAsync($"label{TextIsSelector(oldStatus.GetTitle())}");

            await page.CheckAsync($"label{TextIsSelector(newStatus.GetTitle())}");
        }

        if (isEndDateChange)
        {
            await page.GetFieldByName<DateInputLocator>("EndDate").FillAsync(newEndDate!.Value);
        }

        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditMqStatusReasonPageAsync(qualificationId);

        await page.CheckAsync($"label{TextIsSelector(changeReason)}");
        await page.SelectReasonMoreDetailsAsync("Enter details", true, changeReasonDetail);
        await page.SelectUploadEvidenceAsync(true, "evidence.jpg");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditMqStatusConfirmPageAsync(qualificationId);

        await page.ClickConfirmEditButtonAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);

        await page.AssertFlashMessageAsync("Mandatory qualification changed");
    }

    [Fact]
    public async Task DeleteMq()
    {
        var deletionReason = MqDeletionReasonOption.ProviderRequest;
        var deletionReasonDetail = "My deletion reason detail";
        var person = await TestData.CreatePersonAsync(b => b.WithMandatoryQualification());
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<MandatoryQualification>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);

        await page.GetByRole(AriaRole.Link, new() { Name = "Delete qualification" }).ClickAsync();

        await page.AssertOnDeleteMqPageAsync(qualificationId);

        await page.CheckAsync($"label{TextIsSelector(deletionReason.GetDisplayName())}");
        await page.SelectReasonMoreDetailsAsync("Enter details", true, deletionReasonDetail);
        await page.SelectUploadEvidenceAsync(true, "evidence.jpg");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnDeleteMqConfirmPageAsync(qualificationId);

        await page.GetButtonByText("Confirm and delete qualification").ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(personId);

        await page.AssertFlashMessageAsync("Mandatory qualification deleted");
    }
}
