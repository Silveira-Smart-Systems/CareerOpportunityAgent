namespace COA.Web.Components.Pages;

public sealed record PreviewOpportunity(
    string Title,
    string Organisation,
    string WorkMode,
    string Seniority,
    string Rate,
    string Skills,
    string Explanation);

public static class OpportunityPreviewData
{
    public static readonly IReadOnlyList<PreviewOpportunity> Opportunities =
    [
        new("Senior .NET Technical Lead", "Sample organisation", "Remote", "Lead", "Rate not specified", "C# · Azure · Microservices", "Your sample profile shows C# and Azure evidence. Leadership and rate requirements need confirmation."),
        new(".NET Solution Architect", "Example organisation", "Remote", "Architect", "Duration unknown", "Distributed systems · Architecture", "Your sample profile shows architecture experience. Contract duration and domain requirements need confirmation."),
        new("Backend Engineer", "Illustrative studio", "Hybrid", "Senior", "€550/day", "C# · APIs · SQL Server", "The sample profile covers C# and APIs. The hybrid arrangement would need a preference check.")
    ];

    public static IReadOnlyList<PreviewOpportunity> Filter(
        string? search,
        string? workMode,
        string? seniority,
        string? rate)
    {
        var query = Opportunities.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(item => $"{item.Title} {item.Organisation} {item.Skills}"
                .Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(workMode) && workMode != "Any")
        {
            query = query.Where(item => item.WorkMode.Equals(workMode, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(seniority) && seniority != "Any")
        {
            query = query.Where(item => item.Seniority.Equals(seniority, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(rate) && rate != "Any")
        {
            query = query.Where(item => item.Rate.Equals(rate, StringComparison.OrdinalIgnoreCase));
        }

        return query.ToList();
    }
}
