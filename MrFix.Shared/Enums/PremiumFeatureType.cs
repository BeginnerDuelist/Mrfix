namespace MrFix.Shared.Enums
{
    /// <summary>
    /// Tipuri de funcționalități premium pay-per-use
    /// </summary>
    public enum PremiumFeatureType
    {
        /// <summary>
        /// Promovare profil - 49 MDL - 30 zile
        /// </summary>
        BoostProfile = 0,

        /// <summary>
        /// Cerere urgentă - 19 MDL
        /// </summary>
        UrgentRequest = 1,

        /// <summary>
        /// Cerere privată - 15 MDL
        /// </summary>
        PrivateRequest = 2,

        /// <summary>
        /// Badge verificat - inclus în abonament
        /// </summary>
        VerifiedBadge = 3,

        /// <summary>
        /// Anunț promovat - 5 MDL/anunț
        /// </summary>
        SponsoredListing = 4,

        /// <summary>
        /// Promovare cerere - 29 MDL - 7 zile
        /// </summary>
        PromoteRequest = 5,

        /// <summary>
        /// Verificare rapidă profil - 99 MDL
        /// </summary>
        FastVerification = 6,

        /// <summary>
        /// Chat direct - 5 MDL/conversație
        /// </summary>
        DirectChat = 7,

        /// <summary>
        /// Extindere deadline - 10 MDL
        /// </summary>
        ExtendDeadline = 8
    }
}
