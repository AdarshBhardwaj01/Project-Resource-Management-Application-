using PRM.Business.Formatters;
using PRM.Business.Helpers;
using PRM.Business.Interfaces.Repositories;
using PRM.Business.Interfaces.Services;
using PRM.Common.Exceptions;
using PRM.Models.DTOs.Manager;
using PRM.Models.Entities;
using PRM.Models.Enums;

namespace PRM.Business.Services.Manager;

public class ManagerTeamBuildService
{
    private readonly IResourceRepository _resourceRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IPrmSchedulerService _prmSchedulerService;
    private readonly IManagerAccessValidator _accessValidator;

    public ManagerTeamBuildService(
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

    public async Task<TeamBuildResponse> BuildTeamAsync(
        int managerUserId,
        TeamBuildRequest request,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            throw new BusinessValidationException("Team build prompt is required.");
        }

        var roleSlots = TeamBuildRequirementParser.Parse(request.Prompt);
        if (roleSlots.Count == 0)
        {
            throw new BusinessValidationException(
                "Could not identify any roles from the prompt. " +
                "Please describe roles clearly, e.g. '1 Java developer, 1 QA engineer, 1 DevOps engineer'.");
        }

        await _prmSchedulerService.RecomputeAllResourcesAsync(cancellationToken);
        var allResources = await _resourceRepository.GetAllActiveResourcesWithSkillsAsync(cancellationToken);
        var managerUserIds = (await _projectRepository.GetManagerUserIdsAsync(cancellationToken)).ToHashSet();
        var today = DateTime.UtcNow.Date;
        var benchResources = allResources
            .Where(resource => ResourceSchedulerHelper.ComputeStatus(resource, today, managerUserIds) == ResourceStatus.Bench)
            .ToList();
        var assignedUserIds = new HashSet<int>();
        var results = new List<TeamRoleResultDto>();
        var slotNumber = 0;
        foreach (var slot in roleSlots)
        {
            for (var i = 0; i < slot.Count; i++)
            {
                slotNumber++;
                var best = benchResources
                    .Where(resource => !assignedUserIds.Contains(resource.UserId))
                    .Select(resource =>
                    {
                        var skills = ManagerDisplayHelper.FormatSkills(resource.Skills);
                        var score = SkillMatchHelper.ScoreEmployeeSkills(skills, slot.SkillKeywords);
                        var usedPercent = ResourceSchedulerHelper.ComputeUtilisationPercent(resource, today);
                        return new
                        {
                            Resource = resource,
                            Skills = skills,
                            Score = score,
                            UsedPercent = usedPercent,
                            MatchedSkills = SkillMatchHelper.FormatMatchedSkills(skills, slot.SkillKeywords),
                            Availability = SkillMatchHelper.FormatAvailabilityForDate(usedPercent, true, null)
                        };
                    })
                    .Where(item => item.Score > 0)
                    .OrderByDescending(item => item.Score)
                    .ThenBy(item => item.UsedPercent)
                    .FirstOrDefault();
                if (best is not null)
                {
                    assignedUserIds.Add(best.Resource.UserId);
                    results.Add(new TeamRoleResultDto
                    {
                        SlotNumber = slotNumber,
                        RoleLabel = slot.RoleLabel,
                        Filled = true,
                        EmployeeId = best.Resource.UserId,
                        EmployeeName = best.Resource.User.FullName,
                        Department = best.Resource.User.Department,
                        MatchedSkills = best.MatchedSkills,
                        Availability = best.Availability
                    });
                }
                else
                {
                    results.Add(new TeamRoleResultDto
                    {
                        SlotNumber = slotNumber,
                        RoleLabel = slot.RoleLabel,
                        Filled = false,
                        GapReason = BuildTeamGapReason(slot.SkillKeywords, allResources, assignedUserIds, today)
                    });
                }
            }
        }

        return new TeamBuildResponse
        {
            Roles = results,
            FilledCount = results.Count(r => r.Filled),
            GapCount = results.Count(r => !r.Filled)
        };
    }

    private static string BuildTeamGapReason(
        IReadOnlyList<string> skillKeywords,
        IReadOnlyList<Resource> allResources,
        HashSet<int> assignedUserIds,
        DateTime today)
    {
        var withSkill = allResources
            .Where(resource => !assignedUserIds.Contains(resource.UserId))
            .Where(resource => SkillMatchHelper.ScoreEmployeeSkills(
                ManagerDisplayHelper.FormatSkills(resource.Skills),
                skillKeywords) > 0)
            .ToList();
        if (withSkill.Count == 0)
        {
            return "No one in the organization has this skill. Consider hiring or training.";
        }

        var soonestFree = withSkill
            .Select(resource =>
            {
                var freeDate = resource.Allocations
                    .Where(allocation => allocation.ToDate.Date > today)
                    .OrderBy(allocation => allocation.ToDate)
                    .FirstOrDefault()?.ToDate.Date;
                return (Resource: resource, FreeDate: freeDate);
            })
            .OrderBy(item => item.FreeDate ?? DateTime.MaxValue)
            .First();
        return soonestFree.FreeDate is not null
            ? $"{soonestFree.Resource.User.FullName} has the required skill(s) but is allocated until " +
              $"{DisplayFormatters.FormatDate(soonestFree.FreeDate.Value)}. Plan around their availability."
            : $"{soonestFree.Resource.User.FullName} has the required skill(s) but is currently not on bench.";
    }
}
