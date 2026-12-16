namespace TeachingRecordSystem.Core.Events;

public record PreviousNameUpdatedEvent : IEvent
{
    public required Guid EventId { get; init; }
    Guid[] IEvent.PersonIds => [PersonId];
    string[] IEvent.OneLoginUserSubjects => [];
    string[] IEvent.SupportTaskReferences => [];
    public required Guid PersonId { get; init; }
    public required EventModels.PreviousName PreviousName { get; init; }
    public required EventModels.PreviousName OldPreviousName { get; init; }
}
