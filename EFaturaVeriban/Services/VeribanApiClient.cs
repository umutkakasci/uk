using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using EFaturaVeriban.Config;
using EFaturaVeriban.Models.Responses;
using Newtonsoft.Json;

namespace EFaturaVeriban.Services
{
    /// <summary>
    /// Veriban API İstemcisi
    /// HTTP isteklerini yöneten temel sınıf
    /// </summary>
    public class VeribanApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly VeribanConfig _config;
        private string _authToken;

        public VeribanApiClient()
        {
            _config = VeribanConfig.Instance;

            if (!_config.Validate())
            {
                throw new InvalidOperationException(
                    "Veriban konfigürasyonu eksik. Lütfen App.config dosyasını kontrol edin.");
            }

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_config.ApiUrl),
                Timeout = TimeSpan.FromSeconds(_config.Timeout)
            };

            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        /// <summary>
        /// API'ye kimlik doğrulama yapar ve token alır
        /// </summary>
        public async Task<bool> AuthenticateAsync()
        {
            try
            {
                var loginData = new
                {
                    username = _config.Username,
                    password = _config.Password,
                    companyVkn = _config.CompanyVkn
                };

                var content = new StringContent(
                    JsonConvert.SerializeObject(loginData),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var authResponse = JsonConvert.DeserializeObject<VeribanResponse>(responseContent);

                    if (authResponse?.Success == true && authResponse.Data != null)
                    {
                        // Token'ı al ve header'a ekle
                        _authToken = authResponse.Data.ToString();
                        _httpClient.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", _authToken);

                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Veriban API kimlik doğrulama hatası: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// POST isteği gönderir
        /// </summary>
        public async Task<VeribanResponse<T>> PostAsync<T>(string endpoint, object data)
        {
            try
            {
                // Token yoksa veya süresi dolmuşsa yeniden authenticate ol
                if (string.IsNullOrEmpty(_authToken))
                {
                    await AuthenticateAsync();
                }

                var jsonContent = JsonConvert.SerializeObject(data);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(endpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<VeribanResponse<T>>(responseContent);
                }
                else
                {
                    // Hata durumunda
                    return new VeribanResponse<T>
                    {
                        Success = false,
                        ErrorMessage = $"API Hatası: {response.StatusCode}",
                        ErrorCode = ((int)response.StatusCode).ToString(),
                        Message = responseContent
                    };
                }
            }
            catch (Exception ex)
            {
                return new VeribanResponse<T>
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ErrorCode = "EXCEPTION"
                };
            }
        }

        /// <summary>
        /// GET isteği gönderir
        /// </summary>
        public async Task<VeribanResponse<T>> GetAsync<T>(string endpoint)
        {
            try
            {
                // Token yoksa veya süresi dolmuşsa yeniden authenticate ol
                if (string.IsNullOrEmpty(_authToken))
                {
                    await AuthenticateAsync();
                }

                var response = await _httpClient.GetAsync(endpoint);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<VeribanResponse<T>>(responseContent);
                }
                else
                {
                    return new VeribanResponse<T>
                    {
                        Success = false,
                        ErrorMessage = $"API Hatası: {response.StatusCode}",
                        ErrorCode = ((int)response.StatusCode).ToString(),
                        Message = responseContent
                    };
                }
            }
            catch (Exception ex)
            {
                return new VeribanResponse<T>
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ErrorCode = "EXCEPTION"
                };
            }
        }

        /// <summary>
        /// PUT isteği gönderir
        /// </summary>
        public async Task<VeribanResponse<T>> PutAsync<T>(string endpoint, object data)
        {
            try
            {
                if (string.IsNullOrEmpty(_authToken))
                {
                    await AuthenticateAsync();
                }

                var jsonContent = JsonConvert.SerializeObject(data);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync(endpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<VeribanResponse<T>>(responseContent);
                }
                else
                {
                    return new VeribanResponse<T>
                    {
                        Success = false,
                        ErrorMessage = $"API Hatası: {response.StatusCode}",
                        ErrorCode = ((int)response.StatusCode).ToString(),
                        Message = responseContent
                    };
                }
            }
            catch (Exception ex)
            {
                return new VeribanResponse<T>
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ErrorCode = "EXCEPTION"
                };
            }
        }

        /// <summary>
        /// DELETE isteği gönderir
        /// </summary>
        public async Task<VeribanResponse<T>> DeleteAsync<T>(string endpoint)
        {
            try
            {
                if (string.IsNullOrEmpty(_authToken))
                {
                    await AuthenticateAsync();
                }

                var response = await _httpClient.DeleteAsync(endpoint);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<VeribanResponse<T>>(responseContent);
                }
                else
                {
                    return new VeribanResponse<T>
                    {
                        Success = false,
                        ErrorMessage = $"API Hatası: {response.StatusCode}",
                        ErrorCode = ((int)response.StatusCode).ToString(),
                        Message = responseContent
                    };
                }
            }
            catch (Exception ex)
            {
                return new VeribanResponse<T>
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ErrorCode = "EXCEPTION"
                };
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
