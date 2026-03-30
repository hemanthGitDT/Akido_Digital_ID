using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using EnterpriseGatewayPortal.Core.DTOs;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IUsageReportsService
    {
        Task<IEnumerable<OrganizationUsageReportDTO>> GetOrganizationUsageReports(string organizationUid, string year);

        Task<string> DownloadUsageReport(int reportId);
        Task<ServiceResult> DownloadCurrentMonthUsageReport(string organizationUid);
    }
}
