using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;
using TeachingRecordSystem.SupportUi.Pages.Persons.PersonDetail.SetStatus;
using TeachingRecordSystem.SupportUi.Pages.RoutesToProfessionalStatus.DeleteRoute;

namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.RoutesToProfessionalStatus;

public class DeleteRouteToProfessionalStatusTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task DeleteRouteToProfessionalStatus()
    {
        var deletionReason = ChangeReasonOption.CreatedInError;
        var person = await TestData.CreatePersonAsync(p => p.WithHoldsRouteToProfessionalStatus(ProfessionalStatusType.QualifiedTeacherStatus));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);

        await page.GetByRole(AriaRole.Link, new() { Name = "Delete route" }).ClickAsync();

        await page.AssertOnRouteDeleteChangeReasonPage(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", deletionReason);
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.No);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDeleteCheckYourAnswersPageAsync(qualificationId);
        await page.GetButtonByText("Confirm and delete route").ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
    }

    [Fact]
    public async Task DeleteRouteToProfessionalStatusProvideAdditionalDetails()
    {
        var deletionReason = ChangeReasonOption.AnotherReason;
        var person = await TestData.CreatePersonAsync(p => p.WithHoldsRouteToProfessionalStatus(ProfessionalStatusType.QualifiedTeacherStatus));
        var personId = person.PersonId;
        var qualificationId = person.Qualifications!.OfType<RouteToProfessionalStatus>().Single().QualificationId;

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonQualificationsPageAsync(person.PersonId);

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);

        await page.GetByRole(AriaRole.Link, new() { Name = "Delete route" }).ClickAsync();

        await page.AssertOnRouteDeleteChangeReasonPage(qualificationId);
        await page.SelectChangeReasonAsync("ChangeReason", deletionReason, "some reason");
        await page.SelectProvideAdditionalInformationAsync("ProvideAdditionalInformation", ProvideMoreInformationOption.Yes, "Some additional information");
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnRouteDeleteCheckYourAnswersPageAsync(qualificationId);
        await page.GetButtonByText("Confirm and delete route").ClickAsync();

        await page.AssertOnPersonQualificationsPageAsync(person.PersonId);
    }
}
