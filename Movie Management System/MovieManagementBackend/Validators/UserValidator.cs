using FluentValidation;
using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Validators;

public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(u => u.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

        RuleFor(u => u.Password)
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.");
            
        RuleFor(u => u.FullName)
            .NotEmpty().WithMessage("Full Name is required.");
    }
}

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(u => u.Email)
            .NotEmpty().WithMessage("Email is required.");
        
        RuleFor(u => u.Password)
            .NotEmpty().WithMessage("Password is required.");
    }
}