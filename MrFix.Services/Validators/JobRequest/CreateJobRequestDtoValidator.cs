namespace MrFix.Shared.Validators.JobRequest;

using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.JobRequest;

public class CreateJobRequestDtoValidator : AbstractValidator<CreateJobRequestDto>
{
    public CreateJobRequestDtoValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .WithErrorCode(ErrorCodes.JobRequest.CategoryIdRequired);

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.JobRequest.TitleRequired)
            .MaximumLength(200)
            .WithErrorCode(ErrorCodes.JobRequest.TitleMaxLength);

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.JobRequest.DescriptionRequired)
            .MaximumLength(5000)
            .WithErrorCode(ErrorCodes.JobRequest.DescriptionMaxLength);

        RuleFor(x => x.DistrictId)
            .GreaterThan(0)
            .WithErrorCode(ErrorCodes.JobRequest.DistrictIdRequired);

        RuleFor(x => x.LocalityId)
            .GreaterThan(0)
            .When(x => x.LocalityId.HasValue)
            .WithErrorCode(ErrorCodes.JobRequest.LocalityIdInvalid);

        RuleFor(x => x.Address)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Address))
            .WithErrorCode(ErrorCodes.JobRequest.AddressMaxLength);

        RuleFor(x => x.Budget)
            .IsInEnum()
            .When(x => x.Budget.HasValue)
            .WithErrorCode(ErrorCodes.JobRequest.BudgetInvalid);

        RuleFor(x => x.Urgency)
            .IsInEnum()
            .WithErrorCode(ErrorCodes.JobRequest.UrgencyInvalid);

        RuleFor(x => x.PreferredDate)
            .GreaterThan(DateTime.UtcNow)
            .When(x => x.PreferredDate.HasValue)
            .WithErrorCode(ErrorCodes.JobRequest.PreferredDateFuture);
    }
}

public class UpdateJobRequestStatusDtoValidator : AbstractValidator<UpdateJobRequestStatusDto>
{
    public UpdateJobRequestStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithErrorCode(ErrorCodes.JobRequest.StatusInvalid);
    }
}

