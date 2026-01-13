namespace MrFix.Shared.Validators.Favorite;

using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Favorite;

public class AddFavoriteDtoValidator : AbstractValidator<AddFavoriteDto>
{
    public AddFavoriteDtoValidator()
    {
        RuleFor(x => x.ProfessionalProfileId)
            .GreaterThan(0)
            .WithErrorCode(ErrorCodes.Favorite.ProfessionalProfileIdRequired);
    }
}

