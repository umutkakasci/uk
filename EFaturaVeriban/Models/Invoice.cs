using System;
using System.Collections.Generic;
using EFaturaVeriban.Models.Enums;

namespace EFaturaVeriban.Models
{
    /// <summary>
    /// E-Fatura Modeli (UBL-TR 1.2)
    /// </summary>
    public class Invoice
    {
        /// <summary>
        /// Fatura UUID (Evrensel Benzersiz Tanımlayıcı)
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// Fatura No
        /// </summary>
        public string InvoiceNumber { get; set; }

        /// <summary>
        /// Fatura Tarihi
        /// </summary>
        public DateTime IssueDate { get; set; }

        /// <summary>
        /// Fatura Saati
        /// </summary>
        public TimeSpan IssueTime { get; set; }

        /// <summary>
        /// Fatura Türü (Profil ID)
        /// </summary>
        public InvoiceType InvoiceType { get; set; }

        /// <summary>
        /// Para Birimi
        /// </summary>
        public CurrencyCode DocumentCurrencyCode { get; set; }

        /// <summary>
        /// Fiyatlandırma Para Birimi
        /// </summary>
        public CurrencyCode? PricingCurrencyCode { get; set; }

        /// <summary>
        /// Döviz Kuru
        /// </summary>
        public decimal? ExchangeRate { get; set; }

        /// <summary>
        /// Sipariş No
        /// </summary>
        public string OrderReferenceID { get; set; }

        /// <summary>
        /// İrsaliye No
        /// </summary>
        public string DespatchDocumentReference { get; set; }

        /// <summary>
        /// Sözleşme No
        /// </summary>
        public string ContractDocumentReference { get; set; }

        /// <summary>
        /// Notlar
        /// </summary>
        public List<string> Notes { get; set; }

        /// <summary>
        /// Tedarikçi (Gönderen) Bilgileri
        /// </summary>
        public Party Supplier { get; set; }

        /// <summary>
        /// Müşteri (Alıcı) Bilgileri
        /// </summary>
        public Party Customer { get; set; }

        /// <summary>
        /// Fatura Satırları
        /// </summary>
        public List<InvoiceLine> InvoiceLines { get; set; }

        /// <summary>
        /// Vergi Toplamları
        /// </summary>
        public List<TaxTotal> TaxTotals { get; set; }

        /// <summary>
        /// Parasal Toplamlar
        /// </summary>
        public MonetaryTotal MonetaryTotal { get; set; }

        /// <summary>
        /// İmza Oluşturulma Zamanı
        /// </summary>
        public DateTime? SignatureDateTime { get; set; }

        /// <summary>
        /// İmza Sahibi VKN
        /// </summary>
        public string SignatureVKN { get; set; }

        /// <summary>
        /// İmza Sahibi Adı
        /// </summary>
        public string SignaturePartyName { get; set; }

        /// <summary>
        /// Ödeme Şekli (NAKIT, KREDIKARTI, HAVALE, vb.)
        /// </summary>
        public string PaymentMeansCode { get; set; }

        /// <summary>
        /// Ödeme Koşulları/Açıklaması
        /// </summary>
        public string PaymentNote { get; set; }

        /// <summary>
        /// Ödeme Vadesi
        /// </summary>
        public DateTime? PaymentDueDate { get; set; }

        /// <summary>
        /// İlişkili Fatura No (İade faturaları için)
        /// </summary>
        public string RelatedInvoiceNumber { get; set; }

        /// <summary>
        /// İlişkili Fatura Tarihi
        /// </summary>
        public DateTime? RelatedInvoiceDate { get; set; }

        public Invoice()
        {
            UUID = Guid.NewGuid().ToString();
            IssueDate = DateTime.Now;
            IssueTime = DateTime.Now.TimeOfDay;
            InvoiceType = InvoiceType.TEMELFATURA;
            DocumentCurrencyCode = CurrencyCode.TRY;

            Notes = new List<string>();
            Supplier = new Party();
            Customer = new Party();
            InvoiceLines = new List<InvoiceLine>();
            TaxTotals = new List<TaxTotal>();
            MonetaryTotal = new MonetaryTotal();
        }

        /// <summary>
        /// Fatura toplamlarını hesaplar
        /// </summary>
        public void CalculateTotals()
        {
            decimal lineExtensionAmount = 0;
            decimal taxAmount = 0;

            foreach (var line in InvoiceLines)
            {
                lineExtensionAmount += line.LineExtensionAmount;

                foreach (var taxTotal in line.TaxTotals)
                {
                    taxAmount += taxTotal.TaxAmount;
                }
            }

            MonetaryTotal.LineExtensionAmount = lineExtensionAmount;
            MonetaryTotal.TaxExclusiveAmount = lineExtensionAmount;
            MonetaryTotal.TaxInclusiveAmount = lineExtensionAmount + taxAmount;
            MonetaryTotal.PayableAmount = MonetaryTotal.TaxInclusiveAmount
                - MonetaryTotal.AllowanceTotalAmount
                + MonetaryTotal.ChargeTotalAmount
                - MonetaryTotal.PrepaidAmount;
        }
    }
}
