using Microsoft.Reporting.WebForms;
using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Xml.Linq;

namespace WebFrontEnd.Controllers
{
    public class ShippingController : Controller
    {
        private readonly ShippingService service = new ShippingService();
        private readonly LookupsService lookups = new LookupsService();

        public ActionResult Index()
        {
            return View();
        }
    }
}