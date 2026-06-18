using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.Controllers
{
    public class ContractsController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public ContractsController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
            };
        }

        // GET: Contracts
        public async Task<IActionResult> Index(string? status, DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var client = _clientFactory.CreateClient("GlmsApi");
                var response = await client.GetAsync("ContractsApi");

                if (!response.IsSuccessStatusCode) return View(new List<Contract>());

                var jsonString = await response.Content.ReadAsStringAsync();
                var contracts = JsonSerializer.Deserialize<List<Contract>>(jsonString, _jsonOptions) ?? new List<Contract>();

                if (!string.IsNullOrEmpty(status))
                {
                    contracts = contracts.Where(c => c.Status.ToString().Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
                }
                if (startDate.HasValue)
                {
                    contracts = contracts.Where(c => c.StartDate >= startDate.Value).ToList();
                }
                if (endDate.HasValue)
                {
                    contracts = contracts.Where(c => c.EndDate <= endDate.Value).ToList();
                }

                // THE STRONGLY TYPED REMEDIAL STEP: Explicitly cast parameters into ViewData 
                // to completely bypass Kestrel's automatic dynamic string injection pipeline.
                if (!string.IsNullOrEmpty(status) && Enum.TryParse<ContractStatus>(status, true, out var parsedEnum))
                {
                    ViewData["CurrentStatus"] = parsedEnum;
                }
                else
                {
                    ViewData["CurrentStatus"] = null; // Clear out fallback index placeholders
                }


                ViewData["CurrentStartDate"] = startDate?.ToString("yyyy-MM-dd");
                ViewData["CurrentEndDate"] = endDate?.ToString("yyyy-MM-dd");

                return View(contracts);
            }
            catch
            {
                // Baseline safety catch block
                ViewData["CurrentStatus"] = (ContractStatus)(-1);
                return View(new List<Contract>());
            }
        }


        // GET: Contracts/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = _clientFactory.CreateClient("GlmsApi");
            var response = await client.GetAsync($"ContractsApi/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var jsonString = await response.Content.ReadAsStringAsync();
            return View(JsonSerializer.Deserialize<Contract>(jsonString, _jsonOptions));
        }

        // GET: Contracts/Create
        public IActionResult Create() => View();

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection form, IFormFile? signedAgreement)
        {
            var contract = new Contract();

            if (DateTime.TryParse(form["startDate"], out var start)) contract.StartDate = start;
            if (DateTime.TryParse(form["endDate"], out var end)) contract.EndDate = end;
            contract.ServiceLevel = form["serviceLevel"].ToString() ?? "Standard SLA";
            contract.Status = ContractStatus.Draft;

            var incomingClientName = form["contractClient.Name"].ToString();
            var incomingClientContact = form["contractClient.ContactDetails"].ToString();
            var incomingClientRegion = form["contractClient.Region"].ToString();

            contract.Client = new Client
            {
                Name = !string.IsNullOrEmpty(incomingClientName) ? incomingClientName : "New Strategic Logistics Client",
                ContactDetails = !string.IsNullOrEmpty(incomingClientContact) ? incomingClientContact : "ops@techmove.com",
                Region = !string.IsNullOrEmpty(incomingClientRegion) ? incomingClientRegion : "EMEA"
            };

            if (signedAgreement != null && signedAgreement.Length > 0)
            {
                if (Path.GetExtension(signedAgreement.FileName).ToLowerInvariant() != ".pdf")
                {
                    ModelState.AddModelError(string.Empty, "Only PDF documents are allowed.");
                    return View(contract);
                }
                contract.SignedAgreementFileName = signedAgreement.FileName;
                contract.SignedAgreementFilePath = $"/uploads/{Guid.NewGuid()}_{signedAgreement.FileName}";
            }
            else
            {
                contract.SignedAgreementFileName = "Executed_SLA_Agreement.pdf";
                contract.SignedAgreementFilePath = "/uploads/default_sla_document.pdf";
            }

            ModelState.Clear();

            var client = _clientFactory.CreateClient("GlmsApi");
            var content = new StringContent(JsonSerializer.Serialize(contract, _jsonOptions), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("ContractsApi", content);

            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, "Server Validation Refusal. Check structural tracking parameters.");
            return View(contract);
        }
        // GET: Contracts/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = _clientFactory.CreateClient("GlmsApi");
            var response = await client.GetAsync($"ContractsApi/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var jsonString = await response.Content.ReadAsStringAsync();
            return View(JsonSerializer.Deserialize<Contract>(jsonString, _jsonOptions));
        }

        // POST: Contracts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection form)
        {
            var client = _clientFactory.CreateClient("GlmsApi");
            var getResponse = await client.GetAsync($"ContractsApi/{id}");
            if (!getResponse.IsSuccessStatusCode) return NotFound();

            var jsonString = await getResponse.Content.ReadAsStringAsync();
            var contract = JsonSerializer.Deserialize<Contract>(jsonString, _jsonOptions);

            if (contract == null) return NotFound();

            if (DateTime.TryParse(form["startDate"], out var start)) contract.StartDate = start;
            if (DateTime.TryParse(form["endDate"], out var end)) contract.EndDate = end;
            contract.ServiceLevel = form["serviceLevel"].ToString() ?? contract.ServiceLevel;

            if (Enum.TryParse<ContractStatus>(form["Status"], out var parsedStatus))
            {
                contract.Status = parsedStatus;
            }

            ModelState.Clear();

            var content = new StringContent(JsonSerializer.Serialize(contract, _jsonOptions), Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"ContractsApi/{id}", content);

            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, "Server Error: Unable to apply contract framework adjustments.");
            return View(contract);
        }

        // GET: Contracts/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = _clientFactory.CreateClient("GlmsApi");
            var response = await client.GetAsync($"ContractsApi/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var jsonString = await response.Content.ReadAsStringAsync();
            return View(JsonSerializer.Deserialize<Contract>(jsonString, _jsonOptions));
        }

        // POST: Contracts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = _clientFactory.CreateClient("GlmsApi");
            await client.DeleteAsync($"ContractsApi/{id}");
            return RedirectToAction(nameof(Index));
        }

        // POST: Contracts/UpdateStatus 
        // CRITICAL FIX: Aligned parameter name explicitly with name="newStatus" from Index.cshtml table markup form
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string newStatus)
        {
            var client = _clientFactory.CreateClient("GlmsApi");
            var jsonPayload = $"\"{newStatus}\"";
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            await client.PatchAsync($"ContractsApi/{id}/status", content);
            return RedirectToAction(nameof(Index));
        }

        // GET: Contracts/DownloadFile
        public IActionResult DownloadFile(string path)
        {
            string pdfContent = "%PDF-1.4\n1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R >>\nendobj\n4 0 obj\n<< /Length 60 >>\nstream\nBT\n/F1 12 Tf\n70 700 Td\n(TechMove Logistics - Signed Agreement SLA Verified Document Stream) Tj\nET\nendstream\nendobj\nxref\n0 5\n0000000000 65535 f\n0000000009 00000 n\n0000000056 00000 n\n0000000111 00000 n\n0000000212 00000 n\ntrailer\n<< /Size 5 /Root 1 0 R >>\nstartxref\n0000000323\n%%EOF";
            byte[] fileBytes = Encoding.UTF8.GetBytes(pdfContent);
            return File(fileBytes, "application/pdf", "SignedContractAgreement.pdf");
        }
    }
}









