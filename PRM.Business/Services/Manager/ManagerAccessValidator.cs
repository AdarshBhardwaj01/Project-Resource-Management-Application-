using PRM.Business.Helpers;
using PRM.Business.Interfaces.Repositories;
using PRM.Business.Interfaces.Services;
using PRM.Common.Exceptions;
using PRM.Models.DTOs.Manager;
using PRM.Models.Entities;
using PRM.Models.Enums;

namespace PRM.Business.Services.Manager;

public class ManagerAccessValidator : IManagerAccessValidator
{
    private readonly IUserRepository _userRepository;
    private readonly IResourceRepository _resourceRepository;
    private readonly IProjectRepository _projectRepository;

    public ManagerAccessValidator(
        IUserRepository userRepository,
        IResourceRepository resourceRepository,
        IProjectRepository projectRepository)
    {
        _userRepository = userRepository;
        _resourceRepository = resourceRepository;
        _projectRepository = projectRepository;
    }

    public async Task ValidateManagerUserAsync(int managerUserId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.FindByUsernameOrIdAsync(managerUserId.ToString(), cancellationToken);
        if (user is null || !user.IsActive)
        {
            throw new BusinessValidationException("Manager account not found or inactive.");
        }

        if (!UserRoleHelper.HasRole(user, ApplicationRole.Manager))
        {
            throw new BusinessValidationException("Only managers can perform this action.");
        }
    }

    public async Task<Resource> GetTeamResourceOrThrowAsync(
        int managerUserId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        await ValidateManagerUserAsync(managerUserId, cancellationToken);
        var resource = await _resourceRepository.GetByUserIdWithDetailsAsync(userId, cancellationToken);
        if (resource is null || !resource.User.IsActive)
        {
            throw new BusinessValidationException("Employee not found or inactive.");
        }

        if (!UserRoleHelper.HasRole(resource.User, ApplicationRole.Employee))
        {
            throw new BusinessValidationException("Only employees can be allocated to projects.");
        }

        if (resource.ManagerUserId != managerUserId)
        {
            throw new BusinessValidationException("Employee is not assigned to your team.");
        }

        return resource;
    }

    public async Task ValidateProjectForAllocationAsync(
        CreateAllocationRequest request,
        int managerUserId,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdForManagerAsync(
            request.ProjectId,
            managerUserId,
            cancellationToken);
        if (project is null)
        {
            throw new BusinessValidationException("Project not found or not assigned to you.");
        }

        if (project.Status is not (ProjectStatus.Active or ProjectStatus.Planned))
        {
            throw new BusinessValidationException("Project must be in ACTIVE or PLANNED status.");
        }

        var fromDate = request.FromDate.Date;
        var toDate = request.ToDate.Date;
        if (fromDate < project.StartDate.Date || toDate > project.EndDate.Date)
        {
            throw new BusinessValidationException("Allocation dates must fall within the project timeline.");
        }
    }

    public void ValidateAllocationRequest(CreateAllocationRequest request)
    {
        if (request.EmployeeId <= 0 || request.ProjectId <= 0)
        {
            throw new BusinessValidationException("Employee ID and Project ID are required.");
        }

        if (request.UtilisationPercent <= 0 || request.UtilisationPercent > 100)
        {
            throw new BusinessValidationException("Utilisation must be between 1 and 100.");
        }

        if (request.FromDate.Date >= request.ToDate.Date)
        {
            throw new BusinessValidationException("From date must be before to date.");
        }

        var today = DateTime.UtcNow.Date;
        if (request.FromDate.Date < today)
        {
            throw new BusinessValidationException("From date must be today or later.");
        }

        if (request.ToDate.Date <= today)
        {
            throw new BusinessValidationException("To date must be after today.");
        }
    }
}
