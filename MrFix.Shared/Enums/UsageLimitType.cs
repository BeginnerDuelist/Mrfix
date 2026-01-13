namespace MrFix.Shared.Enums
{
    /// <summary>
    /// Tipuri de limite de utilizare pentru diferite funcționalități
    /// </summary>
    public enum UsageLimitType
    {
        /// <summary>
        /// Limită pentru cereri de servicii (job requests) per lună - pentru clienți
        /// </summary>
        JobRequestsPerMonth = 0,

        /// <summary>
        /// Limită pentru oferte (quotes) per lună - pentru profesioniști
        /// </summary>
        QuotesPerMonth = 1,

        /// <summary>
        /// Limită pentru promovări profil
        /// </summary>
        ProfileBoostsPerMonth = 2,

        /// <summary>
        /// Limită pentru cereri urgente
        /// </summary>
        UrgentRequestsPerMonth = 3,

        /// <summary>
        /// Limită pentru anunțuri promovate
        /// </summary>
        SponsoredListingsPerMonth = 4
    }
}
