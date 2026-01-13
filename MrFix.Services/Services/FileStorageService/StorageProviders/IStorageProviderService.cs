namespace MrFix.Services.Services.FileStorageService.StorageProviders;

public interface IStorageProviderService
{
    Task<string?> UploadFileAsync(string containerName, string fileName, byte[] contents);
    Task<bool> DeleteFileAsync(string containerName, string fileName);
    Task<Stream?> GetFileStreamAsync(string containerName, string fileName);
}

