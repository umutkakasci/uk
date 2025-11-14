namespace EFaturaVeriban.Models.Enums
{
    /// <summary>
    /// E-Fatura Türleri
    /// </summary>
    public enum InvoiceType
    {
        /// <summary>
        /// Temel Fatura (TEMELFATURA)
        /// </summary>
        TEMELFATURA,

        /// <summary>
        /// Ticari Fatura (TICARIFATURA)
        /// </summary>
        TICARIFATURA,

        /// <summary>
        /// Yolcu Beraber Fatura (YOLCUBERABERFATURA)
        /// </summary>
        YOLCUBERABERFATURA,

        /// <summary>
        /// İhracat Fatura (IHRACAT)
        /// </summary>
        IHRACAT,

        /// <summary>
        /// İstisna Fatura
        /// </summary>
        ISTISNA,

        /// <summary>
        /// Özel Matrah Fatura
        /// </summary>
        OZELMATRAH,

        /// <summary>
        /// İade Fatura
        /// </summary>
        IADE,

        /// <summary>
        /// Tevkifat Fatura
        /// </summary>
        TEVKIFAT
    }
}
