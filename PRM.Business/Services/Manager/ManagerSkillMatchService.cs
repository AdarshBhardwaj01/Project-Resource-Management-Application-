using PRM.Business.Formatters;
using PRM.Business.Helpers;
using PRM.Business.Interfaces.Repositories;
using PRM.Business.Interfaces.Services;
using PRM.Common.Exceptions;
using PRM.Models.DTOs.Ai;
using PRM.Models.DTOs.Manager;
using PRM.Models.Entities;
using PRM.Models.Enums;

namespace PRM.Business.Services.Manager;

public class ManagerSkillMatchService
{
    private readonly IResourceRepository _resourceRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IPrmSchedulerService _prmSchedulerService;
    private readonly IAiService _aiService;
    private readonly IManagerAccessValidator _accessValidator;

    public ManagerSkillMatchService(
        IResourceRepository resourceRepository,
        IProjectRepository projectRepository,
        IPrmSchedulerService prmSchedulerService,
        IAiService aiService,
        IManagerAccessValidator accessValidator)
    {
        _resourceRepository = resourceRepository;
        _projectRepository = projectRepository;
        _prmSchedulerService = prmSchedulerService;
        _aiService = aiService;
        _accessValidator = accessValidator;
    }

    public async Task<SkillMatchResponse> GetSkillMatchAsync(
        int managerUserId,
        SkillMatchRequest request,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        if (string.IsNullOrWhiteSpace(request.Requirement))
        {
            throw new BusinessValidationException("Project requirement is required.");
        }

        string? projectName = null;
        if (request.ProjectId is > 0)
        {
            var project = await _projectRepository.GetByIdForManagerAsync(
                request.ProjectId.Value,
                managerUserId,
                cancellationToken);
            if (project is null)
            {
                throw new BusinessValidationException("Project not found or not assigned to you.");
            }

            projectName = project.Name;
        }

        await _prmSchedulerService.RecomputeAllResourcesAsync(cancellationToken);
        var resources = request.SearchEntireOrganization
            ? await _resourceRepository.GetAllActiveResourcesWithSkillsAsync(cancellationToken)
            : await _resourceRepository.GetResourcesWithSkillsForDashboardAsync(
                managerUserId,
                cancellationToken);
        var context = await BuildSkillMatchContextAsync(
            request,
            projectName,
            resources,
            cancellationToken);
        if (context.Candidates.Count == 0)
        {
            var parsed = SkillMatchHelper.ParseRequirement(request.Requirement);
            return new SkillMatchResponse
            {
                NoMatchReason = request.RequireSingleEmployeeMatch
                    ? SkillMatchHelper.BuildSingleEmployeeNoMatchReason(parsed, request.SearchEntireOrganization)
                    : request.SearchEntireOrganization
                        ? "No matching employees with the required skills were found in the organization."
                        : SkillMatchHelper.BuildNoMatchReason(parsed)
            };
        }

        return await _aiService.GetSkillMatchAsync(context, cancellationToken);
    }

    public async Task<ProjectRiskSummaryResponse> GetProjectRiskSummaryAsync(
        int managerUserId,
        ManagerProjectDetailDto project,
        CancellationToken cancellationToken = default)
    {
        var context = BuildRiskSummaryContext(project);
        return new ProjectRiskSummaryResponse
        {
            ProjectName = project.Name,
            Summary = await _aiService.GetRiskSummaryAsync(context, cancellationToken)
        };
    }

    private async Task<AiSkillMatchContext> BuildSkillMatchContextAsync(
        SkillMatchRequest request,
        string? projectName,
        IReadOnlyList<Resource> resources,
        CancellationToken cancellationToken)
    {
        var parsed = SkillMatchHelper.ParseRequirement(request.Requirement);
        var managerUserIds = (await _projectRepository.GetManagerUserIdsAsync(cancellationToken)).ToHashSet();
        var today = DateTime.UtcNow.Date;
        var evaluationDate = parsed.AvailableFromDate ?? today;
        var candidates = new List<AiSkillMatchCandidateDto>();
        var resourcesToConsider = parsed.SkillKeywords.Count > 0
            ? resources.Where(SkillMatchHelper.HasAssignedSkills)
            : resources;
        foreach (var resource in resourcesToConsider)
        {
            var usedPercent = ResourceSchedulerHelper.ComputeUtilisationPercent(resource, evaluationDate);
            var status = ResourceSchedulerHelper.ComputeStatus(resource, evaluationDate, managerUserIds);
            var skills = ManagerDisplayHelper.FormatSkills(resource.Skills);
            var isOnBench = status == ResourceStatus.Bench;
            var availability = SkillMatchHelper.FormatAvailabilityForDate(
                usedPercent,
                isOnBench,
                parsed.AvailableFromDate);
            var candidate = new AiSkillMatchCandidateDto
            {
                EmployeeId = resource.UserId,
                FullName = resource.User.FullName,
                Department = resource.User.Department,
                Skills = skills,
                IsOnBench = isOnBench,
                Availability = availability,
                UtilisationPercent = usedPercent,
                MatchedSkills = SkillMatchHelper.FormatMatchedSkills(skills, parsed.SkillKeywords),
                RecentActivity = SkillMatchHelper.FormatRecentActivity(resource, parsed.SkillKeywords)
            };
            if (!SkillMatchHelper.IsEligibleCandidate(candidate, parsed))
            {
                continue;
            }

            if (request.RequireSingleEmployeeMatch
                && parsed.SkillKeywords.Count > 1
                && !SkillMatchHelper.MatchesAllSkillRequirements(candidate.Skills, parsed.SkillKeywords))
            {
                continue;
            }

            candidates.Add(candidate);
        }

        return new AiSkillMatchContext
        {
            Requirement = request.Requirement,
            ProjectName = projectName,
            MinAvailablePercent = parsed.MinAvailablePercent,
            AvailableFromDate = parsed.AvailableFromDate,
            RequireFullAvailability = parsed.RequireFullAvailability,
            RequireSingleEmployeeMatch = request.RequireSingleEmployeeMatch,
            MaxSuggestions = Math.Max(1, request.MaxSuggestions),
            Candidates = candidates
        };
    }

    private static AiRiskSummaryContext BuildRiskSummaryContext(ManagerProjectDetailDto project)
    {
        return new AiRiskSummaryContext
        {
            ProjectName = project.Name,
            HealthStatus = project.HealthStatus,
            Milestones = project.Milestones
                .Select(milestone => $"{milestone.Title} ({milestone.DueDate}) - {milestone.Status}")
                .ToList(),
            Allocations = project.Allocations
                .Select(allocation =>
                    $"{allocation.EmployeeName}: {allocation.UtilisationPercent}% " +
                    $"({allocation.FromDate} to {allocation.ToDate})")
                .ToList(),
            RiskFlags = project.RiskFlags
                .Where(flag => !flag.IsPositive)
                .Select(flag => flag.Message)
                .ToList()
        };
    }
}
