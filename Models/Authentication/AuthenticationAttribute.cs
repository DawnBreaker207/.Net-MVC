using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Tutorial.Models.Authentication;

public class AuthenticationAttribute : ActionFilterAttribute
{
    public bool RequireAdmin { get; set; } = false;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session;
        var username = session.GetString("UserName");
        var role = session.GetString("UserRole");

        if (string.IsNullOrEmpty(username))
        {
            var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
            context.Result = new RedirectToRouteResult(
                new RouteValueDictionary
                {
                    { "area", "" },
                    { "controller", "Access" },
                    { "action", "Login" },
                    { "returnUrl", returnUrl }
                });
            return;
        }

        if (RequireAdmin && !string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new RedirectToRouteResult(
                new RouteValueDictionary
                {
                    { "area", "" },
                    { "controller", "Home" },
                    { "action", "Index" }
                });
        }
    }
}
