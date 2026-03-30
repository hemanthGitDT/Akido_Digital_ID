using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Services.Communication;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IConfigurationService
    {
        Task<ServiceResult> AddConfigurationAsync(Configuration model);
        Task<ServiceResult> GetAllConfiguration();
    }
}
