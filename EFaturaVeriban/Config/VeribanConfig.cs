using System;
using System.Configuration;

namespace EFaturaVeriban.Config
{
    /// <summary>
    /// Veriban API Konfigürasyon Yöneticisi
    /// </summary>
    public class VeribanConfig
    {
        private static VeribanConfig _instance;
        private static readonly object _lock = new object();

        /// <summary>
        /// Singleton instance
        /// </summary>
        public static VeribanConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new VeribanConfig();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Veriban API Base URL
        /// </summary>
        public string ApiUrl { get; set; }

        /// <summary>
        /// Veriban Kullanıcı Adı
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Veriban Şifre
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Şirket VKN
        /// </summary>
        public string CompanyVkn { get; set; }

        /// <summary>
        /// Test Modu Aktif mi?
        /// </summary>
        public bool TestMode { get; set; }

        /// <summary>
        /// API Timeout (saniye)
        /// </summary>
        public int Timeout { get; set; }

        private VeribanConfig()
        {
            LoadFromConfig();
        }

        /// <summary>
        /// App.config'den ayarları yükler
        /// </summary>
        private void LoadFromConfig()
        {
            ApiUrl = GetConfigValue("VeribanApiUrl", "https://api.veriban.com.tr");
            Username = GetConfigValue("VeribanUsername", "");
            Password = GetConfigValue("VeribanPassword", "");
            CompanyVkn = GetConfigValue("VeribanCompanyVkn", "");
            TestMode = GetConfigValue("VeribanTestMode", "true").ToLower() == "true";
            Timeout = int.Parse(GetConfigValue("ApiTimeout", "60"));

            if (TestMode)
            {
                ApiUrl = "https://apitest.veriban.com.tr"; // Test ortamı URL
            }
        }

        /// <summary>
        /// Config dosyasından değer okur
        /// </summary>
        private string GetConfigValue(string key, string defaultValue)
        {
            try
            {
                var value = ConfigurationManager.AppSettings[key];
                return string.IsNullOrEmpty(value) ? defaultValue : value;
            }
            catch
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// Manuel konfigürasyon
        /// </summary>
        public void Configure(string apiUrl, string username, string password, string companyVkn, bool testMode = false)
        {
            ApiUrl = apiUrl;
            Username = username;
            Password = password;
            CompanyVkn = companyVkn;
            TestMode = testMode;
        }

        /// <summary>
        /// Konfigürasyonu doğrular
        /// </summary>
        public bool Validate()
        {
            return !string.IsNullOrEmpty(ApiUrl)
                && !string.IsNullOrEmpty(Username)
                && !string.IsNullOrEmpty(Password)
                && !string.IsNullOrEmpty(CompanyVkn);
        }
    }
}
