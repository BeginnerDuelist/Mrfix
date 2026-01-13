namespace MrFix.Shared.Validators.Review;

using System;
using System.Linq;
using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Settings;
using MrFix.Shared.Models.Dto.Review;

public class CreateReviewDtoValidator : AbstractValidator<CreateReviewDto>
{
    private readonly ReviewFileSettings _reviewSettings;

    public CreateReviewDtoValidator(AppSettings appSettings)
    {
        _reviewSettings = appSettings.Review;
       
        RuleFor(x => x.ProfessionalProfileId)
            .GreaterThan(0)
            .WithErrorCode(ErrorCodes.Review.ProfessionalProfileIdRequired);

        RuleFor(x => x.JobRequestId)
            .GreaterThan(0)
            .When(x => x.JobRequestId.HasValue)
            .WithErrorCode(ErrorCodes.Review.JobRequestIdInvalid);

        RuleFor(x => x.Rating)
            .GreaterThanOrEqualTo(1)
            .LessThanOrEqualTo(5)
            .WithErrorCode(ErrorCodes.Review.RatingRange);

        RuleFor(x => x.Title)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.Title))
            .WithErrorCode(ErrorCodes.Review.TitleMaxLength);

        RuleFor(x => x.Comment)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Comment))
            .WithErrorCode(ErrorCodes.Review.CommentMaxLength);

        RuleFor(x => x.Attachments)
            .Must(attachments => attachments == null || attachments.Count <= _reviewSettings.MaxAttachments)
            .WithErrorCode(ErrorCodes.Review.MaxAttachmentsExceeded)
            .When(x => x.Attachments != null);

        RuleForEach(x => x.Attachments)
            .Must(file => file != null && file.Length > 0)
            .WithErrorCode(ErrorCodes.Review.AttachmentFileEmpty)
            .When(x => x.Attachments != null);
    }
}