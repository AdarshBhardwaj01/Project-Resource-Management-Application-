using PRM.Models.DTOs.Manager;

namespace PRM.Business.Interfaces.Services;

public interface IManagerTimesheetService
{
    Task<ManagerTeamTimesheetsResponse> GetTeamTimesheetsAsync(
        int managerUserId,
        DateTime? weekStartDate,
        CancellationToken cancellationToken = default);

    Task<ManagerEmployeeTimesheetDetailDto> GetEmployeeTimesheetDetailAsync(
        int managerUserId,
        int employeeId,
        DateTime? weekStartDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FrozenTimesheetItemDto>> GetFrozenTimesheetsAsync(
        int managerUserId,
        CancellationToken cancellationToken = default);

    Task<string> RestoreFrozenTimesheetAsync(
        int managerUserId,
        RestoreFrozenTimesheetRequest request,
        CancellationToken cancellationToken = default);
}
