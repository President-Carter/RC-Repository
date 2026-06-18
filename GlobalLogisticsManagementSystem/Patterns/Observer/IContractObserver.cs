using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.Patterns.Observer
{
    public interface IContractObserver
    {
        void OnContractStatusChanged(Contract contract);
    }

    public class LogisticsNotificationObserver : IContractObserver
    {
        public void OnContractStatusChanged(Contract contract)
        {
            // Simulates proactive compliance notification updates to logging dashboards
            System.Diagnostics.Debug.WriteLine($"[ALERT] Contract #{contract.ContractId} state transitioned to: {contract.Status}");
        }
    }
}
