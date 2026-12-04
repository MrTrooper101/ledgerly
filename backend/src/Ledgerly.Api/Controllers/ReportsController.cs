using FluentValidation;
using Ledgerly.Api.DTOs;
using Ledgerly.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ledgerly.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/reports")]
public sealed class ReportsController(
    ICurrentUserService currentUser,
    ReportService reportService,
    IValidator<MonthlySummaryQuery> queryValidator) : ControllerBase
{
    [HttpGet("monthly-summary")]
    public async Task<ActionResult<MonthlySummaryResponse>> GetMonthlySummary(
        [FromQuery] MonthlySummaryQuery query,
        CancellationToken cancellationToken)
    {
        var validation = await queryValidator.ValidateAsync(query, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
            return BadRequest(new ValidationProblemDetails(errors));
        }

        if (!currentUser.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return Ok(await reportService.GetMonthlySummaryAsync(
            userId,
            query.Year,
            query.Month,
            cancellationToken));
    }
}
