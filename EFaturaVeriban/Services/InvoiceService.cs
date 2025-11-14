using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EFaturaVeriban.Helpers;
using EFaturaVeriban.Models;
using EFaturaVeriban.Models.Requests;
using EFaturaVeriban.Models.Responses;

namespace EFaturaVeriban.Services
{
    /// <summary>
    /// E-Fatura İşlemleri Servisi
    /// Fatura oluşturma, gönderme, sorgulama gibi işlemleri yönetir
    /// </summary>
    public class InvoiceService : IDisposable
    {
        private readonly VeribanApiClient _apiClient;
        private readonly UblInvoiceGenerator _ublGenerator;

        public InvoiceService()
        {
            _apiClient = new VeribanApiClient();
            _ublGenerator = new UblInvoiceGenerator();
        }

        /// <summary>
        /// Veriban API'ye bağlanır ve kimlik doğrulama yapar
        /// </summary>
        public async Task<bool> ConnectAsync()
        {
            return await _apiClient.AuthenticateAsync();
        }

        /// <summary>
        /// Faturayı UBL-TR formatında XML'e çevirir
        /// </summary>
        /// <param name="invoice">Fatura modeli</param>
        /// <returns>UBL-TR XML</returns>
        public string GenerateInvoiceXml(Invoice invoice)
        {
            try
            {
                return _ublGenerator.GenerateUblXml(invoice);
            }
            catch (Exception ex)
            {
                throw new Exception($"Fatura XML oluşturma hatası: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Faturayı GIB'e gönderir
        /// </summary>
        /// <param name="invoice">Gönderilecek fatura</param>
        /// <returns>Gönderim sonucu</returns>
        public async Task<VeribanResponse<InvoiceStatusResponse>> SendInvoiceAsync(Invoice invoice)
        {
            try
            {
                // 1. Faturayı XML'e çevir
                var invoiceXml = GenerateInvoiceXml(invoice);

                // 2. XML'i Base64'e encode et
                var base64Xml = XmlHelper.ToBase64(invoiceXml);

                // 3. Gönderim isteği oluştur
                var request = new SendInvoiceRequest
                {
                    InvoiceUUID = invoice.UUID,
                    InvoiceXml = base64Xml,
                    SendType = "ELEKTRONIK",
                    ReceiverIdentifier = invoice.Customer.VKN ?? invoice.Customer.TCKN,
                    InvoiceScenario = invoice.InvoiceType.ToString()
                };

                // 4. API'ye gönder
                var response = await _apiClient.PostAsync<InvoiceStatusResponse>(
                    "/api/invoice/send",
                    request);

                return response;
            }
            catch (Exception ex)
            {
                return new VeribanResponse<InvoiceStatusResponse>
                {
                    Success = false,
                    ErrorMessage = $"Fatura gönderme hatası: {ex.Message}",
                    ErrorCode = "SEND_ERROR"
                };
            }
        }

        /// <summary>
        /// Faturayı GIB'e gönderir (Hazır XML ile)
        /// </summary>
        /// <param name="invoiceXml">UBL-TR formatında fatura XML</param>
        /// <param name="invoiceUUID">Fatura UUID</param>
        /// <param name="receiverVknTckn">Alıcı VKN/TCKN</param>
        /// <param name="invoiceScenario">Fatura senaryosu (TEMELFATURA, TICARIFATURA, vb.)</param>
        /// <returns>Gönderim sonucu</returns>
        public async Task<VeribanResponse<InvoiceStatusResponse>> SendInvoiceXmlAsync(
            string invoiceXml,
            string invoiceUUID,
            string receiverVknTckn,
            string invoiceScenario = "TEMELFATURA")
        {
            try
            {
                // XML'i Base64'e encode et
                var base64Xml = XmlHelper.ToBase64(invoiceXml);

                // Gönderim isteği oluştur
                var request = new SendInvoiceRequest
                {
                    InvoiceUUID = invoiceUUID,
                    InvoiceXml = base64Xml,
                    SendType = "ELEKTRONIK",
                    ReceiverIdentifier = receiverVknTckn,
                    InvoiceScenario = invoiceScenario
                };

                // API'ye gönder
                var response = await _apiClient.PostAsync<InvoiceStatusResponse>(
                    "/api/invoice/send",
                    request);

                return response;
            }
            catch (Exception ex)
            {
                return new VeribanResponse<InvoiceStatusResponse>
                {
                    Success = false,
                    ErrorMessage = $"Fatura gönderme hatası: {ex.Message}",
                    ErrorCode = "SEND_ERROR"
                };
            }
        }

        /// <summary>
        /// Fatura durumunu sorgular (UUID ile)
        /// </summary>
        /// <param name="invoiceUUID">Fatura UUID</param>
        /// <returns>Fatura durum bilgisi</returns>
        public async Task<VeribanResponse<InvoiceStatusResponse>> GetInvoiceStatusByUuidAsync(string invoiceUUID)
        {
            try
            {
                var response = await _apiClient.GetAsync<InvoiceStatusResponse>(
                    $"/api/invoice/status/{invoiceUUID}");

                return response;
            }
            catch (Exception ex)
            {
                return new VeribanResponse<InvoiceStatusResponse>
                {
                    Success = false,
                    ErrorMessage = $"Fatura durum sorgulama hatası: {ex.Message}",
                    ErrorCode = "QUERY_ERROR"
                };
            }
        }

        /// <summary>
        /// Fatura durumunu sorgular (Fatura No ile)
        /// </summary>
        /// <param name="invoiceNumber">Fatura No</param>
        /// <returns>Fatura durum bilgisi</returns>
        public async Task<VeribanResponse<InvoiceStatusResponse>> GetInvoiceStatusByNumberAsync(string invoiceNumber)
        {
            try
            {
                var response = await _apiClient.GetAsync<InvoiceStatusResponse>(
                    $"/api/invoice/status/number/{invoiceNumber}");

                return response;
            }
            catch (Exception ex)
            {
                return new VeribanResponse<InvoiceStatusResponse>
                {
                    Success = false,
                    ErrorMessage = $"Fatura durum sorgulama hatası: {ex.Message}",
                    ErrorCode = "QUERY_ERROR"
                };
            }
        }

        /// <summary>
        /// Gelen faturaları listeler
        /// </summary>
        /// <param name="startDate">Başlangıç tarihi</param>
        /// <param name="endDate">Bitiş tarihi</param>
        /// <returns>Fatura listesi</returns>
        public async Task<VeribanResponse<List<InvoiceStatusResponse>>> GetIncomingInvoicesAsync(
            DateTime startDate,
            DateTime endDate)
        {
            try
            {
                var request = new
                {
                    startDate = startDate.ToString("yyyy-MM-dd"),
                    endDate = endDate.ToString("yyyy-MM-dd")
                };

                var response = await _apiClient.PostAsync<List<InvoiceStatusResponse>>(
                    "/api/invoice/incoming",
                    request);

                return response;
            }
            catch (Exception ex)
            {
                return new VeribanResponse<List<InvoiceStatusResponse>>
                {
                    Success = false,
                    ErrorMessage = $"Gelen fatura listeleme hatası: {ex.Message}",
                    ErrorCode = "LIST_ERROR"
                };
            }
        }

        /// <summary>
        /// Giden faturaları listeler
        /// </summary>
        /// <param name="startDate">Başlangıç tarihi</param>
        /// <param name="endDate">Bitiş tarihi</param>
        /// <returns>Fatura listesi</returns>
        public async Task<VeribanResponse<List<InvoiceStatusResponse>>> GetOutgoingInvoicesAsync(
            DateTime startDate,
            DateTime endDate)
        {
            try
            {
                var request = new
                {
                    startDate = startDate.ToString("yyyy-MM-dd"),
                    endDate = endDate.ToString("yyyy-MM-dd")
                };

                var response = await _apiClient.PostAsync<List<InvoiceStatusResponse>>(
                    "/api/invoice/outgoing",
                    request);

                return response;
            }
            catch (Exception ex)
            {
                return new VeribanResponse<List<InvoiceStatusResponse>>
                {
                    Success = false,
                    ErrorMessage = $"Giden fatura listeleme hatası: {ex.Message}",
                    ErrorCode = "LIST_ERROR"
                };
            }
        }

        /// <summary>
        /// Faturayı iptal eder
        /// </summary>
        /// <param name="invoiceUUID">İptal edilecek fatura UUID</param>
        /// <param name="cancelReason">İptal nedeni</param>
        /// <returns>İptal sonucu</returns>
        public async Task<VeribanResponse<InvoiceStatusResponse>> CancelInvoiceAsync(
            string invoiceUUID,
            string cancelReason)
        {
            try
            {
                var request = new
                {
                    invoiceUUID = invoiceUUID,
                    reason = cancelReason
                };

                var response = await _apiClient.PostAsync<InvoiceStatusResponse>(
                    "/api/invoice/cancel",
                    request);

                return response;
            }
            catch (Exception ex)
            {
                return new VeribanResponse<InvoiceStatusResponse>
                {
                    Success = false,
                    ErrorMessage = $"Fatura iptal hatası: {ex.Message}",
                    ErrorCode = "CANCEL_ERROR"
                };
            }
        }

        /// <summary>
        /// Fatura HTML görüntüsünü alır
        /// </summary>
        /// <param name="invoiceUUID">Fatura UUID</param>
        /// <returns>HTML içeriği</returns>
        public async Task<VeribanResponse<string>> GetInvoiceHtmlAsync(string invoiceUUID)
        {
            try
            {
                var response = await _apiClient.GetAsync<string>(
                    $"/api/invoice/html/{invoiceUUID}");

                return response;
            }
            catch (Exception ex)
            {
                return new VeribanResponse<string>
                {
                    Success = false,
                    ErrorMessage = $"Fatura HTML alma hatası: {ex.Message}",
                    ErrorCode = "HTML_ERROR"
                };
            }
        }

        /// <summary>
        /// Fatura PDF'ini alır
        /// </summary>
        /// <param name="invoiceUUID">Fatura UUID</param>
        /// <returns>PDF byte array</returns>
        public async Task<VeribanResponse<byte[]>> GetInvoicePdfAsync(string invoiceUUID)
        {
            try
            {
                var response = await _apiClient.GetAsync<byte[]>(
                    $"/api/invoice/pdf/{invoiceUUID}");

                return response;
            }
            catch (Exception ex)
            {
                return new VeribanResponse<byte[]>
                {
                    Success = false,
                    ErrorMessage = $"Fatura PDF alma hatası: {ex.Message}",
                    ErrorCode = "PDF_ERROR"
                };
            }
        }

        public void Dispose()
        {
            _apiClient?.Dispose();
        }
    }
}
