namespace MrFix.Shared.Validators.Category;

using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Category;

public class CategoryDtoValidator : AbstractValidator<CategoryDto>
{
    public CategoryDtoValidator()
    {
        RuleFor(x => x.NameRo)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Category.NameRoRequired)
            .MaximumLength(200)
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.NameRu)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Category.NameRuRequired)
            .MaximumLength(200)
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        // Removed ParentCategoryId validation - no subcategories anymore

        RuleFor(x => x.DescriptionRo)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.DescriptionRo))
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.DescriptionRu)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.DescriptionRu))
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleFor(x => x.Icon)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Icon))
            .WithErrorCode(ErrorCodes.Common.MaxLength);
    }
}

