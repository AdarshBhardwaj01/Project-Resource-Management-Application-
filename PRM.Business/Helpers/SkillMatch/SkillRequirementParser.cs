using System.Globalization;
using System.Text.RegularExpressions;
using PRM.Business.Helpers;

namespace PRM.Business.Helpers.SkillMatch;

/// <summary>
/// Parses natural-language skill requirements into structured tokens and constraints.
/// </summary>
internal static class SkillRequirementParser
{
    internal static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "a", "an", "the", "and", "or", "with", "who", "can", "for", "in", "on", "to", "of", "we", "need",
        "is", "are", "be", "from", "any", "new", "project", "months", "month", "join", "experience", "developer",
        "employee", "having", "have", "has", "knowledge", "some", "idea", "also", "least", "day", "days",
        "atleast", "resource", "type", "kind", "must", "should", "would", "could", "please", "that", "this",
        "fully", "available", "availability", "free", "bench", "full", "partial", "about", "percent", "percentage",
        "starting", "beginning", "january", "february", "march", "april", "may", "june", "july", "august",
        "september", "october", "november", "december", "jan", "feb", "mar", "apr", "jun", "jul", "aug",
        "sep", "sept", "oct", "nov", "dec", "th", "st", "nd", "rd"
    };

    private static readonly Regex MinAvailablePercentPattern = new(
        @"(?:availability|available)\s*(?:is|of|at|:)?\s*(\d{1,3})\s*(?:%|percent)|" +
        @"(\d{1,3})\s*(?:%|percent)\s*(?:availability|available|free)|" +
        @"(?:at\s*least|minimum|min)\s*(\d{1,3})\s*(?:%|percent)\s*(?:free|available|availability)?",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex AvailableFromDayMonthPattern = new(
        @"(?:from|starting|beginning)\s+(\d{1,2})(?:st|nd|rd|th)?\s+" +
        @"(jan(?:uary)?|feb(?:ruary)?|mar(?:ch)?|apr(?:il)?|may|jun(?:e)?|jul(?:y)?|aug(?:ust)?|" +
        @"sep(?:t(?:ember)?)?|oct(?:ober)?|nov(?:ember)?|dec(?:ember)?)(?:\s+(\d{4}))?",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex AvailableFromMonthDayPattern = new(
        @"(?:from|starting|beginning)\s+" +
        @"(jan(?:uary)?|feb(?:ruary)?|mar(?:ch)?|apr(?:il)?|may|jun(?:e)?|jul(?:y)?|aug(?:ust)?|" +
        @"sep(?:t(?:ember)?)?|oct(?:ober)?|nov(?:ember)?|dec(?:ember)?)\s+(\d{1,2})(?:st|nd|rd|th)?(?:\s+(\d{4}))?",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex AvailableFromIsoDatePattern = new(
        @"(?:from|starting|beginning)\s+(\d{2}[-/]\d{2}[-/]\d{4})",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static SkillMatchRequirementParse ParseRequirement(string requirement)
    {
        var requireFullAvailability = RequiresFullAvailability(requirement);
        var minAvailablePercent = TryParseMinAvailablePercent(requirement);
        var availableFromDate = TryParseAvailableFromDate(requirement);
        if (requireFullAvailability && !minAvailablePercent.HasValue)
        {
            minAvailablePercent = 100;
        }

        var skillSource = RemoveParsedAvailabilityPhrases(requirement);
        var skillKeywords = ExtractSkillKeywords(skillSource);
        return new SkillMatchRequirementParse
        {
            SkillKeywords = skillKeywords,
            MinAvailablePercent = minAvailablePercent,
            AvailableFromDate = availableFromDate,
            RequireFullAvailability = requireFullAvailability
        };
    }

    public static IReadOnlyList<string> ExtractRequirementKeywords(string requirement) =>
        ExtractTokens(requirement);

    public static IReadOnlyList<string> ExtractSkillKeywords(string requirement) =>
        ExtractTokens(requirement)
            .Where(keyword => !StopWords.Contains(keyword))
            .Where(keyword => !int.TryParse(keyword, out _))
            .ToList();

    public static bool RequiresFullAvailability(string requirement)
    {
        var normalized = SkillMatchScorer.NormalizeToken(requirement);
        return normalized.Contains("fullyavailable")
            || normalized.Contains("fullavailability")
            || normalized.Contains("100free")
            || normalized.Contains("onbench")
            || normalized.Contains("fullyonbench")
            || (normalized.Contains("fully") && normalized.Contains("available"));
    }

    public static int? TryParseMinAvailablePercent(string requirement)
    {
        var match = MinAvailablePercentPattern.Match(requirement);
        if (!match.Success)
        {
            return null;
        }

        for (var groupIndex = 1; groupIndex <= 3; groupIndex++)
        {
            var value = match.Groups[groupIndex].Value;
            if (int.TryParse(value, out var percent) && percent is > 0 and <= 100)
            {
                return percent;
            }
        }

        return null;
    }

    public static DateTime? TryParseAvailableFromDate(string requirement)
    {
        var dayMonthMatch = AvailableFromDayMonthPattern.Match(requirement);
        if (dayMonthMatch.Success
            && int.TryParse(dayMonthMatch.Groups[1].Value, out var day)
            && TryParseMonth(dayMonthMatch.Groups[2].Value, out var month))
        {
            var year = ParseYearOrDefault(dayMonthMatch.Groups[3].Value, month, day);
            return new DateTime(year, month, day);
        }

        var monthDayMatch = AvailableFromMonthDayPattern.Match(requirement);
        if (monthDayMatch.Success
            && int.TryParse(monthDayMatch.Groups[2].Value, out day)
            && TryParseMonth(monthDayMatch.Groups[1].Value, out month))
        {
            var year = ParseYearOrDefault(monthDayMatch.Groups[3].Value, month, day);
            return new DateTime(year, month, day);
        }

        var isoMatch = AvailableFromIsoDatePattern.Match(requirement);
        if (isoMatch.Success)
        {
            var formats = new[] { "dd-MM-yyyy", "dd/MM/yyyy" };
            var raw = isoMatch.Groups[1].Value.Replace('/', '-');
            if (DateTime.TryParseExact(
                    raw,
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsedDate))
            {
                return parsedDate.Date;
            }
        }

        return null;
    }

    private static string RemoveParsedAvailabilityPhrases(string requirement)
    {
        var cleaned = requirement;
        cleaned = MinAvailablePercentPattern.Replace(cleaned, " ");
        cleaned = AvailableFromDayMonthPattern.Replace(cleaned, " ");
        cleaned = AvailableFromMonthDayPattern.Replace(cleaned, " ");
        cleaned = AvailableFromIsoDatePattern.Replace(cleaned, " ");
        return cleaned;
    }

    private static IReadOnlyList<string> ExtractTokens(string requirement)
    {
        return requirement
            .Split([' ', ',', '.', ';', ':', '/', '-'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(word => word.Length > 2 || IsShortSkillAcronym(word))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool IsShortSkillAcronym(string word)
    {
        var normalized = SkillMatchScorer.NormalizeToken(word);
        return normalized.Length >= 2
            && normalized.Length <= 4
            && normalized.All(char.IsLetter)
            && normalized.Any(char.IsUpper);
    }

    private static bool TryParseMonth(string monthToken, out int month)
    {
        month = monthToken.ToLowerInvariant() switch
        {
            "jan" or "january" => 1,
            "feb" or "february" => 2,
            "mar" or "march" => 3,
            "apr" or "april" => 4,
            "may" => 5,
            "jun" or "june" => 6,
            "jul" or "july" => 7,
            "aug" or "august" => 8,
            "sep" or "sept" or "september" => 9,
            "oct" or "october" => 10,
            "nov" or "november" => 11,
            "dec" or "december" => 12,
            _ => 0
        };
        return month > 0;
    }

    private static int ParseYearOrDefault(string yearToken, int month, int day)
    {
        if (int.TryParse(yearToken, out var year) && year is >= 2000 and <= 2100)
        {
            return year;
        }

        var today = DateTime.UtcNow.Date;
        var candidate = new DateTime(today.Year, month, day);
        return candidate.Date < today ? today.Year + 1 : today.Year;
    }
}
