using PRM.Models.DTOs.Manager;
using PRM.Models.Entities;

namespace PRM.Business.Interfaces.Services;

public interface IManagerAccessValidator
{
    Task ValidateManagerUserAsync(int managerUserId, CancellationToken cancellationToken = default);

    Task<Resource> GetTeamResourceOrThrowAsync(
        int managerUserId,
        int userId,
        CancellationToken cancellationToken = default);

    Task ValidateProjectForAllocationAsync(
        CreateAllocationRequest request,
        int managerUserId,
        CancellationToken cancellationToken = default);

    void ValidateAllocationRequest(CreateAllocationRequest request);
}
