namespace MrFix.Shared.Validators.Role;

using FluentValidation;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Role;

public class UpdateRolePermissionsDtoValidator : AbstractValidator<UpdateRolePermissionsDto>
{
    public UpdateRolePermissionsDtoValidator()
    {
        RuleForEach(x => x.PermissionIds)
            .GreaterThan(0)
            .WithErrorCode(ErrorCodes.Common.GreaterThanZero);
    }
}
