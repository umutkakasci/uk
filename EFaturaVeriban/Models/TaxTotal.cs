using System.Collections.Generic;

namespace EFaturaVeriban.Models
{
    /// <summary>
    /// Toplam Vergi Bilgileri
    /// </summary>
    public class TaxTotal
    {
        /// <summary>
        /// Toplam Vergi Tutarı
        /// </summary>
        public decimal TaxAmount { get; set; }

        /// <summary>
        /// Vergi Alt Toplamları
        /// </summary>
        public List<TaxSubtotal> TaxSubtotals { get; set; }

        public TaxTotal()
        {
            TaxSubtotals = new List<TaxSubtotal>();
        }
    }
}
