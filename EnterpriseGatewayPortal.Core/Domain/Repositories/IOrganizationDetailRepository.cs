using EnterpriseGatewayPortal.Core.Domain.Models;

namespace EnterpriseGatewayPortal.Core.Domain.Repositories
{
    public interface IOrganizationDetailRepository : IGenericRepository<OrganizationDetail>
    {
        OrganizationDetail AddOrganizationDetail(OrganizationDetail model);
        Task<OrganizationDetail?> AddOrganizationDetailAsync(OrganizationDetail model);
        Task<IEnumerable<OrganizationDetail>> GetAllOrganizationDetailAsync();
        Task<OrganizationDetail> GetOrganizationDetailByIdAsync(int id);
        Task<OrganizationDetail> GetOrganizationDetailByUIDAsync(string uid);
        Task<bool> IsOrganizationDetailExistsWithUIDAsync(string uid);
        bool RemoveOrganizationDetail(OrganizationDetail model);
        Task<bool> RemoveOrganizationDetailById(int id);
        Task<OrganizationDetail> UpdateOrganizationDetail(OrganizationDetail model);
    }
}
