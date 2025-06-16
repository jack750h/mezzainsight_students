using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [RequiredUser]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Username = Session["Username"];
            ViewBag.LastLoggedIn = Session["LastLoggedIn"];

            return View();
        }
    }
}