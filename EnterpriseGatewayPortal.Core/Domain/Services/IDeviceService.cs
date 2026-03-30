using EnterpriseGatewayPortal.Core.Domain.Services.Communication;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IDeviceService
    {
        Task<ServiceResult> CheckStatus(string deviceId, string clientId);
        Task<ServiceResult> CheckLicence(string clientId, string type);
        Task<ServiceResult> ActiveLicence(string clientId, string type);
        Task<ServiceResult> ReadLicence();
    }
}
