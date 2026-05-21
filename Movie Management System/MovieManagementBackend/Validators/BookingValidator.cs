using FluentValidation;
using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Validators;

public class BookingCreateValidator : AbstractValidator<BookingCreateDto>
{
    public BookingCreateValidator()
    {
        RuleFor(b => b.Items)
            .NotEmpty().WithMessage("Booking must contain at least one item.")
            .Must(items => items != null && items.Any()).WithMessage("Booking must have at least one item.");

        RuleForEach(b => b.Items).SetValidator(new BookingItemCreateValidator());
    }
}

public class BookingItemCreateValidator : AbstractValidator<BookingItemCreateDto>
{
    public BookingItemCreateValidator()
    {
        RuleFor(bi => bi.MovieId).GreaterThan(0).WithMessage("Valid MovieId is required.");
        RuleFor(bi => bi.Quantity).GreaterThan(0).WithMessage("Quantity must be at least 1.");
    }
}