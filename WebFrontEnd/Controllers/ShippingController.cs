using Microsoft.Reporting.WebForms;
using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using Model;
using Model.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http.Routing.Constraints;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Windows.Controls;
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

        public ActionResult ListOrders()
        {
            var orders = service.GetOrders();

            return View(orders);
        }

        public ActionResult ViewOrderDetails(int? orderID)
        {
            if (orderID == null)
            {
                return RedirectToAction("ListOrders");
            }

            var order = service.GetOrder(orderID.Value);

            if (order == null)
            {
                return RedirectToAction("ListOrders");
            }

            var vm = new OrderWithItemsVM()
            {
                Order = order,
                OrderItems = service.GetOrderItemsFromOrder(orderID.Value)
            };

            return View(vm);
        }

        public ActionResult ShippingReport(ShippingReportSearchVM vm)
        {
            List<Shipping> info = service.GetShippingReport();

            if (vm.PONumber != null && vm.PONumber.Length > 0)
            {
                info = info.Where(s => s.PONumber.ToLower().Trim() == vm.PONumber.ToLower().Trim()).ToList();
            }

            if (vm.ClientName != null && vm.ClientName.Length > 0)
            {
                info = info.Where(s => s.ClientName.ToLower().Trim().Contains(vm.ClientName.ToLower().Trim())).ToList();
            }

            if (vm.StartDate != null)
            {
                info = info.Where(s => Convert.ToDateTime(s.ShippingDate) >= vm.StartDate.Value).ToList();
            }

            if (vm.EndDate != null)
            {
                info = info.Where(s => Convert.ToDateTime(s.ShippingDate) <= vm.EndDate.Value).ToList();
            }

            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateShippingReport(info, vm.StartDate, vm.EndDate);

            return View("ShippingReport", new ShippingReportSearchVM());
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

        [HttpDelete]
        public JsonResult DeleteOrder(int orderID)
        {
            if (service.DeleteOrder(orderID))
            {
                return Json($"Deleted Order #{orderID} successfully.");
            }

            var errorResponse = new
            {
                Success = false,
                Message = "Failed to delete order."
            };

            Response.StatusCode = 500;
            return Json(errorResponse, JsonRequestBehavior.AllowGet);
        }

        public ActionResult EditOrderItem(int? orderItemID)
        {
            if (orderItemID != null)
            {
                var orderItem = service.GetOrderItem(orderItemID.Value);

                if (orderItem != null)
                {
                    // product is only finished good or by-product
                    ViewBag.Products = lookups.GetProducts().Where(p => p.CategoryID == 2 || p.CategoryID == 3).OrderBy(p => p.ProductName).ToList();

                    return View(orderItem);
                }
            }

            return RedirectToAction("ListOrders");
        }

        [HttpPost]
        public ActionResult EditOrderItem(OrderItemsList orderItem)
        {
            orderItem.CaseOrPallet = "Case";

            if (ModelState.IsValid)
            {
                if (service.EditOrderItem(orderItem))
                {
                    TempData["Success"] = $"Successfully edited Order Item #{orderItem.OrderItemID}!";
                    return RedirectToAction("OrderDetails", "Shipping", new { orderID = orderItem.OrderID });
                }

                TempData["Error"] = $"Failed to edit Order Item #{orderItem.OrderItemID}.";
            }

            return View(orderItem);
        }

        [HttpDelete]
        public JsonResult DeleteOrderItem(int orderItemID)
        {
            if (service.DeleteOrderItem(orderItemID))
            {
                return Json($"Deleted Order Item #{orderItemID} successfully.");
            }

            var errorResponse = new
            {
                Success = false,
                Message = "Failed to delete order item."
            };

            Response.StatusCode = 500;
            return Json(errorResponse, JsonRequestBehavior.AllowGet);
        }

        //[HttpGet]
        //public JsonResult FetchClients()
        //{
        //    var clients = lookups.GetClients().OrderBy(c => c.ClientName);

        //    return Json(clients, JsonRequestBehavior.AllowGet);
        //}

        //private ReportViewer GenerateShippingReport(List<Shipping> info, DateTime? startDate, DateTime? endDate)
        //{
        //    ReportViewer reportViewer = new ReportViewer
        //    {
        //        ProcessingMode = ProcessingMode.Local,
        //        AsyncRendering = false,
        //        SizeToReportContent = true
        //    };

        //    Debug.WriteLine(info.Count);
        //    reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ShippingReport.rdlc";
        //    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ShippingItems", info));

        //    ReportParameter genDateTime = new ReportParameter("genDateTime", $"{(startDate != null ? startDate.Value.ToString("dddd, MMMM dd, yyyy") : "")} - {(endDate != null ? endDate.Value.ToString("dddd, MMMM dd, yyyy") : _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"))}");


        //    //ReportParameter reportName = new ReportParameter("reportName", "Scanned Shipping Order Items");
        //    reportViewer.LocalReport.SetParameters(genDateTime);
        //    //reportViewer.LocalReport.SetParameters(reportName);

        //    return reportViewer;
        //}

        private ReportViewer GenerateShippingReport(List<Shipping> info, DateTime? startDate, DateTime? endDate)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ShippingReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ShippingItems", info));

            // Format logic
            string displayDate;
            var now = _timeProvider.NowInAtlantic();

            if (startDate.HasValue && endDate.HasValue && startDate.Value.Date != endDate.Value.Date)
            {
                displayDate = $"{startDate.Value:dddd, MMMM dd, yyyy} - {endDate.Value:dddd, MMMM dd, yyyy}";
            }
            else if (startDate.HasValue)
            {
                displayDate = $"{startDate.Value:dddd, MMMM dd, yyyy}";
            }
            else
            {
                displayDate = now.ToString("dddd, MMMM dd, yyyy");
            }

            // Set parameter
            ReportParameter genDateTime = new ReportParameter("genDateTime", displayDate);
            reportViewer.LocalReport.SetParameters(genDateTime);

            return reportViewer;
        }


        public ActionResult CreateOrder()
        {
            ViewBag.Clients = lookups.GetClients().OrderBy(o => o.ClientName);

            return View(new OrderHeader());
        }

        [HttpPost]
        public ActionResult CreateOrder(OrderHeader order)
        {
            if (ModelState.IsValid)
            {
                order.OrderID = GenerateOrderNumber();
                order.RecDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                if (service.CreateOrder(order))
                {
                    return RedirectToAction("OrderDetails", "Shipping", new { orderID = order.OrderID });
                }

                TempData["Error"] = "Failed to create order.";
            }

            ViewBag.Clients = lookups.GetClients().OrderBy(o => o.ClientName);

            return View(order);
        }

        public ActionResult OrderDetails(int? orderID)
        {
            if (orderID == null)
            {
                return RedirectToAction("ListOrders", "Shipping");
            }

            var order = service.GetOrder(orderID.Value);

            if (order == null)
            {
                return RedirectToAction("ListOrders", "Shipping");
            }

            ViewBag.Order = order;
            ViewBag.CurrentOrderItems = service.GetOrderItemsList(order.OrderID);
            ViewBag.Products = lookups.GetProducts().Where(p => p.CategoryID == 2 || p.CategoryID == 3).OrderBy(p => p.ProductName).ToList();

            return View(new OrderItemsList { OrderID = order.OrderID });
        }

        [HttpPost]
        public ActionResult OrderDetails(OrderItemsList newOrderItem)
        {
            newOrderItem.CaseOrPallet = "Case";

            var order = service.GetOrder(newOrderItem.OrderID);

            if (order == null)
            {
                return RedirectToAction("ListOrders", "Shipping");
            }

            ViewBag.Order = order;
            ViewBag.Products = lookups.GetProducts().Where(p => p.CategoryID == 2 || p.CategoryID == 3).OrderBy(p => p.ProductName).ToList();

            if (ModelState.IsValid)
            {
                service.CreateOrderItemsList(newOrderItem);

                ViewBag.CurrentOrderItems = service.GetOrderItemsList(order.OrderID);

                return View(new OrderItemsList());
            }

            ViewBag.CurrentOrderItems = service.GetOrderItemsList(order.OrderID);

            return View(newOrderItem);
        }

        private int GenerateOrderNumber()
        {
            DateTime date = DateTime.Now;
            string year = DateTime.Now.ToString("yy");
            int dayOfYear = date.DayOfYear;
            int count = service.GetOrderCountForDay();

            int orderNumber = Convert.ToInt32($"{year}{dayOfYear:D3}9{count.ToString().PadLeft(3, '0')}");

            return orderNumber;
        }
    }
}