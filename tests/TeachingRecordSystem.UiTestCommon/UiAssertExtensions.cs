using System.Net;
using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using GovUk.Frontend.AspNetCore.Testing;
using Moq;
using TeachingRecordSystem.Core.Services.Files;
using TeachingRecordSystem.UiTestCommon;
using TeachingRecordSystem.WebCommon;
using Xunit;

// These are in the TeachingRecordSystem namespace, which C# searches for extension members before the global usings,
// so that Assert.HtmlResponseAsync(response) and Assert.HtmlResponseAsync(response, 400) call the version here, which
// also checks the page's content, rather than the GovUk.Frontend.AspNetCore one.
namespace TeachingRecordSystem;

public static class UiAssertExtensions
{
    extension(Assert)
    {
        /// <summary>
        /// Verifies that a response is an HTML page with a status code, as the GovUk.Frontend.AspNetCore version does,
        /// and that the page's content follows our conventions, such as using smart quotes.
        /// </summary>
        public static async Task<IHtmlDocument> HtmlResponseAsync(HttpResponseMessage response, int expectedStatusCode = 200)
        {
            var doc = await Assert.HtmlResponseAsync(response, (HttpStatusCode)expectedStatusCode);

            doc.AssertDocumentIsValid();

            return doc;
        }

        /// <summary>
        /// Verifies that a summary list row has a value, or the empty fallback content when the value is
        /// <see langword="null"/>, as a row with <c>use-empty-fallback</c> shows.
        /// </summary>
        public static SummaryListRow SummaryListHasRowOrFallback(IParentNode node, string key, string? expectedValue) =>
            Assert.SummaryListHasRow(node, key, expectedValue ?? WebConstants.EmptyFallbackContent);

        /// <summary>
        /// Verifies that a summary list has exactly these rows, in this order, with the empty fallback content for a
        /// <see langword="null"/> value, as rows with <c>use-empty-fallback</c> show.
        /// </summary>
        public static SummaryList SummaryListHasRowsOrFallback(IParentNode node, params (string Key, string? Value)[] expectedRows) =>
            Assert.SummaryListHasRows(node, [.. expectedRows.Select(r => (r.Key, r.Value ?? WebConstants.EmptyFallbackContent))]);

        public static void MatchRowHasExpectedHighlight(IElement element, string detailsId, string summaryListKey, bool expectHighlight)
        {
            var details = element.GetElementsByTestId(detailsId).First();
            var valueElement = details.FindSummaryListValueElementByKey(summaryListKey);
            Assert.NotNull(valueElement);
            var highlightElement = valueElement.GetElementsByClassName("hods-highlight").SingleOrDefault();

            if (expectHighlight)
            {
                Assert.NotNull(highlightElement);
            }
            else
            {
                Assert.Null(highlightElement);
            }
        }

        public static void MatchRowHasExpectedHighlight(IHtmlDocument doc, string detailsId, string summaryListKey, bool expectHighlight) =>
            Assert.MatchRowHasExpectedHighlight(doc.Body!, detailsId, summaryListKey, expectHighlight);

        public static async Task<Guid> FileWasUploadedAsync(Mock<IFileService> fileServiceMock)
        {
            fileServiceMock.Verify(mock => mock.UploadFileAsync(It.IsAny<Stream>(), It.IsAny<string?>(), null, It.IsAny<CancellationToken>()), Times.Once);
            return await Assert.IsType<Task<Guid>>(fileServiceMock.Invocations.FirstOrDefault(i => i.Method.Name == "UploadFileAsync")?.ReturnValue);
        }

        public static void FileWasNotUploaded(Mock<IFileService> fileServiceMock) =>
            fileServiceMock.Verify(mock => mock.UploadFileAsync(It.IsAny<Stream>(), It.IsAny<string?>(), null, It.IsAny<CancellationToken>()), Times.Never);

        public static void FileWasDeleted(Mock<IFileService> fileServiceMock, Guid fileId) =>
            fileServiceMock.Verify(mock => mock.DeleteFileAsync(fileId, It.IsAny<CancellationToken>()));
    }
}
