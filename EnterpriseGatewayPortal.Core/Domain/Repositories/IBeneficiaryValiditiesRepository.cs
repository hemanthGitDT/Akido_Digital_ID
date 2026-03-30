using EnterpriseGatewayPortal.Core.Domain.Models;

namespace EnterpriseGatewayPortal.Core.Domain.Repositories
{
    public interface IBeneficiaryValiditiesRepository
    {
        Task<List<BeneficiaryValidity>> GetAllBeneficiaryValiditiesByBeneficiaryIdAsync(int beneficiaryId);
        Task<bool> RemoveBeneficiaryValiditiesByBeneficiaryId(int beneficiaryId);
        Task<List<BeneficiaryValidity>> AddBeneficiaryValiditiesOfUsersListAsync(List<BeneficiaryValidity> models);
    }
}
