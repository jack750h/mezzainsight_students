using System.Web.Mvc;
using System.Web.Routing;

namespace WebFrontEnd.Utilities
{
    public static class SessionHelpers
    {
        public static bool IsUser()
        {
            var context = System.Web.HttpContext.Current;
            return context?.Session["Username"] != null && 
                (int?)context.Session["Access"] > 0;
        }

        public static bool IsAdmin()
        {
            var context = System.Web.HttpContext.Current;
            return context?.Session["Username"] != null &&
                (int?)context.Session["Access"] == 1;
        }
    }

    public class RequiredUserAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (!SessionHelpers.IsUser())
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new
                    {
                        controller = "Login",
                        action = "NoPermission"
                    }));
            }

            base.OnActionExecuting(filterContext);
        }
    }

    public class RequiredAdminAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (!SessionHelpers.IsAdmin())
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new
                    {
                        controller = "Login",
                        action = "NoPermission"
                    }));
            }

            base.OnActionExecuting(filterContext);
        }
    }


}