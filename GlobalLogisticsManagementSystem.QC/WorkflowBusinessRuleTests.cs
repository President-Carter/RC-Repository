using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalLogisticsManagementSystem.QC
{
    public class WorkflowBusinessRuleTests
    {
        private readonly IWorkflowValidator _validator;

        public WorkflowBusinessRuleTests()
        {
            _validator = new LogisticsWorkflowValidator();
        }

        [Fact]
        public void Validate_ActiveContract_ReturnsTrue()
        {
            // Arrange
            var activeContract = new Contract { Status = ContractStatus.Active };

            // Act
            bool complianceState = _validator.CanCreateServiceRequest(activeContract, out string message);

            // Assert
            Assert.True(complianceState);
            Assert.Empty(message);
        }

        [Theory]
        [InlineData(ContractStatus.Expired)]
        [InlineData(ContractStatus.OnHold)]
        [InlineData(ContractStatus.Draft)]
        public void Validate_RestrictedContractStatuses_ReturnsFalseAndBlocksCreation(ContractStatus invalidStatus)
        {
            // Arrange
            var restrictedContract = new Contract { Status = invalidStatus };

            // Act
            bool complianceState = _validator.CanCreateServiceRequest(restrictedContract, out string message);

            // Assert
            Assert.False(complianceState);
            Assert.NotEmpty(message);
        }

        [Fact]
        public void Validate_NullContractInput_HandlesGracefully()
        {
            // Act
            bool result = _validator.CanCreateServiceRequest(null, out string message);

            // Assert
            Assert.False(result);
            Assert.Contains("identifier does not exist", message);
        }
    }
}
