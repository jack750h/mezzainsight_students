using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebFrontEnd
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_Error()
        {
            //Exception exception = Server.GetLastError();
            //Server.ClearError();

            //var httpException = exception as HttpException;

            //if (httpException != null)
            //{
            //    switch (httpException.GetHttpCode())
            //    {
            //        case 404:
            //            Response.Redirect("~/Error/NotFound");
            //            break;
            //        case 500:
            //            Response.Redirect("~/Error/ServerError");
            //            break;
            //        default:
            //            Response.Redirect("~/Error/General");
            //            break;
            //    }
            //}
            //else
            //{
            //    Response.Redirect("~/Error/General");
            //}
        }
    }
}