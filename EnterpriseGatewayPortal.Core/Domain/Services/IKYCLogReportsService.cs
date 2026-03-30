using EnterpriseGatewayPortal.Core.Domain.Services.Communication;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IKYCLogReportsService
    {
        Task<ServiceResult> ValidateSignedDataAsync(string signedData, string serviceName);
    }
}
