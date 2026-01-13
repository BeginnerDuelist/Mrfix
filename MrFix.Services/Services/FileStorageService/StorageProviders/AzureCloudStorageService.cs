namespace MrFix.Services.Services.FileStorageService.StorageProviders;

using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Logging;

public class AzureCloudStorageService : IStorageProviderService
{
    private readonly BlobServiceClient _serviceClient;
    private readonly ILogger<AzureCloudStorageService> _logger;

    public AzureCloudStorageService(BlobServiceClient serviceClient, ILogger<AzureCloudStorageService> logger)
    {
        _serviceClient = serviceClient;
        _logger = logger;
    }

    public async Task<string?> UploadFileAsync(string containerName, string fileName, byte[] contents)
    {
        try
        {
            BlobContainerClient containerClient = _serviceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync();

            BlobClient blobClient = containerClient.GetBlobClient(fileName);
            await using Stream stream = new MemoryStream(contents);
            await blobClient.UploadAsync(stream, new BlobHttpHeaders { ContentType = _getContentType(fileName) });

            return fileName;
        }
        catch (RequestFailedException e)
        {
            _logger.LogError(e, "Failed to upload file {FileName} to container {ContainerName}", fileName, containerName);
            return null;
        }
    }

    private static string _getContentType(string fileName)
    {
        new FileExtensionContentTypeProvider().TryGetContentType(fileName, out string? mimeType);
        return mimeType ?? "application/octet-stream";
    }

    public async Task<bool> DeleteFileAsync(string containerName, string fileName)
    {
        try
        {
            BlobContainerClient containerClient = _serviceClient.GetBlobContainerClient(containerName);

            if (!await containerClient.ExistsAsync())
            {
                return true;
            }

            BlobClient blobClient = containerClient.GetBlobClient(fileName);
            return (await blobClient.DeleteIfExistsAsync()).Value;
        }
        catch (RequestFailedException e)
        {
            _logger.LogError(e, "Failed to delete file {FileName} from container {ContainerName}", fileName, containerName);
            return false;
        }
    }

    public async Task<Stream?> GetFileStreamAsync(string containerName, string fileName)
    {
        try
        {
            BlobContainerClient containerClient = _serviceClient.GetBlobContainerClient(containerName);

            if (!await containerClient.ExistsAsync())
            {
                return null;
            }

            BlobClient blobClient = containerClient.GetBlobClient(fileName);
            return await blobClient.OpenReadAsync();
        }
        catch (RequestFailedException e)
        {
            _logger.LogError(e, "Failed to get file stream for {FileName} from container {ContainerName}", fileName, containerName);
            return null;
        }
    }
}

