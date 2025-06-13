using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using WebFrontEnd.Models;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [RequiredUser]
    public class InventoryController : Controller
    {
        private readonly InventoryService service = new InventoryService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult ManageInventory()
        {
            return View(service.GetInventory());
        }

        public ActionResult ManageInventoryLocations(int idQuery = 0, string descQuery = "", 
            int page = 1, int pageSize = 10)
        {
                try
                {
                        List<InventoryLocation> filteredInventoryLocations = new List<InventoryLocation>();
                        filteredInventoryLocations = service.GetInventoryLocations();

                        descQuery = descQuery?.TrimStart() ?? "";

                        bool searchDone = idQuery > 0 || !string.IsNullOrEmpty(descQuery);

                        ViewBag.SearchDone = searchDone;

                        if (idQuery > 0)
                        {
                            filteredInventoryLocations = filteredInventoryLocations.Where(i =>
                            i.LocationID == idQuery).ToList();
                        }
                        else
                        {

                            if (!string.IsNullOrEmpty(descQuery))
                            {
                                filteredInventoryLocations = filteredInventoryLocations.Where(i =>
                                i.LocationDescription.ToLower().Contains(descQuery.ToLower())).ToList();
                            }
                        }
                        // Pagination
                        int totalItems = filteredInventoryLocations.Count();
                        filteredInventoryLocations = filteredInventoryLocations.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                        ViewBag.Page = page;
                        ViewBag.PageSize = pageSize;
                        ViewBag.TotalItems = totalItems;

                        return View(new InventoryLocationFilterViewModel
                        {
                            InventoryLocations = filteredInventoryLocations
                        });
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "There was a problem retrieving the inventory locations, " +
                        "please screenshot this entire page and submit a ticket at: " +
                        "https://advateksupport.azurewebsites.net/Home";
                    Console.Write(ex.ToString());
                    return View();
                }
            }

        [HttpGet]
        public JsonResult BarcodeInventoryLocation(int locationID)
        {
            InventoryLocation model = service.GetInventoryLocation(locationID);

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AddInventoryLocation()
        {
            return View(new InventoryLocation());
        }

        [HttpPost]
        public ActionResult AddInventoryLocation(InventoryLocation info)
        {
            try
            {
                    ModelHelpers.ReplaceNullStringsWithEmpty(info);

                    var validationResults = service.ValidateInventoryLocation(info);

                    if (!validationResults.Any())
                    {
                        service.InsertLocation(info);
                        TempData["Success"] = "Inventory Location created successfully.";
                        return RedirectToAction("ManageInventoryLocations");
                    }

                    // Push validation results into ModelState
                    foreach (var error in validationResults)
                    {
                        foreach (var member in error.MemberNames.DefaultIfEmpty(""))
                        {
                            ModelState.AddModelError(member, error.ErrorMessage);
                        }
                    }

                    return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem creating the inventory location, " +
                        "please screenshot this entire page and submit a ticket at: " +
                        "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
        }

        public ActionResult EditInventoryLocation(int locationID)
        {
            try
            {
                var model = service.GetInventoryLocation(locationID);
                
                //model.StoredLocationID = model.LocationID;

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the inventory location, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return RedirectToAction("ManageInventoryLocations");
            }
        }

        [HttpPost]
        public ActionResult EditInventoryLocation(InventoryLocation info)
        {
            try
            {
                ModelHelpers.ReplaceNullStringsWithEmpty(info);

                info = service.UpdateLocation(info);

                if (info.Errors.Count == 0)
                {
                    TempData["Success"] = "Inventory Location edited successfully";
                    return RedirectToAction("ManageInventoryLocations");
                }

                //var validationResults = service.ValidateUpdateInventoryLocation(info);

                //if (!validationResults.Any())
                //{
                //    service.UpdateLocation(info);
                //    TempData["Success"] = "Inventory Location edited successfully.";
                //    return RedirectToAction("ManageInventoryLocations");
                //}

                //foreach (var error in validationResults)
                //{
                //    foreach (var member in error.MemberNames.DefaultIfEmpty(""))
                //    {
                //        ModelState.AddModelError(member, error.ErrorMessage);
                //    }
                //}

                return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem editing the inventory location, " +
                        "please screenshot this entire page and submit a ticket at: " +
                        "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
        }

        public ActionResult InventoryProducts()
        {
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

            Debug.WriteLine(info.Count); 
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\InventoryProductsReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("InventoryProductsInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Inventory's Products");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }
    }
}