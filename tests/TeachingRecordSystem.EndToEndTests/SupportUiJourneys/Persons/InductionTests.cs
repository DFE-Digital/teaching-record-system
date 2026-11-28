using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.Core.Services.Persons;
using TeachingRecordSystem.EndToEndTests.SupportUiJourneys.RoutesToProfessionalStatus;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;

public class InductionTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task EditInductionStatus_InductionStatusPassed()
    {
        var startDate = new DateOnly(2021, 1, 1);
        var completedDate = startDate.AddDays(1);
        var setStartDate = startDate.AddDays(1).AddMonths(1).AddYears(1);
        var setCompletedDate = setStartDate.AddDays(1);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.RequiredToComplete)));
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionStatusPageAsync();

        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);
        await page.SelectStatusAsync(InductionStatus.Passed);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("StartDate").FillAsync(setStartDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("CompletedDate").FillAsync(setCompletedDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetButtonByText("Confirm induction details").ClickAsync();
        await page.AssertOnPersonInductionPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditInductionStatus_InductionStatusExempt()
    {
        var exemptionReasonId = InductionExemptionReason.ExemptId;
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.RequiredToComplete)));
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionStatusPageAsync();

        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);
        await page.SelectStatusAsync(InductionStatus.Exempt);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionExemptionReasonPageAsync(person.PersonId);
        await page.SelectExemptionReasonAsync(exemptionReasonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditInductionStatusExempt_NavigateBack()
    {
        var exemptionReasonId = InductionExemptionReason.ExemptDataLossOrErrorCriteriaId;
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.RequiredToComplete)));
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionStatusPageAsync();

        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);
        await page.SelectStatusAsync(InductionStatus.Exempt);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionExemptionReasonPageAsync(person.PersonId);
        await page.SelectExemptionReasonAsync(exemptionReasonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionExemptionReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditInductionStatus_NavigateBack()
    {
        var inductionStatusToSelect = InductionStatus.Failed;
        var startDate = new DateOnly(2021, 1, 1);
        var completedDate = startDate.AddDays(1);
        var setStartDate = startDate.AddDays(1).AddMonths(1).AddYears(1);
        var setCompletedDate = setStartDate.AddDays(1);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.Passed)
                    .WithStartDate(startDate)
                    .WithCompletedDate(completedDate)
                ));
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionStatusPageAsync();

        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);
        await page.SelectStatusAsync(inductionStatusToSelect);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("StartDate").FillAsync(setStartDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("CompletedDate").FillAsync(setCompletedDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.AssertDateInputAsync("CompletedDate", setCompletedDate);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.AssertDateInputAsync("StartDate", setStartDate);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);
        await page.AssertInductionStatusSelectedAsync(inductionStatusToSelect);
    }

    [Fact]
    public async Task EditInductionStartDate_NavigateBack()
    {
        var startDate = new DateOnly(2021, 1, 1);
        var completedDate = startDate.AddDays(1);
        var setStartDate = startDate.AddDays(1).AddMonths(1).AddYears(1);
        var setCompletedDate = setStartDate.AddDays(1);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.Passed)
                    .WithStartDate(startDate)
                    .WithCompletedDate(completedDate)
                ));
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionStartDatePageAsync();

        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("StartDate").FillAsync(setStartDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("CompletedDate").FillAsync(setCompletedDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.AssertDateInputAsync("CompletedDate", setCompletedDate);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.AssertDateInputAsync("StartDate", setStartDate);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonInductionPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditInductionCompletedDate_NavigateBack()
    {
        var startDate = new DateOnly(2021, 1, 1);
        var completedDate = startDate.AddDays(1);
        var setCompletedDate = startDate.AddDays(1);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.Passed)
                    .WithStartDate(startDate)
                    .WithCompletedDate(completedDate)
                ));
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionCompletedDatePageAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("CompletedDate").FillAsync(setCompletedDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");

        await page.SelectReasonMoreDetailsAsync(true, TestData.GenerateLoremIpsum(), "Enter details");
        await page.SelectUploadEvidenceAsync(true, "document.jpeg");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.AssertDateInputAsync("CompletedDate", setCompletedDate);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonInductionPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditStartDate_CYA_ChangeStartDateThatInvalidatesCompletedDate_ContinueToCompletedDate()
    {
        var startDate = new DateOnly(2021, 1, 1);
        var completedDate = startDate.AddYears(1);
        var setStartDate = completedDate.AddDays(1);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.Passed)
                    .WithStartDate(startDate)
                    .WithCompletedDate(completedDate)));
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionStartDatePageAsync();

        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("StartDate").FillAsync(setStartDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditInductionStatus_CYA_ChangeAnyFieldOtherThanStatus_ContinueToCYA()
    {
        var startDate = new DateOnly(2021, 1, 1);
        var completedDate = startDate.AddYears(1);
        var setStartDate = startDate.AddDays(1);
        var setCompletedDate = completedDate.AddDays(1);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.RequiredToComplete)));
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionStatusPageAsync();

        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);
        await page.SelectStatusAsync(InductionStatus.Passed);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("StartDate").FillAsync(setStartDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("CompletedDate").FillAsync(setCompletedDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();
        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Completion date").ChangeLink.ClickAsync();
        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Reason details").ChangeLink.ClickAsync();
        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Evidence").ChangeLink.ClickAsync();
        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(true, "evidence.jpg");
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Additional information").ChangeLink.ClickAsync();
        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.SelectReasonMoreDetailsAsync(true, "some details", "Enter details");
        await page.GetButtonByText("Continue").ClickAsync();
        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditInductionStatus_CYA_ChangeStatus_ContinueThroughJourneyToCYA()
    {
        var startDate = new DateOnly(2021, 1, 1);
        var completedDate = startDate.AddYears(1);
        var setStartDate = startDate.AddDays(1);
        var setCompletedDate = completedDate.AddDays(1);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.RequiredToComplete)));

        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionStatusPageAsync();

        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);
        await page.SelectStatusAsync(InductionStatus.Passed);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("StartDate").FillAsync(setStartDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("CompletedDate").FillAsync(setCompletedDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Status").ChangeLink.ClickAsync();

        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditInductionStatus_CYA_ChangeSomething_NavigatesBackToCYA()
    {
        var startDate = new DateOnly(2021, 1, 1);
        var completedDate = startDate.AddYears(1);
        var setStartDate = startDate.AddDays(1);
        var setCompletedDate = completedDate.AddDays(1);
        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.RequiredToComplete)));
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionStatusPageAsync();

        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);

        await page.SelectStatusAsync(InductionStatus.Passed);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("StartDate").FillAsync(startDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.GetFieldByName<DateInputLocator>("CompletedDate").FillAsync(completedDate);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Status").ChangeLink.ClickAsync();
        await page.AssertOnEditInductionStatusPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Start date").ChangeLink.ClickAsync();
        await page.AssertOnEditInductionStartDatePageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Completion date").ChangeLink.ClickAsync();
        await page.AssertOnEditInductionCompletedDatePageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.GetSummaryListRowByKey("Reason details").ChangeLink.ClickAsync();
        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
    }

    [Fact]
    public async Task PersonHasRouteInductionExemption_Edit_NavigateBack()
    {
        var holdsFromDate = new DateOnly(2024, 1, 1);
        var exemptionReasonId = InductionExemptionReason.PassedInductionInNorthernIrelandId;
        var routeType = (await TestData.ReferenceDataCache.GetRouteToProfessionalStatusTypesAsync())
            .Where(r => r.InductionExemptionReasonId == exemptionReasonId)
            .Single();
        var person = await TestData.CreatePersonAsync(personBuilder => personBuilder
            .WithRouteToProfessionalStatus(r => r
                .WithRouteType(routeType.RouteToProfessionalStatusTypeId)
                .WithStatus(RouteToProfessionalStatusStatus.Holds)
                .WithInductionExemption(true)
                .WithHoldsFrom(holdsFromDate))
            .WithInductionStatus(inductionBuilder => inductionBuilder
                .WithStatus(InductionStatus.Exempt)
                .WithExemptionReasons(exemptionReasonId)));
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await Expect(page.GetSummaryListRowByKey("Route induction exemption reason").Value).ToContainTextAsync(routeType.InductionExemptionReason!.Name);

        await page.GetSummaryListRowByKey("Route induction exemption reason").ChangeLink.ClickAsync();

        await page.AssertOnRouteDetailPageAsync(person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonInductionPageAsync(person.PersonId);
    }

    [Fact]
    public async Task EditInductionExemptionReason_NavigateBack()
    {
        var exemptionReasonId = InductionExemptionReason.PassedInductionInIsleOfManId;

        var person = await TestData.CreatePersonAsync(
                personBuilder => personBuilder
                .WithQts()
                .WithInductionStatus(inductionBuilder => inductionBuilder
                    .WithStatus(InductionStatus.Exempt)
                    .WithExemptionReasons(exemptionReasonId))
                );
        var personId = person.PersonId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonInductionPageAsync(personId);
        await page.ClickEditInductionExemptionReasonPageAsync();

        await page.AssertOnEditInductionExemptionReasonPageAsync(person.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.SelectChangeReasonAsync("ChangeReason", PersonInductionChangeReason.AnotherReason);
        await page.GetTextInputByLabel("Enter a reason").Input.FillAsync("A reason for editing induction");
        await page.SelectReasonMoreDetailsAsync(false);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnEditInductionCheckYourAnswersPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionChangeReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnEditInductionExemptionReasonPageAsync(person.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonInductionPageAsync(person.PersonId);
    }
}
