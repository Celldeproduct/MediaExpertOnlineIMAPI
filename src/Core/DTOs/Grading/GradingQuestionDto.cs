namespace MediaExpert.Core.DTOs.Grading;

/// <summary>A single diagnostic question, as returned by <c>POST /api/gradingquestion</c>.</summary>
public record GradingQuestionDto
{
    public int TestTypeID { get; init; }

    public string TestType { get; init; } = string.Empty;

    public int TestID { get; init; }

    public string Test { get; init; } = string.Empty;

    public string TestDetail { get; init; } = string.Empty;

    public string TestSummaryDetail { get; init; } = string.Empty;

    public int PercentageDeduction { get; init; }

    public int LanguageID { get; init; }
}
