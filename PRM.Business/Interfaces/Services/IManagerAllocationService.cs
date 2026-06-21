using PRM.Models.DTOs.Manager;

namespace PRM.Business.Interfaces.Services;

public interface IManagerAllocationService
{
    Task<string> AllocateResourceAsync(
        int managerUserId,
        CreateAllocationRequest request,
        CancellationToken cancellationToken = default);

    Task<EmployeeDrillDownDto> GetEmployeeDrillDownAsync(
        int managerUserId,
        int employeeId,
        CancellationToken cancellationToken = default);

    Task<EmployeeUtilisationPreviewDto> GetEmployeeUtilisationPreviewAsync(
        int managerUserId,
        int employeeId,
        CancellationToken cancellationToken = default);

    Task<AllocationValidationDto> ValidateAllocationAsync(
        int managerUserId,
        CreateAllocationRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProjectAllocationListItemDto>> GetProjectActiveAllocationsAsync(
        int managerUserId,
        int projectId,
        CancellationToken cancellationToken = default);

    Task<string> EndAllocationAsync(
        int managerUserId,
        int allocationId,
        CancellationToken cancellationToken = default);
}
