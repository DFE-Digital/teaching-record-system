namespace TeachingRecordSystem.Core.Events.Models;

public record PreviousName
{
    public required Guid PreviousNameId { get; init; }
    public required string FirstName { get; init; }
    public required string MiddleName { get; init; }
    public required string LastName { get; init; }

    public static PreviousName FromModel(DataStore.Postgres.Models.PreviousName model) => new()
    {
        PreviousNameId = model.PreviousNameId,
        FirstName = model.FirstName,
        MiddleName = model.MiddleName,
        LastName = model.LastName
    };
}
