using FluentValidation;
using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Validators;

public class MovieCreateValidator : AbstractValidator<MovieCreateDto>
{
    public MovieCreateValidator()
    {
        RuleFor(m => m.Title).NotEmpty().WithMessage("Title is required.");
        RuleFor(m => m.Price).GreaterThanOrEqualTo(0).WithMessage("Price must be 0 or greater.");
        // We will assume a Rating logic is passed if doing direct, else skip
    }
}

public class MovieUpdateValidator : AbstractValidator<MovieUpdateDto>
{
    public MovieUpdateValidator()
    {
        RuleFor(m => m.Title).NotEmpty().WithMessage("Title is required.");
        RuleFor(m => m.Price).GreaterThanOrEqualTo(0).WithMessage("Price must be 0 or greater.");
    }
}