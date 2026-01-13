namespace MrFix.Shared.Validators.Professional;

using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Professional;

public class ProfessionalProfileDtoValidator : AbstractValidator<ProfessionalProfileDto>
{
    public ProfessionalProfileDtoValidator()
    {
        RuleFor(x => x.Bio)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Bio))
            .WithErrorCode(ErrorCodes.Professional.BioMaxLength);

        RuleFor(x => x.ExperienceYears)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(100)
            .When(x => x.ExperienceYears.HasValue)
            .WithErrorCode(ErrorCodes.Professional.ExperienceYearsRange);

        RuleFor(x => x.HourlyRate)
            .GreaterThan(0)
            .When(x => x.HourlyRate.HasValue)
            .WithErrorCode(ErrorCodes.Professional.HourlyRateRequired);

        RuleFor(x => x.ResponseTime)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.ResponseTime))
            .WithErrorCode(ErrorCodes.Professional.ResponseTimeMaxLength);

        RuleFor(x => x.CategoryIds)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Professional.CategoryIdsRequired);

        RuleForEach(x => x.CategoryIds)
            .GreaterThan(0)
            .WithErrorCode(ErrorCodes.Professional.CategoryIdInvalid);

        RuleFor(x => x.ServiceAreas)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Professional.ServiceAreasRequired);

        RuleForEach(x => x.ServiceAreas)
            .SetValidator(new ServiceAreaDtoValidator());
    }
}

public class ServiceAreaDtoValidator : AbstractValidator<ServiceAreaDto>
{
    public ServiceAreaDtoValidator()
    {
        RuleFor(x => x.DistrictId)
            .GreaterThan(0)
            .WithErrorCode(ErrorCodes.Professional.DistrictIdRequired);

        RuleFor(x => x.LocalityId)
            .GreaterThan(0)
            .When(x => x.LocalityId.HasValue)
            .WithErrorCode(ErrorCodes.Professional.LocalityIdInvalid);
    }
}

