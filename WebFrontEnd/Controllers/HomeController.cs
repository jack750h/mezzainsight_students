using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (Session["Username"] != null)
            {
                ViewBag.Username = Session["Username"];
                ViewBag.LastLoggedIn = Session["LastLoggedIn"];

                return View();
            }
            
            return RedirectToAction("Index", "Login");
        }
    }
}