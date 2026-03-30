namespace EnterpriseGatewayPortal.Core.DTOs
{
    public class RawCsvDataDTO
    {
        public string UgpassEmail { get; set; }
        public string NIN { get; set; }
        public string MobNo { get; set; }
        public string PassportNumber { get; set; }
        public string Designation { get; set; }
        public string SignatureImage { get; set; }
        public string Signature_Permission { get; set; }
        public string Signature_Validity_Flag { get; set; }
        public string Signature_Valid_From { get; set; }
        public string Signature_Valid_Upto { get; set; }
        public string User_Permission { get; set; }
        public string User_Validity_Flag { get; set; }
        public string User_Valid_From { get; set; }
        public string User_Valid_Upto { get; set; }
    }

    public class AddMultipleBeneficiaries
    {
        public IEnumerable<RawCsvDataDTO> ListA { get; set; } = new List<RawCsvDataDTO>();
    }
}
