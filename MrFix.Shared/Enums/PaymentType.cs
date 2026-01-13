namespace MrFix.Shared.Enums
{
    /// <summary>
    /// Tipuri de plăți în sistem
    /// </summary>
    public enum PaymentType
    {
        /// <summary>
        /// Plată pentru abonament recurent
        /// </summary>
        Subscription = 0,

        /// <summary>
        /// Plată unică pentru funcționalitate premium
        /// </summary>
        OneTime = 1,

        /// <summary>
        /// Comision pe tranzacție
        /// </summary>
        Commission = 2,

        /// <summary>
        /// Taxă de procesare tranzacție
        /// </summary>
        TransactionFee = 3
    }
}
