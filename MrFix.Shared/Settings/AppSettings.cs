#region

using System;

#endregion

namespace MrFix.Shared.Settings
{
    public class GoogleCalendarCredentials
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }

        public string ProjectId { get; set; }
        public string AuthUri { get; set; }
        public string TokenUri { get; set; }
        public string AuthProviderX509CertUrl { get; set; }
    }

    public class FacebookCredentials
    {
        public string AppId { get; set; }
        public string AppSecret { get; set; }
    }

    public class ConnectionStrings
    {
        public string DefaultConnection { get; set; }
    }

    public class JwtSettings
    {
        public string Key { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public int ExpiryMinutes { get; set; } = 60;
    }

    public class BlobStorageSettings
    {
        public string ServiceUri { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
    }

    public class FileSettings
    {
        public long MaxAttachmentSize { get; set; } = 2097152; // 2MB default
        public string[] AllowedAttachmentTypes { get; set; } = ["image/jpeg", "image/png", "image/gif"];
    }

    public class ReviewFileSettings
    {
        public int MaxAttachments { get; set; } = 5;
        public long MaxAttachmentSize { get; set; } = 5242880; // 5MB default
        public string[] AllowedAttachmentTypes { get; set; } = ["image/jpeg", "image/png", "image/gif", "application/pdf"];
    }

    public class CacheSettings
    {
        public int DefaultExpirationMinutes { get; set; } = 30;
    }

    public class AppSettings
    {
        public string WebsiteName { get; set; } = "MrFixBackend";
        public GoogleCalendarCredentials GoogleCalendarCredentials { get; set; }
        public FacebookCredentials FacebookCredentials { get; set; }
        public ConnectionStrings ConnectionStrings { get; set; }
        public JwtSettings Jwt { get; set; }
        public BlobStorageSettings BlobStorage { get; set; }
        public FileSettings Avatar { get; set; }
        public ReviewFileSettings Review { get; set; } = new ReviewFileSettings();
        public CacheSettings Cache { get; set; } = new CacheSettings();
    }
}














