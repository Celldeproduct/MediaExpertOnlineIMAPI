using MediaExpert.Core.DTOs.Grading;
using MediaExpert.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace MediaExpert.Core.Services.Mock;

/// <summary>In-memory <see cref="IGradingQuestionService"/> serving the seed diagnostic tests.</summary>
public sealed class MockGradingQuestionService : IGradingQuestionService
{
    private readonly ILogger<MockGradingQuestionService> _logger;

    public MockGradingQuestionService(ILogger<MockGradingQuestionService> logger)
    {
        _logger = logger;
    }

    public Task<IReadOnlyList<GradingQuestionDto>> GetQuestionsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<GradingQuestionDto> result = MockData.Tests
            .Select(t => new GradingQuestionDto
            {
                TestTypeID = t.TestTypeID,
                TestType = t.TestType,
                TestID = t.TestID,
                Test = t.Test,
                TestDetail = t.TestDetail,
                TestSummaryDetail = t.TestSummaryDetail,
                PercentageDeduction = t.PercentageDeduction,
                LanguageID = t.LanguageID,
            })
            .ToList();

        _logger.LogInformation("Returning {Count} grading questions.", result.Count);
        return Task.FromResult(result);
    }
}
