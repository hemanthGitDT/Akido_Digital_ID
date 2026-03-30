using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using EnterpriseGatewayPortal.Core.DTOs;
using EnterpriseGatewayPortal.Web.Constants;
using EnterpriseGatewayPortal.Web.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PartyPollingBoothPortal.Core.DTOs;
using System.Net.NetworkInformation;
using System.Security.Claims;

namespace EnterpriseGatewayPortal.Web.Controllers
{
    [Authorize]
    public class LoginController : BaseController
    {
        private readonly IRoleManagementService _roleActivityService;
        private readonly IUserService _userService;
        private readonly ILogger<LoginController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IOrganizationDetailService _organizationDetailService;
        private readonly IOrganizationService _organizationService;
        private readonly IDeviceService _deviceService;
        private readonly ILocalClientService _localClientService;
        public LoginController(IAdminLogService adminLogService,
            IRoleManagementService roleActivityService,
            IUserService userService,
            ILogger<LoginController> logger,
            IConfiguration configuration,
            IOrganizationService organizationService,
            IOrganizationDetailService organizationDetailService,
            IDeviceService deviceService, ILocalClientService localClientService) : base(adminLogService)
        {

            _userService = userService;
            _logger = logger;
            _configuration = configuration;
            _organizationDetailService = organizationDetailService;
            _organizationService = organizationService;
            _deviceService = deviceService;
            _roleActivityService = roleActivityService;
            _localClientService = localClientService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {

            _logger.LogInformation("Login started");

            if (User.Identity.IsAuthenticated)
            {
                var isidplogin = HttpContext.User.Claims.FirstOrDefault(c => c.Type == "IDPLogin").Value;
                if (isidplogin == "false")
                {
                    var id = int.Parse(HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.UserData).Value);

                    var status = (HttpContext.User.Claims.FirstOrDefault(c => c.Type == "UserStatus").Value);

                    return RedirectToAction("Index3", "Login", new { Status = status, Id = id });
                }
                else
                {
                    return RedirectToAction("Index", "Dashboard");
                }
            }

            var licenseResult = await _deviceService.ReadLicence();

            if (licenseResult == null || !licenseResult.Success)
            {
                ViewBag.Licenceinvalid = true;

                return View();
            }

            var OrganizationDetailsindb = await _organizationDetailService.GetAllOrganizationDetailListAsync();

            if (OrganizationDetailsindb == null || !OrganizationDetailsindb.Success)
            {
                ViewBag.error = "Internal Error";

                ViewBag.error_description = "Something went wrong";

                return View("Errorp");
            }

            var OrganizationDetailsList = (IEnumerable<OrganizationDetail>)OrganizationDetailsindb.Resource;

            if (OrganizationDetailsList == null || OrganizationDetailsList.Count() == 0)
            {
                _logger.LogInformation("organization details 0");

                return RedirectToAction("Index", "OrganizationCompleteDetails");
            }
            if (Request.Cookies.ContainsKey("MyCookieName"))
            {
                var cookieValue = Request.Cookies["MyCookieName"];

                Response.Cookies.Delete("MyCookieName");

                ViewBag.SessionExpired = true;

                return View();
            }
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index1(LoginModel loginModel)
        {
            if (!ModelState.IsValid)
                return View("Index", loginModel);

            var user = await _userService.GetUserByEmail(loginModel.Email);
            if (user == null)
                return NotFound();

            var licenceResult = await _deviceService.ReadLicence();
            if (licenceResult?.Success != true)
                return null;

            var licenceDetails = (LicenceDTO)licenceResult.Resource;

            var client = await _localClientService.GetClientByClientIdAsync(licenceDetails.clientId);
            if (client == null)
                return null;

            var roleName = GetRoleName(user.RoleId);

            var roleInDb = await _roleActivityService.GetRoleAsync((int)user.RoleId!);
            if (roleInDb == null)
            {
                _logger.LogError("Login Callback : get user role details failed");
                return NotFound();
            }

            _logger.LogInformation("Login Callback : get user role details successfully");

            var organizationDetails = await _organizationDetailService
                .GetOrganizationDetailByUIdAsync(client.OrganizationUid);

            var org = (OrganizationDetail)organizationDetails.Resource;

            var rolesList = await GetAccessibleModuleList(roleInDb.RoleActivities);

            var privilegeResponse = await _organizationService.GetPrevilagesAsync(org.OrganizationUid);
            if (privilegeResponse?.Privileges != null)
            {
                rolesList.AddRange(privilegeResponse.Privileges
                    .Select(p => new Claim(ClaimTypes.Role, p)));
            }

            var identity = BuildIdentity(user, org, client.OrganizationUid, roleName, rolesList);

            var principal = new ClaimsPrincipal(identity);

            var properties = BuildAuthenticationProperties();

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                properties);

            AppendLoginCookie();

            SendAdminLog(
                ModuleNameConstants.Login,
                ServiceNameConstants.Login,
                "User Login",
                LogMessageType.SUCCESS.ToString(),
                "User login successfully",
                user.Uuid!,
                user.Email!,
                null,
                user.Name);

            return ResolveLoginRedirect(user, roleName);
        }

        [NonAction]
        private async Task<List<Claim>> GetAccessibleModuleList(IEnumerable<RoleActivity> roleActivities)
        {
            var activityLookupItems = await _roleActivityService.GetActivityLookupItemsAsync();

            if (activityLookupItems == null)
            {
                _logger.LogError("Login Callback : get all activity list failed");

                SendAdminLog(
                    ModuleNameConstants.DigitalAuthentication,
                    ServiceNameConstants.Login,
                    "Login callback",
                    LogMessageType.FAILURE.ToString(),
                    "Fail to get all activities list",
                    UUID,
                    Email,
                    FullName);

                throw new Exception("Fail to get role activity");
            }

            if (roleActivities == null)
            {
                SendAdminLog(
                    ModuleNameConstants.DigitalAuthentication,
                    ServiceNameConstants.Login,
                    "Get Accessible Module List",
                    LogMessageType.FAILURE.ToString(),
                    "Fail to get activity info",
                    UUID,
                    Email,
                    FullName);

                return new List<Claim>();
            }

            var claims = new List<Claim>();

            foreach (var activity in activityLookupItems)
            {
                var roleActivity = roleActivities
                    .FirstOrDefault(x => x.ActivityId == activity.Id && x.IsEnabled == true);

                if (roleActivity == null)
                    continue;

                var activityName = activity.DisplayName;

                if (activityName == "Reports")
                    activityName = $"{activityName}_{activity.Id}";

                claims.Add(new Claim(ClaimTypes.Role, activityName));

                if (activity.McSupported && roleActivity.IsChecker)
                {
                    claims.Add(new Claim(ClaimTypes.Role, $"{activity.DisplayName} Checker"));
                }

                var parent = activityLookupItems.FirstOrDefault(x => x.Id == activity.ParentId);
                if (parent != null && claims.All(x => x.Value != parent.DisplayName))
                {
                    claims.Add(new Claim(ClaimTypes.Role, parent.DisplayName));
                }
            }

            return claims;
        }

        private static string GetRoleName(int? roleId)
        {
            return roleId switch
            {
                1 => "ADMIN",
                8 => "KYCADMIN",
                4 => "BUSINESSUSER",
                _ => "OTHER USER"
            };
        }

        private static ClaimsIdentity BuildIdentity(
            User user,
            OrganizationDetail org,
            string organizationUid,
            string role,
            List<Claim> roles)
        {
            var adminUser = role == "ADMIN" ? "true" : "";
            var kycAdminUser = role == "KYCADMIN" ? "true" : "";

            var identity = new ClaimsIdentity(new[]
            {
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Email,user.Email!),
        new Claim("UserRoleID",user.RoleId.ToString()!),
        new Claim("UserStatus",user.Status.ToString()),
        new Claim(ClaimTypes.UserData,user.Id.ToString()),
        new Claim(ClaimTypes.Role,role),
        new Claim(ClaimTypes.NameIdentifier,user.Uuid!),
        new Claim("SpocEmail",org.SpocUgpassEmail!),
        new Claim("userEmail",user.Email!),
        new Claim("userRoleName",role),
        new Claim("OrganizationName",org.OrgName!),
        new Claim("PrePaidOrPostPiad",org.EnablePostPaidOption.ToString()!),
        new Claim("IDPLogin","false"),
        new Claim("AdminUserExist",adminUser),
        new Claim("KYCAdminUserExist",kycAdminUser),
        new Claim("OrganizationUid",organizationUid),
        new Claim("UserExist","false")
    }, CookieAuthenticationDefaults.AuthenticationScheme);

            if (roles.Count > 0)
                identity.AddClaims(roles);

            return identity;
        }

        private AuthenticationProperties BuildAuthenticationProperties()
        {
            var sessionValidationTime = _configuration
                .GetSection("SessionValidationTime")
                .Get<int>();

            return new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = false,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(sessionValidationTime)
            };
        }

        private void AppendLoginCookie()
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Path = "/",
                Expires = DateTime.Now.AddDays(1),
                Secure = Request.IsHttps
            };

            Response.Cookies.Append("MyCookieName", "CookieValue", cookieOptions);
        }

        private IActionResult ResolveLoginRedirect(User user, string role)
        {
            if (user.Status == "NEW")
                return RedirectToAction("ChangePassword", "UserDashboard",
                    new { id = user.Id, isFirstLogin = true });

            if (user.Status == "CHANGE_PASSWORD")
                return RedirectToAction("SetSecurityQuestion", "UserDashboard");

            if (role == "KYCADMIN")
                return RedirectToAction("Index", "KYCDashboard");

            return RedirectToAction("Index", "Dashboard");
        }

        [AllowAnonymous]
        public async Task<IActionResult> CheckPassword(LoginModel loginModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var response = new Response();
            var result = await _userService.IsUserValid(loginModel.Email, loginModel.Password);
            if (result == null)
            {
                response.Success = false;
                response.Message = "Invalid details";
                return Ok(response);
            }
            if (!result.Success)
            {
                var user = result.Result;
                if (user != null)
                {
                    SendAdminLog(ModuleNameConstants.Login, ServiceNameConstants.Login, "User Login Failed", LogMessageType.SUCCESS.ToString(), "User login Failed", user.Uuid!, user.Email!, null, user.Name);
                }
                response.Success = false;
                response.Message = result.Message;
                return Ok(response);
            }
            response.Success = true;
            response.Message = "Success";
            return Ok(response);
        }

        [AllowAnonymous]
        public IActionResult Index3(string Status, int Id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            if (Status == "NEW")
            {
                return RedirectToAction("ChangePassword", "UserDashboard", new { id = Id, isFirstLogin = true });
            }
            else if (Status == "CHANGE_PASSWORD")
            {
                return RedirectToAction("SetSecurityQuestion", "UserDashboard");
            }
            else
            {
                return RedirectToAction("Index", "Dashboard");
            }
        }

        public async Task<bool> IsUserExist(string Email)
        {
            return await _userService.IsUserExist(Email);
        }




        public async Task<IActionResult> IsFirstLogin()
        {
            var OrganizationDetailsindb = await _organizationDetailService.GetAllOrganizationDetailListAsync();

            if (OrganizationDetailsindb == null || !OrganizationDetailsindb.Success)
            {
                ViewBag.error = "Internal Error";
                ViewBag.error_description = "Something went wrong";
                return View("Errorp");
            }
            var OrganizationDetailsList = (IEnumerable<OrganizationDetail>)OrganizationDetailsindb.Resource;
            if (OrganizationDetailsList == null || OrganizationDetailsList.Count() == 0)
            {
                return RedirectToAction("Index", "OrganizationCompleteDetails");
            }
            else
            {
                return RedirectToAction("Index", "Dashboard");
            }
        }

        [HttpGet]
        public IActionResult SessionExpired()
        {
            ViewBag.SessionExpired = true;
            return View();
        }

        public IActionResult Logout()
        {
            ViewBag.logout = true;
            return View("Index");
        }

        public NetworkInterface GetAdapterByName(string name)
        {
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();

            foreach (NetworkInterface adapter in nics)
            {
                if (adapter.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
                {
                    return adapter;
                }
            }
            return null;
        }

        public ServiceResult GetMacAddress()
        {
            string adapterName = "Wi-Fi";

            NetworkInterface adapter = GetAdapterByName(adapterName);

            if (adapter != null)
            {
                PhysicalAddress macAddress = adapter.GetPhysicalAddress();

                byte[] bytes = macAddress.GetAddressBytes();

                string macAddressString = BitConverter.ToString(bytes);

                return new ServiceResult(true, "MacAddress Found", macAddressString);
            }
            _logger.LogError("Mac Address Not Found");
            return new ServiceResult("Mac Address not found");
        }

        [HttpGet]
        public async Task<JsonResult> ActivateLicence()
        {
            var licenseResult = await _deviceService.ReadLicence();

            if (licenseResult == null || !licenseResult.Success)
            {
                ViewBag.Licenceinvalid = true;

                return Json(new { Status = "Failed", Message = "Failed to Activate Licence" });
            }

            var licenceDetails = (LicenceDTO)licenseResult.Resource;

            var result = await _deviceService.ActiveLicence(licenceDetails.clientId, licenceDetails.licenseType);

            if (result == null || !result.Success)
            {
                return Json(new { Status = "Failed", Message = "Failed to Activate Licence" });
            }

            return Json(new { Status = "Success", Message = "Licence Activated Successfully" });
        }


    }
}
