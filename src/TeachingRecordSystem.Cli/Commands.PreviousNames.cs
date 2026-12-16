using System.Transactions;
using Microsoft.Extensions.DependencyInjection;
using TeachingRecordSystem.Core.DataStore.Postgres;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;

namespace TeachingRecordSystem.Cli;

public partial class Commands
{
    public static Command CreatePreviousNamesCommand(IConfiguration configuration)
    {
        return new Command("previous-names", "Commands for managing a person's previous names.")
        {
            CreateListCommand(),
            CreateUpdateCommand(),
            CreateDeleteCommand()
        };

        Option<string> CreateConnectionStringOption()
        {
            var connectionStringOption = new Option<string>("--connection-string") { Required = true };

            var configuredConnectionString = configuration.GetConnectionString("DefaultConnection");
            if (configuredConnectionString is not null)
            {
                connectionStringOption.DefaultValueFactory = _ => configuredConnectionString;
            }

            return connectionStringOption;
        }

        ServiceProvider CreateServices(string connectionString) =>
            new ServiceCollection()
                .AddTimeProvider()
                .AddDatabase(connectionString)
                .AddMemoryCache()
                .AddWebhookMessageFactory()
                .AddEventPublisher()
                .BuildServiceProvider();

        Command CreateListCommand()
        {
            var trnOption = new Option<string>("--trn") { Required = true };
            var connectionStringOption = CreateConnectionStringOption();

            var command = new Command("list", "Lists the previous names for a person, with the ID needed to update or delete each one.")
            {
                trnOption,
                connectionStringOption
            };

            command.SetAction(
                async parseResult =>
                {
                    var trn = parseResult.GetRequiredValue(trnOption);
                    var connectionString = parseResult.GetRequiredValue(connectionStringOption);

                    await using var services = CreateServices(connectionString);
                    using var scope = services.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<TrsDbContext>();

                    var personId = await dbContext.Persons
                        .IgnoreQueryFilters([QueryFilterNames.Person.Deactivated])
                        .Where(p => p.Trn == trn)
                        .Select(p => (Guid?)p.PersonId)
                        .SingleOrDefaultAsync();

                    if (personId is null)
                    {
                        parseResult.InvocationConfiguration.Error.WriteLine("Person was not found");
                        return 1;
                    }

                    var previousNames = await dbContext.PreviousNames
                        .Where(n => n.PersonId == personId)
                        .OrderByDescending(n => n.CreatedOn)
                        .ToListAsync();

                    var output = parseResult.InvocationConfiguration.Output;

                    if (previousNames.Count == 0)
                    {
                        output.WriteLine($"TRN {trn} has no previous names.");
                        return 0;
                    }

                    output.WriteLine("ID\tCreated\tFirst name\tMiddle name\tLast name");
                    foreach (var previousName in previousNames)
                    {
                        output.WriteLine(
                            $"{previousName.PreviousNameId}\t{previousName.CreatedOn:yyyy-MM-dd}\t{previousName.FirstName}\t{previousName.MiddleName}\t{previousName.LastName}");
                    }

                    return 0;
                });

            return command;
        }

        Command CreateUpdateCommand()
        {
            var idOption = new Option<Guid>("--id") { Required = true, Description = "The ID of the previous name, as shown by 'previous-names list'." };
            var firstNameOption = new Option<string>("--first-name");
            var middleNameOption = new Option<string>("--middle-name") { Description = "Pass an empty string to remove the middle name." };
            var lastNameOption = new Option<string>("--last-name");
            var connectionStringOption = CreateConnectionStringOption();

            var command = new Command("update", "Amends an existing previous name. Only the parts of the name that are specified are changed.")
            {
                idOption,
                firstNameOption,
                middleNameOption,
                lastNameOption,
                connectionStringOption
            };

            command.SetAction(
                async parseResult =>
                {
                    var previousNameId = parseResult.GetRequiredValue(idOption);
                    var firstName = parseResult.GetValue(firstNameOption)?.Trim();
                    var middleName = parseResult.GetValue(middleNameOption)?.Trim();
                    var lastName = parseResult.GetValue(lastNameOption)?.Trim();
                    var connectionString = parseResult.GetRequiredValue(connectionStringOption);

                    var error = parseResult.InvocationConfiguration.Error;

                    if (firstName is null && middleName is null && lastName is null)
                    {
                        error.WriteLine("At least one of --first-name, --middle-name or --last-name must be specified.");
                        return 1;
                    }

                    if (firstName is "" || lastName is "")
                    {
                        error.WriteLine("First name and last name cannot be empty.");
                        return 1;
                    }

                    if (firstName?.Length > Person.FirstNameMaxLength ||
                        middleName?.Length > Person.MiddleNameMaxLength ||
                        lastName?.Length > Person.LastNameMaxLength)
                    {
                        error.WriteLine(
                            $"Names cannot be longer than {Person.FirstNameMaxLength} (first), {Person.MiddleNameMaxLength} (middle) or {Person.LastNameMaxLength} (last) characters.");
                        return 1;
                    }

                    await using var services = CreateServices(connectionString);

                    using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

                    using var scope = services.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<TrsDbContext>();
                    var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();
                    var eventPublisher = scope.ServiceProvider.GetRequiredService<IEventPublisher>();

                    var previousName = await dbContext.PreviousNames.SingleOrDefaultAsync(n => n.PreviousNameId == previousNameId);

                    if (previousName is null)
                    {
                        error.WriteLine("Previous name was not found");
                        return 1;
                    }

                    var oldPreviousName = EventModels.PreviousName.FromModel(previousName);

                    previousName.FirstName = firstName ?? previousName.FirstName;
                    previousName.MiddleName = middleName ?? previousName.MiddleName;
                    previousName.LastName = lastName ?? previousName.LastName;

                    var newPreviousName = EventModels.PreviousName.FromModel(previousName);

                    if (newPreviousName == oldPreviousName)
                    {
                        parseResult.InvocationConfiguration.Output.WriteLine("Previous name is unchanged.");
                        return 0;
                    }

                    var now = timeProvider.UtcNow;
                    previousName.UpdatedOn = now;

                    var processContext = new ProcessContext(ProcessType.PreviousNameUpdating, now, SystemUser.SystemUserId);

                    // The event scope runs its handlers when it's disposed, so it has to close before the transaction
                    // is completed.
                    await using (var eventScope = eventPublisher.GetOrCreateEventScope(processContext))
                    {
                        await dbContext.SaveChangesAsync();

                        await eventScope.PublishEventAsync(
                            new PreviousNameUpdatedEvent
                            {
                                EventId = Guid.NewGuid(),
                                PersonId = previousName.PersonId,
                                PreviousName = newPreviousName,
                                OldPreviousName = oldPreviousName
                            });
                    }

                    transaction.Complete();

                    parseResult.InvocationConfiguration.Output.WriteLine(
                        $"Updated previous name from '{FormatName(oldPreviousName)}' to '{FormatName(newPreviousName)}'.");
                    return 0;
                });

            return command;
        }

        Command CreateDeleteCommand()
        {
            var idOption = new Option<Guid>("--id") { Required = true, Description = "The ID of the previous name, as shown by 'previous-names list'." };
            var connectionStringOption = CreateConnectionStringOption();

            var command = new Command("delete", "Deletes a previous name.")
            {
                idOption,
                connectionStringOption
            };

            command.SetAction(
                async parseResult =>
                {
                    var previousNameId = parseResult.GetRequiredValue(idOption);
                    var connectionString = parseResult.GetRequiredValue(connectionStringOption);

                    await using var services = CreateServices(connectionString);

                    using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

                    using var scope = services.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<TrsDbContext>();
                    var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();
                    var eventPublisher = scope.ServiceProvider.GetRequiredService<IEventPublisher>();

                    var previousName = await dbContext.PreviousNames.SingleOrDefaultAsync(n => n.PreviousNameId == previousNameId);

                    if (previousName is null)
                    {
                        parseResult.InvocationConfiguration.Error.WriteLine("Previous name was not found");
                        return 1;
                    }

                    var now = timeProvider.UtcNow;

                    var processContext = new ProcessContext(ProcessType.PreviousNameDeleting, now, SystemUser.SystemUserId);

                    // The event scope runs its handlers when it's disposed, so it has to close before the transaction
                    // is completed.
                    await using (var eventScope = eventPublisher.GetOrCreateEventScope(processContext))
                    {
                        // Soft deleted; the person search attribute triggers drop names with a deleted_on value
                        previousName.DeletedOn = now;
                        previousName.UpdatedOn = now;

                        await dbContext.SaveChangesAsync();

                        await eventScope.PublishEventAsync(
                            new PreviousNameDeletedEvent
                            {
                                EventId = Guid.NewGuid(),
                                PersonId = previousName.PersonId,
                                PreviousName = EventModels.PreviousName.FromModel(previousName)
                            });
                    }

                    transaction.Complete();

                    parseResult.InvocationConfiguration.Output.WriteLine(
                        $"Deleted previous name '{FormatName(EventModels.PreviousName.FromModel(previousName))}'.");
                    return 0;
                });

            return command;
        }

        static string FormatName(EventModels.PreviousName name) =>
            string.JoinNonEmpty(' ', name.FirstName, name.MiddleName, name.LastName);
    }
}
