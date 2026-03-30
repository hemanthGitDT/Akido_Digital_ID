using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Web.Models;
using EnterpriseGatewayPortal.Web.Models.SecurityQuestions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace EnterpriseGatewayPortal.Web.Controllers
{
    [Authorize]
    public class UserDashboardController : BaseController
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserDashboardController> _logger;
        private readonly IUserPasswordService _userPasswordService;
        public UserDashboardController(IAdminLogService adminLogService,
            ILogger<UserDashboardController> logger,
            IUserService userService,
            IUserPasswordService userPasswordService) : base(adminLogService)
        {
            _logger = logger;
            _userService = userService;
            _userPasswordService = userPasswordService;
        }
        public async Task<IActionResult> Profile()
        {
            var id = int.Parse(HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.UserData).Value);
            var userInDb = await _userService.GetUserAsync(id);
            if (userInDb == null)
            {
                return NotFound();
            }

            var roleLookups = await _userService.GetRoleLookupsAsync();
            if (roleLookups == null)
            {
                return NotFound();
            }

            var email = userInDb.Email;

            var model = new ProfileViewModel
            {
                Id = userInDb.Id,

                FullName = userInDb.Name,
                MailId = email,
                gender = (userInDb.Gender ? 1 : 0),
                MobileNo = userInDb.MobileNumber.Replace("+91", ""),
                Role = roleLookups.FirstOrDefault(x => x.Id == userInDb.RoleId!.Value)?.Name,
                Status = userInDb.Status
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View("Profile", viewModel);
            }
            var email = viewModel.MailId;

            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){1,7})+)$",
                RegexOptions.None,
                TimeSpan.FromMilliseconds(500)
            );
            Match match = regex.Match(email);
            if (!match.Success)
            {
                ModelState.AddModelError("MailId", "Invalid MailId");
                return View("Profile", viewModel);
            }

            viewModel.MailId = email;


            if (viewModel.MobileNo.StartsWith("+91"))
            {
                ModelState.AddModelError("MobileNo", "Write only mobile number without country code");
                return View("Edit", viewModel);
            }

            var userInDb = await _userService.GetUserAsync(viewModel.Id);
            if (userInDb == null)
            {
                return NotFound();
            }

            userInDb.Id = viewModel.Id;
            userInDb.Name = viewModel.FullName;
            userInDb.Email = viewModel.MailId;
            userInDb.Gender = (viewModel.gender == 1) ? true : false;
            userInDb.MobileNumber = "+91" + viewModel.MobileNo;

            userInDb.ModifiedBy = UUID;


            var response = await _userService.UpdateUser(userInDb);
            if (response == null || !response.Success)
            {

                AlertViewModel alert = new AlertViewModel { Message = (response == null ? "Internal error please contact to admin" : response.Message) };
                TempData["Alert"] = JsonConvert.SerializeObject(alert);
                return View("Profile", viewModel);
            }
            else
            {
                AlertViewModel alert = new AlertViewModel { IsSuccess = true, Message = "Profile Updated Successfully" };
                TempData["Alert"] = JsonConvert.SerializeObject(alert);

                return RedirectToAction("Profile");
            }
        }

        [HttpGet]
        public IActionResult ChangePassword(int id, bool isFirstLogin = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var model = new ChangePasswordViewModel()
            {
                Id = id,
                isFirstLogin = isFirstLogin
            };

            if (isFirstLogin)
            {
                return View("FirstChangePassword", model);
            }
            else
            {
                return View(model);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return ReturnPasswordView(viewModel);

            try
            {
                var response = await _userPasswordService.ChangePassword(
                    viewModel.Id,
                    viewModel.OldPassword,
                    viewModel.NewPassword);

                if (response == null || !response.Success)
                {
                    SetAlert(false, response?.Message ?? "Internal error please contact admin");
                    return ReturnPasswordView(viewModel);
                }

                SetAlert(true, "Change User Password success");
                return RedirectAfterSuccess(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ChangePassword POST Exception");
                ViewBag.error = "Internal Error";
                ViewBag.error_description = "Something went wrong, Please try again later";
                return View("Errorp");
            }
        }
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AccountActivateSuccess()
        {
            if (TempData.ContainsKey("isForgotPassword"))
            {
                ViewBag.isForgotPassword = TempData["isForgotPassword"].ToString();
            }
            if (TempData.ContainsKey("Alert"))
            {
                var alert = TempData["Alert"].ToString();

            }
            return View("AccountActivateSuccess");
        }

        private IActionResult ReturnPasswordView(ChangePasswordViewModel viewModel)
        {
            return viewModel.isFirstLogin
                ? View("FirstChangePassword", viewModel)
                : View("ChangePassword", viewModel);
        }

        private IActionResult RedirectAfterSuccess(ChangePasswordViewModel viewModel)
        {
            return viewModel.isFirstLogin
                ? RedirectToAction("AccountActivateSuccess")
                : RedirectToAction("Profile");
        }

        private void SetAlert(bool isSuccess, string message)
        {
            var alert = new AlertViewModel
            {
                IsSuccess = isSuccess,
                Message = message
            };

            TempData["Alert"] = JsonConvert.SerializeObject(alert);
        }
    }
}
