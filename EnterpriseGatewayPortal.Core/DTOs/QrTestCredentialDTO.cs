namespace EnterpriseGatewayPortal.Core.DTOs
{
    public class QrTestCredentialDTO
    {

        public string? CredentialId { get; set; }
        public Data Data { get; set; }

    }
    public class Data
    {
        public List<object> publicData { get; set; }
        public List<object> privateData { get; set; }
    }

}
