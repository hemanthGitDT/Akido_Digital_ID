using EnterpriseGatewayPortal.Core.Domain.Models;

namespace EnterpriseGatewayPortal.Core.Domain.Repositories
{
    public interface IConfigurationRepository : IGenericRepository<Configuration>
    {
        Task<List<Configuration>> GetAll();
        Task AddConfigurationAsync(Configuration model);
    }
}
