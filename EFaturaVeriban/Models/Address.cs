namespace EFaturaVeriban.Models
{
    /// <summary>
    /// Adres Bilgileri
    /// </summary>
    public class Address
    {
        /// <summary>
        /// Bina Adı
        /// </summary>
        public string BuildingName { get; set; }

        /// <summary>
        /// Bina Numarası
        /// </summary>
        public string BuildingNumber { get; set; }

        /// <summary>
        /// Kapı No
        /// </summary>
        public string Room { get; set; }

        /// <summary>
        /// Sokak Adı
        /// </summary>
        public string StreetName { get; set; }

        /// <summary>
        /// Mahalle/Köy
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// İlçe
        /// </summary>
        public string CitySubdivisionName { get; set; }

        /// <summary>
        /// İl
        /// </summary>
        public string CityName { get; set; }

        /// <summary>
        /// Posta Kodu
        /// </summary>
        public string PostalZone { get; set; }

        /// <summary>
        /// Ülke Kodu (ISO 3166-1 alpha-2)
        /// </summary>
        public string Country { get; set; }

        public Address()
        {
            Country = "TR"; // Varsayılan Türkiye
        }
    }
}
