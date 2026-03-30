using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Persistance.Repositories
{
    public class PrivilegesRepository : GenericRepository<Privilege, EnterprisegatewayportalDbContext>, IPrivilegesRepository
    {
        public PrivilegesRepository(ILogger logger, EnterprisegatewayportalDbContext context) : base(context, logger)
        {
        }

        public async Task<List<Privilege>> GetAllActivePrivilegesAsync()
        {
            try
            {
                return await Context.Set<Privilege>()
                    .Where(p => p.Status == "ACTIVE")
                    .ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllActivePrivilegesAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }


    }
}
