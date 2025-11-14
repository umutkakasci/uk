using System;

namespace EFaturaVeriban.Models.Responses
{
    /// <summary>
    /// Fatura Durum Sorgulama Yanıtı
    /// </summary>
    public class InvoiceStatusResponse
    {
        /// <summary>
        /// Fatura UUID
        /// </summary>
        public string InvoiceUUID { get; set; }

        /// <summary>
        /// Fatura No
        /// </summary>
        public string InvoiceNumber { get; set; }

        /// <summary>
        /// Fatura Durumu (ISLENDI, ONAYLANDI, REDDEDILDI, vb.)
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Durum Açıklaması
        /// </summary>
        public string StatusDescription { get; set; }

        /// <summary>
        /// GIB Yanıt Kodu
        /// </summary>
        public string GibResponseCode { get; set; }

        /// <summary>
        /// GIB Yanıt Mesajı
        /// </summary>
        public string GibResponseMessage { get; set; }

        /// <summary>
        /// Fatura Oluşturulma Tarihi
        /// </summary>
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Fatura Gönderim Tarihi
        /// </summary>
        public DateTime? SendDate { get; set; }

        /// <summary>
        /// Fatura Onaylanma Tarihi
        /// </summary>
        public DateTime? ApprovalDate { get; set; }

        /// <summary>
        /// Alıcı Tarafından Görüntülenme Tarihi
        /// </summary>
        public DateTime? ViewedDate { get; set; }

        /// <summary>
        /// Yanıt Verilen Tarih
        /// </summary>
        public DateTime? ResponseDate { get; set; }

        /// <summary>
        /// Fatura Etag (Kayıt Numarası)
        /// </summary>
        public string Etag { get; set; }

        /// <summary>
        /// Envelope Identifier (Zarf ID)
        /// </summary>
        public string EnvelopeIdentifier { get; set; }
    }
}
