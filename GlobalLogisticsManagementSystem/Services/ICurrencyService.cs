namespace GlobalLogisticsManagementSystem.Services
{
    public interface ICurrencyService
    {
        /// Asynchronously contacts external banking networks to resolve standard USD-to-ZAR exchange margins.
        Task<decimal> GetLiveUsdToZarExchangeRateAsync();
    }
}
