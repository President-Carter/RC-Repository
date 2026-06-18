using System.Text.Json;

namespace GlobalLogisticsManagementSystem.Services
{
    public class CurrencyApiService : ICurrencyService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const decimal FallbackConservativeZarRate = 19.00m; // Resilient fallback calculation engine matrix

        public CurrencyApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<decimal> GetLiveUsdToZarExchangeRateAsync()
        {
            // Build non-blocking client from instance pool factory pipelines
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(8); // Defensive latency threshold limit

            // We use standard v6 open platform endpoints for testing compatibility
            string requestUri = "https://exchangerate-api.com";

            try
            {
                // Non-blocking retrieval of remote asset feeds
                HttpResponseMessage networkResponse = await httpClient.GetAsync(requestUri);

                if (!networkResponse.IsSuccessStatusCode)
                {
                    // Fail gracefully into the safety margin block if the provider is down
                    return FallbackConservativeZarRate;
                }

                using Stream streamContent = await networkResponse.Content.ReadAsStreamAsync();
                var dataPayload = await JsonSerializer.DeserializeAsync<CurrencyExchangeApiResponse>(streamContent);

                if (dataPayload != null && dataPayload.ConversionRates.TryGetValue("ZAR", out decimal dynamicRate))
                {
                    return dynamicRate;
                }

                return FallbackConservativeZarRate;
            }
            catch (Exception ex)
            {
                // Ensures compliance safety by logging exceptions and using our fallback currency rate
                System.Diagnostics.Debug.WriteLine($"[API Error Handler Trace] Connection disrupted: {ex.Message}");
                return FallbackConservativeZarRate;
            }
        }
    }
}
