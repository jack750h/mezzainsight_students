using System.Web.Mvc;
using System.Web.Routing;
using WebFrontEnd.Authorization;

namespace WebFrontEnd.Utilities
{
    public class AllUsersAuthorizeAttribute : AuthorizeAttribute
    {
        public AllUsersAuthorizeAttribute()
        {
            Roles = string.Join(",", Authorization.Roles.Admin, Authorization.Roles.User);
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                // Authenticated but not authorized
                filterContext.Result = new RedirectResult("/Login/NoPermission");
            }
            else
            {
                // Not authenticated
                base.HandleUnauthorizedRequest(filterContext);
            }
        }
    }

    public class AdminOnlyAuthorizeAttribute : AuthorizeAttribute
    {
        public AdminOnlyAuthorizeAttribute()
        {
            Roles = Authorization.Roles.Admin;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                // Authenticated but not authorized
                filterContext.Result = new RedirectResult("/Login/NoPermission");
            }
            else
            {
                // Not authenticated
                base.HandleUnauthorizedRequest(filterContext);
            }
        }
    }
}