using Microsoft.AspNetCore.Mvc;
using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Validation;
using GlobalLogisticsManagementSystem.Patterns.Factory;
using GlobalLogisticsManagementSystem.Patterns.Strategy;

namespace GlobalLogisticsManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceRequestsApiController : ControllerBase
    {
        private readonly ILogisticsRepository _repository;
        private readonly IWorkflowValidator _workflowValidator;

        public ServiceRequestsApiController(ILogisticsRepository repository, IWorkflowValidator workflowValidator)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _workflowValidator = workflowValidator ?? throw new ArgumentNullException(nameof(workflowValidator));
        }

        // POST: api/ServiceRequestsApi
        [HttpPost]
        public async Task<IActionResult> ProcessServiceRequest([FromBody] ServiceRequestCreationRequest requestInfo)
        {
            var verifiedContract = await _repository.GetContractByIdAsync(requestInfo.ContractId);
            if (verifiedContract == null) return NotFound(new { Message = "Contract targets an invalid structure matrix." });

            // Run backend workflow logic validation rules
            if (!_workflowValidator.CanCreateServiceRequest(verifiedContract, out string denialReason))
            {
                return BadRequest(new { Message = denialReason });
            }

            // Execute your advanced patterns securely on the backend server engine
            var conversionStrategy = new StandardCurrencyConverter();
            var logisticsFactory = new LogisticsServiceRequestFactory();

            var newRequest = logisticsFactory.CreateServiceRequest(
                requestInfo.ContractId,
                requestInfo.Description,
                requestInfo.CostInUsd,
                requestInfo.LiveRate,
                conversionStrategy
            );

            await _repository.AddServiceRequestAsync(newRequest);
            return CreatedAtAction(nameof(ProcessServiceRequest), new { id = newRequest.ServiceRequestId }, newRequest);
        }
    }

    // Explicit Data Transfer Object for processing runtime creation collections safely
    public class ServiceRequestCreationRequest
    {
        public int ContractId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal CostInUsd { get; set; }
        public decimal LiveRate { get; set; }
    }
}

