using EnterpriseGatewayPortal.Core.Domain.Lookups;
using EnterpriseGatewayPortal.Core.Domain.Models;

namespace EnterpriseGatewayPortal.Core.Domain.Repositories
{
    public interface IRoleRepository : IGenericRepository<Role>
    {
        Task<IEnumerable<RoleLookupItem>> GetRoleLookupItemsAsync();

        Task<Role> GetRoleByRoleIdWithActivities(int id);
        Task<bool> IsRoleExistsByName(Role role);
    }
}
