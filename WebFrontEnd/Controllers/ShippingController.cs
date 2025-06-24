using Microsoft.Reporting.WebForms;
using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    //[AllUsersAuthorize]
    public class ShippingController : Controller
    {
        private readonly ShippingService service = new ShippingService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult ListOrders()
        {
            return View();
        }

        public ActionResult ScannedOrderItems()
        {
            List<ScannedOrderItem> info = lookups.GetOrdersWithScannedItems();
            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateScannedOrderItemsReport(info);

            return View("ScannedOrderItemsReport");
        }

        [HttpGet]
        public JsonResult LoadOrderList(int? orderID, string clientName, char? completed)
        {
            var orders = service.GetOrders();

            if (orderID != null)
            {
                orders = orders.Where(o => o.OrderID == orderID.Value).ToList();
            }

            if (clientName != null && clientName.Trim().Length > 0)
            {
                orders = orders.Where(o => o.ClientName.ToLower().Contains(clientName.ToLower())).ToList();
            }

            if (completed != null)
            {
                orders = orders.Where(o => o.Completed).ToList();
            }

            return Json(orders, JsonRequestBehavior.AllowGet);
        }

        [HttpPut]
        public JsonResult CompleteIncompleteOrder(int orderID, bool completeIncomplete)
        {
            if (service.CompleteIncompleteOrder(orderID, completeIncomplete))
            {
                var _order = service.GetOrder(orderID);
                return Json(_order);
            }

            var errorResponse = new
            {
                Success = false,
                Message = "Failed to update order status."
            };

            Response.StatusCode = 500;
            return Json(errorResponse, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult FetchClients()
        {
            var clients = lookups.GetClients().OrderBy(c => c.ClientName);
            
            return Json(clients, JsonRequestBehavior.AllowGet);
        }

        private ReportViewer GenerateScannedOrderItemsReport(List<ScannedOrderItem> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ScannedOrderItemsReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ScannedOrderItemsInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Scanned Order's Items");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }

    }
}