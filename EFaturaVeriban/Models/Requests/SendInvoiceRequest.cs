namespace EFaturaVeriban.Models.Requests
{
    /// <summary>
    /// Fatura Gönderme İsteği
    /// </summary>
    public class SendInvoiceRequest
    {
        /// <summary>
        /// Fatura UUID
        /// </summary>
        public string InvoiceUUID { get; set; }

        /// <summary>
        /// Fatura XML İçeriği (Base64 veya Plain Text)
        /// </summary>
        public string InvoiceXml { get; set; }

        /// <summary>
        /// Gönderim Tipi (KAGIT, ELEKTRONIK)
        /// </summary>
        public string SendType { get; set; }

        /// <summary>
        /// Alıcı VKN/TCKN
        /// </summary>
        public string ReceiverIdentifier { get; set; }

        /// <summary>
        /// Alıcı E-Posta (Kağıt fatura için)
        /// </summary>
        public string ReceiverEmail { get; set; }

        /// <summary>
        /// Fatura Senaryosu (TEMELFATURA, TICARIFATURA, vb.)
        /// </summary>
        public string InvoiceScenario { get; set; }

        public SendInvoiceRequest()
        {
            SendType = "ELEKTRONIK";
            InvoiceScenario = "TEMELFATURA";
        }
    }
}
