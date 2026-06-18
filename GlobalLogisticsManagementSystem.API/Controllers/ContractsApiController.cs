using Microsoft.AspNetCore.Mvc;
using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Validation;

namespace GlobalLogisticsManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractsApiController : ControllerBase
    {
        private readonly ILogisticsRepository _repository;

        public ContractsApiController(ILogisticsRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // GET: /api/ContractsApi
        [HttpGet]
        public async Task<IActionResult> GetContracts([FromQuery] string? status)
        {
            var contracts = await _repository.FindContractsAsync(c =>
                string.IsNullOrEmpty(status) || c.Status.ToString() == status);
            return Ok(contracts);
        }

        // GET: /api/ContractsApi/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetContractById(int id)
        {
            var contract = await _repository.GetContractByIdAsync(id);
            if (contract == null) return NotFound(new { Message = $"Contract with ID {id} not found." });
            return Ok(contract);
        }

        // POST: /api/ContractsApi
        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] Contract contract)
        {
            ModelState.Clear();
            try
            {
                contract.ServiceRequests = new List<ServiceRequest>();

                if (contract.Client != null)
                {
                    var freshClient = new Client
                    {
                        Name = contract.Client.Name,
                        ContactDetails = contract.Client.ContactDetails,
                        Region = contract.Client.Region
                    };
                    contract.Client = freshClient;
                }
                else
                {
                    contract.ClientId = 1;
                    contract.Client = null!;
                }

                await _repository.AddContractAsync(contract);
                return CreatedAtAction(nameof(GetContractById), new { id = contract.ContractId }, contract);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // PUT: /api/ContractsApi/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateContract(int id, [FromBody] Contract contract)
        {
            ModelState.Clear();
            try
            {
                var existing = await _repository.GetContractByIdAsync(id);
                if (existing == null) return NotFound();

                existing.StartDate = contract.StartDate;
                existing.EndDate = contract.EndDate;
                existing.ServiceLevel = contract.ServiceLevel;
                existing.Status = contract.Status;

                if (!string.IsNullOrEmpty(contract.SignedAgreementFileName))
                {
                    existing.SignedAgreementFileName = contract.SignedAgreementFileName;
                    existing.SignedAgreementFilePath = contract.SignedAgreementFilePath;
                }

                await _repository.UpdateContractAsync(existing);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // PATCH: /api/ContractsApi/{id}/status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] System.Text.Json.JsonElement body)
        {
            var existingContract = await _repository.GetContractByIdAsync(id);
            if (existingContract == null) return NotFound();

            string? rawStatus = body.ValueKind == System.Text.Json.JsonValueKind.String ? body.GetString() : body.ToString();

            if (Enum.TryParse<ContractStatus>(rawStatus, true, out var updatedEnum))
            {
                existingContract.Status = updatedEnum;
                await _repository.UpdateContractStatusAsync(existingContract);
                return Ok(existingContract);
            }

            return BadRequest(new { Message = "Could not map status enum." });
        }

        // DELETE: /api/ContractsApi/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteContract(int id)
        {
            var contract = await _repository.GetContractByIdAsync(id);
            if (contract == null) return NotFound();

            await _repository.DeleteContractAsync(id);
            return Ok(new { Message = "Contract purged." });
        }
    }
}






