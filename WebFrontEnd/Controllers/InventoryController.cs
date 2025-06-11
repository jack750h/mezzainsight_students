using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    public class InventoryController : Controller
    {
        private readonly InventoryService service = new InventoryService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult ManageInventory()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetInventory());
        }

        public ActionResult ManageInventoryLocations()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetInventoryLocations());
        }

        public ActionResult BarcodeInventoryLocation(int locationID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.Barcode = locationID;
            ViewBag.BarcodeText = service.GetInventoryLocationName(locationID);

            return View();
        }

        public ActionResult AddInventoryLocation()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(new InventoryLocation());
        }

        [HttpPost]
        public ActionResult AddInventoryLocation(InventoryLocation info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!info.LocationID.HasValue)
            {
                ViewBag.Msg = "Location ID is required!";
                return View(info);
            }
            if (info.LocationID.Value < 0)
            {
                ViewBag.Msg = "Location ID must be a positive number!";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.LocationDescription) || string.IsNullOrWhiteSpace(info.LocationDescription) || info.LocationDescription.Length > 255)
            {
                ViewBag.Msg = "Location Description is required!";
                return View(info);
            }
            if (!service.InsertLocation(info))
            {
                ViewBag.Msg = "Location ID already exists or there was an error trying to save this record!";
                return View(info);
            }

            return RedirectToAction("ManageInventoryLocations");
        }

        public ActionResult EditInventoryLocation(int locationID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetInventoryLocation(locationID));
        }

        [HttpPost]
        public ActionResult EditInventoryLocation(InventoryLocation info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!info.LocationID.HasValue)
            {
                ViewBag.Msg = "Location ID is required!";
                return View(info);
            }
            if (info.LocationID.Value < 0)
            {
                ViewBag.Msg = "Location ID must be a positive number!";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.LocationDescription) || string.IsNullOrWhiteSpace(info.LocationDescription) || info.LocationDescription.Length > 255)
            {
                ViewBag.Msg = "Location Description is required!";
                return View(info);
            }
            if (!service.UpdateLocation(info))
            {
                ViewBag.Msg = "Location ID already exists or there was an error trying to save this record!";
                return View(info);
            }

            return RedirectToAction("ManageInventoryLocations");
        }

        public ActionResult InventoryProducts()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            List<Product> info = lookups.GetProducts();
            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateInventoryProducts(info);

            return View("InventoryProductsReport");
        }

        private ReportViewer GenerateInventoryProducts(List<Product> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\InventoryProductsReport.rdlc";
            //reportViewer.LocalReport.DataSources.Add(new ReportDataSource("InventoryProductsInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Inventory's Products");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }
    }
}