using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.Validation
{
    public interface IWorkflowValidator
    {
        bool CanCreateServiceRequest(Contract? parentContract, out string validationErrorMessage);
    }

    public class LogisticsWorkflowValidator : IWorkflowValidator
    {
        public bool CanCreateServiceRequest(Contract? parentContract, out string validationErrorMessage)
        {
            validationErrorMessage = string.Empty;

            if (parentContract == null)
            {
                validationErrorMessage = "The specified parent assignment identifier does not exist.";
                return false;
            }

            if (parentContract.Status == ContractStatus.Expired)
            {
                validationErrorMessage = "Action Denied: Service requests cannot be generated for an Expired agreement state.";
                return false;
            }

            if (parentContract.Status == ContractStatus.OnHold)
            {
                validationErrorMessage = "Action Denied: Service requests cannot be generated while an agreement is On Hold.";
                return false;
            }

            if (parentContract.Status == ContractStatus.Draft)
            {
                validationErrorMessage = "Action Denied: Service requests cannot be mapped onto a basic Draft placeholder.";
                return false;
            }

            return true;
        }
    }
}
