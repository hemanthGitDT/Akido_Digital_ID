using Newtonsoft.Json;

namespace EnterpriseGatewayPortal.Core.DTOs
{
    public class KYCValidationResponseDTO
    {
        public string identifier { get; set; }
        public string identifierName { get; set; }
        public string name { get; set; }
        public string orgName { get; set; }
        public string applicationName { get; set; }
        public string date { get; set; }
        public string time { get; set; }
        public string status { get; set; }
        public string kycMethod { get; set; }
        public string signedResponse { get; set; }
        public string nationality { get; set; }
        public string photo { get; set; }
        public string expiryDate { get; set; }
        public string deviceId { get; set; }
        public string datetime;
        public string validationDateTime { get; set; }
        public string issueDate { get; set; }
        public string documentStatus { get; set; }
        public CallStackRequestDTO request { get; set; }

    }

    public class CallStackRequestDTO
    {
        public string? idNumber { get; set; }
        public string? dateOfBirth { get; set; }
        public string? expiryDate { get; set; }
        public string? name { get; set; }
        public string? cardNumber { get; set; }
        public string? faceImage { get; set; }
        public string? capturedFingerImage { get; set; }
        public string? passportImage { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
        public int? fingerIndex { get; set; }
        public string? customerPhoneNumber { get; set; }
        public string? customerEmail { get; set; }
        public string? remoteVerificationdata { get; set; }
        public bool? manualEntry { get; set; }
        public bool? authentication { get; set; }
        public string? documentType { get; set; }
        public string? documentNumber { get; set; }
        public string? documentNationality { get; set; }
    }


    public class IdCardData
    {
        public IdNumber idNumber { get; set; }
        public NonModifiableData nonModifiableData { get; set; }
        public ModifiableData modifiableData { get; set; }
        public HomeAddress homeAddress { get; set; }
        public WorkAddress workAddress { get; set; }
        public Photography photography { get; set; }
        public HolderSignatureImage holderSignatureImage { get; set; }
    }

    public class IdNumber
    {
        public string idNumber { get; set; }
        public string cardNumber { get; set; }
    }

    public class NonModifiableData
    {
        public string idType { get; set; }
        public string issueDate { get; set; }
        public string expiryDate { get; set; }
        public string titleArabic { get; set; }
        public string fullNameArabic { get; set; }
        public string titleEnglish { get; set; }
        public string fullNameEnglish { get; set; }
        public string gender { get; set; }
        public string nationalityArabic { get; set; }
        public string nationalityEnglish { get; set; }
        public string nationalityCode { get; set; }
        public string dateOfBirth { get; set; }
        public string placeOfBirthArabic { get; set; }
        public string placeOfBirthEnglish { get; set; }
        public string dataSignature { get; set; }
    }

    public class ModifiableData
    {
        public string occupationCode { get; set; }
        public string occupationArabic { get; set; }
        public string occupationEnglish { get; set; }
        public string familyId { get; set; }
        public string occupationTypeArabic { get; set; }
        public string occupationTypeEnglish { get; set; }
        public string occupationFieldCode { get; set; }
        public string companyNameArabic { get; set; }
        public string companyNameEnglish { get; set; }
        public string maritalStatusCode { get; set; }
        public string husbandIdNumber { get; set; }
        public string sponsorTypeCode { get; set; }
        public string sponsorUnifiedNumber { get; set; }
        public string sponsorName { get; set; }
        public string residencyTypeCode { get; set; }
        public string residencyNumber { get; set; }
        public string residencyExpiryDate { get; set; }
        public string passportNumber { get; set; }
        public string passportTypeCode { get; set; }
        public string passportCountryCode { get; set; }
        public string passportCountryArabic { get; set; }
        public string passportCountryEnglish { get; set; }
        public string passportIssueDate { get; set; }
        public string passportExpiryDate { get; set; }
        public string qualificationLevelCode { get; set; }
        public string qualificationLevelArabic { get; set; }
        public string qualificationLevelEnglish { get; set; }
        public string degreeDescriptionArabic { get; set; }
        public string degreeDescriptionEnglish { get; set; }
        public string fieldOfStudyCode { get; set; }
        public string fieldOfStudyArabic { get; set; }
        public string fieldOfStudyEnglish { get; set; }
        public string placeOfStudyArabic { get; set; }
        public string placeOfStudyEnglish { get; set; }
        public string dateOfGraduation { get; set; }
        public string motherFullNameArabic { get; set; }
        public string motherFullNameEnglish { get; set; }
        public string dataSignature { get; set; }
    }

    public class HomeAddress
    {
        public string addressTypeCode { get; set; }
        public string locationCode { get; set; }
        public string emiratesCode { get; set; }
        public string emiratesDescArabic { get; set; }
        public string emiratesDescEnglish { get; set; }
        public string cityCode { get; set; }
        public string cityDescArabic { get; set; }
        public string cityDescEnglish { get; set; }
        public string streetArabic { get; set; }
        public string streetEnglish { get; set; }
        public string pobox { get; set; }
        public string areaCode { get; set; }
        public string areaDescArabic { get; set; }
        public string areaDescEnglish { get; set; }
        public string buildingNameArabic { get; set; }
        public string buildingNameEnglish { get; set; }
        public string flatNo { get; set; }
        public string residentPhoneNumber { get; set; }
        public string mobilePhoneNumber { get; set; }
        public string email { get; set; }
        public string dataSignature { get; set; }
    }

    public class WorkAddress
    {
        public string addressTypeCode { get; set; }
        public string locationCode { get; set; }
        public string companyNameArabic { get; set; }
        public string companyNameEnglish { get; set; }
        public string emiratesCode { get; set; }
        public string emiratesDescArabic { get; set; }
        public string emiratesDescEnglish { get; set; }
        public string cityCode { get; set; }
        public string cityDescArabic { get; set; }
        public string cityDescEnglish { get; set; }
        public string pobox { get; set; }
        public string streetArabic { get; set; }
        public string streetEnglish { get; set; }
        public string areaCode { get; set; }
        public string areaDescArabic { get; set; }
        public string areaDescEnglish { get; set; }
        public string buildingNameArabic { get; set; }
        public string buildingNameEnglish { get; set; }
        public string landPhoneNumber { get; set; }
        public string mobilePhoneNumber { get; set; }
        public string email { get; set; }
        public string dataSignature { get; set; }
    }

    public class Photography
    {
        public string cardHolderPhoto { get; set; }
        public string dataSignature { get; set; }
    }

    public class HolderSignatureImage
    {
        public string holderSignatureImage { get; set; }
        public string dataSignature { get; set; }
    }

    public class OrgKycSummaryDTO
    {
        public string orgName { get; set; }
        public string spocEmail { get; set; }
        public string orgLogo { get; set; }
        public string orgId { get; set; }
        public List<string> KycMethods { get; set; }
        public List<string> KycDevices { get; set; }
        public string spocName { get; set; }
        public string spocMobileNumber { get; set; }
        public Dictionary<string, MonthlyStat> monthlyStats { get; set; }
        public int totalKycCountSuccessful { get; set; }

        public int totalKycCountFailed { get; set; }

        public int totalKycDone { get; set; }

        public int totalKycCountSuccessfulCurrentMonth { get; set; }

        public int totalKycCountFailedCurrentMonth { get; set; }

        public int totalKycDoneCurrentMonth { get; set; }

        public int totalKycCountSuccessfulCurrentYear { get; set; }

        public int totalKycCountFailedCurrentYear { get; set; }

        public string lastKycSuccessfulTimestamp { get; set; }
    }

    public class MonthlyStat
    {
        public int successCount { get; set; }
        public int failedCount { get; set; }
    }

    public class CodeDescription
    {
        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("descriptionAr", NullValueHandling = NullValueHandling.Ignore)]
        public string? DescriptionAr { get; set; }

        [JsonProperty("descriptionEn", NullValueHandling = NullValueHandling.Ignore)]
        public string? DescriptionEn { get; set; }

        [JsonProperty("abbreviation", NullValueHandling = NullValueHandling.Ignore)]
        public string? Abbreviation { get; set; }
    }

}
