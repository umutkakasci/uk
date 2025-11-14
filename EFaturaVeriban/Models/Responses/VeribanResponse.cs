namespace EFaturaVeriban.Models.Responses
{
    /// <summary>
    /// Veriban API Temel Yanıt Modeli
    /// </summary>
    public class VeribanResponse
    {
        /// <summary>
        /// İşlem Başarılı mı?
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Hata Mesajı
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Hata Kodu
        /// </summary>
        public string ErrorCode { get; set; }

        /// <summary>
        /// İşlem Mesajı
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// İşlem Kodu
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// Yanıt Verisi (JSON)
        /// </summary>
        public object Data { get; set; }
    }

    /// <summary>
    /// Tipli Veriban Yanıtı
    /// </summary>
    /// <typeparam name="T">Veri tipi</typeparam>
    public class VeribanResponse<T> : VeribanResponse
    {
        /// <summary>
        /// Tipli Veri
        /// </summary>
        public new T Data { get; set; }
    }
}
