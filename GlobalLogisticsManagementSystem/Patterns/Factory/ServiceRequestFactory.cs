using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Patterns.Strategy;

namespace GlobalLogisticsManagementSystem.Patterns.Factory
{
    public abstract class ServiceRequestFactory
    {
        public abstract ServiceRequest CreateServiceRequest(int contractId, string description, decimal costInUsd, decimal liveRate, ICurrencyConverter converter);
    }

    public class LogisticsServiceRequestFactory : ServiceRequestFactory
    {
        public override ServiceRequest CreateServiceRequest(int contractId, string description, decimal costInUsd, decimal liveRate, ICurrencyConverter converter)
        {
            decimal convertedZar = converter.ConvertUsdToZar(costInUsd, liveRate);

            return new ServiceRequest
            {
                ContractId = contractId,
                Description = description,
                CostInUsd = costInUsd,
                CostInZar = convertedZar,
                Status = "Pending"
            };
        }
    }
}
