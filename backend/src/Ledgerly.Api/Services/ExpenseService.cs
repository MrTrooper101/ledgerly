using Ledgerly.Api.Data;
using Ledgerly.Api.DTOs;
using Ledgerly.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Ledgerly.Api.Services;

public sealed class ExpenseService(AppDbContext dbContext)
{
    public async Task<PagedResponse<ExpenseResponse>> GetAllAsync(
        Guid userId,
        ExpenseQuery query,
        CancellationToken cancellationToken)
    {
        var expenses = dbContext.Expenses
            .AsNoTracking()
            .Where(expense => expense.UserId == userId);

        if (query.From is { } from)
        {
            expenses = expenses.Where(expense => expense.ExpenseDate >= from);
        }

        if (query.To is { } to)
        {
            expenses = expenses.Where(expense => expense.ExpenseDate <= to);
        }

        if (query.CategoryId is { } categoryId)
        {
            expenses = expenses.Where(expense => expense.CategoryId == categoryId);
        }

        var totalCount = await expenses.CountAsync(cancellationToken);
        var items = await expenses
            .OrderByDescending(expense => expense.ExpenseDate)
            .ThenBy(expense => expense.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(expense => new ExpenseResponse(
                expense.Id,
                expense.Amount,
                expense.Description,
                expense.ExpenseDate,
                expense.CategoryId,
                expense.Category.Name))
            .ToListAsync(cancellationToken);

        return new PagedResponse<ExpenseResponse>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<ExpenseResponse?> CreateAsync(
        Guid userId,
        ExpenseWriteRequest request,
        CancellationToken cancellationToken)
    {
        var category = await dbContext.Categories.SingleOrDefaultAsync(
            candidate => candidate.Id == request.CategoryId && candidate.UserId == userId,
            cancellationToken);
        if (category is null)
        {
            return null;
        }

        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            Amount = request.Amount,
            Description = request.Description?.Trim(),
            ExpenseDate = request.ExpenseDate,
            UserId = userId,
            CategoryId = category.Id,
            Category = category
        };
        dbContext.Expenses.Add(expense);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(expense);
    }

    public async Task<ExpenseResponse?> UpdateAsync(
        Guid userId,
        Guid expenseId,
        ExpenseWriteRequest request,
        CancellationToken cancellationToken)
    {
        var expense = await dbContext.Expenses.SingleOrDefaultAsync(
            candidate => candidate.Id == expenseId && candidate.UserId == userId,
            cancellationToken);
        if (expense is null)
        {
            return null;
        }

        var category = await dbContext.Categories.SingleOrDefaultAsync(
            candidate => candidate.Id == request.CategoryId && candidate.UserId == userId,
            cancellationToken);
        if (category is null)
        {
            return null;
        }

        expense.Amount = request.Amount;
        expense.Description = request.Description?.Trim();
        expense.ExpenseDate = request.ExpenseDate;
        expense.CategoryId = category.Id;
        expense.Category = category;
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(expense);
    }

    public async Task<bool> DeleteAsync(
        Guid userId,
        Guid expenseId,
        CancellationToken cancellationToken)
    {
        var expense = await dbContext.Expenses.SingleOrDefaultAsync(
            candidate => candidate.Id == expenseId && candidate.UserId == userId,
            cancellationToken);
        if (expense is null)
        {
            return false;
        }

        dbContext.Expenses.Remove(expense);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ExpenseResponse ToResponse(Expense expense) =>
        new(
            expense.Id,
            expense.Amount,
            expense.Description,
            expense.ExpenseDate,
            expense.CategoryId,
            expense.Category.Name);
}
