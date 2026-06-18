using GlobalLogisticsManagementSystem.Models;
using System.Linq.Expressions;

namespace GlobalLogisticsManagementSystem.Validation
{
    public interface ILogisticsRepository
    {
        // Client operations
        Task<IEnumerable<Client>> GetAllClientsAsync();
        Task<Client?> GetClientByIdAsync(int id);

        // Contract operations
        Task<IEnumerable<Contract>> FindContractsAsync(Expression<Func<Contract, bool>> predicate);
        Task<Contract?> GetContractByIdAsync(int id);
        Task AddContractAsync(Contract contract);
        Task UpdateContractAsync(Contract contract);

        // Adjusted parameter to match how your controller calls it on line 144
        Task UpdateContractStatusAsync(Contract contract);

        Task DeleteContractAsync(int id);

        // Service Request operations
        Task<ServiceRequest?> GetServiceRequestByIdAsync(int id);
        Task AddServiceRequestAsync(ServiceRequest request);
    }
}
