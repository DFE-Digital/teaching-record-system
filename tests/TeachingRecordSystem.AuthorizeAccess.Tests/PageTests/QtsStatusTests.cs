using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using static TeachingRecordSystem.AuthorizeAccess.SignInJourneyCoordinator.Vtrs;

namespace TeachingRecordSystem.AuthorizeAccess.Tests.PageTests;

public class QtsStatusTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public Task Get_ValidRequest_RendersExpectedContent(bool haveExistingValueInState) =>
        WithJourneyCoordinatorAsync(
            CreateSignInJourneyState,
            async coordinator =>
            {
                // Arrange
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceStateAsync(coordinator, oneLoginUser);

                if (haveExistingValueInState)
                {
                    coordinator.UpdateState(s => s.SetQts(true));
                }

                var request = new HttpRequestMessage(HttpMethod.Get, JourneyUrls.QtsStatus(coordinator.InstanceId));

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                await Assert.HtmlResponseAsync(response);
            });

    [Fact]
    public Task Post_HaveQtsNotAnswered_RendersError() =>
        WithJourneyCoordinatorAsync(
            CreateSignInJourneyState,
            async coordinator =>
            {
                // Arrange
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceStateAsync(coordinator, oneLoginUser);

                var request = new FormSubmission(JourneyUrls.QtsStatus(coordinator.InstanceId)) { }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                var doc = await Assert.HtmlResponseAsync(response, 400);
                Assert.FieldHasError(doc, "HaveQts", "Select yes if you have qualified teacher status (QTS)");
            });

    [Fact]
    public Task Post_HaveQtsNo_UpdatesStateAndRedirectsToCheckAnswersPage() =>
        WithJourneyCoordinatorAsync(
            CreateSignInJourneyState,
            async coordinator =>
            {
                // Arrange
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceStateAsync(coordinator, oneLoginUser);

                var request = new FormSubmission(JourneyUrls.QtsStatus(coordinator.InstanceId)) { { "HaveQts", bool.FalseString } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                Assert.RedirectsTo(response, JourneyUrls.CheckAnswers(coordinator.InstanceId));

                var state = coordinator.State;
                Assert.False(state.HaveQts);
            });

    [Fact]
    public Task Post_HaveQtsYes_UpdatesStateAndRedirectsToQtsDetailsPage() =>
        WithJourneyCoordinatorAsync(
            CreateSignInJourneyState,
            async coordinator =>
            {
                // Arrange
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceStateAsync(coordinator, oneLoginUser);

                var request = new FormSubmission(JourneyUrls.QtsStatus(coordinator.InstanceId)) { { "HaveQts", bool.TrueString } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                Assert.RedirectsTo(response, JourneyUrls.QtsDetails(coordinator.InstanceId));

                var state = coordinator.State;
                Assert.True(state.HaveQts);
            });

    private async Task SetupInstanceStateAsync(SignInJourneyCoordinator coordinator, OneLoginUser oneLoginUser)
    {
        var ticket = CreateOneLoginAuthenticationTicket(vtr: AuthenticationOnly, oneLoginUser);
        await coordinator.OnOneLoginCallbackAsync(ticket);
        AddUrlToPath(coordinator, StepUrls.NotFound);
        AddUrlToPath(coordinator, StepUrls.QtsStatus);
    }
}
