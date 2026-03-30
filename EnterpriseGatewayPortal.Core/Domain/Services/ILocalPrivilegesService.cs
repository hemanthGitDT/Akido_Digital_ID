using EnterpriseGatewayPortal.Core.Domain.Services.Communication;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface ILocalPrivilegesService
    {
        Task<ServiceResult> GetAllPrivilegesListAsync();
    }
}
