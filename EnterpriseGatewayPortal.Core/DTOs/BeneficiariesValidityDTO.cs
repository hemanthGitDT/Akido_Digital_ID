namespace EnterpriseGatewayPortal.Core.DTOs
{
    public class BeneficiariesValidityDTO
    {
        public int? Id { get; set; }
        public int? BeneficiaryId { get; set; }
        public int? PrivilegeServiceId { get; set; }
        public bool ValidityApplicable { get; set; }
        public bool PrivilegeChecked { get; set; }
        public DateTime? validFrom { get; set; }
        public DateTime? validUpTo { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }

}
