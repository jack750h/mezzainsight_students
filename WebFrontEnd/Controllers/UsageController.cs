using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class UsageController : Controller
    {
        // GET: Usage
        public ActionResult UsageReport()
        {
            return View();
        }
    }
}