using EnterpriseGatewayPortal.Core.Domain.Services.Communication;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IBalanceSheetsService
    {
        Task<ServiceResult> GetBalanceSheetDetailsAsync(string orgId);
    }
}
