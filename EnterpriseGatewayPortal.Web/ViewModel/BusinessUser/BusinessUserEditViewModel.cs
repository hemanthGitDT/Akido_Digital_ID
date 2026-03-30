using System.ComponentModel.DataAnnotations;

namespace EnterpriseGatewayPortal.Web.ViewModel.BusinessUser
{
    public class BusinessUserEditViewModel
    {
        
        public required int orgContactsEmailId { get; set; }

        [Display(Name = "Employee Email")]
        [Required(ErrorMessage = "Employee Email is Required")]
        public string EmployeeEmail { get; set; }

        [Display(Name = "Designation")]
        public string? Designation { get; set; }

        [Display(Name = "Signature Photo(Accepted max 20kb)")]
        public string? SignaturePhoto { get; set; }

        [Display(Name = "Initial Image(Accepted max 20kb)")]
        public string? InitialImage { get; set; }

        [Display(Name = "UAEID Email")]
        [Required(ErrorMessage = "UAEID Email is Required")]
        public string? UgpassEmail { get; set; }

        [Display(Name = "Passport Number")]
        public string? PassportNumber { get; set; }

        [Display(Name = "National Id Number")]
        public string? NationalIdNumber { get; set; }

        [Display(Name = "Mobile Number")]
        [DataType(DataType.PhoneNumber, ErrorMessage = "Mobile number length should be 10 digit required")]

        public string? MobileNumber { get; set; }

        public string? SubscriberUid { get; set; }

        public string Status { get; set; }

        public string? ExistingSignaturePhoto { get; set; }

        public string? ExistingInitialImage { get; set; }
    }
}
