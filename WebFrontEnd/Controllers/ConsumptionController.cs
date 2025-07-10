using Microsoft.Reporting.WebForms;
using Model;
using Model.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class ConsumptionController : Controller
    {
        private readonly ConsumptionService service = new ConsumptionService();
        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult ConsumptionReport()
        {
            return View();
        }

        public ActionResult ConsumptionByDates()
        {
            ViewBag.StartDate = _timeProvider.NowInAtlantic();
            ViewBag.EndDate = _timeProvider.NowInAtlantic();

            return View();
        }

        [HttpPost]
        public ActionResult ConsumptionByDates(DateTime? startDate, DateTime? endDate)
        {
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

            List<Consumption> info = service.GetConsumptionByDates(startDate, endDate);
            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateConsumptionByDates(info);
            ViewBag.StartDate = startDate.Value.ToShortDateString();
            ViewBag.EndDate = endDate.Value.ToShortDateString();

            return View("ConsumptionReport");
        }

        private ReportViewer GenerateConsumptionByDates(List<Consumption> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            ViewBag.Count = info.Count();

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ConsumptionReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ConsumptionInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Batch / Consumption");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }
    }
}