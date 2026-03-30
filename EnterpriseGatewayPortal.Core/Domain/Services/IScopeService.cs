using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using EnterpriseGatewayPortal.Core.DTOs;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IScopeService
    {
        Task<IEnumerable<UserClaimDTO>> GetScopeAttributeList();

        Task<ServiceResult> CreateScopeAsync(Scope scope);

        Task<Scope> GetScopeById(int id);

        Task<ServiceResult> UpdateScopeAsync(Scope scope);

        Task<ServiceResult> DeleteScopeById(int id);
    }
}
