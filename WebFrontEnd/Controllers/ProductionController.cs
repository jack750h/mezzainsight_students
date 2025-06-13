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
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    public class ProductionController : Controller
    {
        private readonly ProductionService service = new ProductionService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult ManageProduction()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        public ActionResult ProductionByDates()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");


            ViewBag.StartDate = _timeProvider.NowInAtlantic();
            ViewBag.EndDate = _timeProvider.NowInAtlantic();

            return View();
        }

        [HttpPost]
        public ActionResult ProductionByDates(DateTime? startDate, DateTime? endDate)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");


            ViewBag.StartDate = _timeProvider.NowInAtlantic();
            ViewBag.EndDate = _timeProvider.NowInAtlantic();

            if (!startDate.HasValue)
            {
                ViewBag.Msg = "Start Date is required!";
                return View();
            }
            if (startDate.Value > _timeProvider.NowInAtlantic())
            {
                ViewBag.Msg = "Start Date cannot be in the future!";
                return View();
            }

            if (!endDate.HasValue)
            {
                ViewBag.Msg = "End Date is required!";
                return View();
            }
            if (endDate.Value < startDate.Value)
            {
                ViewBag.Msg = "End Date cannot be before Start Date!";
                return View();
            }

            List<Production> info = service.GetProductionByDates(startDate, endDate);
            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateProductionByDates(info);
            ViewBag.StartDate = startDate.Value.ToShortDateString();
            ViewBag.EndDate = endDate.Value.ToShortDateString();

            return View("ProductionReport");
        }

        public ActionResult ProductionReport()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        public ActionResult ProductionByRoomAndDates()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.Devices = service.GetProductionDevices();
            ViewBag.StartDate = _timeProvider.NowInAtlantic();
            ViewBag.EndDate = _timeProvider.NowInAtlantic();
            return View();
        }

        [HttpPost]
        public ActionResult ProductionByRoomAndDates(int deviceID, DateTime? startDate, DateTime? endDate)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");


            ViewBag.StartDate = _timeProvider.NowInAtlantic();
            ViewBag.EndDate = _timeProvider.NowInAtlantic();

            if (!startDate.HasValue)
            {
                ViewBag.Msg = "Start Date is required!";
                return View();
            }
            if (startDate.Value > _timeProvider.NowInAtlantic())
            {
                ViewBag.Msg = "Start Date cannot be in the future!";
                return View();
            }

            if (!endDate.HasValue)
            {
                ViewBag.Msg = "End Date is required!";
                return View();
            }
            if (endDate.Value < startDate.Value)
            {
                ViewBag.Msg = "End Date cannot be before Start Date!";
                return View();
            }
            List<Production> info = service.GetProductionByRoomAndDates(startDate, endDate, deviceID);
            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateProductionByDates(info);
            ViewBag.StartDate = startDate.Value.ToShortDateString();
            ViewBag.EndDate = endDate.Value.ToShortDateString();

            return View("ProductionReport");
        }

        private ReportViewer GenerateProductionByDates(List<Production> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            ViewBag.Count = info.Count();

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Production");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }
    }
}