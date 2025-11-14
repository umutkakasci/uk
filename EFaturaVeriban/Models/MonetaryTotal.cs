namespace EFaturaVeriban.Models
{
    /// <summary>
    /// Parasal Toplamlar
    /// </summary>
    public class MonetaryTotal
    {
        /// <summary>
        /// Satır Toplamı (Vergisiz)
        /// </summary>
        public decimal LineExtensionAmount { get; set; }

        /// <summary>
        /// Vergi Öncesi Toplam
        /// </summary>
        public decimal TaxExclusiveAmount { get; set; }

        /// <summary>
        /// Vergi Dahil Toplam
        /// </summary>
        public decimal TaxInclusiveAmount { get; set; }

        /// <summary>
        /// İndirim Toplamı
        /// </summary>
        public decimal AllowanceTotalAmount { get; set; }

        /// <summary>
        /// Artırım Toplamı
        /// </summary>
        public decimal ChargeTotalAmount { get; set; }

        /// <summary>
        /// Peşin Ödeme Tutarı
        /// </summary>
        public decimal PrepaidAmount { get; set; }

        /// <summary>
        /// Ödenmesi Gereken Toplam (Genel Toplam)
        /// </summary>
        public decimal PayableAmount { get; set; }
    }
}
