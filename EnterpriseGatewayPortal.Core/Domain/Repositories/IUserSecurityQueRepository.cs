using EnterpriseGatewayPortal.Core.Domain.Models;

namespace EnterpriseGatewayPortal.Core.Domain.Repositories
{
    public interface IUserSecurityQueRepository : IGenericRepository<UserSecurityQue>
    {
        Task<IEnumerable<UserSecurityQue>> GetAllUserSecQueAnsAsync(int userId);
    }
}
