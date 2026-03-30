using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using EnterpriseGatewayPortal.Core.DTOs;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface ISubscriptionVerifyService
    {
        Task<ServiceResult> GetAllSubscriptionListByIdAsync(string orgId);
        Task<ServiceResult> GetAllSubscriptionListAsync();
        Task<ServiceResult> SaveSubscriptionDetails(SubscriptionModelDTO subscriptionModelDTO);
        Task<ServiceResult> GetSubscriptionDetailByIdAsync(int id);
        Task<ServiceResult> GetAllSubscriptionByissuerIdAsync(string orgId);
        Task<ServiceResult> UpdateSubscriptionDetails(SubscriptionUpdateDTO subscriptionUpdateDTO);
    }
}
