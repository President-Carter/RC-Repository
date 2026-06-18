namespace GlobalLogisticsManagementSystem.Patterns.Strategy
{
    public interface ICurrencyConverter
    {
        decimal ConvertUsdToZar(decimal amountInUsd, decimal liveExchangeRate);
    }

    public class StandardCurrencyConverter : ICurrencyConverter
    {
        public decimal ConvertUsdToZar(decimal amountInUsd, decimal liveExchangeRate)
        {
            if (amountInUsd < 0 || liveExchangeRate <= 0)
                throw new ArgumentException("Financial calculation data inputs must be positive values.");

            return Math.Round(amountInUsd * liveExchangeRate, 2, MidpointRounding.AwayFromZero);
        }
    }
}
