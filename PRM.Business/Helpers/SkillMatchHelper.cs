using PRM.Models.DTOs.Ai;
using PRM.Models.Entities;

namespace PRM.Business.Helpers;

/// <summary>
/// Facade over skill-match sub-components (Parser, Scorer, Filter, Formatter).
/// </summary>
public static class SkillMatchHelper
{
    public static SkillMatchRequirementParse ParseRequirement(string requirement) =>
        SkillMatch.SkillRequirementParser.ParseRequirement(requirement);

    public static bool HasAssignedSkills(Resource resource) =>
        SkillMatch.SkillMatchCandidateFilter.HasAssignedSkills(resource);

    public static bool HasAssignedSkills(string skillsDisplay) =>
        SkillMatch.SkillMatchScorer.HasAssignedSkills(skillsDisplay);

    public static IReadOnlyList<string> ExtractRequirementKeywords(string requirement) =>
        SkillMatch.SkillRequirementParser.ExtractRequirementKeywords(requirement);

    public static IReadOnlyList<string> ExtractSkillKeywords(string requirement) =>
        SkillMatch.SkillRequirementParser.ExtractSkillKeywords(requirement);

    public static bool RequiresFullAvailability(string requirement) =>
        SkillMatch.SkillRequirementParser.RequiresFullAvailability(requirement);

    public static int? TryParseMinAvailablePercent(string requirement) =>
        SkillMatch.SkillRequirementParser.TryParseMinAvailablePercent(requirement);

    public static DateTime? TryParseAvailableFromDate(string requirement) =>
        SkillMatch.SkillRequirementParser.TryParseAvailableFromDate(requirement);

    public static bool MatchesSkillRequirement(string skillsDisplay, IReadOnlyList<string> skillKeywords) =>
        SkillMatch.SkillMatchScorer.MatchesSkillRequirement(skillsDisplay, skillKeywords);

    public static bool MatchesAllSkillRequirements(string skillsDisplay, IReadOnlyList<string> skillKeywords) =>
        SkillMatch.SkillMatchScorer.MatchesAllSkillRequirements(skillsDisplay, skillKeywords);

    public static bool IsEligibleCandidate(AiSkillMatchCandidateDto candidate, SkillMatchRequirementParse parsed) =>
        SkillMatch.SkillMatchCandidateFilter.IsEligibleCandidate(candidate, parsed);

    public static bool IsEligibleCandidate(
        AiSkillMatchCandidateDto candidate,
        IReadOnlyList<string> skillKeywords,
        bool requireFullAvailability) =>
        SkillMatch.SkillMatchCandidateFilter.IsEligibleCandidate(candidate, skillKeywords, requireFullAvailability);

    public static bool IsFullyAvailable(AiSkillMatchCandidateDto candidate) =>
        SkillMatch.SkillMatchCandidateFilter.IsFullyAvailable(candidate);

    public static int GetAvailablePercent(AiSkillMatchCandidateDto candidate) =>
        SkillMatch.SkillMatchCandidateFilter.GetAvailablePercent(candidate);

    public static string FormatAvailabilityForDate(int usedPercent, bool isOnBench, DateTime? availableFromDate) =>
        SkillMatch.SkillAvailabilityFormatter.FormatAvailabilityForDate(usedPercent, isOnBench, availableFromDate);

    public static string BuildNoMatchReason(SkillMatchRequirementParse parsed) =>
        SkillMatch.SkillMatchMessageBuilder.BuildNoMatchReason(parsed);

    public static string FormatMatchedSkills(string skillsDisplay, IReadOnlyList<string> skillKeywords) =>
        SkillMatch.SkillMatchScorer.FormatMatchedSkills(skillsDisplay, skillKeywords);

    public static string FormatRecentActivity(Resource resource, IReadOnlyList<string> skillKeywords) =>
        SkillMatch.SkillMatchMessageBuilder.FormatRecentActivity(resource, skillKeywords);

    public static string FormatTableAvailability(bool isOnBench, int usedPercent, string availability) =>
        SkillMatch.SkillAvailabilityFormatter.FormatTableAvailability(isOnBench, usedPercent, availability);

    public static int ScoreEmployeeSkills(string skillsDisplay, IReadOnlyList<string> skillKeywords) =>
        SkillMatch.SkillMatchScorer.ScoreEmployeeSkills(skillsDisplay, skillKeywords);

    public static string BuildSingleEmployeeNoMatchReason(
        SkillMatchRequirementParse parsed,
        bool searchEntireOrganization) =>
        SkillMatch.SkillMatchMessageBuilder.BuildSingleEmployeeNoMatchReason(parsed, searchEntireOrganization);

    public static bool SkillMatchesKeyword(string skill, string keyword) =>
        SkillMatch.SkillMatchScorer.SkillMatchesKeyword(skill, keyword);
}
