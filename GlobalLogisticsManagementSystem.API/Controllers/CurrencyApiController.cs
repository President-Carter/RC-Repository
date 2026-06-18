using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Nodes;

namespace GlobalLogisticsManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CurrencyApiController : ControllerBase
    {
        private readonly IHttpClientFactory _clientFactory;

        public CurrencyApiController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        // GET: /api/CurrencyApi/usd-to-zar
        [HttpGet("usd-to-zar")]
        public async Task<IActionResult> GetUsdToZarRate()
        {
            try
            {
                var client = _clientFactory.CreateClient();
                // Consuming standard free public API architecture fallback
                var response = await client.GetAsync("https://er-api.com");

                if (!response.IsSuccessStatusCode)
                    return StatusCode(500, new { Message = "Failed to pull conversion rates from external infrastructure." });

                var content = await response.Content.ReadAsStringAsync();
                var jsonNode = JsonNode.Parse(content);
                var zarRate = jsonNode?["rates"]?["ZAR"]?.GetValue<decimal>();

                if (zarRate == null) return BadRequest(new { Message = "ZAR node parsing exception." });

                return Ok(new { Rate = zarRate.Value });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
