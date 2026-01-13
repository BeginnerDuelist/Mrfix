namespace MrFix.Shared.Validators.Avatar;

using FluentValidation;
using Microsoft.AspNetCore.Http;
using MrFix.Shared.Constants;
using MrFix.Shared.Settings;
using MrFix.Shared.Models.Dto.Avatar;

public class UploadAvatarDtoValidator : AbstractValidator<UploadAvatarDto>
{
    private readonly FileSettings _avatarSettings;

    public UploadAvatarDtoValidator(AppSettings appSettings)
    {
        _avatarSettings = appSettings.Avatar;

        RuleFor(x => x.File)
            .NotNull()
            .WithErrorCode(ErrorCodes.Avatar.FileRequired);

        RuleFor(x => x.File)
            .Must(file => file != null && file.Length > 0)
            .WithErrorCode(ErrorCodes.Avatar.FileEmpty)
            .When(x => x.File != null);

        RuleFor(x => x.File)
            .Must(file => file == null || file.Length <= _avatarSettings.MaxAttachmentSize)
            .WithErrorCode(ErrorCodes.Avatar.FileTooLarge)
            .When(x => x.File != null);
    }
}

