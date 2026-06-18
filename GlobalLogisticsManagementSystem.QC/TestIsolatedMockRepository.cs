using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GlobalLogisticsManagementSystem.QC
{
    public class TestIsolatedMockRepository : ILogisticsRepository
    {
        // Using static storage arrays ensures the data state persists across separate API controller network lifecycle calls
        private static readonly List<Contract> _contracts = new();
        private static readonly List<Client> _clients = new();
        private static readonly List<ServiceRequest> _serviceRequests = new();

        static TestIsolatedMockRepository()
        {
            var defaultClient = new Client { ClientId = 1, Name = "Mock TechMove Client", Region = "Gauteng" };
            _clients.Add(defaultClient);

            _contracts.Add(new Contract
            {
                ContractId = 101,
                ClientId = 1,
                Client = defaultClient,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(30),
                Status = ContractStatus.Active,
                ServiceLevel = "SLA-Gold",
                SignedAgreementFileName = "sample_agreement.pdf",
                SignedAgreementFilePath = "/uploads/test_agreement.pdf"
            });
        }

        public async Task<IEnumerable<Client>> GetAllClientsAsync() => await Task.FromResult(_clients);

        public async Task<Client?> GetClientByIdAsync(int id) => await Task.FromResult(_clients.FirstOrDefault(c => c.ClientId == id));

        public async Task<IEnumerable<Contract>> FindContractsAsync(Expression<Func<Contract, bool>> predicate)
        {
            var compiled = predicate.Compile();
            return await Task.FromResult(_contracts.Where(compiled).ToList());
        }

        public async Task<Contract?> GetContractByIdAsync(int id)
            => await Task.FromResult(_contracts.FirstOrDefault(c => c.ContractId == id));

        public async Task AddContractAsync(Contract contract)
        {
            if (contract.ContractId == 0)
            {
                contract.ContractId = _contracts.Any() ? _contracts.Max(c => c.ContractId) + 1 : 101;
            }
            _contracts.Add(contract);
            await Task.CompletedTask;
        }

        public async Task UpdateContractAsync(Contract contract)
        {
            var existing = _contracts.FirstOrDefault(c => c.ContractId == contract.ContractId);
            if (existing != null)
            {
                _contracts.Remove(existing);
                _contracts.Add(contract);
            }
            await Task.CompletedTask;
        }

        public async Task UpdateContractStatusAsync(Contract contract)
        {
            // CRITICAL FIX: Locate the direct reference pointer in our in-memory list and update its lifecycle state
            var existing = _contracts.FirstOrDefault(c => c.ContractId == contract.ContractId);
            if (existing != null)
            {
                existing.Status = contract.Status;
            }
            await Task.CompletedTask;
        }

        public async Task DeleteContractAsync(int id)
        {
            var contract = _contracts.FirstOrDefault(c => c.ContractId == id);
            if (contract != null) _contracts.Remove(contract);
            await Task.CompletedTask;
        }

        public async Task<ServiceRequest?> GetServiceRequestByIdAsync(int id)
            => await Task.FromResult(_serviceRequests.FirstOrDefault(s => s.ServiceRequestId == id));

        public async Task AddServiceRequestAsync(ServiceRequest request)
        {
            if (request.ServiceRequestId == 0) request.ServiceRequestId = _serviceRequests.Count + 501;
            _serviceRequests.Add(request);
            await Task.CompletedTask;
        }
    }
}

