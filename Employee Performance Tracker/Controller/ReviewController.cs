using System.Data;
using Employee_Performance_Tracker.Interfaces;
using Employee_Performance_Tracker.Model;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Performance_Tracker.Controller;

[ApiController]
[Route("api/[controller]")]
public class ReviewController(IReviewRepository repository) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddReview([FromBody] PerformanceReview review)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await repository.AddPerformanceReviewAsync(review);
        return CreatedAtAction(nameof(AddReview), new { id = review.EmployeeId }, review);
    }

    [HttpGet("department-summary")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDepartmentSummary()
    {
        var summary = await repository.GetDepartmentPerformanceSummaryAsync();
        return Ok(summary);
    }
}