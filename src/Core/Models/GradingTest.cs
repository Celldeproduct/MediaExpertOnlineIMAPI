using MediaExpert.Core.Constants;

namespace MediaExpert.Core.Models;

/// <summary>
/// Internal domain model for a diagnostic test. <see cref="PercentageDeduction"/> expresses how
/// much device value this aspect represents; failing the test removes the complementary portion.
/// </summary>
public sealed class GradingTest
{
    public int TestTypeID { get; init; }

    public string TestType { get; init; } = string.Empty;

    public int TestID { get; init; }

    public string Test { get; init; } = string.Empty;

    public string TestDetail { get; init; } = string.Empty;

    public string TestSummaryDetail { get; init; } = string.Empty;

    public int PercentageDeduction { get; init; }

    public int LanguageID { get; init; } = TradeInConstants.DefaultLanguageId;
}
