namespace MrFix.Shared.Utils;

public static class StringUtils
{
    public static string? ExtractFirstName(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return null;
        }

        string[] parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[0] : null;
    }

    public static string? ExtractLastName(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return null;
        }

        string[] parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length <= 1)
        {
            return null;
        }

        return string.Join(" ", parts.Skip(1));
    }

    public static string? ToAvatarUrl(string? avatarStorageReference)
    {
        if (string.IsNullOrEmpty(avatarStorageReference))
        {
            return null;
        }

        return $"/api/user/avatar/{avatarStorageReference}";
    }
}


