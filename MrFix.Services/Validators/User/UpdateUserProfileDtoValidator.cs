namespace MrFix.Shared.Validators.User;

using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.User;

public class UpdateUserProfileDtoValidator : AbstractValidator<UpdateUserProfileDto>
{
    public UpdateUserProfileDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Auth.FullNameRequired)
            .MaximumLength(100)
            .WithErrorCode(ErrorCodes.Auth.FullNameMaxLength);

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+?[0-9\s\-\(\)]+$")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
            .WithErrorCode(ErrorCodes.Auth.PhoneInvalid);

        RuleFor(x => x.PreferredLanguage)
            .IsInEnum()
            .WithErrorCode(ErrorCodes.Common.InvalidEnum);
    }
}

public class ChangeEmailDtoValidator : AbstractValidator<ChangeEmailDto>
{
    public ChangeEmailDtoValidator()
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Auth.EmailRequired)
            .EmailAddress()
            .WithErrorCode(ErrorCodes.Auth.EmailInvalid);

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Auth.PasswordRequired);
    }
}

public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordDtoValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Auth.PasswordRequired);

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Auth.PasswordRequired)
            .MinimumLength(8)
            .WithErrorCode(ErrorCodes.Auth.PasswordMinLength)
            .Matches("[A-Z]")
            .WithErrorCode(ErrorCodes.Auth.PasswordUppercase)
            .Matches("[a-z]")
            .WithErrorCode(ErrorCodes.Auth.PasswordLowercase)
            .Matches("[0-9]")
            .WithErrorCode(ErrorCodes.Auth.PasswordDigit)
            .Matches("[^a-zA-Z0-9]")
            .WithErrorCode(ErrorCodes.Auth.PasswordSpecialChar);

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Auth.ConfirmPasswordRequired)
            .Equal(x => x.NewPassword)
            .WithErrorCode(ErrorCodes.Auth.PasswordMismatch);
    }
}

