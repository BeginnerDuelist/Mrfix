namespace MrFix.Shared.Enums
{
    /// <summary>
    /// Tipuri de planuri de abonament pentru utilizatori și profesioniști
    /// </summary>
    public enum SubscriptionPlanType
    {
        /// <summary>
        /// Plan Basic gratuit pentru clienți - 2 cereri/lună
        /// </summary>
        ClientBasic = 0,

        /// <summary>
        /// Plan Premium pentru clienți - 49 MDL/lună - cereri nelimitate
        /// </summary>
        ClientPremium = 1,

        /// <summary>
        /// Plan Basic gratuit pentru profesioniști - 3 oferte/lună
        /// </summary>
        ProfessionalBasic = 2,

        /// <summary>
        /// Plan Professional pentru profesioniști - 99 MDL/lună - oferte nelimitate
        /// </summary>
        ProfessionalProfessional = 3,

        /// <summary>
        /// Plan Business pentru profesioniști - 199 MDL/lună - funcționalități avansate
        /// </summary>
        ProfessionalBusiness = 4
    }
}
