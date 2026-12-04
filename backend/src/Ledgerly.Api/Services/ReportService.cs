using Ledgerly.Api.Data;
using Ledgerly.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Ledgerly.Api.Services;

public sealed class ReportService(AppDbContext dbContext)
{
    public async Task<MonthlySummaryResponse> GetMonthlySummaryAsync(
        Guid userId,
        int year,
        int month,
        CancellationToken cancellationToken)
    {
        var from = new DateOnly(year, month, 1);
        var expenses = dbContext.Expenses
            .AsNoTracking()
            .Where(expense =>
                expense.UserId == userId
                && expense.Category.UserId == userId
                && expense.ExpenseDate >= from);
        if (year < 9999 || month < 12)
        {
            var to = from.AddMonths(1);
            expenses = expenses.Where(expense => expense.ExpenseDate < to);
        }

        var categoryTotals = await expenses
            .GroupBy(expense => new { expense.CategoryId, expense.Category.Name })
            .Select(group => new CategoryTotal(
                group.Key.CategoryId,
                group.Key.Name,
                group.Sum(expense => expense.Amount)))
            .OrderBy(category => category.CategoryName)
            .ToListAsync(cancellationToken);

        return new MonthlySummaryResponse(
            year,
            month,
            categoryTotals.Sum(category => category.TotalSpent),
            categoryTotals);
    }
}
