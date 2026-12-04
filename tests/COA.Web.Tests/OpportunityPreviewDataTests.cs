using COA.Web.Components.Pages;
using Xunit;

namespace COA.Web.Tests;

public sealed class OpportunityPreviewDataTests
{
    [Fact]
    public void Filter_matches_search_and_selected_filters()
    {
        var results = OpportunityPreviewData.Filter("azure", "Remote", "Lead", "Any");

        var opportunity = Assert.Single(results);
        Assert.Equal("Senior .NET Technical Lead", opportunity.Title);
    }

    [Fact]
    public void Filter_returns_empty_results_for_unmatched_search()
    {
        var results = OpportunityPreviewData.Filter("cobol", "Any", "Any", "Any");

        Assert.Empty(results);
    }
}
