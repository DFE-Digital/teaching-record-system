using Optional;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.OneLogins.OneLoginDetail;

public class IndexTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task Get_WithNonExistentOneLoginUserSubject_ReturnsNotFound()
    {
        // Arrange
        var nonExistentSubject = "non-existent-subject";
        var request = new HttpRequestMessage(HttpMethod.Get, $"/one-logins/{nonExistentSubject}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, (int)response.StatusCode);
    }

    [Fact]
    public async Task Get_WithOneLoginUserNotConnectedAndOneLoginVerificationRoute_DisplaysOneLoginDetailsAndVerifiedDetails()
    {
        // Arrange
        var email = TestData.GenerateUniqueEmail();
        var verifiedName = new[] { "John", "Doe" };
        var verifiedDateOfBirth = new DateOnly(1990, 1, 1);

        var user = await TestData.CreateOneLoginUserAsync(
            personId: null,
            email: Option.Some<string?>(email),
            verifiedInfo: (verifiedName, verifiedDateOfBirth));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/one-logins/{user.Subject}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        Assert.Equal(email, doc.GetElementByTestId("page-title").TrimmedText());

        var oneLoginDetailsCard = doc.GetElementByTestId("one-login-details");
        Assert.SummaryListHasRow(oneLoginDetailsCard, "Email address", email);
        Assert.SummaryListHasRow(oneLoginDetailsCard, "Name", "John Doe");
        Assert.SummaryListHasRow(oneLoginDetailsCard, "Date of birth", verifiedDateOfBirth.ToString(WebConstants.DateDisplayFormat));

        var verifiedDetailsCard = doc.FindElementByTestId("verified-details");
        Assert.Null(verifiedDetailsCard);

        var connectedRecordCard = doc.FindElementByTestId("connected-record-details");
        Assert.Null(connectedRecordCard);

        var connectButton = doc.GetElementByTestId("connect-to-record-button");
        var disconnectButton = doc.FindElementByTestId("disconnect-record-button");
        Assert.Null(disconnectButton);
    }

    [Theory]
    [InlineData(OneLoginUserVerificationRoute.Support)]
    [InlineData(OneLoginUserVerificationRoute.External)]
    public async Task Get_WithOneLoginUserNotConnectedAndManualVerificationRoute_DisplaysOneLoginDetailsAndSeparateVerifiedDetailsCard(OneLoginUserVerificationRoute verificationRoute)
    {
        // Arrange
        var email = TestData.GenerateUniqueEmail();
        var verifiedName = new[] { "Jane", "Smith" };
        var verifiedDateOfBirth = new DateOnly(1985, 5, 15);
        Guid? verifiedByApplicationUserId = null;

        if (verificationRoute == OneLoginUserVerificationRoute.External)
        {
            var applicationUser = await TestData.CreateApplicationUserAsync();
            verifiedByApplicationUserId = applicationUser.UserId;
        }

        var user = await TestData.CreateOneLoginUserAsync(
            personId: null,
            email: Option.Some<string?>(email),
            verifiedInfo: (verifiedName, verifiedDateOfBirth));

        await WithDbContextAsync(async dbContext =>
        {
            var oneLoginUser = await dbContext.OneLoginUsers.SingleAsync(u => u.Subject == user.Subject);
            oneLoginUser.SetVerified(
                TimeProvider.UtcNow,
                verificationRoute,
                verifiedByApplicationUserId: verifiedByApplicationUserId,
                [verifiedName],
                [verifiedDateOfBirth],
                coreIdentityClaimVc: null);
            await dbContext.SaveChangesAsync();
        });

        var request = new HttpRequestMessage(HttpMethod.Get, $"/one-logins/{user.Subject}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var oneLoginDetailsCard = doc.GetElementByTestId("one-login-details");
        Assert.SummaryListHasRow(oneLoginDetailsCard, "Email address", email);

        var verifiedDetailsCard = doc.GetElementByTestId("verified-details");
        Assert.SummaryListHasRow(verifiedDetailsCard, "Name", "Jane Smith");
        Assert.SummaryListHasRow(verifiedDetailsCard, "Date of birth", verifiedDateOfBirth.ToString(WebConstants.DateDisplayFormat));
    }

    [Fact]
    public async Task Get_WithOneLoginUserConnectedToPerson_DisplaysConnectedRecordDetailsAndDisconnectButton()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(b => b
            .WithEmailAddress()
            .WithNationalInsuranceNumber()
            .WithGender());

        var email = TestData.GenerateUniqueEmail();
        var user = await TestData.CreateOneLoginUserAsync(
            personId: person.PersonId,
            email: Option.Some<string?>(email),
            verifiedInfo: ([person.FirstName, person.LastName], person.DateOfBirth!.Value));

        var request = new HttpRequestMessage(HttpMethod.Get, $"/one-logins/{user.Subject}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var oneLoginDetailsCard = doc.GetElementByTestId("one-login-details");
        Assert.SummaryListHasRow(oneLoginDetailsCard, "Email address", email);

        var verifiedDetailsCard = doc.FindElementByTestId("verified-details");
        Assert.Null(verifiedDetailsCard);
        var verifiedDetailsOneLoginCard = doc.FindElementByTestId("verified-details-one-login");
        Assert.Null(verifiedDetailsOneLoginCard);

        var connectedRecordCard = doc.GetElementByTestId("connected-record-details");

        var expectedName = string.JoinNonEmpty(' ', person.FirstName, person.MiddleName, person.LastName);
        Assert.SummaryListHasRow(connectedRecordCard, "Name", expectedName);
        Assert.SummaryListHasRow(connectedRecordCard, "Email address", person.EmailAddress);
        Assert.SummaryListHasRow(connectedRecordCard, "Date of birth", person.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        Assert.SummaryListHasRow(connectedRecordCard, "TRN", person.Trn);
        Assert.SummaryListHasRow(connectedRecordCard, "National Insurance number", person.NationalInsuranceNumber);
        Assert.SummaryListHasRow(connectedRecordCard, "Gender", person.Gender?.GetDisplayName());

        var viewRecordLink = connectedRecordCard.GetElementByTestId("view-record-link");
        Assert.Contains($"/persons/{person.PersonId}", viewRecordLink.GetAttribute("href"));

        var disconnectButton = doc.GetElementByTestId("disconnect-record-button");
        Assert.Equal($"/one-logins/{user.Subject}/disconnect-person/{person.PersonId}", disconnectButton.GetAttribute("href"));
        var connectButton = doc.FindElementByTestId("connect-to-record-button");
        Assert.Null(connectButton);
    }

    [Theory]
    [InlineData(PersonStatus.Active)]
    [InlineData(PersonStatus.Deactivated)]
    public async Task Get_WithOneLoginUserConnectedToPerson_DisplaysPersonStatus(PersonStatus personStatus)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync(b => b.WithEmailAddress());

        var email = TestData.GenerateUniqueEmail();
        var user = await TestData.CreateOneLoginUserAsync(
            personId: person.PersonId,
            email: Option.Some<string?>(email),
            verifiedInfo: ([person.FirstName, person.LastName], person.DateOfBirth!.Value));

        // Set the person status
        if (personStatus == PersonStatus.Deactivated)
        {
            await WithDbContextAsync(async dbContext =>
            {
                var personEntity = await dbContext.Persons.SingleAsync(p => p.PersonId == person.PersonId);
                personEntity.Status = PersonStatus.Deactivated;
                await dbContext.SaveChangesAsync();
            });
        }

        var request = new HttpRequestMessage(HttpMethod.Get, $"/one-logins/{user.Subject}");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var expectedVerifiedName = $"{person.FirstName} {person.LastName}";
        Assert.Equal(expectedVerifiedName, doc.GetElementByTestId("page-title").TrimmedText());

        var connectedRecordCard = doc.GetElementByTestId("connected-record-details");

        var statusRow = connectedRecordCard.FindSummaryListValueElementByKey("Status");
        Assert.NotNull(statusRow);

        if (personStatus == PersonStatus.Deactivated)
        {
            Assert.Contains("Deactivated", statusRow.TrimmedText());
        }
        else
        {
            Assert.Contains("Active", statusRow.TrimmedText());
        }
    }
}
