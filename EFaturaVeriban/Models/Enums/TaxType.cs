namespace EFaturaVeriban.Models.Enums
{
    /// <summary>
    /// Vergi Türleri
    /// </summary>
    public enum TaxType
    {
        /// <summary>
        /// Katma Değer Vergisi (KDV)
        /// </summary>
        KDV = 0015,

        /// <summary>
        /// Özel Tüketim Vergisi (ÖTV)
        /// </summary>
        OTV = 9077,

        /// <summary>
        /// Özel İletişim Vergisi (ÖİV)
        /// </summary>
        OIV = 9021,

        /// <summary>
        /// Kaynak Kullanım Destekleme Fonu (KKDF)
        /// </summary>
        KKDF = 4080,

        /// <summary>
        /// Banka ve Sigorta Muameleleri Vergisi (BSMV)
        /// </summary>
        BSMV = 4171,

        /// <summary>
        /// Şans Oyunları Vergisi
        /// </summary>
        SOV = 9040,

        /// <summary>
        /// Gelir Vergisi Tevkifatı
        /// </summary>
        GV_TEVKIFAT = 9015,

        /// <summary>
        /// Damga Vergisi
        /// </summary>
        DV = 9040
    }
}
