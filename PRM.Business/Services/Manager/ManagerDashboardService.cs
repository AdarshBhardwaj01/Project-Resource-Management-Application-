using PRM.Business.Formatters;
using PRM.Business.Helpers;
using PRM.Business.Interfaces.Repositories;
using PRM.Business.Interfaces.Services;
using PRM.Models.DTOs.Manager;
using PRM.Models.Enums;

namespace PRM.Business.Services.Manager;

public class ManagerDashboardService
{
    private readonly IResourceRepository _resourceRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IPrmSchedulerService _prmSchedulerService;
    private readonly IManagerAccessValidator _accessValidator;

    public ManagerDashboardService(
        IResourceRepository resourceRepository,
        IProjectRepository projectRepository,
        IPrmSchedulerService prmSchedulerService,
        IManagerAccessValidator accessValidator)
    {
        _resourceRepository = resourceRepository;
        _projectRepository = projectRepository;
        _prmSchedulerService = prmSchedulerService;
        _accessValidator = accessValidator;
    }

    public async Task<ResourceDashboardResponse> GetDashboardAsync(
        int managerUserId,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        await _prmSchedulerService.RecomputeAllResourcesAsync(cancellationToken);
        var resources = await _resourceRepository.GetResourcesWithSkillsForDashboardAsync(
            managerUserId,
            cancellationToken);
        var managerUserIds = (await _projectRepository.GetManagerUserIdsAsync(cancellationToken)).ToHashSet();
        var today = DateTime.UtcNow.Date;
        var benchEmployees = new List<ResourceDashboardBenchItemDto>();
        var activeEmployees = new List<ResourceDashboardActiveItemDto>();
        var overUtilisedCount = 0;
        var partialCount = 0;
        foreach (var resource in resources)
        {
            var usedPercent = ResourceSchedulerHelper.ComputeUtilisationPercent(resource, today);
            var status = ResourceSchedulerHelper.ComputeStatus(resource, today, managerUserIds);
            var skills = ManagerDisplayHelper.FormatSkills(resource.Skills);
            if (usedPercent > 100)
            {
                overUtilisedCount++;
            }
            else if (usedPercent > 0 && usedPercent < 100)
            {
                partialCount++;
            }

            if (status == ResourceStatus.Bench)
            {
                benchEmployees.Add(new ResourceDashboardBenchItemDto
                {
                    Id = resource.UserId,
                    FullName = resource.User.FullName,
                    Department = resource.User.Department,
                    Skills = skills
                });
                continue;
            }

            var availablePercent = 100 - usedPercent;
            activeEmployees.Add(new ResourceDashboardActiveItemDto
            {
                Id = resource.UserId,
                FullName = resource.User.FullName,
                Department = resource.User.Department,
                Skills = skills,
                AllocatedPercent = usedPercent,
                Availability = ManagerDisplayHelper.FormatAvailability(usedPercent, availablePercent)
            });
        }

        return new ResourceDashboardResponse
        {
            BenchEmployees = benchEmployees,
            ActiveEmployees = activeEmployees,
            BenchCount = benchEmployees.Count,
            OverUtilisedCount = overUtilisedCount,
            PartialCount = partialCount
        };
    }
}
