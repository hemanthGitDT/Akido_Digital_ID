using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using EnterpriseGatewayPortal.Core.DTOs;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IBeneficiariesService
    {
        Task<ServiceResult> GetAllBeneficiariesServicesAsync();
        Task<ServiceResult> GetBeneficiariesDetailsIdAsync(int Id);
        Task<ServiceResult> GetAllBeneficiariesListByOrgIdAsync(string orgId);

        Task<ServiceResult> SaveBeneficiaryDetails(BeneficiariesSendDTO beneficiariesSendDTO);
        Task<ServiceResult> UpdateBeneficiaryDetails(BeneficiariesUpdateDTO beneficiariesUpdateDTO);
        Task<ServiceResult> AddMultipleBeneficiariesAsync(IList<BeneficiariesSendDTO> beneficiaries);
    }
}
