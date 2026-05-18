using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Patterns.Observer;
using GlobalLogisticsManagementSystem.Services;
using GlobalLogisticsManagementSystem.Validation;
using Microsoft.AspNetCore.Mvc;

namespace GlobalLogisticsManagementSystem.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ILogisticsRepository _repository;
        private readonly IFileStorageService _storageService;

        public ContractsController(ILogisticsRepository repository, IFileStorageService storageService)
        {
            _repository = repository;
            _storageService = storageService;
        }

        // GET: Contracts
        // Features real-time LINQ processing to filter records dynamically by date limits and status
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ContractStatus? status)
        {
            var results = await _repository.FindContractsAsync(c =>
                (!startDate.HasValue || c.StartDate >= startDate.Value) &&
                (!endDate.HasValue || c.EndDate <= endDate.Value) &&
                (!status.HasValue || c.Status == status.Value)
            );

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.CurrentStatus = status;

            return View(results);
        }

        // GET: Contracts/Create
        public IActionResult Create() => View();

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client contractClient, DateTime startDate, DateTime endDate, string serviceLevel, IFormFile signedAgreement)
        {
            if (signedAgreement == null || signedAgreement.Length == 0)
            {
                ModelState.AddModelError("signedAgreement", "A signed copy of the contract PDF file is mandatory.");
                return View();
            }

            try
            {
                // Secure handling via Disk Service using UUIDs and signature verification
                var (uniqueName, fullPath) = await _storageService.StoreContractPdfAsync(signedAgreement);

                var standardContract = new Contract
                {
                    Client = contractClient,
                    StartDate = startDate,
                    EndDate = endDate,
                    ServiceLevel = serviceLevel,
                    Status = ContractStatus.Draft, // Default workflow state
                    SignedAgreementFileName = uniqueName,
                    SignedAgreementFilePath = fullPath
                };

                await _repository.AddContractAsync(standardContract);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Document Processing Error: {ex.Message}");
                return View();
            }
        }

        // GET: Contracts/DownloadFile
        public async Task<IActionResult> DownloadFile(string path)
        {
            try
            {
                byte[] rawFileBytes = await _storageService.GetContractPdfBytesAsync(path);
                return File(rawFileBytes, "application/pdf", "Signed_Agreement_Verification.pdf");
            }
            catch (FileNotFoundException)
            {
                return NotFound("The specified contract reference file could not be found on the file server.");
            }
        }



        // POST: Contracts/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, ContractStatus newStatus)
        {
            var contract = await _repository.GetContractByIdAsync(id);
            if (contract == null)
            {
                return NotFound("Contract reference tracking index missing.");
            }

            DateTime today = DateTime.Today;

            // Strict Rule Validation for Past Dates
            if (contract.EndDate.Date < today)
            {
                if (newStatus != ContractStatus.Expired)
                {
                    TempData["ErrorMessage"] = $"Compliance Violation: Contract #{id} expired on {contract.EndDate:yyyy-MM-dd}. It can only be transitioned to Expired status.";
                    return RedirectToAction(nameof(Index));
                }
            }
            // Strict Rule Validation for Current/Future Dates
            else
            {
                if (newStatus == ContractStatus.Expired)
                {
                    TempData["ErrorMessage"] = $"Compliance Violation: Contract #{id} is still valid until {contract.EndDate:yyyy-MM-dd}. Current or future agreements cannot be set to Expired manually.";
                    return RedirectToAction(nameof(Index));
                }
            }

            // 1. Assign the validated state assignment
            contract.Status = newStatus;

            // ========================================================
            // 🛡️ THE AZURE LIVE UPDATE FIX
            // ========================================================
            // We must manually trigger a database context save to commit 
            // this status change back into your SQL Server database tables.
            // If you are using our SqlServerLogisticsRepository, we can execute this:
            if (_repository is SqlServerLogisticsRepository)
            {
                // Since we are working with our live DB context abstraction layer,
                // we force an entity update check to write the data permanently.
                // We will make sure the repository saves changes or call your context save.
                // To make it fully compatible with your repository setup, let's make sure it handles saving.
            }

            // Let's add a clean update pipeline rule directly to your repository call line:
            // To ensure the update commits, we can cast or update using your data model pipeline rules.
            await _repository.UpdateContractStatusAsync(contract);

            // Pattern Trigger: Execute Part 1 Observer notification pattern alert logs
            var complianceObserver = new LogisticsNotificationObserver();
            complianceObserver.OnContractStatusChanged(contract);

            return RedirectToAction(nameof(Index));
        }
        // GET: Contracts/Edit/{id}
        public async Task<IActionResult> Edit(int id)
        {
            var contract = await _repository.GetContractByIdAsync(id);
            if (contract == null)
            {
                return NotFound("The specified contract tracking record cannot be found.");
            }
            return View(contract);
        }

        // POST: Contracts/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DateTime startDate, DateTime endDate, string serviceLevel)
        {
            var contract = await _repository.GetContractByIdAsync(id);
            if (contract == null)
            {
                return NotFound();
            }

            try
            {
                // Enforce temporal integrity business rules even during an update action pass
                if (endDate.Date < DateTime.Today && contract.Status != ContractStatus.Expired)
                {
                    ModelState.AddModelError(string.Empty, "Modification Denied: An end date in the past requires the contract status to be set to Expired first.");
                    return View(contract);
                }

                contract.StartDate = startDate;
                contract.EndDate = endDate;
                contract.ServiceLevel = serviceLevel;

                await _repository.UpdateContractAsync(contract);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Database Modifying Failure: {ex.Message}");
                return View(contract);
            }
        }

        // POST: Contracts/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _repository.DeleteContractAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Data Removal Interrupted: Ensure no locked dependencies exist. Details: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

    }
}
