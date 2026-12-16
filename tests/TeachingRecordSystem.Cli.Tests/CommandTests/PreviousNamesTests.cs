using System.CommandLine;
using TeachingRecordSystem.Core.DataStore.Postgres;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.TestCommon;

namespace TeachingRecordSystem.Cli.Tests.CommandTests;

public class PreviousNamesTests(IServiceProvider services) : CommandTestBase(services)
{
    [Fact]
    public async Task List_WritesEachPreviousNameWithItsId()
    {
        // Arrange
        var (person, previousName) = await CreatePersonWithPreviousNameAsync();

        var command = GetSubcommand("list");
        var parseResult = command.Parse($"--trn {person.Trn}");

        var output = new StringWriter();

        // Act
        var result = await parseResult.InvokeAsync(new InvocationConfiguration { Output = output });

        // Assert
        Assert.Equal(0, result);
        Assert.Contains(
            $"{previousName.PreviousNameId}\t{previousName.CreatedOn:yyyy-MM-dd}\t{previousName.FirstName}\t{previousName.MiddleName}\t{previousName.LastName}",
            output.ToString());
    }

    [Fact]
    public async Task List_PersonDoesNotExist_ReturnsError()
    {
        // Arrange
        var command = GetSubcommand("list");
        var parseResult = command.Parse("--trn 1234567");

        // Act
        var result = await parseResult.InvokeAsync();

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public async Task Update_UpdatesSpecifiedPartsOfNameAndPublishesPreviousNameUpdatedEvent()
    {
        // Arrange
        var (person, previousName) = await CreatePersonWithPreviousNameAsync();

        var command = GetSubcommand("update");
        var parseResult = command.Parse(["--id", previousName.PreviousNameId.ToString(), "--middle-name", "", "--last-name", "Smyth"]);

        // Act
        var result = await parseResult.InvokeAsync();

        // Assert
        Assert.Equal(0, result);

        await WithDbContextAsync(async dbContext =>
        {
            var updated = await dbContext.PreviousNames.SingleAsync(n => n.PreviousNameId == previousName.PreviousNameId);
            Assert.Equal(previousName.FirstName, updated.FirstName);
            Assert.Equal(string.Empty, updated.MiddleName);
            Assert.Equal("Smyth", updated.LastName);
        });

        var (process, processEvent) = await GetProcessAndEventAsync<PreviousNameUpdatedEvent>(person.PersonId);

        Assert.Equal(ProcessType.PreviousNameUpdating, process.ProcessType);
        Assert.Equal(SystemUser.SystemUserId, process.UserId);

        var updatedEvent = Assert.IsType<PreviousNameUpdatedEvent>(processEvent.Payload);
        Assert.Equal(person.PersonId, updatedEvent.PersonId);
        Assert.Equal(previousName.PreviousNameId, updatedEvent.PreviousName.PreviousNameId);
        Assert.Equal(previousName.MiddleName, updatedEvent.OldPreviousName.MiddleName);
        Assert.Equal(previousName.LastName, updatedEvent.OldPreviousName.LastName);
        Assert.Equal(string.Empty, updatedEvent.PreviousName.MiddleName);
        Assert.Equal("Smyth", updatedEvent.PreviousName.LastName);
    }

    [Fact]
    public async Task Update_NoNameOptionsSpecified_ReturnsError()
    {
        // Arrange
        var (_, previousName) = await CreatePersonWithPreviousNameAsync();

        var command = GetSubcommand("update");
        var parseResult = command.Parse($"--id {previousName.PreviousNameId}");

        // Act
        var result = await parseResult.InvokeAsync();

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public async Task Update_PreviousNameDoesNotExist_ReturnsError()
    {
        // Arrange
        var command = GetSubcommand("update");
        var parseResult = command.Parse($"--id {Guid.NewGuid()} --last-name Smyth");

        // Act
        var result = await parseResult.InvokeAsync();

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public async Task Update_NameIsUnchanged_DoesNotPublishEvent()
    {
        // Arrange
        var (person, previousName) = await CreatePersonWithPreviousNameAsync();

        var command = GetSubcommand("update");
        var parseResult = command.Parse($"--id {previousName.PreviousNameId} --last-name {previousName.LastName}");

        // Act
        var result = await parseResult.InvokeAsync();

        // Assert
        Assert.Equal(0, result);

        var eventCount = await WithDbContextAsync(dbContext => dbContext.ProcessEvents
            .CountAsync(pe => pe.EventName == nameof(PreviousNameUpdatedEvent) && pe.PersonIds.Contains(person.PersonId)));
        Assert.Equal(0, eventCount);
    }

    [Fact]
    public async Task Delete_SoftDeletesPreviousNameAndPublishesPreviousNameDeletedEvent()
    {
        // Arrange
        var (person, previousName) = await CreatePersonWithPreviousNameAsync();

        var command = GetSubcommand("delete");
        var parseResult = command.Parse($"--id {previousName.PreviousNameId}");

        // Act
        var result = await parseResult.InvokeAsync();

        // Assert
        Assert.Equal(0, result);

        await WithDbContextAsync(async dbContext =>
        {
            Assert.False(await dbContext.PreviousNames.AnyAsync(n => n.PreviousNameId == previousName.PreviousNameId));

            var deleted = await dbContext.PreviousNames
                .IgnoreQueryFilters([QueryFilterNames.Deleted])
                .SingleAsync(n => n.PreviousNameId == previousName.PreviousNameId);
            Assert.NotNull(deleted.DeletedOn);
        });

        var (process, processEvent) = await GetProcessAndEventAsync<PreviousNameDeletedEvent>(person.PersonId);

        Assert.Equal(ProcessType.PreviousNameDeleting, process.ProcessType);
        Assert.Equal(SystemUser.SystemUserId, process.UserId);

        var deletedEvent = Assert.IsType<PreviousNameDeletedEvent>(processEvent.Payload);
        Assert.Equal(person.PersonId, deletedEvent.PersonId);
        Assert.Equal(previousName.PreviousNameId, deletedEvent.PreviousName.PreviousNameId);
        Assert.Equal(previousName.LastName, deletedEvent.PreviousName.LastName);
    }

    [Fact]
    public async Task Delete_PreviousNameAlreadyDeleted_ReturnsError()
    {
        // Arrange
        var (_, previousName) = await CreatePersonWithPreviousNameAsync();

        var command = GetSubcommand("delete");
        var parseResult = command.Parse($"--id {previousName.PreviousNameId}");
        await parseResult.InvokeAsync();

        // Act
        var result = await parseResult.InvokeAsync();

        // Assert
        Assert.Equal(1, result);
    }

    private Command GetSubcommand(string name) =>
        Commands.CreatePreviousNamesCommand(Configuration).Subcommands.Single(c => c.Name == name);

    private async Task<(Person Person, PreviousName PreviousName)> CreatePersonWithPreviousNameAsync()
    {
        var person = await TestData.CreatePersonAsync(p => p
            .WithPreviousNames((TestData.GenerateFirstName(), TestData.GenerateMiddleName(), TestData.GenerateLastName(), new DateTime(2020, 8, 1, 0, 0, 0, DateTimeKind.Utc))));

        var previousName = await WithDbContextAsync(dbContext =>
            dbContext.PreviousNames.SingleAsync(n => n.PersonId == person.PersonId));

        return (person, previousName);
    }

    // Finds the single process event of the given type raised for the given person, along with the process it belongs to.
    private Task<(Core.DataStore.Postgres.Models.Process Process, ProcessEvent ProcessEvent)> GetProcessAndEventAsync<TEvent>(Guid personId) =>
        WithDbContextAsync(async dbContext =>
        {
            var processEvents = await dbContext.ProcessEvents
                .Where(pe => pe.EventName == typeof(TEvent).Name && pe.PersonIds.Contains(personId))
                .ToListAsync();

            var processEvent = Assert.Single(processEvents);

            var process = await dbContext.Processes.SingleAsync(p => p.ProcessId == processEvent.ProcessId);

            return (process, processEvent);
        });
}
