using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using Optional;
using TeachingRecordSystem.SupportUi.Pages.OneLogins.OneLoginDetail.ConnectPerson;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.OneLogins.OneLoginDetail.ConnectPerson;

public class ReasonTests(HostFixture hostFixture) : ConnectPersonTestBase(hostFixture)
{
    [Fact]
    public async Task Get_WithValidJourney_RendersExpectedContent()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(
            personId: null,
            email: Option.Some<string?>("test@example.com"),
            verifiedInfo: (["John", "Doe"], new DateOnly(1990, 1, 15)));

        var journeyInstance = await CreateJourneyInstanceAsync(
            oneLoginUser.Subject,
            new ConnectPersonState
            {
                PersonId = person.PersonId,
                PersonTrn = person.Trn
            });

        var request = new HttpRequestMessage(HttpMethod.Get, $"/one-logins/{oneLoginUser.Subject}/connect-person/reason?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var radioButtons = doc.GetElementByTestId("reason-options")
            .QuerySelectorAll<IHtmlInputElement>("input[type='radio']");
        Assert.Equal(3, radioButtons.Count());

        Assert.Contains(person.Trn, Assert.Single(doc.InsetTexts).Text);
    }

    [Fact]
    public async Task Get_WithExistingStateData_PopulatesForm()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(
            personId: null,
            email: Option.Some<string?>("test@example.com"),
            verifiedInfo: (["John", "Doe"], new DateOnly(1990, 1, 15)));

        var journeyInstance = await CreateJourneyInstanceAsync(
            oneLoginUser.Subject,
            new ConnectPersonState
            {
                PersonId = person.PersonId,
                PersonTrn = person.Trn,
                ConnectReason = ConnectPersonReason.AnotherReason,
                ReasonDetail = "Test reason detail"
            });

        var request = new HttpRequestMessage(HttpMethod.Get, $"/one-logins/{oneLoginUser.Subject}/connect-person/reason?{journeyInstance.GetUniqueIdQueryParameter()}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var selectedRadio = doc.GetElementByTestId("reason-options")
            .QuerySelectorAll<IHtmlInputElement>("input[type='radio']")
            .Single(i => i.IsChecked);
        Assert.Equal(ConnectPersonReason.AnotherReason.ToString(), selectedRadio.Value);

        var reasonDetailTextArea = doc.QuerySelector("textarea[name='ReasonDetail']");
        Assert.NotNull(reasonDetailTextArea);
        Assert.Equal("Test reason detail", reasonDetailTextArea.TextContent);
    }

    [Fact]
    public async Task Post_WithoutReason_ReturnsError()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(
            personId: null,
            email: Option.Some<string?>("test@example.com"),
            verifiedInfo: (["John", "Doe"], new DateOnly(1990, 1, 15)));

        var journeyInstance = await CreateJourneyInstanceAsync(
            oneLoginUser.Subject,
            new ConnectPersonState
            {
                PersonId = person.PersonId,
                PersonTrn = person.Trn
            });

        var request = new FormSubmission($"/one-logins/{oneLoginUser.Subject}/connect-person/reason?{journeyInstance.GetUniqueIdQueryParameter()}").ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, "ConnectReason", "Select a reason");
    }

    [Fact]
    public async Task Post_WithAnotherReasonButNoDetail_ReturnsError()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(
            personId: null,
            email: Option.Some<string?>("test@example.com"),
            verifiedInfo: (["John", "Doe"], new DateOnly(1990, 1, 15)));

        var journeyInstance = await CreateJourneyInstanceAsync(
            oneLoginUser.Subject,
            new ConnectPersonState
            {
                PersonId = person.PersonId,
                PersonTrn = person.Trn
            });

        var request = new FormSubmission($"/one-logins/{oneLoginUser.Subject}/connect-person/reason?{journeyInstance.GetUniqueIdQueryParameter()}")
        {
            { "ConnectReason", ConnectPersonReason.AnotherReason.ToString() }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, "ReasonDetail", "Enter details");
    }

    [Fact]
    public async Task Post_WithValidReason_UpdatesStateAndRedirectsToCheckAnswers()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(
            personId: null,
            email: Option.Some<string?>("test@example.com"),
            verifiedInfo: (["John", "Doe"], new DateOnly(1990, 1, 15)));

        var journeyInstance = await CreateJourneyInstanceAsync(
            oneLoginUser.Subject,
            new ConnectPersonState
            {
                PersonId = person.PersonId,
                PersonTrn = person.Trn
            });

        var request = new FormSubmission($"/one-logins/{oneLoginUser.Subject}/connect-person/reason?{journeyInstance.GetUniqueIdQueryParameter()}")
        {
            { "ConnectReason", ConnectPersonReason.DataLossOrIncompleteInformation.ToString() }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/one-logins/{oneLoginUser.Subject}/connect-person/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}");

        var journeyState = GetJourneyInstanceState(journeyInstance);
        Assert.Equal(ConnectPersonReason.DataLossOrIncompleteInformation, journeyState!.ConnectReason);
    }

    [Fact]
    public async Task Post_WithAnotherReasonAndDetail_UpdatesStateAndRedirectsToCheckAnswers()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(
            personId: null,
            email: Option.Some<string?>("test@example.com"),
            verifiedInfo: (["John", "Doe"], new DateOnly(1990, 1, 15)));

        var journeyInstance = await CreateJourneyInstanceAsync(
            oneLoginUser.Subject,
            new ConnectPersonState
            {
                PersonId = person.PersonId,
                PersonTrn = person.Trn
            });

        var request = new FormSubmission($"/one-logins/{oneLoginUser.Subject}/connect-person/reason?{journeyInstance.GetUniqueIdQueryParameter()}")
        {
            { "ConnectReason", ConnectPersonReason.AnotherReason.ToString() },
            { "ReasonDetail", "Custom connection reason" }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/one-logins/{oneLoginUser.Subject}/connect-person/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}");

        var journeyState = GetJourneyInstanceState(journeyInstance);
        Assert.Equal(ConnectPersonReason.AnotherReason, journeyState!.ConnectReason);
        Assert.Equal("Custom connection reason", journeyState!.ReasonDetail);
    }

    [Fact]
    public async Task Post_FromCheckAnswers_RedirectsBackToCheckAnswers()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var oneLoginUser = await TestData.CreateOneLoginUserAsync(
            personId: null,
            email: Option.Some<string?>("test@example.com"),
            verifiedInfo: (["John", "Doe"], new DateOnly(1990, 1, 15)));

        var journeyInstance = await CreateJourneyInstanceAsync(
            oneLoginUser.Subject,
            new ConnectPersonState
            {
                PersonId = person.PersonId,
                PersonTrn = person.Trn,
                ConnectReason = ConnectPersonReason.DataLossOrIncompleteInformation
            });

        var request = new FormSubmission($"/one-logins/{oneLoginUser.Subject}/connect-person/reason?fromCheckAnswers=True&{journeyInstance.GetUniqueIdQueryParameter()}")
        {
            { "ConnectReason", ConnectPersonReason.NewInformationReceived.ToString() }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/one-logins/{oneLoginUser.Subject}/connect-person/check-answers?{journeyInstance.GetUniqueIdQueryParameter()}");
    }
}
