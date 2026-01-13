namespace MrFix.Shared.Enums
{
    /// <summary>
    /// Statusuri pentru plăți
    /// </summary>
    public enum PaymentStatus
    {
        /// <summary>
        /// Plată în așteptare
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Plată completată cu succes
        /// </summary>
        Completed = 1,

        /// <summary>
        /// Plată eșuată
        /// </summary>
        Failed = 2,

        /// <summary>
        /// Plată rambursată
        /// </summary>
        Refunded = 3
    }
}
