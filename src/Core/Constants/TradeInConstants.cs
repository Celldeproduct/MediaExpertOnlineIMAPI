namespace MediaExpert.Core.Constants;

/// <summary>Named constants for the trade-in domain to avoid magic strings/values.</summary>
public static class TradeInConstants
{
    public const string TokenType = "bearer";

    public const string DefaultMeasurementUnit = "GB";

    public const int DefaultLanguageId = 1;

    /// <summary>Upper bound on combined deduction so a mock offer price never drops below this fraction of base.</summary>
    public const decimal MaxDeductionFraction = 0.90m;
}
