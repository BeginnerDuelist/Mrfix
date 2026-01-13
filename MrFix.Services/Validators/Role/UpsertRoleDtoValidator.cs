using FluentValidation;
using MrFix.Shared.Models.Dto.Role;
using MrFix.Repositories_.Repositories.RoleRepository;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Constants;

namespace MrFix.API.Validators;

public class UpsertRoleDtoValidator : AbstractValidator<UpsertRoleDto>
{
    public UpsertRoleDtoValidator(IRoleRepository roleRepository)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCodes.Role.NameRequired)
            .MaximumLength(100)
            .WithErrorCode(ErrorCodes.Common.MaxLength)
            .MustAsync(async (dto, name, cancellation) =>
            {
                Role? existingRole = await roleRepository.GetByNameAsync(name, cancellation);
                
                if (existingRole == null || dto.RoleId.HasValue && existingRole.RoleId == dto.RoleId.Value)
                {
                    return true;
                }
                
                return false;
            })
            .WithErrorCode(ErrorCodes.Role.NameAlreadyExists);

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Description))
            .WithErrorCode(ErrorCodes.Common.MaxLength);

        RuleForEach(x => x.PermissionIds)
            .GreaterThan(0)
            .WithErrorCode(ErrorCodes.Common.GreaterThanZero);
    }
}
