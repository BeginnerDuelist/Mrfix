namespace MrFix.Services.Services.FileStorageService;

using MrFix.Services.Services.FileStorageService.StorageProviders;

public class FileStorageService : IFileStorageService
{
    private const string AvatarsContainer = "avatars";
    private const string ReviewAttachmentsContainer = "review-attachments";

    private readonly IStorageProviderService _storageProviderService;

    public FileStorageService(IStorageProviderService storageProviderService)
    {
        _storageProviderService = storageProviderService;
    }

    #region Avatar
    public Task<bool> DeleteAvatarAsync(string storageReference)
    {
        return _storageProviderService.DeleteFileAsync(AvatarsContainer, storageReference);
    }

    public Task<string?> SaveAvatarAsync(string fileName, byte[] contents)
    {
        return _storageProviderService.UploadFileAsync(AvatarsContainer, _generateReference(fileName), contents);
    }

    public Task<Stream?> GetAvatarAsync(string storageReference)
    {
        return _storageProviderService.GetFileStreamAsync(AvatarsContainer, storageReference);
    }


    #endregion

    #region Review-Attachment
    public Task<string?> SaveReviewAttachmentAsync(string fileName, byte[] contents)
    {
        return _storageProviderService.UploadFileAsync(ReviewAttachmentsContainer, _generateReference(fileName), contents);
    }

    public Task<Stream?> GetReviewAttachmentAsync(string storageReference)
    {
        return _storageProviderService.GetFileStreamAsync(ReviewAttachmentsContainer, storageReference);
    }

    public Task<bool> DeleteReviewAttachmentAsync(string storageReference)
    {
        return _storageProviderService.DeleteFileAsync(ReviewAttachmentsContainer, storageReference);
    }

    #endregion

    private static string _generateReference(string originalName)
    {
        return $"{Guid.NewGuid()}{Path.GetExtension(originalName)}";
    }
}

