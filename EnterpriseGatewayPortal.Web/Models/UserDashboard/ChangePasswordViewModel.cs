using System.ComponentModel.DataAnnotations;

namespace EnterpriseGatewayPortal.Web.Models.SecurityQuestions
{
    public class ChangePasswordViewModel
    {
        public required int Id { get; set; }

        public required bool isFirstLogin { get; set; } = false;

        [Required]
        [Display(Name = "Old Password")]
        public string OldPassword { get; set; }

        [Required]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; }

        [Required]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
