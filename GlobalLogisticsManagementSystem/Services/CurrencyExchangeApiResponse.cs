using System.Text.Json.Serialization;

namespace GlobalLogisticsManagementSystem.Services
{
    public class CurrencyExchangeApiResponse
    {
        [JsonPropertyName("result")]
        public string Result { get; set; } = string.Empty;

        [JsonPropertyName("conversion_rates")]
        public Dictionary<string, decimal> ConversionRates { get; set; } = new();
    }
}
