using System.Globalization;
using System.Text.Json;
using PortfolioWebApp.Models;

namespace PortfolioWebApp.Services;

public interface IPortfolioService
{
    PortfolioData GetPortfolio();
    ProjectItem? GetProjectById(string id);
    List<string> GetProjectCategories();
}

public sealed class PortfolioService : IPortfolioService
{
    private const string ExperienceYearsToken = "{{EXPERIENCE_YEARS}}";
    private const string ExperienceSuffixToken = "{{EXPERIENCE_SUFFIX}}";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private readonly string _dataFilePath;
    private readonly Lock _cacheLock = new();
    private DateTime _lastWriteTimeUtc = DateTime.MinValue;
    private DateOnly _lastComputedDate = DateOnly.MinValue;
    private PortfolioData? _cachedData;

    public PortfolioService(IWebHostEnvironment env)
    {
        _dataFilePath = Path.Combine(env.ContentRootPath, "Data", "portfolio.json");
    }

    public PortfolioData GetPortfolio()
    {
        lock (_cacheLock)
        {
            var lastWriteUtc = File.Exists(_dataFilePath)
                ? File.GetLastWriteTimeUtc(_dataFilePath)
                : DateTime.MinValue;
            var today = GetCurrentIndiaDate();

            if (_cachedData is not null && lastWriteUtc == _lastWriteTimeUtc && today == _lastComputedDate)
            {
                return _cachedData;
            }

            if (!File.Exists(_dataFilePath))
            {
                _cachedData = new PortfolioData();
                _lastWriteTimeUtc = DateTime.MinValue;
                _lastComputedDate = today;
                return _cachedData;
            }

            var json = File.ReadAllText(_dataFilePath);
            var data = JsonSerializer.Deserialize<PortfolioData>(json, JsonOptions) ?? new PortfolioData();
            ApplyDynamicExperience(data, today);

            _cachedData = data;
            _lastWriteTimeUtc = lastWriteUtc;
            _lastComputedDate = today;
            return _cachedData;
        }
    }

    private static DateOnly GetCurrentIndiaDate()
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "India Standard Time" : "Asia/Kolkata");
        var nowIst = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz);
        return DateOnly.FromDateTime(nowIst.DateTime);
    }

    private static void ApplyDynamicExperience(PortfolioData data, DateOnly today)
    {
        if (data.Profile.CareerStartDate is not { } start)
        {
            return;
        }

        var totalMonths = ((today.Year - start.Year) * 12)
            + (today.Month - start.Month)
            - (today.Day < start.Day ? 1 : 0);

        if (totalMonths < 0)
        {
            totalMonths = 0;
        }

        var years = Math.Round(totalMonths / 12.0, 1, MidpointRounding.AwayFromZero);
        var formattedYears = years.ToString("0.#", CultureInfo.InvariantCulture);
        var wholeYears = (int)Math.Floor(years);
        var wholeText = wholeYears.ToString(CultureInfo.InvariantCulture);
        var decimalSuffix = formattedYears.Length > wholeText.Length
            ? formattedYears[wholeText.Length..]
            : string.Empty;

        string ReplaceToken(string input) =>
            string.IsNullOrEmpty(input)
                ? input
                : input.Replace(ExperienceYearsToken, formattedYears, StringComparison.Ordinal);

        data.Profile.ShortBio = ReplaceToken(data.Profile.ShortBio);
        data.Profile.CodeCardLines = data.Profile.CodeCardLines.Select(ReplaceToken).ToList();
        data.About.Paragraphs = data.About.Paragraphs.Select(ReplaceToken).ToList();

        foreach (var stat in data.Stats)
        {
            if (stat.Suffix.Contains(ExperienceSuffixToken, StringComparison.Ordinal))
            {
                stat.Value = wholeYears;
                stat.Suffix = stat.Suffix.Replace(ExperienceSuffixToken, decimalSuffix, StringComparison.Ordinal);
            }
        }
    }

    public ProjectItem? GetProjectById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        return GetPortfolio().Projects
            .FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
    }

    public List<string> GetProjectCategories()
    {
        return GetPortfolio().Projects
            .Select(p => p.Category)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
