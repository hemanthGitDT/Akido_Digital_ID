using System.ComponentModel.DataAnnotations;

namespace EnterpriseGatewayPortal.Web.ViewModel.BusinessUser
{
    public class BusinessUserAddViewModel
    {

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
        public string? MobileNumber { get; set; }

        public string? SubscriberUid { get; set; }

    }
}
