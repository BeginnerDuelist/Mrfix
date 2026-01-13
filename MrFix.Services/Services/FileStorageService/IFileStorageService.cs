namespace MrFix.Services.Services.FileStorageService;

public interface IFileStorageService
{
    Task<bool> DeleteAvatarAsync(string storageReference);
    Task<string?> SaveAvatarAsync(string fileName, byte[] contents);
    Task<Stream?> GetAvatarAsync(string storageReference);
    
    Task<string?> SaveReviewAttachmentAsync(string fileName, byte[] contents);
    Task<Stream?> GetReviewAttachmentAsync(string storageReference);
    Task<bool> DeleteReviewAttachmentAsync(string storageReference);
}

