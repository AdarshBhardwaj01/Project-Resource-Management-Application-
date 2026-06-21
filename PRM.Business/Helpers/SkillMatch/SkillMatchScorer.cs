namespace PRM.Business.Helpers.SkillMatch;

/// <summary>
/// Scores and matches employee skills against requirement keywords (Strategy pattern).
/// </summary>
internal static class SkillMatchScorer
{
    public static bool HasAssignedSkills(string skillsDisplay) =>
        !string.IsNullOrWhiteSpace(skillsDisplay) &&
        !skillsDisplay.Equals("(none)", StringComparison.OrdinalIgnoreCase);

    public static bool MatchesSkillRequirement(string skillsDisplay, IReadOnlyList<string> skillKeywords)
    {
        if (skillKeywords.Count == 0)
        {
            return true;
        }

        if (!HasAssignedSkills(skillsDisplay))
        {
            return false;
        }

        var skillNames = SplitSkillNames(skillsDisplay);
        return skillKeywords.Any(keyword =>
            skillNames.Any(skill => SkillMatchesKeyword(skill, keyword)));
    }

    public static bool MatchesAllSkillRequirements(string skillsDisplay, IReadOnlyList<string> skillKeywords)
    {
        if (skillKeywords.Count == 0)
        {
            return true;
        }

        if (!HasAssignedSkills(skillsDisplay))
        {
            return false;
        }

        var skillNames = SplitSkillNames(skillsDisplay);
        return skillKeywords.All(keyword =>
            skillNames.Any(skill => SkillMatchesKeyword(skill, keyword)));
    }

    public static int ScoreEmployeeSkills(string skillsDisplay, IReadOnlyList<string> skillKeywords)
    {
        if (!HasAssignedSkills(skillsDisplay) || skillKeywords.Count == 0)
        {
            return 0;
        }

        var skillNames = SplitSkillNames(skillsDisplay);
        return skillKeywords.Count(keyword =>
            skillNames.Any(skill => SkillMatchesKeyword(skill, keyword)));
    }

    public static string FormatMatchedSkills(string skillsDisplay, IReadOnlyList<string> skillKeywords)
    {
        var skillNames = SplitSkillNames(skillsDisplay);
        if (skillNames.Count == 0)
        {
            return skillsDisplay;
        }

        if (skillKeywords.Count == 0)
        {
            return string.Join(", ", skillNames.Take(2));
        }

        var matched = skillNames
            .Where(skill => skillKeywords.Any(keyword => SkillMatchesKeyword(skill, keyword)))
            .ToList();
        return matched.Count == 0 ? string.Empty : string.Join(", ", matched);
    }

    public static bool SkillMatchesKeyword(string skill, string keyword)
    {
        var normalizedSkill = NormalizeToken(skill);
        var normalizedKeyword = NormalizeToken(keyword);
        if (string.IsNullOrWhiteSpace(normalizedSkill) || string.IsNullOrWhiteSpace(normalizedKeyword))
        {
            return false;
        }

        if (normalizedSkill.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase)
            || normalizedKeyword.Contains(normalizedSkill, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return normalizedKeyword.Length >= 4
            && normalizedSkill.StartsWith(normalizedKeyword, StringComparison.OrdinalIgnoreCase);
    }

    internal static string NormalizeToken(string value) =>
        new string(value.Where(char.IsLetterOrDigit).ToArray());

    private static IReadOnlyList<string> SplitSkillNames(string skillsDisplay) =>
        skillsDisplay
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
}
