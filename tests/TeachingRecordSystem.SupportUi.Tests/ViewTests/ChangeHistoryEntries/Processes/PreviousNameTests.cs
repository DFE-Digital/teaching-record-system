namespace TeachingRecordSystem.SupportUi.Tests.ViewTests.ChangeHistoryEntries.Processes;

public class PreviousNameTests(HostFixture hostFixture) : ChangeHistoryEntryTestBase(hostFixture)
{
    [Fact]
    public async Task PreviousNameUpdating_RendersOldAndNewName()
    {
        // Arrange
        var user = await TestData.CreateUserAsync();
        var person = await TestData.CreatePersonAsync();
        var previousNameId = Guid.NewGuid();

        var process = await TestData.CreateProcessAsync(
            ProcessType.PreviousNameUpdating,
            user.UserId,
            changeReason: null,
            new PreviousNameUpdatedEvent
            {
                EventId = Guid.NewGuid(),
                PersonId = person.PersonId,
                PreviousName = new EventModels.PreviousName
                {
                    PreviousNameId = previousNameId,
                    FirstName = "Jane",
                    MiddleName = "",
                    LastName = "Smyth"
                },
                OldPreviousName = new EventModels.PreviousName
                {
                    PreviousNameId = previousNameId,
                    FirstName = "Jane",
                    MiddleName = "Ann",
                    LastName = "Smith"
                }
            });

        // Act
        var entry = await GetEntryHtmlAsync(process.ProcessId, person.PersonId);

        // Assert
        AssertTitle(entry, "Previous name updated");
        Assert.Equal(
            "Previous name changed from Jane Ann Smith to Jane Smyth",
            entry.FindElementByTestId("previous-name")?.TrimmedText());
    }

    [Fact]
    public async Task PreviousNameDeleting_RendersDeletedName()
    {
        // Arrange
        var user = await TestData.CreateUserAsync();
        var person = await TestData.CreatePersonAsync();

        var process = await TestData.CreateProcessAsync(
            ProcessType.PreviousNameDeleting,
            user.UserId,
            changeReason: null,
            new PreviousNameDeletedEvent
            {
                EventId = Guid.NewGuid(),
                PersonId = person.PersonId,
                PreviousName = new EventModels.PreviousName
                {
                    PreviousNameId = Guid.NewGuid(),
                    FirstName = "Jane",
                    MiddleName = "Ann",
                    LastName = "Smith"
                }
            });

        // Act
        var entry = await GetEntryHtmlAsync(process.ProcessId, person.PersonId);

        // Assert
        AssertTitle(entry, "Previous name deleted");
        Assert.Equal(
            "Previous name Jane Ann Smith deleted",
            entry.FindElementByTestId("previous-name")?.TrimmedText());
    }
}
