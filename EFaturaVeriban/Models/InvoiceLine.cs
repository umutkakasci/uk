using System.Collections.Generic;

namespace EFaturaVeriban.Models
{
    /// <summary>
    /// Fatura Satırı (Ürün/Hizmet)
    /// </summary>
    public class InvoiceLine
    {
        /// <summary>
        /// Satır Numarası
        /// </summary>
        public int LineNumber { get; set; }

        /// <summary>
        /// Ürün/Hizmet Adı
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ürün/Hizmet Açıklaması
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Miktar
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Birim (Adet, Kg, Metre, vb.)
        /// </summary>
        public string UnitCode { get; set; }

        /// <summary>
        /// Birim Fiyat
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Satır Toplamı (Vergisiz)
        /// </summary>
        public decimal LineExtensionAmount { get; set; }

        /// <summary>
        /// İndirim Tutarı
        /// </summary>
        public decimal AllowanceAmount { get; set; }

        /// <summary>
        /// İndirim Oranı (%)
        /// </summary>
        public decimal AllowancePercent { get; set; }

        /// <summary>
        /// Artırım Tutarı
        /// </summary>
        public decimal ChargeAmount { get; set; }

        /// <summary>
        /// Vergi Toplamları
        /// </summary>
        public List<TaxTotal> TaxTotals { get; set; }

        /// <summary>
        /// Ürün Kodu (Stok Kodu)
        /// </summary>
        public string SellersItemIdentification { get; set; }

        /// <summary>
        /// Üretici Ürün Kodu
        /// </summary>
        public string ManufacturersItemIdentification { get; set; }

        /// <summary>
        /// GTIP Numarası (Gümrük Tarife İstatistik Pozisyonu)
        /// </summary>
        public string CommodityClassificationCode { get; set; }

        public InvoiceLine()
        {
            UnitCode = "C62"; // Varsayılan birim: Adet
            TaxTotals = new List<TaxTotal>();
        }
    }
}
