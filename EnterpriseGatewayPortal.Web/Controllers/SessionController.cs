using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseGatewayPortal.Web.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        [AllowAnonymous]
        public IActionResult Index()
        {
            TempData["Message"] = "Session Expired.";
            return RedirectToAction("Index", "Login");
        }
    }
}
