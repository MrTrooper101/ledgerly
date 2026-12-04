using Ledgerly.Api.Data;
using Ledgerly.Api.DTOs;
using Ledgerly.Api.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Ledgerly.Api.Services;

public enum CategoryDeleteResult
{
    Deleted,
    NotFound,
    InUse
}

public sealed class CategoryService(AppDbContext dbContext)
{
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Categories
            .AsNoTracking()
            .Where(category => category.UserId == userId)
            .OrderBy(category => category.Name)
            .Select(category => new CategoryResponse(category.Id, category.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<CategoryResponse> CreateAsync(
        Guid userId,
        CategoryWriteRequest request,
        CancellationToken cancellationToken)
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            UserId = userId
        };
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new CategoryResponse(category.Id, category.Name);
    }

    public async Task<CategoryResponse?> UpdateAsync(
        Guid userId,
        Guid categoryId,
        CategoryWriteRequest request,
        CancellationToken cancellationToken)
    {
        var category = await dbContext.Categories.SingleOrDefaultAsync(
            candidate => candidate.Id == categoryId && candidate.UserId == userId,
            cancellationToken);
        if (category is null)
        {
            return null;
        }

        category.Name = request.Name.Trim();
        await dbContext.SaveChangesAsync(cancellationToken);
        return new CategoryResponse(category.Id, category.Name);
    }

    public async Task<CategoryDeleteResult> DeleteAsync(
        Guid userId,
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        var category = await dbContext.Categories.SingleOrDefaultAsync(
            candidate => candidate.Id == categoryId && candidate.UserId == userId,
            cancellationToken);
        if (category is null)
        {
            return CategoryDeleteResult.NotFound;
        }

        if (await dbContext.Expenses.AnyAsync(
                expense => expense.CategoryId == categoryId && expense.UserId == userId,
                cancellationToken))
        {
            return CategoryDeleteResult.InUse;
        }

        dbContext.Categories.Remove(category);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.ForeignKeyViolation,
                ConstraintName: "FK_Expenses_Categories_CategoryId"
            })
        {
            return CategoryDeleteResult.InUse;
        }

        return CategoryDeleteResult.Deleted;
    }
}
