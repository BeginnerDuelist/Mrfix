namespace MrFix.Shared.Validators.Quote;

using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Quote;

public class CreateQuoteResponseDtoValidator : AbstractValidator<CreateQuoteResponseDto>
{
    public CreateQuoteResponseDtoValidator()
    {
        RuleFor(x => x.JobRequestId)
            .GreaterThan(0)
            .WithErrorCode(ErrorCodes.Quote.JobRequestIdRequired);

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithErrorCode(ErrorCodes.Quote.PriceRequired);

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Description))
            .WithErrorCode(ErrorCodes.Quote.DescriptionMaxLength);

        RuleFor(x => x.EstimatedDuration)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.EstimatedDuration))
            .WithErrorCode(ErrorCodes.Quote.EstimatedDurationMaxLength);

        RuleFor(x => x.ValidUntil)
            .GreaterThan(DateTime.UtcNow)
            .When(x => x.ValidUntil.HasValue)
            .WithErrorCode(ErrorCodes.Quote.ValidUntilFuture);
    }
}

public class UpdateQuoteResponseStatusDtoValidator : AbstractValidator<UpdateQuoteResponseStatusDto>
{
    public UpdateQuoteResponseStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithErrorCode(ErrorCodes.Quote.StatusInvalid);
    }
}

