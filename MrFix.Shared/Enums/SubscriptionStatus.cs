namespace MrFix.Shared.Enums
{
    /// <summary>
    /// Statusuri pentru abonamente
    /// </summary>
    public enum SubscriptionStatus
    {
        /// <summary>
        /// Abonament activ
        /// </summary>
        Active = 0,

        /// <summary>
        /// Abonament expirat
        /// </summary>
        Expired = 1,

        /// <summary>
        /// Abonament anulat de utilizator
        /// </summary>
        Cancelled = 2,

        /// <summary>
        /// Abonament suspendat (de ex. pentru neplată)
        /// </summary>
        Suspended = 3
    }
}
