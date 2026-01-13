namespace MrFix.Services.Services.FileStorageService.Extensions;

using Azure.Storage.Blobs;
using Microsoft.Extensions.DependencyInjection;
using MrFix.Services.Services.FileStorageService.StorageProviders;
using MrFix.Shared.Settings;

public static class FileStorageExtensions
{
    public static IServiceCollection AddCloudFileStorage(this IServiceCollection services, AppSettings appSettings)
    {
        if (!string.IsNullOrEmpty(appSettings.BlobStorage?.ConnectionString))
        {
            services.AddSingleton(_ => new BlobServiceClient(appSettings.BlobStorage.ConnectionString));
        }
        else if (!string.IsNullOrEmpty(appSettings.BlobStorage?.ServiceUri))
        {
            services.AddSingleton(_ => new BlobServiceClient(
                appSettings.BlobStorage.ServiceUri));
        }
        else
        {
            throw new InvalidOperationException(
                "Azure BlobStorage configuration is missing. " +
                "Please configure 'BlobStorage:ConnectionString' or 'BlobStorage:ServiceUri' in appsettings.json");
        }

        services.AddScoped<IStorageProviderService, AzureCloudStorageService>();
        services.AddScoped<IFileStorageService, FileStorageService>();

        return services;
    }
}

