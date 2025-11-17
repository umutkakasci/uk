using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace CurrencyConverter
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("Döviz Çevirici / Currency Converter");
                Console.WriteLine("==================================\n");

                // Kullanıcının sorusu: 130 EUR + 50 USD = ? TL
                decimal euroAmount = 130m;
                decimal usdAmount = 50m;

                Console.WriteLine($"Hesaplama: {euroAmount} EUR + {usdAmount} USD = ? TL\n");

                // Döviz kurlarını al
                var (eurToTry, usdToTry) = await GetExchangeRates();

                // Hesaplamaları yap
                decimal euroInTry = euroAmount * eurToTry;
                decimal usdInTry = usdAmount * usdToTry;
                decimal totalInTry = euroInTry + usdInTry;

                // Sonuçları göster
                Console.WriteLine("Güncel Kurlar:");
                Console.WriteLine($"1 EUR = {eurToTry:F4} TL");
                Console.WriteLine($"1 USD = {usdToTry:F4} TL\n");

                Console.WriteLine("Hesaplama Detayı:");
                Console.WriteLine($"{euroAmount} EUR × {eurToTry:F4} = {euroInTry:F2} TL");
                Console.WriteLine($"{usdAmount} USD × {usdToTry:F4} = {usdInTry:F2} TL");
                Console.WriteLine(new string('-', 40));
                Console.WriteLine($"TOPLAM: {totalInTry:F2} TL");

                // Genel kullanım için menü
                Console.WriteLine("\n\n=== Farklı bir hesaplama yapmak ister misiniz? ===");
                Console.WriteLine("Çeviri yapmak istediğiniz tutarı girin:");
                Console.Write("Tutar (örn: 100): ");
                string amountInput = Console.ReadLine();

                Console.Write("Kaynak para birimi (EUR/USD/GBP/CHF): ");
                string fromCurrency = Console.ReadLine()?.ToUpper();

                if (decimal.TryParse(amountInput, out decimal amount) && !string.IsNullOrEmpty(fromCurrency))
                {
                    decimal rate = await GetSpecificRate(fromCurrency, "TRY");
                    decimal result = amount * rate;
                    Console.WriteLine($"\n{amount} {fromCurrency} = {result:F2} TL");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata oluştu: {ex.Message}");
            }

            Console.WriteLine("\nÇıkmak için bir tuşa basın...");
            Console.ReadKey();
        }

        static async Task<(decimal eurToTry, decimal usdToTry)> GetExchangeRates()
        {
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(10);

                // TRY bazlı kurları al
                string url = "https://api.exchangerate-api.com/v4/latest/TRY";
                Console.WriteLine("Döviz kurları alınıyor...\n");

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string content = await response.Content.ReadAsStringAsync();
                JObject json = JObject.Parse(content);

                // TRY bazlı olduğu için, tersini alıyoruz (1 / rate)
                decimal tryToEur = json["rates"]["EUR"].Value<decimal>();
                decimal tryToUsd = json["rates"]["USD"].Value<decimal>();

                decimal eurToTry = 1m / tryToEur;
                decimal usdToTry = 1m / tryToUsd;

                return (eurToTry, usdToTry);
            }
        }

        static async Task<decimal> GetSpecificRate(string fromCurrency, string toCurrency)
        {
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(10);

                string url = $"https://api.exchangerate-api.com/v4/latest/{fromCurrency}";
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string content = await response.Content.ReadAsStringAsync();
                JObject json = JObject.Parse(content);

                return json["rates"][toCurrency].Value<decimal>();
            }
        }
    }
}
