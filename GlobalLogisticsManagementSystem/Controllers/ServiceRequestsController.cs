using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public ServiceRequestsController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
            };
        }

        // GET: ServiceRequests/Create
        public async Task<IActionResult> Create(int contractId)
        {
            var client = _clientFactory.CreateClient("GlmsApi");
            var contractResponse = await client.GetAsync($"ContractsApi/{contractId}");

            if (!contractResponse.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Target contract could not be located.";
                return RedirectToAction("Index", "Contracts");
            }

            var contractJson = await contractResponse.Content.ReadAsStringAsync();
            var contract = JsonSerializer.Deserialize<Contract>(contractJson, _jsonOptions);

            if (contract == null || contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)
            {
                TempData["ErrorMessage"] = "Workflow violation: Cannot generate requests against Expired or On Hold contracts.";
                return RedirectToAction("Index", "Contracts");
            }

            decimal liveExchangeRate = 18.50m;
            var currencyResponse = await client.GetAsync("CurrencyApi/usd-to-zar");
            if (currencyResponse.IsSuccessStatusCode)
            {
                var currencyJson = await currencyResponse.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(currencyJson);
                if (doc.RootElement.TryGetProperty("rate", out var rateProp))
                {
                    liveExchangeRate = rateProp.GetDecimal();
                }
            }

            ViewBag.LiveRate = liveExchangeRate;
            ViewBag.ContractId = contractId;

            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int contractId, string description, decimal costInUsd, decimal liveRate)
        {
            var client = _clientFactory.CreateClient("GlmsApi");
            var payload = new { ContractId = contractId, Description = description, CostInUsd = costInUsd, LiveRate = liveRate };
            var content = new StringContent(JsonSerializer.Serialize(payload, _jsonOptions), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("ServiceRequestsApi", content);
            if (response.IsSuccessStatusCode) return RedirectToAction("Index", "Contracts");

            ModelState.AddModelError(string.Empty, "Failed to build Service Request. Check workflow rules.");
            ViewBag.LiveRate = liveRate;
            ViewBag.ContractId = contractId;
            return View();
        }
    }
}


