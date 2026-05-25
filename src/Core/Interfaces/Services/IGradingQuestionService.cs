using MediaExpert.Core.DTOs.Grading;

namespace MediaExpert.Core.Interfaces.Services;

/// <summary>Serves the diagnostic questions used to grade device condition.</summary>
public interface IGradingQuestionService
{
    Task<IReadOnlyList<GradingQuestionDto>> GetQuestionsAsync(CancellationToken cancellationToken = default);
}
