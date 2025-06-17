using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var identity = (System.Security.Claims.ClaimsIdentity)User.Identity; 
            ViewBag.Username = identity.Name;
            ViewBag.LastLoggedIn = identity.FindFirst("LastLoggedIn")?.Value;

            return View();
        }
    }
}