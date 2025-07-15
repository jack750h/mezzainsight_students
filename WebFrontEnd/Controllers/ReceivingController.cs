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
    [AllUsersAuthorize]
    public class ReceivingController : Controller
    {
        private readonly ReceivingService service = new ReceivingService();
        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult ReceivingByDates()
        {
            ViewBag.StartDate = _timeProvider.NowInAtlantic();
            ViewBag.EndDate = _timeProvider.NowInAtlantic();

            return View();
        }

        [HttpPost]
        public ActionResult ReceivingByDates(DateTime? startDate, DateTime? endDate)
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

            List<Pallet> info = service.GetReceivingByDates(startDate, endDate);

            List<RecvRejects> info2 = service.GetReceivingRejectsByDates(startDate, endDate);

            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateReceivingByDates(info, info2);
            ViewBag.StartDate = startDate.Value.ToShortDateString();
            ViewBag.EndDate = endDate.Value.ToShortDateString();

            return View("ReceivingReport");
        }

        private ReportViewer GenerateReceivingByDates(List<Pallet> info, List<RecvRejects> info2)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            ViewBag.Count = info.Count();

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ReceivingReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ReceivingInfo", info));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RecvRejectsInfo", info2));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Receiving");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }
    }
}