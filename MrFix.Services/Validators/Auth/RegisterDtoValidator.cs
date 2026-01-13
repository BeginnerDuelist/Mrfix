using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Auth;

namespace MrFix.Shared.Validators.Auth;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithErrorCode(ErrorCodes.Auth.EmailRequired)
            .EmailAddress().WithErrorCode(ErrorCodes.Auth.EmailInvalid);

        RuleFor(x => x.Password)
            .NotEmpty().WithErrorCode(ErrorCodes.Auth.PasswordRequired)
            .MinimumLength(8).WithErrorCode(ErrorCodes.Auth.PasswordMinLength)
            .Matches("[A-Z]").WithErrorCode(ErrorCodes.Auth.PasswordUppercase)
            .Matches("[a-z]").WithErrorCode(ErrorCodes.Auth.PasswordLowercase)
            .Matches("[0-9]").WithErrorCode(ErrorCodes.Auth.PasswordDigit)
            .Matches("[^a-zA-Z0-9]").WithErrorCode(ErrorCodes.Auth.PasswordSpecialChar);

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithErrorCode(ErrorCodes.Auth.ConfirmPasswordRequired)
            .Equal(x => x.Password).WithErrorCode(ErrorCodes.Auth.PasswordMismatch);

        RuleFor(x => x.FullName)
            .NotEmpty().WithErrorCode(ErrorCodes.Auth.FullNameRequired)
            .MaximumLength(100).WithErrorCode(ErrorCodes.Auth.FullNameMaxLength);

        RuleFor(x => x.Phone)
            .Matches(@"^\+?[0-9\s\-\(\)]+$")
            .When(x => !string.IsNullOrEmpty(x.Phone))
            .WithErrorCode(ErrorCodes.Auth.PhoneInvalid);
    }
}

