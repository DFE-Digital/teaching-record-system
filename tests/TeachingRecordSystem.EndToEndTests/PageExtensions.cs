using System.Text.RegularExpressions;

namespace TeachingRecordSystem.EndToEndTests;

public static class PageExtensions
{
    public static Task WaitForUrlPathAsync(this IPage page, string path) =>
        page.WaitForURLAsync(
            url => new Uri(url).LocalPath == path,
            new PageWaitForURLOptions { WaitUntil = WaitUntilState.Commit });

    public static async Task GoToAuthorizeAccessTestStartPageAsync(this IPage page, string? trnToken = null, bool deferred = false)
    {
        var scheme = deferred ? HostFixture.DeferredFakeOneLoginAuthenticationScheme : HostFixture.FakeOneLoginAuthenticationScheme;

        var url = $"{HostFixture.AuthorizeAccessBaseUrl}/test" +
            $"?scheme={Uri.EscapeDataString(scheme)}" +
            $"&trn_token={Uri.EscapeDataString(trnToken ?? "")}";

        await page.GotoAsync(url);
    }

    public static async Task AssertSignedInAsync(this IPage page, string trn)
    {
        await page.WaitForUrlPathAsync("/test");
        await Expect(page.GetSummaryListRowByKey("TRN").Value).ToHaveTextAsync(trn);
    }

    public static async Task AssertSignedInWithDormantTrnRequestAsync(this IPage page, string expectedTrnRequestId)
    {
        await page.WaitForUrlPathAsync("/test");
        await Expect(page.GetSummaryListRowByKey("TRN request ID").Value).ToHaveTextAsync(expectedTrnRequestId);
    }


    public static async Task AssertFlashMessageAsync(this IPage page, string? expectedHeader = null, string? expectedMessage = null)
    {
        if (expectedHeader != null)
        {
            await Expect(page.NotificationBanner.Heading).ToHaveTextAsync(expectedHeader);
        }
        if (expectedMessage != null)
        {
            await Expect(page.NotificationBanner.Locator.Locator("p").GetByText(expectedMessage, new() { Exact = true })).ToBeVisibleAsync();
        }
    }

    public static async Task AssertDateInputAsync(this IPage page, string name, DateOnly date)
    {
        var dateInput = page.GetFieldByName<DateInputLocator>(name);
        await Expect(dateInput.Day).ToHaveValueAsync(date.Day.ToString());
        await Expect(dateInput.Month).ToHaveValueAsync(date.Month.ToString());
        await Expect(dateInput.Year).ToHaveValueAsync(date.Year.ToString());
    }

    public static async Task AssertBannerAsync(this IPage page, string title, string text)
    {
        await Expect(page.NotificationBanner.Title).ToHaveTextAsync(title);
        await Expect(page.NotificationBanner.Heading).ToHaveTextAsync(text);
    }


    // Fields rendered as a <select> and enhanced by accessible-autocomplete (initialised on
    // window.onload) are replaced with an <input> carrying the same id, with the now-hidden
    // <select> renamed to "{id}-select". Filling the visible input and then confirming the
    // highlighted suggestion mirrors the user interaction that commits a value to the hidden
    // select before Continue is clicked.
    public static async Task FillAutocompleteAsync(this IPage page, string id, string name)
    {
        var input = page.Locator($"input#{id}");
        await input.FillAsync(name);

        if (name.Length == 0)
        {
            return;
        }

        await page.Locator(".autocomplete__menu--visible").WaitForAsync();
        await input.PressAsync("Enter");
    }


    /// <param name="exact">
    /// Match the whole label. Pass false only for a label that is deliberately identified by a
    /// prefix; a substring match resolves to every label containing <paramref name="labelText"/>,
    /// which is ambiguous when the label is a data value that may appear inside another label.
    /// </param>
    public static Task ClickRadioByLabelAsync(this IPage page, string labelText, bool exact = true) =>
        page.GetByLabel(labelText, new() { Exact = exact }).CheckAsync();

    public static Task AssertBannerLinksToPersonRecord(this IPage page) =>
        Expect(page.NotificationBanner.Content.Locator("a")).ToHaveAttributeAsync(
            "href",
            new Regex("persons/(.+/)?[0-9a-fA-F]{8}(-[0-9a-fA-F]{4}){3}-[0-9a-fA-F]{12}/*$"));

    public static Task AssertBannerLinksToPersonRecord(this IPage page, Guid personId) =>
        Expect(page.NotificationBanner.GetLinkByText("View record (opens in a new tab)")).ToHaveAttributeAsync(
            "href",
            new Regex(Regex.Escape($"/persons/{personId}")));

    public static Task SelectReasonMoreDetailsAsync(this IPage page, bool addAdditionalDetail, string? details = null, string labelText = "Add additional detail") =>
        page.SelectReasonMoreDetailsAsync(labelText, addAdditionalDetail, details);

    public static async Task SelectReasonMoreDetailsAsync(this IPage page, string additionalDetailLabel, bool addAdditionalDetail, string? details = null)
    {
        await page.GetRadiosByLegend("Do you want to provide more information?")
            .GetItemByValue(addAdditionalDetail.ToString())
            .Input.CheckAsync();

        if (details != null)
        {
            await page.GetCharacterCountByLabel(additionalDetailLabel).Textarea.FillAsync(details);
        }
    }

    /// <summary>
    /// Checks the radio with the value <paramref name="value"/> in the radios named <paramref name="name"/>, and fills in
    /// the textarea in its conditional reveal with <paramref name="details"/> if given.
    /// </summary>
    public static async Task SelectChangeReasonAsync(this IPage page, string name, Enum value, string? details = null)
    {
        var item = page.GetFieldByName<RadiosLocator>(name).GetItemByValue(value.ToString());
        await item.Input.CheckAsync();

        if (details != null)
        {
            await item.ConditionalContent.GetByRole(AriaRole.Textbox).FillAsync(details);
        }
    }

    public static Task SelectProvideAdditionalInformationAsync(this IPage page, string name, Enum value, string? details = null) =>
        page.SelectChangeReasonAsync(name, value, details);

    public static async Task SelectUploadEvidenceAsync(this IPage page, bool uploadFile, string? evidenceFileName = null)
    {
        await page.GetFieldByName<RadiosLocator>("Evidence.UploadEvidence").GetItemByValue(uploadFile.ToString()).Input.CheckAsync();
        if (uploadFile)
        {
            if (evidenceFileName is null)
            {
                throw new ArgumentNullException(nameof(evidenceFileName), "Must set a filename to upload");
            }
            await page.GetFieldByName<FileUploadLocator>("Evidence.EvidenceFile").Input
                .SetInputFilesAsync(
                    new FilePayload()
                    {
                        Name = evidenceFileName,
                        MimeType = "image/jpeg",
                        Buffer = TestData.JpegImage
                    });
        }
    }
}
