using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Auth;

namespace MrFix.Shared.Validators.Auth;

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithErrorCode(ErrorCodes.Auth.EmailRequired)
            .EmailAddress().WithErrorCode(ErrorCodes.Auth.EmailInvalid);

        RuleFor(x => x.Password)
            .NotEmpty().WithErrorCode(ErrorCodes.Auth.PasswordRequired);
    }
}

