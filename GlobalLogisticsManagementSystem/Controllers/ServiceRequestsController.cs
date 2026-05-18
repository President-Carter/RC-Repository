using GlobalLogisticsManagementSystem.Patterns.Factory;
using GlobalLogisticsManagementSystem.Patterns.Strategy;
using GlobalLogisticsManagementSystem.Services;
using GlobalLogisticsManagementSystem.Validation;
using Microsoft.AspNetCore.Mvc;

namespace GlobalLogisticsManagementSystem.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ILogisticsRepository _repository;
        private readonly ICurrencyService _currencyService;
        private readonly IWorkflowValidator _workflowValidator;

        public ServiceRequestsController(ILogisticsRepository repository, ICurrencyService currencyService, IWorkflowValidator workflowValidator)
        {
            _repository = repository;
            _currencyService = currencyService;
            _workflowValidator = workflowValidator;
        }

        // GET: ServiceRequests/Create
        public async Task<IActionResult> Create(int contractId)
        {
            var verifiedContract = await _repository.GetContractByIdAsync(contractId);

            // Workflow rule confirmation before rendering input markup views
            if (!_workflowValidator.CanCreateServiceRequest(verifiedContract, out string denialReason))
            {
                TempData["ErrorMessage"] = denialReason;
                return RedirectToAction("Index", "Contracts");
            }

            // Asynchronous fetch of external exchange data feeds
            decimal liveExchangeRate = await _currencyService.GetLiveUsdToZarExchangeRateAsync();
            ViewBag.LiveRate = liveExchangeRate;
            ViewBag.ContractId = contractId;

            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int contractId, string description, decimal costInUsd, decimal liveRate)
        {
            var verifiedContract = await _repository.GetContractByIdAsync(contractId);

            // Double check validation server-side before processing transaction commitments
            if (!_workflowValidator.CanCreateServiceRequest(verifiedContract, out string denialReason))
            {
                ModelState.AddModelError(string.Empty, denialReason);
                ViewBag.LiveRate = liveRate;
                ViewBag.ContractId = contractId;
                return View();
            }

            // Patterns Integration: Strategy combined into structural creation factory pipelines
            var conversionStrategy = new StandardCurrencyConverter();
            var logisticsFactory = new LogisticsServiceRequestFactory();

            var newRequest = logisticsFactory.CreateServiceRequest(contractId, description, costInUsd, liveRate, conversionStrategy);

            await _repository.AddServiceRequestAsync(newRequest);
            return RedirectToAction("Index", "Contracts");
        }
    }
}
