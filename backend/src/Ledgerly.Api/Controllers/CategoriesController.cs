using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Ledgerly.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ledgerly.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/categories")]
public sealed class CategoriesController(AppDbContext dbContext) : ControllerBase
{
    [HttpDelete("{categoryId:guid}")]
    public async Task<IActionResult> Delete(Guid categoryId, CancellationToken cancellationToken)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(subject, out var userId))
        {
            return Unauthorized();
        }

        var category = await dbContext.Categories.SingleOrDefaultAsync(
            candidate => candidate.Id == categoryId && candidate.UserId == userId,
            cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        if (await dbContext.Expenses.AnyAsync(expense => expense.CategoryId == categoryId, cancellationToken))
        {
            return CategoryInUse();
        }

        dbContext.Categories.Remove(category);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is Npgsql.PostgresException
            {
                SqlState: Npgsql.PostgresErrorCodes.ForeignKeyViolation
            })
        {
            return CategoryInUse();
        }

        return NoContent();
    }

    private ConflictObjectResult CategoryInUse() =>
        Conflict(new ProblemDetails
        {
            Title = "Category has expenses",
            Detail = "This category cannot be deleted while it is assigned to one or more expenses.",
            Status = StatusCodes.Status409Conflict
        });
}
