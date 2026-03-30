using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace EnterpriseGatewayPortal.Web.Attribute
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class SessionValidationAttribute : ActionFilterAttribute
    {
        private readonly ILogger<SessionValidationAttribute> _logger;
        public SessionValidationAttribute(ILogger<SessionValidationAttribute> logger)
        {
            _logger = logger;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation("--> Custom Attribute :: OnActionExecuting");
            var RequestPath = context.HttpContext.Request.Path.Value;
            bool isbulksignurl = RequestPath.StartsWith("/BulkSign") || RequestPath.StartsWith("/DocumentTemplates");

            // Check if the user is authenticated
            if (!context.HttpContext.User.Identity.IsAuthenticated)
            {
                bool isAjax = context.HttpContext.Request.Headers.XRequestedWith == "XMLHttpRequest";
                if (isAjax)
                {
                    context.Result = new StatusCodeResult(StatusCodes.Status401Unauthorized);
                }
                else
                {
                    context.Result = new RedirectToRouteResult(
                        new RouteValueDictionary {
                    { "Controller", "Login" },
                    { "Action", "Index" }
                        });
                }
            }
            if (isbulksignurl)
            {
                var ugpassLogin = context.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "IDPLogin").Value;
                if (ugpassLogin == "false")
                {
                    context.Result = new RedirectToRouteResult(
                        new RouteValueDictionary {
                    { "Controller", "Dashboard" },
                    { "Action", "Index1" }
                        });
                }
            }

            base.OnActionExecuting(context);
        }
    }
}
