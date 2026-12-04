using Ledgerly.Api.DTOs;
using Ledgerly.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ledgerly.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/categories")]
public sealed class CategoriesController(
    ICurrentUserService currentUser,
    CategoryService categoryService,
    IValidator<CategoryWriteRequest> requestValidator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        if (!currentUser.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return Ok(await categoryService.GetAllAsync(userId, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(
        CategoryWriteRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await requestValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return ValidationError(validation);
        }

        if (!currentUser.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var category = await categoryService.CreateAsync(userId, request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), category);
    }

    [HttpPut("{categoryId:guid}")]
    public async Task<ActionResult<CategoryResponse>> Update(
        Guid categoryId,
        CategoryWriteRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await requestValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return ValidationError(validation);
        }

        if (!currentUser.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var category = await categoryService.UpdateAsync(userId, categoryId, request, cancellationToken);
        return category is null ? NotFound() : Ok(category);
    }

    [HttpDelete("{categoryId:guid}")]
    public async Task<IActionResult> Delete(Guid categoryId, CancellationToken cancellationToken)
    {
        if (!currentUser.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await categoryService.DeleteAsync(userId, categoryId, cancellationToken);
        return result switch
        {
            CategoryDeleteResult.Deleted => NoContent(),
            CategoryDeleteResult.NotFound => NotFound(),
            CategoryDeleteResult.InUse => CategoryInUse(),
            _ => throw new InvalidOperationException($"Unexpected category delete result: {result}.")
        };
    }

    private BadRequestObjectResult ValidationError(FluentValidation.Results.ValidationResult validation)
    {
        var errors = validation.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
        return BadRequest(new ValidationProblemDetails(errors));
    }

    private ConflictObjectResult CategoryInUse() =>
        Conflict(new ProblemDetails
        {
            Title = "Category has expenses",
            Detail = "This category cannot be deleted while it is assigned to one or more expenses.",
            Status = StatusCodes.Status409Conflict
        });
}
