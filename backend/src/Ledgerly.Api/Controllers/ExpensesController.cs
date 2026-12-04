using FluentValidation;
using Ledgerly.Api.DTOs;
using Ledgerly.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ledgerly.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/expenses")]
public sealed class ExpensesController(
    ICurrentUserService currentUser,
    ExpenseService expenseService,
    IValidator<ExpenseWriteRequest> writeRequestValidator,
    IValidator<ExpenseQuery> queryValidator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<ExpenseResponse>>> GetAll(
        [FromQuery] ExpenseQuery query,
        CancellationToken cancellationToken)
    {
        var validation = await queryValidator.ValidateAsync(query, cancellationToken);
        if (!validation.IsValid)
        {
            return ValidationError(validation);
        }

        if (!currentUser.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return Ok(await expenseService.GetAllAsync(userId, query, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseResponse>> Create(
        ExpenseWriteRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await writeRequestValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return ValidationError(validation);
        }

        if (!currentUser.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var expense = await expenseService.CreateAsync(userId, request, cancellationToken);
        return expense is null
            ? NotFound()
            : CreatedAtAction(nameof(GetAll), expense);
    }

    [HttpPut("{expenseId:guid}")]
    public async Task<ActionResult<ExpenseResponse>> Update(
        Guid expenseId,
        ExpenseWriteRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await writeRequestValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return ValidationError(validation);
        }

        if (!currentUser.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var expense = await expenseService.UpdateAsync(userId, expenseId, request, cancellationToken);
        return expense is null ? NotFound() : Ok(expense);
    }

    [HttpDelete("{expenseId:guid}")]
    public async Task<IActionResult> Delete(Guid expenseId, CancellationToken cancellationToken)
    {
        if (!currentUser.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return await expenseService.DeleteAsync(userId, expenseId, cancellationToken)
            ? NoContent()
            : NotFound();
    }

    private BadRequestObjectResult ValidationError(FluentValidation.Results.ValidationResult validation)
    {
        var errors = validation.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
        return BadRequest(new ValidationProblemDetails(errors));
    }
}
