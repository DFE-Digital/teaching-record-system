using System.Diagnostics;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using static TeachingRecordSystem.AuthorizeAccess.SignInJourneyCoordinator.Vtrs;

namespace TeachingRecordSystem.AuthorizeAccess.Tests.PageTests;

public class TrnTests(HostFixture hostFixture) : TestBase(hostFixture)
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

                await SetupInstanceForVerifiedUserStateAsync(coordinator, oneLoginUser);

                var existingTrn = haveExistingValueInState ? "0000000" : null;

                coordinator.UpdateState(state =>
                {
                    if (existingTrn is not null)
                    {
                        state.SetTrn(true, existingTrn);
                    }
                });

                var request = new HttpRequestMessage(HttpMethod.Get, JourneyUrls.Trn(coordinator.InstanceId));

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                var doc = await Assert.HtmlResponseAsync(response);
                Assert.Equal(existingTrn, doc.GetElementById("Trn")?.GetAttribute("value"));
            });

    [Fact]
    public Task Post_HaveTrnNotAnswered_RendersError() =>
        WithJourneyCoordinatorAsync(
            CreateSignInJourneyState,
            async coordinator =>
            {
                // Arrange
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceForVerifiedUserStateAsync(coordinator, oneLoginUser);

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                var doc = await Assert.HtmlResponseAsync(response, 400);
                Assert.FieldHasError(doc, "HaveTrn", "Select yes if you have a teacher reference number");
            });

    [Fact]
    public Task Post_EmptyTrn_RendersError() =>
        WithJourneyCoordinatorAsync(
            CreateSignInJourneyState,
            async coordinator =>
            {
                // Arrange
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceForVerifiedUserStateAsync(coordinator, oneLoginUser);

                var trn = "";

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.TrueString }, { "Trn", trn } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                var doc = await Assert.HtmlResponseAsync(response, 400);
                Assert.FieldHasError(doc, "Trn", "Enter your teacher reference number");
            });

    [Fact]
    public Task Post_InvalidTrn_RendersError() =>
        WithJourneyCoordinatorAsync(
            CreateSignInJourneyState,
            async coordinator =>
            {
                // Arrange
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceForVerifiedUserStateAsync(coordinator, oneLoginUser);

                var trn = "xxx";

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.TrueString }, { "Trn", trn } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                var doc = await Assert.HtmlResponseAsync(response, 400);
                Assert.FieldHasError(doc, "Trn", "Your teacher reference number should contain 7 digits");
            });

    [Fact]
    public Task Post_TrnWithAllZeros_RendersError() =>
        WithJourneyCoordinatorAsync(
            CreateSignInJourneyState,
            async coordinator =>
            {
                // Arrange
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceForVerifiedUserStateAsync(coordinator, oneLoginUser);

                var trn = "0000000";

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.TrueString }, { "Trn", trn } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                var doc = await Assert.HtmlResponseAsync(response, 400);
                Assert.FieldHasError(doc, "Trn", "Enter a valid teacher reference number");
            });

    [Fact]
    public async Task Post_NoTrnSpecifiedForVerifiedUserWithRequiredRecordMatchingPolicy_UpdatesStateAndRedirectsToNoTrnPage()
    {
        // Arrange
        var clientApplicationUser = await TestData.CreateApplicationUserAsync(recordMatchingPolicy: RecordMatchingPolicy.Required);

        await WithJourneyCoordinatorAsync(
            (instanceId, processId) => CreateSignInJourneyState(instanceId, processId, "/", clientApplicationUser.UserId),
            async coordinator =>
            {
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceForVerifiedUserStateAsync(coordinator, oneLoginUser);

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.FalseString } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                Assert.RedirectsTo(response, JourneyUrls.NoTrn(coordinator.InstanceId));

                var state = coordinator.State;
                Assert.False(state.HaveTrn);
                Assert.Null(state.Trn);
                Assert.Null(state.AuthenticationTicket);
            });
    }

    [Fact]
    public async Task Post_NoTrnSpecifiedForVerifiedUserWithDeferredRecordMatchingPolicy_UpdatesStateAndRedirectsToTrnDeferredPage()
    {
        // Arrange
        var clientApplicationUser = await TestData.CreateApplicationUserAsync(recordMatchingPolicy: RecordMatchingPolicy.Deferred);

        await WithJourneyCoordinatorAsync(
            (instanceId, processId) => CreateSignInJourneyState(instanceId, processId, "/", clientApplicationUser.UserId, recordMatchingPolicy: RecordMatchingPolicy.Deferred),
            async coordinator =>
            {
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceForVerifiedUserStateAsync(coordinator, oneLoginUser);

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.FalseString } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                Assert.RedirectsTo(response, JourneyUrls.TrnDeferred(coordinator.InstanceId));

                var state = coordinator.State;
                Assert.False(state.HaveTrn);
                Assert.Null(state.Trn);
                Assert.Null(state.AuthenticationTicket);
            });
    }

    [Theory]
    [InlineData(RecordMatchingPolicy.Required)]
    [InlineData(RecordMatchingPolicy.Deferred)]
    public async Task Post_ValidTrnButLookupFailedForVerifiedUser_UpdatesStateAndRedirectsToNotFoundPage(RecordMatchingPolicy recordMatchingPolicy)
    {
        // Arrange
        var clientApplicationUser = await TestData.CreateApplicationUserAsync(recordMatchingPolicy: recordMatchingPolicy);

        await WithJourneyCoordinatorAsync(
            (instanceId, processId) => CreateSignInJourneyState(instanceId, processId, "/", clientApplicationUser.UserId),
            async coordinator =>
            {
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(verified: true);

                await SetupInstanceForVerifiedUserStateAsync(coordinator, oneLoginUser);

                var trn = "9999999";

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.TrueString }, { "Trn", trn } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                Assert.RedirectsTo(response, JourneyUrls.NotFound(coordinator.InstanceId));

                var state = coordinator.State;
                Assert.True(state.HaveTrn);
                Assert.Equal(trn, state.Trn);
                Assert.Null(state.AuthenticationTicket);
            });
    }

    [Theory]
    [InlineData(RecordMatchingPolicy.Required)]
    [InlineData(RecordMatchingPolicy.Deferred)]
    public async Task Post_ValidTrnAndLookupSucceeded_UpdatesStateUpdatesOneLoginUserCompletesAuthenticationAndRedirectsToFoundPage(RecordMatchingPolicy recordMatchingPolicy)
    {
        // Arrange
        var clientApplicationUser = await TestData.CreateApplicationUserAsync(recordMatchingPolicy: recordMatchingPolicy);

        await WithJourneyCoordinatorAsync(
            (instanceId, processId) => CreateSignInJourneyState(instanceId, processId, "/", clientApplicationUser.UserId),
            async coordinator =>
            {
                var person = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber());
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(
                    personId: null,
                    verifiedInfo: ([person.FirstName, person.LastName], person.DateOfBirth!.Value));

                await SetupInstanceForVerifiedUserStateAsync(coordinator, oneLoginUser);

                var trn = person.Trn;

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.TrueString }, { "Trn", trn } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                Assert.RedirectsTo(response, JourneyUrls.Found(coordinator.InstanceId));

                var state = coordinator.State;
                Assert.True(state.HaveTrn);
                Assert.Equal(trn, state.Trn);
                Assert.NotNull(state.AuthenticationTicket);

                oneLoginUser = await WithDbContextAsync(dbContext => dbContext.OneLoginUsers.SingleAsync(u => u.Subject == oneLoginUser.Subject));
                Assert.Equal(person.PersonId, oneLoginUser.PersonId);
            });
    }

    [Fact]
    public async Task Post_NoTrnSpecifiedForUnverifiedUserWithRequiredRecordMatchingPolicy_UpdatesStateAndRedirectsToNoTrnPage()
    {
        // Arrange
        var clientApplicationUser = await TestData.CreateApplicationUserAsync(recordMatchingPolicy: RecordMatchingPolicy.Required);

        await WithJourneyCoordinatorAsync(
            (instanceId, processId) => CreateSignInJourneyState(instanceId, processId, "/", clientApplicationUser.UserId),
            async coordinator =>
            {
                var person = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber());
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(personId: null, verifiedInfo: null);

                await SetupInstanceForUnverifiedUserStateAsync(coordinator, oneLoginUser, person.NationalInsuranceNumber!);

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.FalseString } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                Assert.RedirectsTo(response, JourneyUrls.NoTrn(coordinator.InstanceId));

                var state = coordinator.State;
                Assert.False(state.HaveTrn);
                Assert.Null(state.Trn);
                Assert.Null(state.AuthenticationTicket);
            });
    }

    [Fact]
    public async Task Post_NoTrnSpecifiedForUnverifiedUserWithDeferredRecordMatchingPolicy_UpdatesStateAndRedirectsToProofOfIdentity()
    {
        // Arrange
        var clientApplicationUser = await TestData.CreateApplicationUserAsync(recordMatchingPolicy: RecordMatchingPolicy.Deferred);

        await WithJourneyCoordinatorAsync(
            (instanceId, processId) => CreateSignInJourneyState(instanceId, processId, "/", clientApplicationUser.UserId, recordMatchingPolicy: RecordMatchingPolicy.Deferred),
            async coordinator =>
            {
                var person = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber());
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(personId: null, verifiedInfo: null);

                await SetupInstanceForUnverifiedUserStateAsync(coordinator, oneLoginUser, person.NationalInsuranceNumber!);

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.FalseString } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                Assert.RedirectsTo(response, JourneyUrls.ProofOfIdentity(coordinator.InstanceId));

                var state = coordinator.State;
                Assert.False(state.HaveTrn);
                Assert.Null(state.Trn);
                Assert.Null(state.AuthenticationTicket);
            });
    }

    [Theory]
    [InlineData(RecordMatchingPolicy.Required)]
    [InlineData(RecordMatchingPolicy.Deferred)]
    public async Task Post_ValidTrnForUnverifiedUser_UpdatesStateAndRedirectsToProofOfIdentity(RecordMatchingPolicy recordMatchingPolicy)
    {
        // Arrange
        var clientApplicationUser = await TestData.CreateApplicationUserAsync(recordMatchingPolicy: recordMatchingPolicy);

        await WithJourneyCoordinatorAsync(
            (instanceId, processId) => CreateSignInJourneyState(instanceId, processId, "/", clientApplicationUser.UserId),
            async coordinator =>
            {
                var person = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber());
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(personId: null, verifiedInfo: null);

                await SetupInstanceForUnverifiedUserStateAsync(coordinator, oneLoginUser, person.NationalInsuranceNumber!);

                var trn = person.Trn;

                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.TrueString }, { "Trn", trn } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                Assert.RedirectsTo(response, JourneyUrls.ProofOfIdentity(coordinator.InstanceId));

                var state = coordinator.State;
                Assert.True(state.HaveTrn);
                Assert.Equal(trn, state.Trn);
                Assert.Null(state.AuthenticationTicket);
            });
    }

    [Fact]
    public async Task Post_UserConnectedInAnotherJourney_DoesNotRematchAndCompletesSignIn()
    {
        // Arrange
        var clientApplicationUser = await TestData.CreateApplicationUserAsync();
        var connectedPerson = await TestData.CreatePersonAsync();

        await WithJourneyCoordinatorAsync(
            (instanceId, processId) => CreateSignInJourneyState(instanceId, processId, "/", clientApplicationUser.UserId),
            async coordinator =>
            {
                // The person the typed TRN would match, had this journey's state still been current
                var person = await TestData.CreatePersonAsync(p => p.WithNationalInsuranceNumber());
                var oneLoginUser = await TestData.CreateOneLoginUserAsync(
                    personId: null,
                    verifiedInfo: ([person.FirstName, person.LastName], person.DateOfBirth!.Value));

                await SetupInstanceForVerifiedUserStateAsync(coordinator, oneLoginUser);

                await SetOneLoginUserConnectedAsync(oneLoginUser.Subject, connectedPerson.PersonId);

                var redirectUri = coordinator.State.RedirectUri;
                var request = new FormSubmission(JourneyUrls.Trn(coordinator.InstanceId)) { { "HaveTrn", bool.TrueString }, { "Trn", person.Trn } }.ToRequest();

                // Act
                var response = await HttpClient.SendAsync(request);

                // Assert
                Assert.RedirectsTo(response, redirectUri);

                Assert.NotNull(coordinator.State.AuthenticationTicket);

                oneLoginUser = await WithDbContextAsync(dbContext => dbContext.OneLoginUsers.SingleAsync(u => u.Subject == oneLoginUser.Subject));
                Assert.Equal(connectedPerson.PersonId, oneLoginUser.PersonId);
            });
    }

    private async Task SetupInstanceForVerifiedUserStateAsync(
        SignInJourneyCoordinator coordinator,
        OneLoginUser oneLoginUser,
        string? nationalInsuranceNumber = null)
    {
        var ticket = CreateOneLoginAuthenticationTicket(vtr: AuthenticationOnly, oneLoginUser);
        await coordinator.OnOneLoginCallbackAsync(ticket);
        Debug.Assert(coordinator.State.IdentityVerified);
        AddUrlToPath(coordinator, StepUrls.NationalInsuranceNumber);
        coordinator.UpdateState(s => s.SetNationalInsuranceNumber(true, nationalInsuranceNumber ?? TestData.GenerateNationalInsuranceNumber()));
        AddUrlToPath(coordinator, StepUrls.Trn);
    }

    private async Task SetupInstanceForUnverifiedUserStateAsync(
        SignInJourneyCoordinator coordinator,
        OneLoginUser oneLoginUser,
        string? nationalInsuranceNumber = null)
    {
        var ticket = CreateOneLoginAuthenticationTicket(vtr: AuthenticationOnly, oneLoginUser);
        await coordinator.OnOneLoginCallbackAsync(ticket);
        Debug.Assert(!coordinator.State.IdentityVerified);
        AddUrlToPath(coordinator, StepUrls.Name);
        coordinator.UpdateState(s => s.SetName(TestData.GenerateFirstName(), TestData.GenerateLastName()));
        AddUrlToPath(coordinator, StepUrls.DateOfBirth);
        coordinator.UpdateState(s => s.SetDateOfBirth(TestData.GenerateDateOfBirth()));
        AddUrlToPath(coordinator, StepUrls.NationalInsuranceNumber);
        coordinator.UpdateState(s => s.SetNationalInsuranceNumber(true, nationalInsuranceNumber ?? TestData.GenerateNationalInsuranceNumber()));
        AddUrlToPath(coordinator, StepUrls.Trn);
    }
}
