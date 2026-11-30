using System.Globalization;
using System.Resources;
using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using GovUk.Frontend.AspNetCore.Testing;
using Xunit.Sdk;

namespace TeachingRecordSystem.UiTestCommon;

public static class AngleSharpExtensions
{
    private static readonly Lazy<string[]> _testDataStrings = new(GetTestDataStrings);

    public static IReadOnlyList<IElement> GetElementsByTestId(this IElement element, params string[] testIds) =>
        testIds.SelectMany(testId => element.QuerySelectorAll($"*[data-testid='{testId}']")).ToList();

    public static IReadOnlyList<IElement> GetElementsByTestId(this IHtmlDocument doc, params string[] testIds) =>
        doc.Body!.GetElementsByTestId(testIds);

    public static IElement? FindElementByDataAttribute(this IElement element, string attributeName, string attributeValue) =>
        element.QuerySelector($"[{attributeName}='{attributeValue}']");

    public static IElement? FindElementByDataAttribute(this IHtmlDocument doc, string attributeName, string attributeValue) =>
        doc.Body!.FindElementByDataAttribute(attributeName, attributeValue);

    /// <summary>
    /// Gets the element with a <c>data-testid</c>, failing if there isn't exactly one.
    /// </summary>
    public static IElement GetElementByTestId(this IElement element, string testId) =>
        element.FindElementByTestId(testId) ?? throw new XunitException($"No element with data-testid '{testId}' found.");

    /// <inheritdoc cref="GetElementByTestId(IElement, string)"/>
    public static IElement GetElementByTestId(this IHtmlDocument doc, string testId) =>
        doc.Body!.GetElementByTestId(testId);

    /// <summary>
    /// Gets the element with a <c>data-testid</c>, or <see langword="null"/> if there isn't one, failing if there's more
    /// than one.
    /// </summary>
    public static IElement? FindElementByTestId(this IElement element, string testId)
    {
        var elements = element.GetElementsByTestId(testId);

        return elements.Count <= 1
            ? elements.SingleOrDefault()
            : throw new XunitException($"{elements.Count} elements with data-testid '{testId}' found; expected at most one.");
    }

    /// <inheritdoc cref="FindElementByTestId(IElement, string)"/>
    public static IElement? FindElementByTestId(this IHtmlDocument doc, string testId) =>
        doc.Body!.FindElementByTestId(testId);

    public static IElement? FindSummaryListValueElementByKey(this IDocument doc, string key) =>
        doc.FindSummaryListRowByKey(key)?.ValueElement;

    public static IElement? FindSummaryListValueElementByKey(this IElement element, string key) =>
        element.FindSummaryListRowByKey(key)?.ValueElement;

    public static string TrimmedText(this INode node) => node.Text().Trim();

    public static void AssertDocumentIsValid(this IHtmlDocument doc)
    {
        AssertSmartQuotesUsed();
        AssertDateInputsIncludeHint();

        void AssertSmartQuotesUsed()
        {
            VisitDocumentNodes(
                doc,
                node =>
                {
                    if (node.NodeType != NodeType.Text)
                    {
                        return;
                    }

                    if (node.ParentElement is IHtmlScriptElement)
                    {
                        return;
                    }

                    using var reader = new StringReader(node.Text());
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // Some of our test data has non-smart quotes in it; ignore errors for that data
                        if (_testDataStrings.Value.Any(d => line.Contains(d)))
                        {
                            continue;
                        }

                        var nonSmartQuoteIndex = line.IndexOf('\'');
                        if (nonSmartQuoteIndex != -1)
                        {
                            var indicatorLine = new string(' ', nonSmartQuoteIndex) + "^";
                            var message = $"Missing smart quote:\n{line}\n{indicatorLine}";
                            throw new XunitException(message);
                        }
                    }
                });
        }

        void AssertDateInputsIncludeHint()
        {
            foreach (var dateInputContainer in doc.QuerySelectorAll(".govuk-date-input"))
            {
                // Find the closest fieldset ancestor
                var dateParentElement = dateInputContainer.ParentElement;
                while (dateParentElement != null && dateParentElement is not IHtmlFieldSetElement)
                {
                    dateParentElement = dateParentElement.ParentElement;
                }

                if (dateParentElement is IHtmlFieldSetElement fieldsetElement)
                {
                    // Look for a .govuk-hint element inside the fieldset
                    var hintElement = fieldsetElement.QuerySelector(".govuk-hint");
                    if (hintElement == null)
                    {
                        throw new XunitException("Date input is missing a govuk-hint element in the fieldset.");
                    }
                }
                else
                {
                    throw new XunitException("Date input is not inside a fieldset.");
                }
            }
        }

        void VisitDocumentNodes(IHtmlDocument document, Action<INode> visit)
        {
            VisitNode(document.DocumentElement);

            void VisitNode(INode node)
            {
                visit(node);

                foreach (var child in node.GetDescendants())
                {
                    visit(child);
                }
            }
        }
    }

    private static string[] GetTestDataStrings()
    {
        var resourceManager = new ResourceManager("Faker.Resources.Name", typeof(Faker.Name).Assembly);
        var allNames = resourceManager.GetString("First", CultureInfo.InvariantCulture)!.Split(';', StringSplitOptions.TrimEntries)
            .Concat(resourceManager.GetString("Last", CultureInfo.InvariantCulture)!.Split(';', StringSplitOptions.TrimEntries));
        return allNames.ToArray();
    }
}
