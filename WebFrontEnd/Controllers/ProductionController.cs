using Microsoft.Reporting.WebForms;
using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using Model;
using Model.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Xml.Linq;
using WebFrontEnd.Models;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class ProductionController : Controller
    {
        private readonly ProductionService service = new ProductionService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly SetupService setup = new SetupService();
        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult ManageProduction()
        {
            return View();
        }

        public ActionResult ProductionByDates()
        {
            ViewBag.StartDate = _timeProvider.NowInAtlantic();
            ViewBag.EndDate = _timeProvider.NowInAtlantic();

            return View();
        }

        [HttpPost]
        public ActionResult ProductionByDates(DateTime? startDate, DateTime? endDate)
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

            List<Production> info = service.GetProductionByDates(startDate, endDate);
            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateProductionByDates(info);
            ViewBag.StartDate = startDate.Value.ToShortDateString();
            ViewBag.EndDate = endDate.Value.ToShortDateString();

            return View("ProductionReport");
        }

        public ActionResult ProductionReport()
        {
            return View();
        }

        public ActionResult ProductionByRoomAndDates()
        {
            ViewBag.Devices = service.GetProductionDevices();
            ViewBag.StartDate = _timeProvider.NowInAtlantic();
            ViewBag.EndDate = _timeProvider.NowInAtlantic();
            return View();
        }

        [HttpPost]
        public ActionResult ProductionByRoomAndDates(int deviceID, DateTime? startDate, DateTime? endDate)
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
            List<Production> info = service.GetProductionByRoomAndDates(startDate, endDate, deviceID);
            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateProductionByDates(info);
            ViewBag.StartDate = startDate.Value.ToShortDateString();
            ViewBag.EndDate = endDate.Value.ToShortDateString();

            return View("ProductionReport");
        }

        public ActionResult DeltaReport()
        {
            ViewBag.Products = lookups.GetProducts().OrderBy(p => p.ProductName.Trim());

            return View();
        }

        [HttpPost]
        public ActionResult DeltaReport(DeltaReportSearchVM vm)
        {
            ViewBag.Products = lookups.GetProducts().OrderBy(p => p.ProductName.Trim());

            if (vm.ProductID != null && vm.StartDate != null && vm.EndDate != null)
            {
                Product product = setup.GetProduct(vm.ProductID.Value);

                if (product != null)
                {
                    var delta = service.GetProductionDeltaReport(product.ProductID, vm.StartDate, vm.EndDate);

                    ViewBag.ReportViewer = GenerateProductionDeltaReport(product, delta);
                    ViewBag.Count = delta.Count;
                }
            }

            return View(vm);
        }

        private ReportViewer GenerateProductionByDates(List<Production> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };
            reportViewer.LocalReport.EnableHyperlinks = true;
            ViewBag.Count = info.Count();

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Production");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);
            
            return reportViewer;
        }

        private ReportViewer GenerateProductionDeltaReport(Product product, List<ProductionDelta> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            ViewBag.Count = info.Count();

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionDeltaReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionDelta", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Production Delta");
            ReportParameter productID = new ReportParameter("productID", product.ProductID.ToString());
            ReportParameter productName = new ReportParameter("productName", product.ProductName.ToString());
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);
            reportViewer.LocalReport.SetParameters(productID);
            reportViewer.LocalReport.SetParameters(productName);

            return reportViewer;
        }

        #region Delete Record
        public ActionResult DeleteRecordConfirm(string id)
        {
            ViewBag.SerialNo = id;
            return View();
        }

        [HttpPost]
        public ActionResult DeleteRecord(string id)
        {
            try
            {
                service.DeleteRecord(id);

                TempData["Success"] = "Deleted successfully.";

                return RedirectToAction("ProductionByDates");
            }
            catch (Exception ex)
            {
                ViewBag.SerialNo = id;
                TempData["Error"] = "There was a problem deleting, SerialNo=" + id  +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return RedirectToAction("DeleteRecordConfirm", new { id });
            }
        }
        #endregion
    }
}