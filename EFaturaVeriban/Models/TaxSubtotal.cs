using EFaturaVeriban.Models.Enums;

namespace EFaturaVeriban.Models
{
    /// <summary>
    /// Vergi Alt Toplamı
    /// </summary>
    public class TaxSubtotal
    {
        /// <summary>
        /// Vergilendirilebilir Tutar
        /// </summary>
        public decimal TaxableAmount { get; set; }

        /// <summary>
        /// Vergi Tutarı
        /// </summary>
        public decimal TaxAmount { get; set; }

        /// <summary>
        /// Vergi Oranı (%)
        /// </summary>
        public decimal TaxPercent { get; set; }

        /// <summary>
        /// Vergi Türü
        /// </summary>
        public TaxType TaxType { get; set; }

        /// <summary>
        /// Vergi İstisna Nedeni
        /// </summary>
        public string TaxExemptionReason { get; set; }

        /// <summary>
        /// Vergi İstisna Kodu
        /// </summary>
        public string TaxExemptionReasonCode { get; set; }

        public TaxSubtotal()
        {
            TaxType = TaxType.KDV;
        }
    }
}
