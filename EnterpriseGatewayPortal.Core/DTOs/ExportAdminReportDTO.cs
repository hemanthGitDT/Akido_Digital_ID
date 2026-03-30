namespace EnterpriseGatewayPortal.Core.DTOs
{
    public class ExportAdminReportDTO
    {
        public string ExportType { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string StartDate { get; set; } = default!;
        public string EndDate { get; set; } = default!;
        public string? UserName { get; set; }
        public string? ModuleName { get; set; }
        public int TotalCount { get; set; }
    }
}
