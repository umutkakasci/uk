namespace EFaturaVeriban.Models
{
    /// <summary>
    /// Taraf Bilgileri (Müşteri/Tedarikçi)
    /// </summary>
    public class Party
    {
        /// <summary>
        /// VKN (Vergi Kimlik Numarası) - Tüzel Kişi için
        /// </summary>
        public string VKN { get; set; }

        /// <summary>
        /// TCKN (T.C. Kimlik Numarası) - Gerçek Kişi için
        /// </summary>
        public string TCKN { get; set; }

        /// <summary>
        /// Ünvan/Ad Soyad
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ticari Sicil No
        /// </summary>
        public string RegisterNumber { get; set; }

        /// <summary>
        /// Vergi Dairesi
        /// </summary>
        public string TaxOffice { get; set; }

        /// <summary>
        /// E-Posta
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Telefon
        /// </summary>
        public string Telephone { get; set; }

        /// <summary>
        /// Fax
        /// </summary>
        public string Fax { get; set; }

        /// <summary>
        /// Web Sitesi
        /// </summary>
        public string WebSite { get; set; }

        /// <summary>
        /// Adres Bilgileri
        /// </summary>
        public Address Address { get; set; }

        public Party()
        {
            Address = new Address();
        }
    }
}
