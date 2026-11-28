namespace TeachingRecordSystem.EndToEndTests.SupportUiJourneys.Persons;

public class MergePersonTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task MergePerson_PersonsMatchOnAllFields()
    {
        var person1 = await TestData.CreatePersonAsync(p => p
            .WithEmailAddress(TestData.GenerateUniqueEmail())
            .WithNationalInsuranceNumber(TestData.GenerateNationalInsuranceNumber()));

        var person2 = await TestData.CreatePersonAsync(p => p
            .WithFirstName(person1.FirstName)
            .WithMiddleName(person1.MiddleName)
            .WithLastName(person1.LastName)
            .WithDateOfBirth(person1.DateOfBirth!.Value)
            .WithEmailAddress(person1.EmailAddress)
            .WithNationalInsuranceNumber(person1.NationalInsuranceNumber!));

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person1.PersonId);
        await page.GetButtonByText("Merge with another record").ClickAsync();

        await page.AssertOnMergePersonEnterTrnPageAsync(person1.PersonId);
        await page.FillFieldByLabelAsync("Enter the TRN of the other record you want to merge", person2.Trn);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonMatchesPageAsync(person1.PersonId);
        // select Person 2 as primary record
        await page.ClickRadioByLabelAsync($"TRN {person2.Trn}");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonMergePageAsync(person1.PersonId);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonCheckAnswersPageAsync(person1.PersonId);
        await page.GetButtonByText("Confirm and update primary record").ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person1.PersonId);
        await page.AssertBannerAsync("Success", $"Records merged for {string.JoinNonEmpty(' ', person1.FirstName, person1.MiddleName, person1.LastName)}");

        await page.AssertBannerLinksToPersonRecord(person2.PersonId);
    }

    [Fact]
    public async Task MergePerson_PersonsDifferOnAllFields()
    {
        var person1 = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alice").WithMiddleName("Amelia").WithLastName("Anderson")
            .WithEmailAddress(TestData.GenerateUniqueEmail())
            .WithNationalInsuranceNumber(TestData.GenerateNationalInsuranceNumber()));

        var person2 = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Bob").WithMiddleName("Brian").WithLastName("Baker")
            .WithEmailAddress(TestData.GenerateUniqueEmail())
            .WithNationalInsuranceNumber(TestData.GenerateNationalInsuranceNumber()));

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person1.PersonId);
        await page.GetButtonByText("Merge with another record").ClickAsync();

        await page.AssertOnMergePersonEnterTrnPageAsync(person1.PersonId);
        await page.FillFieldByLabelAsync("Enter the TRN of the other record you want to merge", person2.Trn);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonMatchesPageAsync(person1.PersonId);
        // select Person 1 as primary record
        await page.ClickRadioByLabelAsync($"TRN {person1.Trn}");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonMergePageAsync(person1.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.ClickRadioByLabelAsync(person2.FirstName);
        await page.ClickRadioByLabelAsync(person2.MiddleName);
        await page.ClickRadioByLabelAsync(person2.LastName);
        await page.ClickRadioByLabelAsync(person2.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        await page.ClickRadioByLabelAsync(person2.EmailAddress!);
        await page.ClickRadioByLabelAsync(person2.NationalInsuranceNumber!);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonCheckAnswersPageAsync(person1.PersonId);
        await Expect(page.GetSummaryListRowByKey("First name").Value).ToHaveTextAsync(person2.FirstName);
        await Expect(page.GetSummaryListRowByKey("Middle name").Value).ToHaveTextAsync(person2.MiddleName);
        await Expect(page.GetSummaryListRowByKey("Last name").Value).ToHaveTextAsync(person2.LastName);
        await Expect(page.GetSummaryListRowByKey("Date of birth").Value).ToHaveTextAsync(person2.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("Email").Value).ToHaveTextAsync(person2.EmailAddress!);
        await Expect(page.GetSummaryListRowByKey("National Insurance number").Value).ToHaveTextAsync(person2.NationalInsuranceNumber!);
        await page.GetButtonByText("Confirm and update primary record").ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person1.PersonId);
        await page.AssertBannerAsync("Success", $"Records merged for {person2.FirstName} {person2.MiddleName} {person2.LastName}");

        await page.AssertBannerLinksToPersonRecord(person1.PersonId);
    }

    [Fact]
    public async Task MergePerson_NavigateBack()
    {
        var person1 = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alice").WithMiddleName("Amelia").WithLastName("Anderson")
            .WithEmailAddress(TestData.GenerateUniqueEmail())
            .WithNationalInsuranceNumber(TestData.GenerateNationalInsuranceNumber()));

        var person2 = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Bob").WithMiddleName("Brian").WithLastName("Baker")
            .WithEmailAddress(TestData.GenerateUniqueEmail())
            .WithNationalInsuranceNumber(TestData.GenerateNationalInsuranceNumber()));

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person1.PersonId);
        await page.GetButtonByText("Merge with another record").ClickAsync();

        await page.AssertOnMergePersonEnterTrnPageAsync(person1.PersonId);
        await page.FillFieldByLabelAsync("Enter the TRN of the other record you want to merge", person2.Trn);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonMatchesPageAsync(person1.PersonId);
        // select Person 1 as primary record
        await page.ClickRadioByLabelAsync($"TRN {person1.Trn}");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonMergePageAsync(person1.PersonId);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.ClickRadioByLabelAsync(person2.FirstName);
        await page.ClickRadioByLabelAsync(person2.MiddleName);
        await page.ClickRadioByLabelAsync(person2.LastName);
        await page.ClickRadioByLabelAsync(person2.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        await page.ClickRadioByLabelAsync(person2.EmailAddress!);
        await page.ClickRadioByLabelAsync(person2.NationalInsuranceNumber!);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonCheckAnswersPageAsync(person1.PersonId);
        await Expect(page.GetSummaryListRowByKey("First name").Value).ToHaveTextAsync(person2.FirstName);
        await Expect(page.GetSummaryListRowByKey("Middle name").Value).ToHaveTextAsync(person2.MiddleName);
        await Expect(page.GetSummaryListRowByKey("Last name").Value).ToHaveTextAsync(person2.LastName);
        await Expect(page.GetSummaryListRowByKey("Date of birth").Value).ToHaveTextAsync(person2.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("Email").Value).ToHaveTextAsync(person2.EmailAddress!);
        await Expect(page.GetSummaryListRowByKey("National Insurance number").Value).ToHaveTextAsync(person2.NationalInsuranceNumber!);
        await page.BackLink.ClickAsync();

        await page.AssertOnMergePersonMergePageAsync(person1.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnMergePersonMatchesPageAsync(person1.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnMergePersonEnterTrnPageAsync(person1.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person1.PersonId);
    }


    [Theory]
    [InlineData("First name")]
    [InlineData("Middle name")]
    [InlineData("Last name")]
    [InlineData("Date of birth")]
    [InlineData("Email")]
    [InlineData("Gender")]
    public async Task MergePerson_CYA_ClickChangeLink_RedirectsToMergePage(string rowKey)
    {
        var person1 = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alice").WithMiddleName("Amelia").WithLastName("Anderson")
            .WithEmailAddress(TestData.GenerateUniqueEmail())
            .WithNationalInsuranceNumber(TestData.GenerateNationalInsuranceNumber()).WithGender(Gender.Male));

        var person2 = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Bob").WithMiddleName("Brian").WithLastName("Baker")
            .WithEmailAddress(TestData.GenerateUniqueEmail())
            .WithNationalInsuranceNumber(TestData.GenerateNationalInsuranceNumber()).WithGender(Gender.Female));

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person1.PersonId);
        await page.GetButtonByText("Merge with another record").ClickAsync();

        await page.AssertOnMergePersonEnterTrnPageAsync(person1.PersonId);
        await page.FillFieldByLabelAsync("Enter the TRN of the other record you want to merge", person2.Trn);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonMatchesPageAsync(person1.PersonId);
        // select Person 1 as primary record
        await page.ClickRadioByLabelAsync($"TRN {person1.Trn}");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonMergePageAsync(person1.PersonId);
        await page.ClickRadioByLabelAsync(person2.FirstName);
        await page.ClickRadioByLabelAsync(person2.MiddleName);
        await page.ClickRadioByLabelAsync(person2.LastName);
        await page.ClickRadioByLabelAsync(person2.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        await page.ClickRadioByLabelAsync(person2.EmailAddress!);
        await page.ClickRadioByLabelAsync(person2.NationalInsuranceNumber!);
        await page.ClickRadioByLabelAsync(person2.Gender.ToString()!);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonCheckAnswersPageAsync(person1.PersonId);
        await Expect(page.GetSummaryListRowByKey("First name").Value).ToHaveTextAsync(person2.FirstName);
        await Expect(page.GetSummaryListRowByKey("Middle name").Value).ToHaveTextAsync(person2.MiddleName);
        await Expect(page.GetSummaryListRowByKey("Last name").Value).ToHaveTextAsync(person2.LastName);
        await Expect(page.GetSummaryListRowByKey("Date of birth").Value).ToHaveTextAsync(person2.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("Email").Value).ToHaveTextAsync(person2.EmailAddress!);
        await Expect(page.GetSummaryListRowByKey("National Insurance number").Value).ToHaveTextAsync(person2.NationalInsuranceNumber!);
        await page.GetSummaryListRowByKey(rowKey).ChangeLink.ClickAsync();
        await page.AssertOnMergePersonMergePageAsync(person1.PersonId);
    }

    [Theory]
    [InlineData("First name")]
    [InlineData("Middle name")]
    [InlineData("Last name")]
    [InlineData("Date of birth")]
    [InlineData("Email")]
    [InlineData("National Insurance number")]
    [InlineData("Evidence")]
    [InlineData("Comments")]
    public async Task MergePerson_CYA_ChangeDetails_ContinuesToCYA(string rowKey)
    {
        var person1 = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Alice").WithMiddleName("Amelia").WithLastName("Anderson")
            .WithEmailAddress(TestData.GenerateUniqueEmail())
            .WithNationalInsuranceNumber(TestData.GenerateNationalInsuranceNumber()));

        var person2 = await TestData.CreatePersonAsync(p => p
            .WithFirstName("Bob").WithMiddleName("Brian").WithLastName("Baker")
            .WithEmailAddress(TestData.GenerateUniqueEmail())
            .WithNationalInsuranceNumber(TestData.GenerateNationalInsuranceNumber()));

        await using var context = await HostFixture.CreateSupportUiBrowserContext();
        var page = await context.NewPageAsync();

        await page.GoToPersonDetailPageAsync(person1.PersonId);
        await page.GetButtonByText("Merge with another record").ClickAsync();

        await page.AssertOnMergePersonEnterTrnPageAsync(person1.PersonId);
        await page.FillFieldByLabelAsync("Enter the TRN of the other record you want to merge", person2.Trn);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonMatchesPageAsync(person1.PersonId);
        // select Person 1 as primary record
        await page.ClickRadioByLabelAsync($"TRN {person1.Trn}");
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonMergePageAsync(person1.PersonId);
        await page.ClickRadioByLabelAsync(person2.FirstName);
        await page.ClickRadioByLabelAsync(person2.MiddleName);
        await page.ClickRadioByLabelAsync(person2.LastName);
        await page.ClickRadioByLabelAsync(person2.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        await page.ClickRadioByLabelAsync(person2.EmailAddress!);
        await page.ClickRadioByLabelAsync(person2.NationalInsuranceNumber!);
        await page.SelectUploadEvidenceAsync(false);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonCheckAnswersPageAsync(person1.PersonId);
        await Expect(page.GetSummaryListRowByKey("First name").Value).ToHaveTextAsync(person2.FirstName);
        await Expect(page.GetSummaryListRowByKey("Middle name").Value).ToHaveTextAsync(person2.MiddleName);
        await Expect(page.GetSummaryListRowByKey("Last name").Value).ToHaveTextAsync(person2.LastName);
        await Expect(page.GetSummaryListRowByKey("Date of birth").Value).ToHaveTextAsync(person2.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("Email").Value).ToHaveTextAsync(person2.EmailAddress!);
        await Expect(page.GetSummaryListRowByKey("National Insurance number").Value).ToHaveTextAsync(person2.NationalInsuranceNumber!);


        await page.GetSummaryListRowByKey(rowKey).ChangeLink.ClickAsync();

        await page.AssertOnMergePersonMergePageAsync(person1.PersonId);
        await page.ClickRadioByLabelAsync(person1.FirstName);
        await page.ClickRadioByLabelAsync(person1.MiddleName);
        await page.ClickRadioByLabelAsync(person1.LastName);
        await page.ClickRadioByLabelAsync(person1.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        await page.ClickRadioByLabelAsync(person1.EmailAddress!);
        await page.ClickRadioByLabelAsync(person1.NationalInsuranceNumber!);
        await page.GetButtonByText("Continue").ClickAsync();

        await page.AssertOnMergePersonCheckAnswersPageAsync(person1.PersonId);
        await Expect(page.GetSummaryListRowByKey("First name").Value).ToHaveTextAsync(person1.FirstName);
        await Expect(page.GetSummaryListRowByKey("Middle name").Value).ToHaveTextAsync(person1.MiddleName);
        await Expect(page.GetSummaryListRowByKey("Last name").Value).ToHaveTextAsync(person1.LastName);
        await Expect(page.GetSummaryListRowByKey("Date of birth").Value).ToHaveTextAsync(person1.DateOfBirth!.Value.ToString(WebConstants.DateDisplayFormat));
        await Expect(page.GetSummaryListRowByKey("Email").Value).ToHaveTextAsync(person1.EmailAddress!);
        await Expect(page.GetSummaryListRowByKey("National Insurance number").Value).ToHaveTextAsync(person1.NationalInsuranceNumber!);
        await page.BackLink.ClickAsync();

        await page.AssertOnMergePersonMergePageAsync(person1.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnMergePersonMatchesPageAsync(person1.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnMergePersonEnterTrnPageAsync(person1.PersonId);
        await page.BackLink.ClickAsync();

        await page.AssertOnPersonDetailPageAsync(person1.PersonId);
    }
}
