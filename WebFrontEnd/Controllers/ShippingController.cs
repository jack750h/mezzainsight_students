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
    [AllUsersAuthorize]
    public class ShippingController : Controller
    {
        private readonly ShippingService service = new ShippingService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult Index()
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

        //public ActionResult ListOrders(int idQuery = 0, string nameQuery = "",
        //    string addressQuery = "", string phoneQuery = "", string emailQuery = "",
        //    bool showOnlyEnabled = false, int page = 1, int pageSize = 10)
        //{
        //    try
        //    {
        //        List<OrderHeaderInfo> filteredOrders = new List<OrderHeaderInfo>();
        //        filteredOrders = service.GetOrdersInfo();

        //        nameQuery = nameQuery?.TrimStart() ?? "";
        //        addressQuery = addressQuery?.TrimStart() ?? "";
        //        phoneQuery = phoneQuery?.Trim() ?? "";
        //        emailQuery = emailQuery?.Trim() ?? "";

        //        bool searchDone = idQuery > 0 ||
        //            !string.IsNullOrEmpty(nameQuery) ||
        //            !string.IsNullOrEmpty(addressQuery) ||
        //            !string.IsNullOrEmpty(phoneQuery) ||
        //            !string.IsNullOrEmpty(emailQuery)
        //            || showOnlyEnabled;

        //        ViewBag.SearchDone = searchDone;

        //        if (idQuery > 0)
        //        {
        //            filteredOrders = filteredOrders.Where(s =>
        //            s.OrderID == idQuery).ToList();
        //        }
        //        else
        //        {

        //            if (!string.IsNullOrEmpty(nameQuery))
        //            {
        //                filteredOrders = filteredOrders.Where(s =>
        //                s.TrailerNumber.ToLower().Contains(nameQuery.ToLower())).ToList();
        //            }


        //            //if (!string.IsNullOrEmpty(emailQuery))
        //            //{
        //            //    filteredOrders = filteredOrders.Where(s =>
        //            //    s.Deleted.ToLower().Contains(emailQuery.ToLower())).ToList();
        //            //}


        //        }
        //        // Pagination
        //        int totalItems = filteredOrders.Count();
        //        filteredOrders = filteredOrders.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        //        ViewBag.Page = page;
        //        ViewBag.PageSize = pageSize;
        //        ViewBag.TotalItems = totalItems;

        //        return View(new ShippingFilterViewModel
        //        {
        //            Shipping = filteredOrders
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = "There was a problem retrieving the Orders, " +
        //            "please screenshot this entire page and submit a ticket at: " +
        //            "https://advateksupport.azurewebsites.net/Home";
        //        Console.Write(ex.ToString());
        //        return View();
        //    }
        //}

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