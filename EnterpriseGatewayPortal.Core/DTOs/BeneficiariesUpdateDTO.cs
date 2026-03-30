namespace EnterpriseGatewayPortal.Core.DTOs
{
    public class BeneficiariesUpdateDTO
    {
        public int id { get; set; }
        public string sponsorDigitalId { get; set; }
        public string sponsorName { get; set; }
        public string sponsorType { get; set; }
        public string? sponsorExternalId { get; set; }
        public string? beneficiaryDigitalId { get; set; }
        public string beneficiaryType { get; set; }
        public string beneficiaryName { get; set; }
        public string beneficiaryNin { get; set; }
        public string beneficiaryPassport { get; set; }
        public string beneficiaryMobileNumber { get; set; }
        public string beneficiaryOfficeEmail { get; set; }
        public string beneficiaryUgpassEmail { get; set; }
        public string signaturePhoto { get; set; }
        public string designation { get; set; }
        public List<BeneficiaryUpdateValidityDTO> BeneficiaryValidities { get; set; }
    }

    public class BeneficiaryUpdateValidityDTO
    {
        public int? beneficiaryId { get; set; }
        public int privilegeServiceId { get; set; }
        public bool validityApplicable { get; set; }
        public DateTime? validFrom { get; set; }
        public DateTime? validUpTo { get; set; }
        public string privilageStatus { get; set; }
    }
}
