using MediaExpert.Core.DTOs.Grading;
using MediaExpert.Core.Interfaces.Services;
using MediaExpert.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaExpert.Api.Controllers;

[ApiController]
[Authorize]
[Produces("application/json")]
public sealed class GradingController : ControllerBase
{
    private readonly IGradingQuestionService _grading;

    public GradingController(IGradingQuestionService grading)
    {
        _grading = grading;
    }

    /// <summary>Returns the diagnostic questions used to determine price deductions.</summary>
    [HttpPost("/api/gradingquestion")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<GradingQuestionDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GradingQuestionDto>>>> GetQuestions(
        CancellationToken cancellationToken)
    {
        var questions = await _grading.GetQuestionsAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<GradingQuestionDto>>.Ok(questions));
    }
}
