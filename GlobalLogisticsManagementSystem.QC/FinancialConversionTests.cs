using GlobalLogisticsManagementSystem.Patterns.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalLogisticsManagementSystem.QC
{
    public class FinancialConversionTests
    {
        private readonly ICurrencyConverter _converter;

        public FinancialConversionTests()
        {
            _converter = new StandardCurrencyConverter();
        }

        [Theory]
        [InlineData(100.00, 18.50, 1850.00)]
        [InlineData(10.50, 19.25, 202.13)] // Midpoint rounding checked here
        [InlineData(0.00, 18.00, 0.00)]
        public void ConvertUsdToZar_ShouldCalculateWithPrecision(decimal usd, decimal rate, decimal expectedZar)
        {
            // Act
            decimal physicalResult = _converter.ConvertUsdToZar(usd, rate);

            // Assert
            Assert.Equal(expectedZar, physicalResult);
        }

        [Fact]
        public void ConvertUsdToZar_NegativeInput_ThrowsArgumentException()
        {
            // Assert & Act
            Assert.Throws<ArgumentException>(() => _converter.ConvertUsdToZar(-50, 18.50m));
            Assert.Throws<ArgumentException>(() => _converter.ConvertUsdToZar(50, -1.00m));
        }
    }
}
