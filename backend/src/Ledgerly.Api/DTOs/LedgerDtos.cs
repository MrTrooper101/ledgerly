namespace Ledgerly.Api.DTOs;

public sealed record CategoryWriteRequest(string Name);

public sealed record CategoryResponse(Guid Id, string Name);

public sealed record ExpenseWriteRequest(
    decimal Amount,
    string? Description,
    DateOnly ExpenseDate,
    Guid CategoryId);

public sealed record ExpenseResponse(
    Guid Id,
    decimal Amount,
    string? Description,
    DateOnly ExpenseDate,
    Guid CategoryId,
    string CategoryName);

public sealed class ExpenseQuery
{
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
    public Guid? CategoryId { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public sealed class MonthlySummaryQuery
{
    public int Year { get; init; }
    public int Month { get; init; }
}

public sealed record CategoryTotal(Guid CategoryId, string CategoryName, decimal TotalSpent);

public sealed record MonthlySummaryResponse(
    int Year,
    int Month,
    decimal TotalSpent,
    IReadOnlyList<CategoryTotal> Categories);
