namespace MrFix.Shared.Validators.FAQ;

using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.FAQ;

public class UpsertFaqDtoValidator : AbstractValidator<UpsertFaqDto>
{
    public UpsertFaqDtoValidator()
    {
        RuleFor(x => x.Question)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.FAQ.QuestionRequired)
            .WithMessage(ErrorCodes.FAQ.QuestionRequired)
            .MaximumLength(500)
            .WithErrorCode(ErrorCodes.Common.MaxLength)
            .WithMessage(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.Answer)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.FAQ.AnswerRequired)
            .WithMessage(ErrorCodes.FAQ.AnswerRequired)
            .MaximumLength(5000)
            .WithErrorCode(ErrorCodes.Common.MaxLength)
            .WithMessage(ErrorCodes.Common.MaxLength);
    }
}

