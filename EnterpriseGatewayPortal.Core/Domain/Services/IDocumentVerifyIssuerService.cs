using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using EnterpriseGatewayPortal.Core.DTOs;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IDocumentVerifyIssuerService
    {
        Task<ServiceResult> GetAllDocumentListAsync();
        Task<ServiceResult> GetVerificationDetailListBySuidAndOrgUidAsync(string orgId, string suid);

        Task<ServiceResult> GetVerificationDetailByIdAsync(int id);
        Task<ServiceResult> GetAllIssuerOrgNamesListAsync();
        Task<ServiceResult> GetDocTypeListByIdAsync(string id);
        Task<ServiceResult> GetVerificationMethodListByDocTypeAsync(string docType, string id);
        Task<DownloadVerifyDocumentDTO> GetDownloadReportByFileId(string fileId);
    }
}
