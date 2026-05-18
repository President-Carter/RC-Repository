using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Data;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace GlobalLogisticsManagementSystem.Validation
{
    public class SqlServerLogisticsRepository : ILogisticsRepository
    {
        private readonly LogisticsDbContext _context;

        public SqlServerLogisticsRepository(LogisticsDbContext context)
        {
            _context = context;
        }

        public async Task<Contract?> GetContractByIdAsync(int id)
        {
            // Includes child collections so service descriptions and conversions render on the UI
            return await _context.Contracts
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(c => c.ContractId == id);
        }

        public async Task<IEnumerable<Contract>> FindContractsAsync(Expression<Func<Contract, bool>> predicate)
        {
            return await _context.Contracts
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .Where(predicate)
                .ToListAsync();
        }

        public async Task AddContractAsync(Contract contract)
        {
            await _context.Contracts.AddAsync(contract);
            await _context.SaveChangesAsync();
        }

        public async Task AddServiceRequestAsync(ServiceRequest request)
        {
            await _context.ServiceRequests.AddAsync(request);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateContractStatusAsync(Contract contract)
        {
            // Mark the entity state as modified so EF Core knows to update it
            _context.Entry(contract).State = EntityState.Modified;

            // Commit the changes live onto your Azure SQL cloud server
            await _context.SaveChangesAsync();
        }
        public async Task UpdateContractAsync(Contract contract)
        {
            _context.Entry(contract).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteContractAsync(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract != null)
            {
                _context.Contracts.Remove(contract);
                await _context.SaveChangesAsync();
            }
        }
    }
}
