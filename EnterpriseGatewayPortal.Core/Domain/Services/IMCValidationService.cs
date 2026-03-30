using EnterpriseGatewayPortal.Core.Domain.Services.Communication;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IMCValidationService
    {
        Task<bool> IsMCEnabled(int activityId);
        Task<BooleanResponse> IsCheckerApprovalRequired(
               int activityID, string operationType, string maker, string requestData);
    }
}
