using HotelManagementERP.Models.Settings;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HotelManagementERP.Services.Security
{
    public class TurnstileService : ITurnstileService
    {
        private readonly HttpClient _httpClient;
        private readonly TurnstileSettings _settings;
        private readonly ILogger<TurnstileService> _logger;

        public TurnstileService(
            IHttpClientFactory httpClientFactory,
            IOptions<TurnstileSettings> settings,
            ILogger<TurnstileService> logger)
        {
            _httpClient = httpClientFactory.CreateClient();
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<bool> VerifyAsync(string token, string? remoteIp = null)
        {
            if (string.IsNullOrWhiteSpace(_settings.SecretKey))
            {
                _logger.LogWarning("Turnstile verification skipped because secret key is not configured.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(token))
                return false;

            var values = new Dictionary<string, string>
            {
                { "secret", _settings.SecretKey },
                { "response", token }
            };

            if (!string.IsNullOrWhiteSpace(remoteIp))
                values.Add("remoteip", remoteIp);

            using var content = new FormUrlEncodedContent(values);

            var response = await _httpClient.PostAsync(
                "https://challenges.cloudflare.com/turnstile/v0/siteverify",
                content);

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Turnstile verification failed with status {StatusCode}. Response: {ResponseBody}", response.StatusCode, responseBody);
                return false;
            }

            var result = JsonSerializer.Deserialize<TurnstileVerificationResponse>(
                responseBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return result?.Success == true;
        }

        private class TurnstileVerificationResponse
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }

            [JsonPropertyName("error-codes")]
            public string[] ErrorCodes { get; set; } = Array.Empty<string>();
        }
    }
}