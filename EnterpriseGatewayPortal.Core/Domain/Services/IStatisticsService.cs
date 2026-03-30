using EnterpriseGatewayPortal.Core.DTOs;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IStatisticsService
    {
        Task<GraphDTO> GetGraphCountAsync(string serviceProviderName);
        Task<IEnumerable<AdminActivity>> GetAdminLogReportAsync(int page = 1);
        Task<GraphDTO> GetOranizationGraphCountAsync();
    }
}
