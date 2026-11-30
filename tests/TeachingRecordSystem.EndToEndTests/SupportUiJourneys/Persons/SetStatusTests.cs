using TeachingRecordSystem.Core.Services.Persons;
using TeachingRecordSystem.SupportUi.Pages.Persons.PersonDetail.SetStatus;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;

public class SetStatusTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task Deactivate()
    {
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Ethelred")
            .WithMiddleName("The")
            .WithLastName("Unready"));

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetButtonByText("Deactivate record").ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.SelectChangeReasonAsync("DeactivateReason", PersonDeactivateReason.ProblemWithTheRecord);
        await page.SelectProvideAdditionalInformationAsync("ProvideMoreInformation", ProvideMoreInformationOption.Yes, "Reason for de-activation");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.GetButtonByText("Confirm and deactivate record").ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
        await page.AssertFlashMessageAsync(expectedHeader: "Ethelred The Unready’s record has been deactivated");
    }

    [Fact]
    public async Task Reactivate()
    {
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Ethelred")
            .WithMiddleName("The")
            .WithLastName("Unready"));

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(person);
            person.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetButtonByText("Reactivate record").ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Active);
        await page.SelectChangeReasonAsync("ReactivateReason", PersonReactivateReason.DeactivatedByMistake);
        await page.SelectProvideAdditionalInformationAsync("ProvideMoreInformation", ProvideMoreInformationOption.Yes, "Reason for re-activation is a mistake");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Active);
        await page.GetButtonByText("Confirm and reactivate record").ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
        await page.AssertFlashMessageAsync(expectedHeader: "Ethelred The Unready’s record has been reactivated");
    }

    [Fact]
    public async Task Deactivate_NavigateBack()
    {
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Ethelred")
            .WithMiddleName("The")
            .WithLastName("Unready"));

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetButtonByText("Deactivate record").ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.SelectChangeReasonAsync("DeactivateReason", PersonDeactivateReason.ProblemWithTheRecord);
        await page.SelectProvideAdditionalInformationAsync("ProvideMoreInformation", ProvideMoreInformationOption.Yes, "Reason for de-activation");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
    }

    [Fact]
    public async Task Reactivate_NavigateBack()
    {
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Ethelred")
            .WithMiddleName("The")
            .WithLastName("Unready"));

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(person);
            person.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetButtonByText("Reactivate record").ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Active);
        await page.SelectChangeReasonAsync("ReactivateReason", PersonReactivateReason.DeactivatedByMistake);
        await page.SelectProvideAdditionalInformationAsync("ProvideMoreInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Active);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Active);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
    }

    [Fact]
    public async Task Deactivate_CYA_ChangeReason_ContinuesToCYA()
    {
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Ethelred")
            .WithMiddleName("The")
            .WithLastName("Unready"));

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetButtonByText("Deactivate record").ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.SelectChangeReasonAsync("DeactivateReason", PersonDeactivateReason.ProblemWithTheRecord);
        await page.SelectProvideAdditionalInformationAsync("ProvideMoreInformation", ProvideMoreInformationOption.Yes, "Reason for de-activation");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Deactivated);

        await page.GetSummaryListRowByKey("Reason").ChangeLink.ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Deactivated);
    }

    [Fact]
    public async Task Reactivate_CYA_ChangeReason_ContinuesToCYA()
    {
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Ethelred")
            .WithMiddleName("The")
            .WithLastName("Unready"));

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(person);
            person.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetButtonByText("Reactivate record").ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Active);
        await page.SelectChangeReasonAsync("ReactivateReason", PersonReactivateReason.DeactivatedByMistake);
        await page.SelectProvideAdditionalInformationAsync("ProvideMoreInformation", ProvideMoreInformationOption.Yes, "Reason for re-activation is a mistake");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Active);
        await page.GetSummaryListRowByKey("Reason").ChangeLink.ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Active);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Active);
    }

    [Fact]
    public async Task Deactivate_CYA_NavigatesBackToCYA()
    {
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Ethelred")
            .WithMiddleName("The")
            .WithLastName("Unready"));

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetButtonByText("Deactivate record").ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.SelectChangeReasonAsync("DeactivateReason", PersonDeactivateReason.ProblemWithTheRecord);
        await page.SelectProvideAdditionalInformationAsync("ProvideMoreInformation", ProvideMoreInformationOption.Yes, "Reason for de-activation");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.GetSummaryListRowByKey("Reason").ChangeLink.ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Deactivated);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
    }

    [Fact]
    public async Task Reactivate_CYA_NavigatesBackToCYA()
    {
        var person = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Ethelred")
            .WithMiddleName("The")
            .WithLastName("Unready"));

        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(person);
            person.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person.PersonId);
        await page.GetButtonByText("Reactivate record").ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Active);
        await page.SelectChangeReasonAsync("ReactivateReason", PersonReactivateReason.DeactivatedByMistake);
        await page.SelectProvideAdditionalInformationAsync("ProvideMoreInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Active);
        await page.GetSummaryListRowByKey("Reason").ChangeLink.ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Active);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonSetStatusCheckAnswersPageAsync(person.PersonId, PersonStatus.Active);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonSetStatusChangeReasonPageAsync(person.PersonId, PersonStatus.Active);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person.PersonId);
    }
}
