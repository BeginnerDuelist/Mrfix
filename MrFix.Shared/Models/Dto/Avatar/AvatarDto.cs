namespace MrFix.Shared.Models.Dto.Avatar;

using MrFix.Shared.Utils;

public class AvatarDto
{
    public string? AvatarUrl { get; set; }

    public AvatarDto() { }

    public AvatarDto(string? avatarStorageReference)
    {
        AvatarUrl = StringUtils.ToAvatarUrl(avatarStorageReference);
    }
}

