using GlobalLogisticsManagementSystem.Models;
using System.Linq.Expressions;

namespace GlobalLogisticsManagementSystem.Validation
{
    public interface ILogisticsRepository
    {
        Task<Contract?> GetContractByIdAsync(int id);
        Task<IEnumerable<Contract>> FindContractsAsync(Expression<Func<Contract, bool>> predicate);
        Task AddServiceRequestAsync(ServiceRequest request);
        Task AddContractAsync(Contract contract);
        Task UpdateContractStatusAsync(Contract contract);
        Task UpdateContractAsync(Contract contract);
        Task DeleteContractAsync(int id);
    }

    public class InMemoryMockLogisticsRepository : ILogisticsRepository
    {
        private readonly List<Contract> _contracts = new();
        private readonly List<ServiceRequest> _requests = new();

        //I started with a mock respository to allow for quick testing and development of the UI components without needing a full database setup. This also allows us to easily seed some initial data for demonstration purposes. The in-memory lists will hold our contracts and service requests, and we can perform basic CRUD operations on them as needed.
        public InMemoryMockLogisticsRepository()
        {
            // Build the default Active Contract
            var activeContract = new Contract
            {
                ContractId = 1,
                StartDate = new DateTime(2026, 01, 01),
                EndDate = new DateTime(2026, 12, 31),
                ServiceLevel = "Gold Tier - Premium Support",
                Status = ContractStatus.Active,
                SignedAgreementFileName = "active_agreement.pdf",
                SignedAgreementFilePath = "App_Data/SecureAgreements/sample.pdf",
                Client = new Client { Name = "Alpha Shipping Ltd", ContactDetails = "ops@alpha.com", Region = "EMEA" }
            };

            // Automatically seed a default Service Request inside this active contract context
            // This allows you to visually check description text and converted ZAR logic on application startup
            activeContract.ServiceRequests.Add(new ServiceRequest
            {
                ServiceRequestId = 101,
                ContractId = 1,
                Description = "Cross-border container transshipment handling fees for 40x high-cube freight units via Cape Town port.",
                CostInUsd = 4500.00m,
                CostInZar = 83250.00m, // Evaluated automatically using the system conversion rate matrix rules
                Status = "In Transit"
            });

            _contracts.Add(activeContract);

            // Seed 2: DRAFT CONTRACT
            _contracts.Add(new Contract
            {
                ContractId = 2,
                StartDate = new DateTime(2026, 02, 15),
                EndDate = new DateTime(2027, 02, 14),
                ServiceLevel = "Silver Tier - Standard Support",
                Status = ContractStatus.Draft,
                SignedAgreementFileName = "draft_agreement.pdf",
                SignedAgreementFilePath = "App_Data/SecureAgreements/sample.pdf",
                Client = new Client { Name = "Beta Freight Corp", ContactDetails = "info@betafreight.com", Region = "AMER" }
            });

            // Seed 3: ON-HOLD CONTRACT (Displays using the new custom purple color)
            _contracts.Add(new Contract
            {
                ContractId = 3,
                StartDate = new DateTime(2025, 06, 01),
                EndDate = new DateTime(2026, 06, 01),
                ServiceLevel = "Bronze Tier - Economy Support",
                Status = ContractStatus.OnHold,
                SignedAgreementFileName = "onhold_agreement.pdf",
                SignedAgreementFilePath = "App_Data/SecureAgreements/sample.pdf",
                Client = new Client { Name = "Delta Logistics Global", ContactDetails = "compliance@deltalog.com", Region = "APAC" }
            });

            // Seed 4: EXPIRED CONTRACT
            _contracts.Add(new Contract
            {
                ContractId = 4,
                StartDate = new DateTime(2024, 01, 01),
                EndDate = new DateTime(2024, 12, 31),
                ServiceLevel = "Gold Tier - Legacy Plan",
                Status = ContractStatus.Expired,
                SignedAgreementFileName = "expired_agreement.pdf",
                SignedAgreementFilePath = "App_Data/SecureAgreements/sample.pdf",
                Client = new Client { Name = "Zeta Maritime Partners", ContactDetails = "legal@zetamaritime.com", Region = "Global" }
            });
        }

        public async Task<Contract?> GetContractByIdAsync(int id)
        {
            await Task.CompletedTask;
            return _contracts.FirstOrDefault(c => c.ContractId == id);
        }

        public async Task<IEnumerable<Contract>> FindContractsAsync(Expression<Func<Contract, bool>> predicate)
        {
            await Task.CompletedTask;
            return _contracts.AsQueryable().Where(predicate).ToList();
        }

        public async Task AddServiceRequestAsync(ServiceRequest request)
        {
            await Task.CompletedTask;

            // 1. Assign a unique operational primary key identification token
            request.ServiceRequestId = _requests.Count + 101;
            _requests.Add(request);

            // 2. Locate the parent contract structure inside our in-memory data tables
            var targetParentContract = _contracts.FirstOrDefault(c => c.ContractId == request.ContractId);

            if (targetParentContract != null)
            {
                // Ensure the navigation list collection initialization is verified
                if (targetParentContract.ServiceRequests == null)
                {
                    targetParentContract.ServiceRequests = new List<ServiceRequest>();
                }

                // 3. Link the new service request directly into the parent contract's tracking profile
                targetParentContract.ServiceRequests.Add(request);
            }
        }

        public async Task AddContractAsync(Contract contract)
        {
            await Task.CompletedTask;
            contract.ContractId = _contracts.Count + 1;
            _contracts.Add(contract);
        }
        public async Task UpdateContractStatusAsync(Contract contract)
        {
            // In-memory update happens automatically via references, so we can just complete the task safely
            await Task.CompletedTask;
        }
        public async Task UpdateContractAsync(Contract contract)
        {
            var existing = _contracts.FirstOrDefault(c => c.ContractId == contract.ContractId);
            if (existing != null)
            {
                existing.ServiceLevel = contract.ServiceLevel;
                existing.StartDate = contract.StartDate;
                existing.EndDate = contract.EndDate;
            }
            await Task.CompletedTask;
        }

        public async Task DeleteContractAsync(int id)
        {
            var contract = _contracts.FirstOrDefault(c => c.ContractId == id);
            if (contract != null)
            {
                _contracts.Remove(contract);
            }
            await Task.CompletedTask;
        }
    }
}
