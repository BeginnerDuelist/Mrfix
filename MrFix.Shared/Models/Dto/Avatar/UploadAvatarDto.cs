namespace MrFix.Shared.Models.Dto.Avatar;

using Microsoft.AspNetCore.Http;

public class UploadAvatarDto
{
    public IFormFile File { get; set; } = null!;
}




