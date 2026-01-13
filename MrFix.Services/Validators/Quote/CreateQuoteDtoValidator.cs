namespace MrFix.Shared.Validators.Quote;

using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Quotes;

public class CreateQuoteDtoValidator : AbstractValidator<CreateQuoteDto>
{
    public CreateQuoteDtoValidator()
    {
        RuleFor(x => x.Region)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.QuoteOld.RegionRequired)
            .MaximumLength(200)
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.District)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.QuoteOld.DistrictRequired)
            .MaximumLength(200)
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.QuoteOld.DescriptionRequired)
            .MaximumLength(5000)
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.QuoteOld.NameRequired)
            .MaximumLength(200)
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.Phone)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.QuoteOld.PhoneRequired)
            .MaximumLength(50)
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithErrorCode(ErrorCodes.Auth.EmailInvalid)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.Location)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.QuoteOld.LocationRequired)
            .MaximumLength(500)
            .WithErrorCode(ErrorCodes.Common.MaxLength);
    }
}

public class UpdateQuoteStatusDtoValidator : AbstractValidator<UpdateQuoteStatusDto>
{
    public UpdateQuoteStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.QuoteOld.StatusRequired);
    }
}

