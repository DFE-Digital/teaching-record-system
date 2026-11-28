using AngleSharp.Html.Dom;

namespace TeachingRecordSystem.SupportUi.Tests.ViewTests.ChangeHistoryEntries.Processes;

public class NoteCreatingTests(HostFixture hostFixture) : ChangeHistoryEntryTestBase(hostFixture)
{
    [Fact]
    public async Task ProcessRendersCorrectly()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        var user = await TestData.CreateUserAsync();
        var noteContent = "Test note content";

        // Act
        var entry = await PublishNoteCreatedEventAsync(person.PersonId, user.UserId, noteContent);

        // Assert
        AssertTitle(entry, "Notes added");

        var details = Assert.Single(entry.GetElementByTestId("note-content").AllDetails);
        Assert.Equal("Note", details.Summary);
        Assert.Equal(noteContent, details.Text);
    }

    private async Task<IHtmlElement> PublishNoteCreatedEventAsync(
        Guid personId,
        Guid userId,
        string noteContent = "Test note content")
    {
        var noteId = Guid.NewGuid();

        var process = await TestData.CreateProcessAsync(
            ProcessType.NoteCreating,
            userId,
            changeReason: null,
            new NoteCreatedEvent
            {
                EventId = Guid.NewGuid(),
                PersonId = personId,
                Note = new EventModels.Note
                {
                    NoteId = noteId,
                    PersonId = personId,
                    Content = noteContent,
                    File = null
                }
            });

        return await GetEntryHtmlAsync(process.ProcessId);
    }
}
