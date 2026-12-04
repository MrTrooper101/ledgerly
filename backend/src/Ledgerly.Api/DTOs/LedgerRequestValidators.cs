using FluentValidation;

namespace Ledgerly.Api.DTOs;

public sealed class CategoryWriteRequestValidator : AbstractValidator<CategoryWriteRequest>
{
    public CategoryWriteRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .MaximumLength(100);
    }
}

public sealed class ExpenseWriteRequestValidator : AbstractValidator<ExpenseWriteRequest>
{
    public ExpenseWriteRequestValidator()
    {
        RuleFor(request => request.Amount)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .LessThanOrEqualTo(9_999_999_999.99m)
            .Must(amount => amount * 100 == decimal.Truncate(amount * 100))
            .WithMessage("Amount must have at most two decimal places.");
        RuleFor(request => request.Description).MaximumLength(500);
        RuleFor(request => request.ExpenseDate).NotEqual(DateOnly.MinValue);
        RuleFor(request => request.CategoryId).NotEmpty();
    }
}

public sealed class ExpenseQueryValidator : AbstractValidator<ExpenseQuery>
{
    public ExpenseQueryValidator()
    {
        RuleFor(query => query.From)
            .LessThanOrEqualTo(query => query.To)
            .When(query => query.From.HasValue && query.To.HasValue)
            .WithMessage("'from' must be on or before 'to'.");
        RuleFor(query => query.CategoryId)
            .Must(categoryId => !categoryId.HasValue || categoryId.Value != Guid.Empty);
        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(1)
            .Must((query, page) => query.PageSize > 0 && page <= int.MaxValue / query.PageSize);
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class MonthlySummaryQueryValidator : AbstractValidator<MonthlySummaryQuery>
{
    public MonthlySummaryQueryValidator()
    {
        RuleFor(query => query.Year).InclusiveBetween(1, 9999);
        RuleFor(query => query.Month).InclusiveBetween(1, 12);
    }
}
