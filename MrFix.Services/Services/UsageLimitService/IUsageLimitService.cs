namespace MrFix.Services.Services.UsageLimitService;

using MrFix.Shared.Enums;

public interface IUsageLimitService
{
    /// <summary>
    /// Verifică dacă utilizatorul poate efectua o acțiune (de ex. creare job request sau quote)
    /// </summary>
    Task<(bool canPerform, string? errorMessage)> CanPerformActionAsync(
        int userId, UsageLimitType limitType, CancellationToken cancellationToken);

    /// <summary>
    /// Incrementează utilizarea pentru o limită specifică
    /// </summary>
    Task<bool> IncrementUsageAsync(
        int userId, UsageLimitType limitType, CancellationToken cancellationToken);

    /// <summary>
    /// Resetează limitele expirate (apelat de un background job)
    /// </summary>
    Task ResetExpiredLimitsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Inițializează limite pentru un utilizator nou bazat pe rolul său
    /// </summary>
    Task InitializeDefaultLimitsForNewUserAsync(
        int userId, bool isProfessional, int? currentUserId, CancellationToken cancellationToken);
}
