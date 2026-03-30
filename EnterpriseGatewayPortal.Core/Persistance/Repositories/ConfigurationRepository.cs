using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Persistance.Repositories
{
    public class ConfigurationRepository : GenericRepository<Configuration, EnterprisegatewayportalDbContext>, IConfigurationRepository
    {
        public ConfigurationRepository(ILogger logger, EnterprisegatewayportalDbContext context) : base(context, logger)
        {
        }

        public async Task<List<Configuration>> GetAll()
        {
            try
            {
                var list = await Context.Configurations.AsNoTracking().ToListAsync();
                return list;
            }
            catch (Exception error)
            {
                string errorMessage = $"ListOAuth2ClientAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task AddConfigurationAsync(Configuration model)
        {
            try
            {
                await AddAsync(model);
            }
            catch (Exception error)
            {
                string errorMessage = $"AddUserAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }
    }
}
