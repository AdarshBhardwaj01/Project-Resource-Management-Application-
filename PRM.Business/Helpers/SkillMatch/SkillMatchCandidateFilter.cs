using PRM.Models.DTOs.Ai;
using PRM.Models.Entities;
using PRM.Business.Helpers;

namespace PRM.Business.Helpers.SkillMatch;

/// <summary>
/// Filters skill-match candidates by eligibility rules (Specification pattern).
/// </summary>
internal static class SkillMatchCandidateFilter
{
    public static bool HasAssignedSkills(Resource resource) => resource.Skills.Count > 0;

    public static bool IsEligibleCandidate(
        AiSkillMatchCandidateDto candidate,
        SkillMatchRequirementParse parsed)
    {
        if (!SkillMatchScorer.MatchesSkillRequirement(candidate.Skills, parsed.SkillKeywords))
        {
            return false;
        }

        var availablePercent = GetAvailablePercent(candidate);
        var requiredPercent = parsed.RequiredAvailablePercent;
        if (requiredPercent > 0 && availablePercent < requiredPercent)
        {
            return false;
        }

        return true;
    }

    public static bool IsEligibleCandidate(
        AiSkillMatchCandidateDto candidate,
        IReadOnlyList<string> skillKeywords,
        bool requireFullAvailability)
    {
        return IsEligibleCandidate(
            candidate,
            new SkillMatchRequirementParse
            {
                SkillKeywords = skillKeywords,
                RequireFullAvailability = requireFullAvailability,
                MinAvailablePercent = requireFullAvailability ? 100 : null
            });
    }

    public static bool IsFullyAvailable(AiSkillMatchCandidateDto candidate) =>
        GetAvailablePercent(candidate) >= 100;

    public static int GetAvailablePercent(AiSkillMatchCandidateDto candidate)
    {
        if (candidate.UtilisationPercent >= 100)
        {
            return 0;
        }

        if (candidate.IsOnBench && candidate.UtilisationPercent == 0)
        {
            return 100;
        }

        return Math.Max(0, 100 - candidate.UtilisationPercent);
    }
}
