using System.Text.Json;
using Data.Core.Models;
using FrontEnd.Core.Data;

namespace FrontEnd.Core.Services;

public class ContributionRecord
{
    public string EntityType { get; init; } = string.Empty;
    public string Emoji { get; init; } = string.Empty;
    public Guid EntityGuid { get; init; }
    public string EntityName { get; init; } = string.Empty;
    public string? EntityUrlPath { get; init; }
    public ContributionEntry Entry { get; init; } = new();
}

public class ContributionService
{
    private readonly FrontEndDataContext _context;

    public ContributionService(FrontEndDataContext context)
    {
        _context = context;
    }

    public static List<ContributionEntry> ParseHistory(string? json)
    {
        try
        {
            return ContributionHistoryJson.Deserialize(json);
        }
        catch (JsonException)
        {
            return new List<ContributionEntry>();
        }
    }

    public List<ContributionRecord> GetAll()
    {
        var records = new List<ContributionRecord>();

        foreach (var i in _context.Films)
        {
            Add(records, "Film", "🎬", i.Guid, i.Title, $"Film/{Uri.EscapeDataString(i.Title ?? string.Empty)}/{i.Guid}", i.ContributionHistory);
        }
        foreach (var i in _context.People)
        {
            Add(records, "Person", "🧑", i.Guid, $"{i.FirstName} {i.LastName}".Trim(), $"Search/ByPerson/{i.Guid}", i.ContributionHistory);
        }
        foreach (var i in _context.Companies)
        {
            Add(records, "Company", "🏢", i.Guid, i.Name, $"Search/ByCompany/{i.Guid}", i.ContributionHistory);
        }
        foreach (var i in _context.Countries)
        {
            Add(records, "Country", "🌍", i.Guid, i.Name, $"Search/ByCountry/{i.Guid}", i.ContributionHistory);
        }
        foreach (var i in _context.Languages)
        {
            Add(records, "Language", "🗣️", i.Guid, i.Name, $"Search/ByLanguage/{i.Guid}", i.ContributionHistory);
        }
        foreach (var i in _context.Origins)
        {
            Add(records, "Origin", "📖", i.Guid, i.Title, $"Search/ByOrigin/{i.Guid}", i.ContributionHistory);
        }
        foreach (var i in _context.Roles)
        {
            Add(records, "Role", "🎭", i.Guid, i.Name, null, i.ContributionHistory);
        }

        return records;
    }

    public List<ContributionRecord> GetRecent(string? contributor = null)
    {
        var records = GetAll().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(contributor))
        {
            records = records.Where(i => string.Equals(i.Entry.Who?.Trim(), contributor.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        return records
            .OrderByDescending(i => i.Entry.When ?? DateTime.MinValue)
            .ThenBy(i => i.EntityName)
            .ToList();
    }

    private static void Add(List<ContributionRecord> records, string type, string emoji, Guid guid, string? name, string? urlPath, string? history)
    {
        foreach (var entry in ParseHistory(history))
        {
            records.Add(new ContributionRecord
            {
                EntityType = type,
                Emoji = emoji,
                EntityGuid = guid,
                EntityName = name ?? string.Empty,
                EntityUrlPath = urlPath,
                Entry = entry
            });
        }
    }
}
