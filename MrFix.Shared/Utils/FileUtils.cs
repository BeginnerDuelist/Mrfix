namespace MrFix.Shared.Utils;

using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.StaticFiles;

public static class FileUtils
{
    private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    /// <summary>
    /// Gets the MIME type from a file extension.
    /// </summary>
    /// <param name="extension">File extension (e.g., ".jpg", ".png")</param>
    /// <returns>MIME type if found, otherwise "application/octet-stream"</returns>
    public static string GetMimeTypeFromExtension(string extension)
    {
        if (string.IsNullOrWhiteSpace(extension))
        {
            return "application/octet-stream";
        }

        // Ensure extension starts with a dot
        if (!extension.StartsWith("."))
        {
            extension = "." + extension;
        }

        string normalizedExtension = extension.ToLowerInvariant();
        if (ContentTypeProvider.TryGetContentType(normalizedExtension, out string? mimeType))
        {
            return mimeType;
        }

        return "application/octet-stream";
    }

    /// <summary>
    /// Gets the MIME type from a file name.
    /// </summary>
    /// <param name="fileName">File name (e.g., "image.jpg", "document.pdf")</param>
    /// <returns>MIME type if found, otherwise "application/octet-stream"</returns>
    public static string GetMimeTypeFromFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return "application/octet-stream";
        }

        string extension = Path.GetExtension(fileName);
        return GetMimeTypeFromExtension(extension);
    }

    /// <summary>
    /// Checks if a file extension is allowed based on a list of allowed MIME types.
    /// </summary>
    /// <param name="fileName">File name to check</param>
    /// <param name="allowedMimeTypes">Array of allowed MIME types</param>
    /// <returns>True if the file's MIME type is in the allowed list</returns>
    public static bool IsAllowedFileType(string fileName, string[]? allowedMimeTypes)
    {
        if (string.IsNullOrWhiteSpace(fileName) || allowedMimeTypes == null || allowedMimeTypes.Length == 0)
        {
            return false;
        }

        string mimeType = GetMimeTypeFromFileName(fileName);
        return allowedMimeTypes.Any(allowed => 
            allowed.Equals(mimeType, StringComparison.InvariantCultureIgnoreCase));
    }
}

