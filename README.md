# E-Fatura Veriban API Entegrasyonu

.NET Framework 4.8 için Veriban API kullanarak GIB E-Fatura operasyonlarını gerçekleştiren kapsamlı bir kütüphane.

## 📋 İçindekiler

- [Özellikler](#özellikler)
- [Kurulum](#kurulum)
- [Konfigürasyon](#konfigürasyon)
- [Kullanım](#kullanım)
- [API Referansı](#api-referansı)
- [Örnekler](#örnekler)
- [UBL-TR 1.2 Desteği](#ubl-tr-12-desteği)

## ✨ Özellikler

- ✅ **UBL-TR 1.2** formatında E-Fatura oluşturma
- ✅ GIB'e fatura gönderimi (Veriban API üzerinden)
- ✅ Fatura durum sorgulama
- ✅ Gelen/Giden fatura listeleme
- ✅ Fatura iptal işlemleri
- ✅ Fatura HTML/PDF görüntüleme
- ✅ Tüm fatura türleri desteği (Temel, Ticari, İhracat, vb.)
- ✅ KDV, ÖTV ve diğer vergi türleri
- ✅ Çoklu para birimi desteği (TRY, USD, EUR, vb.)
- ✅ İndirim ve artırım hesaplamaları
- ✅ Async/Await desteği
- ✅ Test ve Production ortam desteği
- ✅ Detaylı hata yönetimi

## 🚀 Kurulum

### 1. Projeyi Klonlayın

```bash
git clone https://github.com/yourusername/efatura-veriban.git
cd efatura-veriban
```

### 2. Visual Studio'da Açın

`EFaturaVeriban.sln` dosyasını Visual Studio ile açın.

### 3. NuGet Paketlerini Yükleyin

Solution Explorer'da solution'a sağ tıklayın ve "Restore NuGet Packages" seçeneğini seçin.

Gerekli paketler:
- `Newtonsoft.Json` (v13.0.3)

### 4. Projenizi Build Edin

```
Build > Build Solution (Ctrl+Shift+B)
```

## ⚙️ Konfigürasyon

### App.config Dosyası

Projenizin `App.config` veya `Web.config` dosyasına aşağıdaki ayarları ekleyin:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <appSettings>
    <!-- Veriban API Ayarları -->
    <add key="VeribanApiUrl" value="https://api.veriban.com.tr" />
    <add key="VeribanUsername" value="YOUR_USERNAME" />
    <add key="VeribanPassword" value="YOUR_PASSWORD" />
    <add key="VeribanCompanyVkn" value="YOUR_COMPANY_VKN" />

    <!-- Test/Production Modu -->
    <add key="VeribanTestMode" value="true" />

    <!-- Timeout Ayarları (saniye) -->
    <add key="ApiTimeout" value="60" />
  </appSettings>
</configuration>
```

### Manuel Konfigürasyon

App.config kullanmak istemiyorsanız, koddan da konfigürasyon yapabilirsiniz:

```csharp
using EFaturaVeriban.Config;

VeribanConfig.Instance.Configure(
    apiUrl: "https://apitest.veriban.com.tr",
    username: "your_username",
    password: "your_password",
    companyVkn: "1234567890",
    testMode: true
);
```

## 📖 Kullanım

### Temel Kullanım

```csharp
using EFaturaVeriban.Services;
using EFaturaVeriban.Models;
using EFaturaVeriban.Models.Enums;

// Invoice Service oluştur
using (var invoiceService = new InvoiceService())
{
    // 1. API'ye bağlan
    bool connected = await invoiceService.ConnectAsync();

    if (!connected)
    {
        Console.WriteLine("API'ye bağlanılamadı!");
        return;
    }

    // 2. Fatura oluştur
    var invoice = new Invoice
    {
        InvoiceNumber = "FAT2025000001",
        IssueDate = DateTime.Now,
        InvoiceType = InvoiceType.TEMELFATURA
    };

    // 3. Tedarikçi bilgileri
    invoice.Supplier.VKN = "1234567890";
    invoice.Supplier.Name = "ABC Teknoloji A.Ş.";
    invoice.Supplier.TaxOffice = "Kadıköy";
    invoice.Supplier.Address.CityName = "İstanbul";

    // 4. Müşteri bilgileri
    invoice.Customer.VKN = "9876543210";
    invoice.Customer.Name = "XYZ Ticaret Ltd. Şti.";
    invoice.Customer.TaxOffice = "Beşiktaş";

    // 5. Ürün/Hizmet ekle
    var line = new InvoiceLine
    {
        LineNumber = 1,
        Name = "Laptop Bilgisayar",
        Quantity = 2,
        Price = 25000.00m,
        LineExtensionAmount = 50000.00m
    };

    // KDV %20 ekle
    var taxTotal = new TaxTotal();
    var taxSubtotal = new TaxSubtotal
    {
        TaxableAmount = 50000.00m,
        TaxPercent = 20,
        TaxAmount = 10000.00m,
        TaxType = TaxType.KDV
    };
    taxTotal.TaxSubtotals.Add(taxSubtotal);
    taxTotal.TaxAmount = 10000.00m;
    line.TaxTotals.Add(taxTotal);

    invoice.InvoiceLines.Add(line);

    // 6. Faturayı GIB'e gönder
    var result = await invoiceService.SendInvoiceAsync(invoice);

    if (result.Success)
    {
        Console.WriteLine($"✓ Fatura başarıyla gönderildi! UUID: {invoice.UUID}");
    }
    else
    {
        Console.WriteLine($"✗ Hata: {result.ErrorMessage}");
    }
}
```

### Fatura Durumu Sorgulama

```csharp
using (var invoiceService = new InvoiceService())
{
    await invoiceService.ConnectAsync();

    // UUID ile sorgulama
    var statusResult = await invoiceService.GetInvoiceStatusByUuidAsync("your-invoice-uuid");

    if (statusResult.Success)
    {
        Console.WriteLine($"Durum: {statusResult.Data.Status}");
        Console.WriteLine($"Açıklama: {statusResult.Data.StatusDescription}");
    }

    // Fatura No ile sorgulama
    var statusResult2 = await invoiceService.GetInvoiceStatusByNumberAsync("FAT2025000001");
}
```

### Fatura Listeleme

```csharp
using (var invoiceService = new InvoiceService())
{
    await invoiceService.ConnectAsync();

    // Son 30 günün giden faturalarını listele
    DateTime startDate = DateTime.Now.AddDays(-30);
    DateTime endDate = DateTime.Now;

    var listResult = await invoiceService.GetOutgoingInvoicesAsync(startDate, endDate);

    if (listResult.Success)
    {
        foreach (var invoice in listResult.Data)
        {
            Console.WriteLine($"{invoice.InvoiceNumber} - {invoice.Status}");
        }
    }

    // Gelen faturaları listele
    var incomingResult = await invoiceService.GetIncomingInvoicesAsync(startDate, endDate);
}
```

### Fatura İptal Etme

```csharp
using (var invoiceService = new InvoiceService())
{
    await invoiceService.ConnectAsync();

    var cancelResult = await invoiceService.CancelInvoiceAsync(
        invoiceUUID: "your-invoice-uuid",
        cancelReason: "Müşteri talebi üzerine iptal edilmiştir."
    );

    if (cancelResult.Success)
    {
        Console.WriteLine("Fatura iptal edildi!");
    }
}
```

## 📚 API Referansı

### InvoiceService

Ana servis sınıfı. Tüm E-Fatura işlemlerini yönetir.

#### Metodlar

| Metod | Açıklama | Parametreler | Dönüş |
|-------|----------|--------------|-------|
| `ConnectAsync()` | API'ye bağlanır ve kimlik doğrulama yapar | - | `Task<bool>` |
| `GenerateInvoiceXml(invoice)` | Faturayı UBL-TR XML'e çevirir | `Invoice` | `string` |
| `SendInvoiceAsync(invoice)` | Faturayı GIB'e gönderir | `Invoice` | `Task<VeribanResponse<InvoiceStatusResponse>>` |
| `SendInvoiceXmlAsync(xml, uuid, receiver, scenario)` | Hazır XML'i gönderir | `string, string, string, string` | `Task<VeribanResponse<InvoiceStatusResponse>>` |
| `GetInvoiceStatusByUuidAsync(uuid)` | UUID ile durum sorgular | `string` | `Task<VeribanResponse<InvoiceStatusResponse>>` |
| `GetInvoiceStatusByNumberAsync(number)` | Fatura No ile durum sorgular | `string` | `Task<VeribanResponse<InvoiceStatusResponse>>` |
| `GetOutgoingInvoicesAsync(start, end)` | Giden faturaları listeler | `DateTime, DateTime` | `Task<VeribanResponse<List<InvoiceStatusResponse>>>` |
| `GetIncomingInvoicesAsync(start, end)` | Gelen faturaları listeler | `DateTime, DateTime` | `Task<VeribanResponse<List<InvoiceStatusResponse>>>` |
| `CancelInvoiceAsync(uuid, reason)` | Faturayı iptal eder | `string, string` | `Task<VeribanResponse<InvoiceStatusResponse>>` |
| `GetInvoiceHtmlAsync(uuid)` | HTML görüntüsünü alır | `string` | `Task<VeribanResponse<string>>` |
| `GetInvoicePdfAsync(uuid)` | PDF'i alır | `string` | `Task<VeribanResponse<byte[]>>` |

### Invoice Modeli

E-Fatura verileri için ana model sınıfı.

#### Özellikler

```csharp
public class Invoice
{
    public string UUID { get; set; }                    // Otomatik oluşturulur
    public string InvoiceNumber { get; set; }           // FAT2025000001
    public DateTime IssueDate { get; set; }             // Fatura tarihi
    public TimeSpan IssueTime { get; set; }             // Fatura saati
    public InvoiceType InvoiceType { get; set; }        // TEMELFATURA, TICARIFATURA, vb.
    public CurrencyCode DocumentCurrencyCode { get; set; } // TRY, USD, EUR, vb.

    public Party Supplier { get; set; }                 // Tedarikçi (Gönderen)
    public Party Customer { get; set; }                 // Müşteri (Alıcı)
    public List<InvoiceLine> InvoiceLines { get; set; } // Fatura satırları
    public List<TaxTotal> TaxTotals { get; set; }       // Vergi toplamları
    public MonetaryTotal MonetaryTotal { get; set; }    // Parasal toplamlar

    public string PaymentMeansCode { get; set; }        // Ödeme şekli
    public DateTime? PaymentDueDate { get; set; }       // Ödeme vadesi
    public List<string> Notes { get; set; }             // Notlar
}
```

### Fatura Türleri (InvoiceType)

```csharp
public enum InvoiceType
{
    TEMELFATURA,         // Temel Fatura
    TICARIFATURA,        // Ticari Fatura
    YOLCUBERABERFATURA,  // Yolcu Beraber Fatura
    IHRACAT,             // İhracat Fatura
    ISTISNA,             // İstisna Fatura
    OZELMATRAH,          // Özel Matrah Fatura
    IADE,                // İade Fatura
    TEVKIFAT             // Tevkifat Fatura
}
```

### Para Birimleri (CurrencyCode)

```csharp
public enum CurrencyCode
{
    TRY,  // Türk Lirası
    USD,  // Amerikan Doları
    EUR,  // Euro
    GBP,  // İngiliz Sterlini
    CHF,  // İsviçre Frangı
    JPY,  // Japon Yeni
    SAR,  // Suudi Arabistan Riyali
    RUB,  // Rus Rublesi
    CNY   // Çin Yuanı
}
```

### Vergi Türleri (TaxType)

```csharp
public enum TaxType
{
    KDV = 0015,           // Katma Değer Vergisi
    OTV = 9077,           // Özel Tüketim Vergisi
    OIV = 9021,           // Özel İletişim Vergisi
    KKDF = 4080,          // Kaynak Kullanım Destekleme Fonu
    BSMV = 4171,          // Banka ve Sigorta Muameleleri Vergisi
    SOV = 9040,           // Şans Oyunları Vergisi
    GV_TEVKIFAT = 9015,   // Gelir Vergisi Tevkifatı
    DV = 9040             // Damga Vergisi
}
```

## 📝 Örnekler

Detaylı kullanım örnekleri için `Examples/BasicUsageExample.cs` dosyasına bakın.

### Örnek 1: Basit Fatura

```csharp
await BasicUsageExample.Example1_CreateAndSendSimpleInvoice();
```

### Örnek 2: Durum Sorgulama

```csharp
await BasicUsageExample.Example2_QueryInvoiceStatus();
```

### Örnek 3: Fatura Listeleme

```csharp
await BasicUsageExample.Example3_ListOutgoingInvoices();
```

### Örnek 4: İndirimli Fatura

```csharp
await BasicUsageExample.Example4_InvoiceWithDiscount();
```

### Örnek 5: Fatura İptal

```csharp
await BasicUsageExample.Example5_CancelInvoice();
```

### Tüm Örnekleri Çalıştırma

```csharp
await BasicUsageExample.RunAllExamples();
```

## 🔧 UBL-TR 1.2 Desteği

Bu kütüphane, GIB tarafından belirlenen **UBL-TR 1.2** (Universal Business Language - Turkey) standardını destekler.

### UBL Namespace'leri

```xml
xmlns="urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"
xmlns:cac="urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"
xmlns:cbc="urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"
```

### Desteklenen Özellikler

- ✅ UBL 2.1 Standart
- ✅ CustomizationID: TR1.2
- ✅ Tüm zorunlu alanlar
- ✅ Dijital imza desteği (placeholder)
- ✅ Çoklu vergi türleri
- ✅ İndirim ve artırımlar
- ✅ Çoklu para birimi
- ✅ Adres bilgileri
- ✅ İlişkili belgeler (Sipariş, İrsaliye, vb.)

## 🧪 Test Ortamı

Test ortamında çalışmak için `VeribanTestMode` ayarını `true` yapın:

```xml
<add key="VeribanTestMode" value="true" />
```

Bu durumda API URL otomatik olarak test ortamına yönlendirilir:
- **Production**: `https://api.veriban.com.tr`
- **Test**: `https://apitest.veriban.com.tr`

## ⚠️ Önemli Notlar

1. **API Credentials**: Gerçek Veriban kullanıcı adı ve şifrenizi App.config'e ekleyin
2. **VKN/TCKN**: Geçerli vergi kimlik numaraları kullanın
3. **UUID**: Her fatura için benzersiz olmalıdır (otomatik oluşturulur)
4. **Fatura No**: Sıralı ve tekil olmalıdır
5. **Test Ortamı**: İlk testlerinizi test ortamında yapın
6. **İmza**: Production ortamında e-imza gereklidir (bu kütüphane imza placeholder içerir)

## 🤝 Katkıda Bulunma

1. Fork yapın
2. Feature branch oluşturun (`git checkout -b feature/amazing-feature`)
3. Commit yapın (`git commit -m 'Add amazing feature'`)
4. Push edin (`git push origin feature/amazing-feature`)
5. Pull Request açın

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

## 🔗 Bağlantılar

- [Veriban API Dokümantasyonu](https://www.veriban.com.tr/dokumantasyon)
- [GIB E-Fatura Portal](https://portal.efatura.gov.tr)
- [UBL-TR Standartları](https://www.efatura.gov.tr/dosyalar/kilavuzlar/UBLTR_1.2_Kilavuzlar.zip)

## 📞 Destek

Sorularınız için:
- GitHub Issues: [Issues sayfası](https://github.com/yourusername/efatura-veriban/issues)
- E-posta: support@yourcompany.com

## 🎯 Yapılacaklar (Roadmap)

- [ ] E-İmza entegrasyonu
- [ ] E-Arşiv fatura desteği
- [ ] E-SMM (Serbest Meslek Makbuzu) desteği
- [ ] Toplu fatura gönderimi
- [ ] Webhook desteği
- [ ] .NET Core/.NET 6+ versiyonu
- [ ] NuGet paketi

---

**Geliştirici**: EFaturaVeriban Team
**Versiyon**: 1.0.0
**Son Güncelleme**: 2025-01-14
