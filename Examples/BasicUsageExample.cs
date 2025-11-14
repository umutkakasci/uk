using System;
using System.Threading.Tasks;
using EFaturaVeriban.Models;
using EFaturaVeriban.Models.Enums;
using EFaturaVeriban.Services;

namespace EFaturaVeriban.Examples
{
    /// <summary>
    /// Temel Kullanım Örnekleri
    /// </summary>
    public class BasicUsageExample
    {
        /// <summary>
        /// Örnek 1: Basit Bir Fatura Oluşturma ve Gönderme
        /// </summary>
        public static async Task Example1_CreateAndSendSimpleInvoice()
        {
            Console.WriteLine("=== Örnek 1: Basit Fatura Oluşturma ve Gönderme ===\n");

            // Invoice Service oluştur
            using (var invoiceService = new InvoiceService())
            {
                // 1. Veriban API'ye bağlan
                Console.WriteLine("Veriban API'ye bağlanılıyor...");
                bool connected = await invoiceService.ConnectAsync();

                if (!connected)
                {
                    Console.WriteLine("HATA: API'ye bağlanılamadı!");
                    return;
                }

                Console.WriteLine("✓ Bağlantı başarılı!\n");

                // 2. Fatura oluştur
                var invoice = new Invoice
                {
                    InvoiceNumber = "FAT2025000001",
                    IssueDate = DateTime.Now,
                    InvoiceType = InvoiceType.TEMELFATURA,
                    DocumentCurrencyCode = CurrencyCode.TRY
                };

                // 3. Tedarikçi (Gönderen) bilgileri
                invoice.Supplier.VKN = "1234567890";
                invoice.Supplier.Name = "ABC Teknoloji A.Ş.";
                invoice.Supplier.TaxOffice = "Kadıköy";
                invoice.Supplier.Email = "info@abcteknoloji.com";
                invoice.Supplier.Telephone = "+90 216 555 0001";

                invoice.Supplier.Address.StreetName = "Atatürk Caddesi";
                invoice.Supplier.Address.BuildingNumber = "123";
                invoice.Supplier.Address.District = "Caferağa";
                invoice.Supplier.Address.CitySubdivisionName = "Kadıköy";
                invoice.Supplier.Address.CityName = "İstanbul";
                invoice.Supplier.Address.PostalZone = "34710";

                // 4. Müşteri (Alıcı) bilgileri
                invoice.Customer.VKN = "9876543210";
                invoice.Customer.Name = "XYZ Ticaret Ltd. Şti.";
                invoice.Customer.TaxOffice = "Beşiktaş";
                invoice.Customer.Email = "muhasebe@xyzticaret.com";

                invoice.Customer.Address.StreetName = "Bağdat Caddesi";
                invoice.Customer.Address.BuildingNumber = "456";
                invoice.Customer.Address.District = "Erenköy";
                invoice.Customer.Address.CitySubdivisionName = "Kadıköy";
                invoice.Customer.Address.CityName = "İstanbul";
                invoice.Customer.Address.PostalZone = "34738";

                // 5. Fatura satırları ekle
                var line1 = new InvoiceLine
                {
                    LineNumber = 1,
                    Name = "Laptop Bilgisayar",
                    Description = "Dell XPS 15, 16GB RAM, 512GB SSD",
                    Quantity = 2,
                    UnitCode = "C62", // Adet
                    Price = 25000.00m,
                    LineExtensionAmount = 50000.00m
                };

                // KDV %20
                var taxTotal1 = new TaxTotal();
                var taxSubtotal1 = new TaxSubtotal
                {
                    TaxableAmount = 50000.00m,
                    TaxPercent = 20,
                    TaxAmount = 10000.00m,
                    TaxType = TaxType.KDV
                };
                taxTotal1.TaxSubtotals.Add(taxSubtotal1);
                taxTotal1.TaxAmount = 10000.00m;
                line1.TaxTotals.Add(taxTotal1);

                invoice.InvoiceLines.Add(line1);

                // 6. İkinci satır
                var line2 = new InvoiceLine
                {
                    LineNumber = 2,
                    Name = "Yazıcı",
                    Description = "HP LaserJet Pro, Renkli",
                    Quantity = 1,
                    UnitCode = "C62", // Adet
                    Price = 3500.00m,
                    LineExtensionAmount = 3500.00m
                };

                // KDV %20
                var taxTotal2 = new TaxTotal();
                var taxSubtotal2 = new TaxSubtotal
                {
                    TaxableAmount = 3500.00m,
                    TaxPercent = 20,
                    TaxAmount = 700.00m,
                    TaxType = TaxType.KDV
                };
                taxTotal2.TaxSubtotals.Add(taxSubtotal2);
                taxTotal2.TaxAmount = 700.00m;
                line2.TaxTotals.Add(taxTotal2);

                invoice.InvoiceLines.Add(line2);

                // 7. Ödeme bilgileri
                invoice.PaymentMeansCode = "30"; // Havale/EFT
                invoice.PaymentNote = "30 gün vadeli";
                invoice.PaymentDueDate = DateTime.Now.AddDays(30);

                // 8. Not ekle
                invoice.Notes.Add("Ürünlerin garantisi 2 yıldır.");

                // 9. Faturayı XML'e çevir
                Console.WriteLine("Fatura XML'i oluşturuluyor...");
                string invoiceXml = invoiceService.GenerateInvoiceXml(invoice);
                Console.WriteLine($"✓ XML oluşturuldu (UUID: {invoice.UUID})\n");

                // XML'i konsola yazdır (opsiyonel)
                // Console.WriteLine(invoiceXml);

                // 10. Faturayı GIB'e gönder
                Console.WriteLine("Fatura GIB'e gönderiliyor...");
                var sendResult = await invoiceService.SendInvoiceAsync(invoice);

                if (sendResult.Success)
                {
                    Console.WriteLine("✓ Fatura başarıyla gönderildi!");
                    Console.WriteLine($"  - UUID: {invoice.UUID}");
                    Console.WriteLine($"  - Durum: {sendResult.Data?.Status}");
                    Console.WriteLine($"  - Mesaj: {sendResult.Message}");
                }
                else
                {
                    Console.WriteLine($"✗ Fatura gönderilemedi!");
                    Console.WriteLine($"  - Hata: {sendResult.ErrorMessage}");
                }
            }
        }

        /// <summary>
        /// Örnek 2: Fatura Durumu Sorgulama
        /// </summary>
        public static async Task Example2_QueryInvoiceStatus()
        {
            Console.WriteLine("\n=== Örnek 2: Fatura Durumu Sorgulama ===\n");

            using (var invoiceService = new InvoiceService())
            {
                // API'ye bağlan
                await invoiceService.ConnectAsync();

                // UUID ile sorgulama
                string invoiceUUID = "550e8400-e29b-41d4-a716-446655440000"; // Örnek UUID
                Console.WriteLine($"Fatura durumu sorgulanıyor (UUID: {invoiceUUID})...");

                var statusResult = await invoiceService.GetInvoiceStatusByUuidAsync(invoiceUUID);

                if (statusResult.Success)
                {
                    var status = statusResult.Data;
                    Console.WriteLine("✓ Fatura bulundu!");
                    Console.WriteLine($"  - Fatura No: {status.InvoiceNumber}");
                    Console.WriteLine($"  - Durum: {status.Status}");
                    Console.WriteLine($"  - Açıklama: {status.StatusDescription}");
                    Console.WriteLine($"  - Gönderim Tarihi: {status.SendDate}");
                    Console.WriteLine($"  - Onay Tarihi: {status.ApprovalDate}");
                }
                else
                {
                    Console.WriteLine($"✗ Fatura bulunamadı: {statusResult.ErrorMessage}");
                }
            }
        }

        /// <summary>
        /// Örnek 3: Giden Faturaları Listeleme
        /// </summary>
        public static async Task Example3_ListOutgoingInvoices()
        {
            Console.WriteLine("\n=== Örnek 3: Giden Faturaları Listeleme ===\n");

            using (var invoiceService = new InvoiceService())
            {
                // API'ye bağlan
                await invoiceService.ConnectAsync();

                // Son 30 günün faturalarını listele
                DateTime startDate = DateTime.Now.AddDays(-30);
                DateTime endDate = DateTime.Now;

                Console.WriteLine($"Giden faturalar listeleniyor ({startDate:yyyy-MM-dd} - {endDate:yyyy-MM-dd})...");

                var listResult = await invoiceService.GetOutgoingInvoicesAsync(startDate, endDate);

                if (listResult.Success && listResult.Data != null)
                {
                    Console.WriteLine($"✓ {listResult.Data.Count} adet fatura bulundu:\n");

                    foreach (var invoice in listResult.Data)
                    {
                        Console.WriteLine($"  • {invoice.InvoiceNumber}");
                        Console.WriteLine($"    UUID: {invoice.InvoiceUUID}");
                        Console.WriteLine($"    Durum: {invoice.Status}");
                        Console.WriteLine($"    Tarih: {invoice.CreatedDate:yyyy-MM-dd HH:mm}");
                        Console.WriteLine();
                    }
                }
                else
                {
                    Console.WriteLine($"✗ Faturalar listelenemedi: {listResult.ErrorMessage}");
                }
            }
        }

        /// <summary>
        /// Örnek 4: İndirimli Fatura
        /// </summary>
        public static async Task Example4_InvoiceWithDiscount()
        {
            Console.WriteLine("\n=== Örnek 4: İndirimli Fatura ===\n");

            using (var invoiceService = new InvoiceService())
            {
                await invoiceService.ConnectAsync();

                var invoice = new Invoice
                {
                    InvoiceNumber = "FAT2025000002",
                    IssueDate = DateTime.Now,
                    InvoiceType = InvoiceType.TEMELFATURA
                };

                // Tedarikçi ve Müşteri bilgileri (önceki örnekteki gibi)
                invoice.Supplier.VKN = "1234567890";
                invoice.Supplier.Name = "ABC Teknoloji A.Ş.";
                invoice.Supplier.TaxOffice = "Kadıköy";

                invoice.Customer.VKN = "9876543210";
                invoice.Customer.Name = "XYZ Ticaret Ltd. Şti.";
                invoice.Customer.TaxOffice = "Beşiktaş";

                // İndirimli ürün
                var line = new InvoiceLine
                {
                    LineNumber = 1,
                    Name = "Monitör",
                    Quantity = 5,
                    Price = 2000.00m,
                    LineExtensionAmount = 8500.00m, // 10000 - 1500 indirim
                    AllowanceAmount = 1500.00m, // İndirim tutarı
                    AllowancePercent = 15 // %15 indirim
                };

                // KDV %20
                var taxTotal = new TaxTotal();
                var taxSubtotal = new TaxSubtotal
                {
                    TaxableAmount = 8500.00m,
                    TaxPercent = 20,
                    TaxAmount = 1700.00m,
                    TaxType = TaxType.KDV
                };
                taxTotal.TaxSubtotals.Add(taxSubtotal);
                taxTotal.TaxAmount = 1700.00m;
                line.TaxTotals.Add(taxTotal);

                invoice.InvoiceLines.Add(line);

                // Genel indirim
                invoice.MonetaryTotal.AllowanceTotalAmount = 1500.00m;

                Console.WriteLine("İndirimli fatura gönderiliyor...");
                var result = await invoiceService.SendInvoiceAsync(invoice);

                if (result.Success)
                {
                    Console.WriteLine("✓ İndirimli fatura başarıyla gönderildi!");
                }
                else
                {
                    Console.WriteLine($"✗ Hata: {result.ErrorMessage}");
                }
            }
        }

        /// <summary>
        /// Örnek 5: Fatura İptal Etme
        /// </summary>
        public static async Task Example5_CancelInvoice()
        {
            Console.WriteLine("\n=== Örnek 5: Fatura İptal Etme ===\n");

            using (var invoiceService = new InvoiceService())
            {
                await invoiceService.ConnectAsync();

                string invoiceUUID = "550e8400-e29b-41d4-a716-446655440000"; // İptal edilecek fatura UUID
                string cancelReason = "Müşteri talebi üzerine iptal edilmiştir.";

                Console.WriteLine($"Fatura iptal ediliyor (UUID: {invoiceUUID})...");

                var cancelResult = await invoiceService.CancelInvoiceAsync(invoiceUUID, cancelReason);

                if (cancelResult.Success)
                {
                    Console.WriteLine("✓ Fatura başarıyla iptal edildi!");
                    Console.WriteLine($"  - Yeni Durum: {cancelResult.Data?.Status}");
                }
                else
                {
                    Console.WriteLine($"✗ İptal edilemedi: {cancelResult.ErrorMessage}");
                }
            }
        }

        /// <summary>
        /// Tüm örnekleri çalıştır
        /// </summary>
        public static async Task RunAllExamples()
        {
            try
            {
                await Example1_CreateAndSendSimpleInvoice();
                await Task.Delay(2000); // 2 saniye bekle

                await Example2_QueryInvoiceStatus();
                await Task.Delay(2000);

                await Example3_ListOutgoingInvoices();
                await Task.Delay(2000);

                await Example4_InvoiceWithDiscount();
                await Task.Delay(2000);

                await Example5_CancelInvoice();

                Console.WriteLine("\n=== Tüm örnekler tamamlandı! ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nHATA: {ex.Message}");
                Console.WriteLine($"Detay: {ex.StackTrace}");
            }
        }
    }
}
