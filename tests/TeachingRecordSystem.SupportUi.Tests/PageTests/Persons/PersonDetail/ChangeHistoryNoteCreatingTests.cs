namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.PersonDetail;

public partial class ChangeHistoryTests
{
    [Fact]
    public async Task Get_WithNoteCreatingProcess_RendersExpectedEntry()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var user = await TestData.CreateUserAsync();
        var noteContent = "Test note content";

        var noteId = Guid.NewGuid();
        var @event = new NoteCreatedEvent
        {
            EventId = Guid.NewGuid(),
            PersonId = person.PersonId,
            Note = new EventModels.Note
            {
                NoteId = noteId,
                PersonId = person.PersonId,
                Content = noteContent,
                File = null
            }
        };

        var process = await TestData.CreateProcessAsync(ProcessType.NoteCreating, user.UserId, changeReason: null, @event);

        var request = new HttpRequestMessage(HttpMethod.Get, $"/persons/{person.PersonId}/change-history");

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response);

        var entry = doc.FindElementByDataAttribute("data-process-id", process.ProcessId.ToString());
        Assert.NotNull(entry);

        var title = entry.QuerySelector(".moj-timeline__title")?.TextContent;
        Assert.Equal("Notes added", title);

        var details = Assert.Single(entry.GetElementByTestId("note-content").AllDetails);
        Assert.Equal("Note", details.Summary);
        Assert.Equal(noteContent, details.Text);
    }
}
