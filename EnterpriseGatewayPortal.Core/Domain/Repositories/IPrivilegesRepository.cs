using EnterpriseGatewayPortal.Core.Domain.Models;

namespace EnterpriseGatewayPortal.Core.Domain.Repositories
{
    public interface IPrivilegesRepository
    {
        Task<List<Privilege>> GetAllActivePrivilegesAsync();
    }
}
