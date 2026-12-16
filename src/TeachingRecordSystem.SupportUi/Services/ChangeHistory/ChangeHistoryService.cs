using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using TeachingRecordSystem.Core.DataStore.Postgres;
using TeachingRecordSystem.Core.DataStore.Postgres.Models;
using TeachingRecordSystem.Core.Models.SupportTasks;
using TeachingRecordSystem.SupportUi.Infrastructure.Security;
using TeachingRecordSystem.SupportUi.Infrastructure.Security.Requirements;

namespace TeachingRecordSystem.SupportUi.Services.ChangeHistory;

public class ChangeHistoryService(
    TrsDbContext dbContext,
    ReferenceDataCache referenceDataCache,
    IAuthorizationService authorizationService)
{
    public async Task<ResultPage<ProcessChangeHistoryEntry>> GetChangeHistoryByPersonAsync(
        Guid personId,
        ClaimsPrincipal user,
        PaginationOptions paginationOptions,
        CancellationToken cancellationToken = default)
    {
        var alertTypesWithReadPermission = await referenceDataCache.GetAlertTypesAsync(activeOnly: false)
            .ToAsyncEnumerableAsync()
            .Select(async (AlertType at, CancellationToken _) => (
                AlertType: at,
                CanRead: (await authorizationService.AuthorizeAsync(user, at.AlertTypeId, new AlertTypePermissionRequirement(Permissions.Alerts.Read))) is { Succeeded: true }))
            .Where(t => t.CanRead)
            .ToArrayAsync(cancellationToken);

        var alertTypeIdsWithReadPermission = alertTypesWithReadPermission.Select(at => at.AlertType.AlertTypeId).ToArray();

        var dqtSanctionCodesWithReadPermission = alertTypesWithReadPermission
            .Select(at => at.AlertType.DqtSanctionCode)
            .Where(sc => sc is not null)
            .ToArray();

        var processTypesToQuery = new[]
        {
            ProcessType.PersonCreating,
            ProcessType.PersonCreatingInDqt,
            ProcessType.PersonImportingIntoDqt,
            ProcessType.PersonMigratingFromDqt,
            ProcessType.PersonUpdatingInDqt,
            ProcessType.PersonDeactivatingInDqt,
            ProcessType.PersonReactivatingInDqt,
            ProcessType.PersonMergingInDqt,
            ProcessType.PersonMerging,
            ProcessType.PersonUnmerging,
            ProcessType.PersonDeactivating,
            ProcessType.PersonReactivating,
            ProcessType.PersonDeceased,
            ProcessType.PersonDetailsUpdating,
            ProcessType.PreviousNameUpdating,
            ProcessType.PreviousNameDeleting,
            ProcessType.AlertCreating,
            ProcessType.AlertUpdating,
            ProcessType.AlertDeleting,
            ProcessType.AlertDeactivatingInDqt,
            ProcessType.AlertImportingIntoDqt,
            ProcessType.AlertReactivatingInDqt,
            ProcessType.AlertMigratingFromDqt,
            ProcessType.InductionCreatingInDqt,
            ProcessType.InductionUpdatingInDqt,
            ProcessType.InductionImportingIntoDqt,
            ProcessType.InductionDeactivatingInDqt,
            ProcessType.InductionReactivatingInDqt,
            ProcessType.PersonInductionStatusChangingInDqt,
            ProcessType.InitialTeacherTrainingCreatingInDqt,
            ProcessType.InitialTeacherTrainingUpdatingInDqt,
            ProcessType.QtsRegistrationCreatingInDqt,
            ProcessType.QtsRegistrationUpdatingInDqt,
            ProcessType.ChangeOfNameRequestCreating,
            ProcessType.ChangeOfNameRequestApproving,
            ProcessType.ChangeOfNameRequestCancelling,
            ProcessType.ChangeOfNameRequestRejecting,
            ProcessType.ChangeOfDateOfBirthRequestCreating,
            ProcessType.ChangeOfDateOfBirthRequestApproving,
            ProcessType.ChangeOfDateOfBirthRequestCancelling,
            ProcessType.ChangeOfDateOfBirthRequestRejecting,
            ProcessType.NpqTrnRequestApproving,
            ProcessType.MandatoryQualificationCreating,
            ProcessType.MandatoryQualificationUpdating,
            ProcessType.MandatoryQualificationDeleting,
            ProcessType.MandatoryQualificationDeactivatingInDqt,
            ProcessType.MandatoryQualificationImportingIntoDqt,
            ProcessType.MandatoryQualificationMigratingFromDqt,
            ProcessType.RouteToProfessionalStatusCreating,
            ProcessType.RouteToProfessionalStatusUpdating,
            ProcessType.RouteToProfessionalStatusDeleting,
            ProcessType.RouteToProfessionalStatusMigratingFromDqt,
            ProcessType.PersonInductionUpdating,
            ProcessType.PersonCpdInductionUpdating,
            ProcessType.PersonWelshInductionUpdating,
            ProcessType.InductionMigratingFromDqt,
            ProcessType.NoteCreating,
            ProcessType.PersonOneLoginUserDisconnecting,
            ProcessType.PersonOneLoginUserConnecting,
            ProcessType.OneLoginUserRecordMatchingSupportTaskCompleting,
            ProcessType.OneLoginUserIdVerificationSupportTaskCompleting,
            ProcessType.OneLoginUserPersonConnecting,
            ProcessType.OneLoginUserPersonDisconnecting,
            ProcessType.NotifyingQtsAwardee,
            ProcessType.NotifyingInternationalQtsAwardee,
            ProcessType.NotifyingEytsAwardee,
            ProcessType.NotifyingQtlsAwardee,
            ProcessType.NotifyingInductionCompletee,
            ProcessType.NotifyingLapsedQtlsHolder,
            ProcessType.NotifyingTrnRecipient,
            ProcessType.TeacherPensionsRecordImporting,
            ProcessType.PersonImportingFromEwcWales,
            ProcessType.TrnAllocating,
            ProcessType.TrnRequestCreating,
            ProcessType.TrnRequestResolving,
            ProcessType.TrnRequestActivating,
            ProcessType.TrnRequestManualChecksNeededTaskCompleting,
            ProcessType.TrnRequestResetting,
            ProcessType.SupportTaskDeleting,
            ProcessType.SupportTaskAllocating,
            ProcessType.SupportTasksAssigning,
            ProcessType.TeacherPensionsDuplicateSupportTaskResolvingWithMerge,
            ProcessType.TeacherPensionsDuplicateSupportTaskResolvingWithoutMerge,
            ProcessType.TeacherSigningIn
        };

        var processes = await FilterRelevantTeacherSigningInProcesses(
                dbContext.Processes.AsSplitQuery().Where(p => p.PersonIds.Contains(personId) && processTypesToQuery.Contains(p.ProcessType)))
            .Include(p => p.User)
            .Include(p => p.Events)
            .OrderByDescending(p => p.CreatedOn)
            .ToListAsync(cancellationToken);

        // Filter alert processes by alert type permissions
        var alertProcessTypes = new[]
        {
            ProcessType.AlertCreating,
            ProcessType.AlertUpdating,
            ProcessType.AlertDeleting,
            ProcessType.AlertDeactivatingInDqt,
            ProcessType.AlertImportingIntoDqt,
            ProcessType.AlertReactivatingInDqt,
            ProcessType.AlertMigratingFromDqt
        };
        var alertFilteredProcesses = processes.Where(p =>
        {
            if (!alertProcessTypes.Contains(p.ProcessType))
            {
                return true;
            }

            var alertEvent = p.Events!.First(e => e.Payload is
                AlertCreatedEvent or AlertUpdatedEvent or AlertDeletedEvent or
                AlertDqtDeactivatedEvent or AlertDqtImportedEvent or AlertDqtReactivatedEvent or AlertMigratedEvent);
            (Guid? alertTypeId, EventModels.AlertDqtSanctionCode? dqtSanctionCode) = alertEvent.Payload switch
            {
                AlertCreatedEvent created => (created.Alert.AlertTypeId, created.Alert.DqtSanctionCode),
                AlertUpdatedEvent updated => (updated.Alert.AlertTypeId, updated.Alert.DqtSanctionCode),
                AlertDeletedEvent deleted => (deleted.Alert.AlertTypeId, deleted.Alert.DqtSanctionCode),
                AlertDqtDeactivatedEvent deactivated => (deactivated.Alert.AlertTypeId, deactivated.Alert.DqtSanctionCode),
                AlertDqtImportedEvent imported => (imported.Alert.AlertTypeId, imported.Alert.DqtSanctionCode),
                AlertDqtReactivatedEvent reactivated => (reactivated.Alert.AlertTypeId, reactivated.Alert.DqtSanctionCode),
                AlertMigratedEvent migrated => (migrated.Alert.AlertTypeId, migrated.Alert.DqtSanctionCode),
                _ => (null, null)
            };

            return (alertTypeId.HasValue && alertTypeIdsWithReadPermission.Contains(alertTypeId.Value))
                || (dqtSanctionCode is not null && dqtSanctionCodesWithReadPermission.Contains(dqtSanctionCode.Value));
        }).ToList();

        var totalItemCount = alertFilteredProcesses.Count;
        var pageNumber = ResultPage.ResolveCurrentPage(paginationOptions.PageNumber, paginationOptions.PageSize, totalItemCount);

        var pageOfProcesses = alertFilteredProcesses
            .Skip((pageNumber - 1) * paginationOptions.PageSize)
            .Take(paginationOptions.PageSize)
            .ToArray();

        var contextData = await GetContextDataAsync(pageOfProcesses, cancellationToken);
        var context = ChangeHistoryContext.ForPerson(personId, contextData);

        var items = pageOfProcesses
            .Select(p => new ProcessChangeHistoryEntry(p, new RaisedByUserInfo { Name = p.DqtUserName ?? p.User?.Name! }, context))
            .ToArray();

        return new ResultPage<ProcessChangeHistoryEntry>(items, pageNumber, paginationOptions.PageSize, totalItemCount);
    }

    public async Task<IReadOnlyCollection<ProcessChangeHistoryEntry>> GetChangeHistoryBySupportTaskAsync(
        string supportTaskReference,
        CancellationToken cancellationToken = default)
    {
        var results = await FilterRelevantTeacherSigningInProcesses(
                dbContext.Processes.AsSplitQuery().Where(p => p.SupportTaskReferences.Contains(supportTaskReference)))
            .Include(p => p.User)
            .Include(p => p.Events)
            .OrderByDescending(p => p.CreatedOn)
            .Select(process =>
                new Result(
                    process,
                    new RaisedByUserInfo
                    {
                        Name = process.User != null ? process.User.Name : process.DqtUserName!
                    }))
            .ToArrayAsync(cancellationToken);

        var contextData = await GetContextDataAsync(results.Select(r => r.Process).AsReadOnly(), cancellationToken);
        var context = ChangeHistoryContext.ForSupportTask(supportTaskReference, contextData);

        return results.Select(r => new ProcessChangeHistoryEntry(r.Process, r.RaisedByUser, context)).AsReadOnly();
    }

    public async Task<ResultPage<ProcessChangeHistoryEntry>> GetChangeHistoryByOneLoginUserAsync(
        string oneLoginUserSubject,
        PaginationOptions paginationOptions,
        CancellationToken cancellationToken = default)
    {
        var query = FilterRelevantTeacherSigningInProcesses(
                dbContext.Processes.AsSplitQuery().Where(p => p.OneLoginUserSubjects.Contains(oneLoginUserSubject)))
            .Include(p => p.User)
            .Include(p => p.Events)
            .OrderByDescending(p => p.CreatedOn);

        var allProcesses = await query.ToListAsync(cancellationToken);

        var totalCount = allProcesses.Count;
        var pageNumber = ResultPage.ResolveCurrentPage(paginationOptions.PageNumber, paginationOptions.PageSize, totalCount);

        var pageOfProcesses = allProcesses
            .Skip((pageNumber - 1) * paginationOptions.PageSize)
            .Take(paginationOptions.PageSize)
            .ToArray();

        var results = pageOfProcesses
            .Select(process =>
                new Result(
                    process,
                    new RaisedByUserInfo { Name = process.User != null ? process.User.Name : process.DqtUserName! }))
            .ToArray();

        var contextData = await GetContextDataAsync(results.Select(r => r.Process).AsReadOnly(), cancellationToken);
        var context = ChangeHistoryContext.ForOneLoginUser(oneLoginUserSubject, contextData);

        var items = results
            .Select(r => new ProcessChangeHistoryEntry(r.Process, r.RaisedByUser, context))
            .ToArray();

        return new ResultPage<ProcessChangeHistoryEntry>(items, pageNumber, paginationOptions.PageSize, totalCount);
    }

    public async Task<ContextData> GetContextDataAsync(IReadOnlyCollection<Process> allResults, CancellationToken cancellationToken = default)
    {
        var allPersonIds = allResults
            .SelectMany(r =>
            {
                var personIds = r.PersonIds.ToList();

                // Support tasks that assign the PersonId to a OneLogin don't have PersonId set on the event itself;
                // explicitly include it here.
                r.Events!
                    .Select(e => e.Payload)
                    .OfType<SupportTaskUpdatedEvent>()
                    .SelectMany(e => e.SupportTask.Data is IOneLoginUserMatchingData { PersonId: { } personId } ? [personId] : Array.Empty<Guid>())
                    .ForEach(personIds.Add);

                return personIds;
            })
            .Distinct()
            .ToArray();

        var allPersons = await dbContext.Persons
            .IgnoreQueryFilters([QueryFilterNames.Person.Deactivated])
            .Where(p => allPersonIds.Contains(p.PersonId))
            .Select(p => new ChangeHistoryContext.PersonInfo(p.PersonId, p.Trn, p.FirstName, p.LastName))
            .ToArrayAsync(cancellationToken);

        var allOneLoginUserSubjects = allResults.SelectMany(r => r.OneLoginUserSubjects).Distinct().ToArray();

        var allOneLoginUsers = await dbContext.OneLoginUsers
            .Where(u => allOneLoginUserSubjects.Contains(u.Subject))
            .Select(u => new ChangeHistoryContext.OneLoginUserInfo(u.Subject, u.EmailAddress))
            .ToArrayAsync(cancellationToken);

        var allEvents = allResults.SelectMany(r => r.Events!).Select(e => e.Payload).ToArray();

        var allUserIds = allEvents
            .OfType<SupportTaskUpdatedEvent>()
            .Select(e => e.SupportTask.AssignedToUserId)
            .OfType<Guid>()
            .Distinct()
            .ToArray();

        var allUserNames = allUserIds.Length > 0
            ? await dbContext.Users
                .Where(u => allUserIds.Contains(u.UserId))
                .Select(u => new { u.UserId, u.Name })
                .ToDictionaryAsync(u => u.UserId, u => u.Name, cancellationToken)
            : [];

        var allApplicationUserIds = allEvents
            .OfType<TrnRequestUpdatedEvent>()
            .SelectMany(e => new[] { e.TrnRequest.ApplicationUserId, e.SourceApplicationUserId })
            .Distinct()
            .ToArray();

        var allApplicationUsers = allApplicationUserIds.Length > 0
            ? await dbContext.ApplicationUsers
                .Where(u => allApplicationUserIds.Contains(u.UserId))
                .Select(u => new ChangeHistoryContext.ApplicationUserInfo(u.UserId, u.Name, u.ShortName))
                .ToDictionaryAsync(u => u.UserId, u => u, cancellationToken)
            : [];

        return new(
            allPersons.ToDictionary(p => p.PersonId, p => p),
            allOneLoginUsers.ToDictionary(u => u.OneLoginUserSubject, u => u),
            allUserNames,
            allApplicationUsers);
    }

    public record ContextData(
        IReadOnlyDictionary<Guid, ChangeHistoryContext.PersonInfo> AllPersons,
        IReadOnlyDictionary<string, ChangeHistoryContext.OneLoginUserInfo> AllOneLoginUsers,
        IReadOnlyDictionary<Guid, string> AllUserNames,
        IReadOnlyDictionary<Guid, ChangeHistoryContext.ApplicationUserInfo> AllApplicationUsers);


    private record Result(Process Process, RaisedByUserInfo RaisedByUser);


    private static IQueryable<Process> FilterRelevantTeacherSigningInProcesses(IQueryable<Process> query)
    {
        return query.Where(p =>
            p.ProcessType != ProcessType.TeacherSigningIn ||
            p.Events!.Any(e =>
                e.EventName == nameof(OneLoginUserCreatedEvent) ||
                e.EventName == nameof(OneLoginUserUpdatedEvent) ||
                e.EventName == nameof(TrnRequestCreatedEvent) ||
                e.EventName == nameof(SupportTaskCreatedEvent)) ||
            (p.Events!.Any(e => e.EventName == nameof(OneLoginUserSignedInEvent)) &&
             !p.Events!.Any(e => e.EventName == nameof(AuthorizeAccessRequestCompletedEvent))));
    }
}
