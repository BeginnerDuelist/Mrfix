namespace MrFix.Shared.Validators.Company;

using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Companies;

public class UpdateCompanyDtoValidator : AbstractValidator<UpdateCompanyDto>
{
    public UpdateCompanyDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Company.NameRequired)
            .MaximumLength(200)
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.Region)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Company.RegionRequired)
            .MaximumLength(200)
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.Rating)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(10)
            .WithErrorCode(ErrorCodes.Company.RatingRange);

        RuleFor(x => x.Reviews)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode(ErrorCodes.Common.GreaterThanZero);

        RuleFor(x => x.Address)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Address))
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl))
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber))
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithErrorCode(ErrorCodes.Auth.EmailInvalid)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithErrorCode(ErrorCodes.Common.MaxLength);
    }
}

