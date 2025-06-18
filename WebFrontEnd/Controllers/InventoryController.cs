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
    [AllUsersAuthorize]
    public class InventoryController : Controller
    {
        private readonly InventoryService service = new InventoryService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult ManageInventory(InventoryFilterViewModel vm,
            int activePage = 1, int activePageSize = 10, int deletedPage = 1, 
            int deletedPageSize = 10)
        {
            try
            {
                var model = service.GetInventory();

                #region Active Inventory
                List<Inventory> filteredActiveInventories = new List<Inventory>();
                filteredActiveInventories = model.Where(i => !i.DeleteFlag).ToList();

                vm.APalletNumberQuery = vm.APalletNumberQuery?.TrimStart() ?? "";
                vm.AProductQuery = vm.AProductQuery?.TrimStart() ?? "";
                vm.ALocationQuery = vm.ALocationQuery?.TrimStart() ?? "";
                vm.AScanDateQuery = vm.AScanDateQuery?.TrimStart() ?? "";

                bool activeSearchDone = vm.ATareWeightQuery > 0 || vm.ARemainingNetWeightQuery > 0 || 
                    !string.IsNullOrEmpty(vm.APalletNumberQuery) ||
                    !string.IsNullOrEmpty(vm.AProductQuery) ||
                    !string.IsNullOrEmpty(vm.ALocationQuery) ||
                    !string.IsNullOrEmpty(vm.AScanDateQuery);

                ViewBag.ActiveSearchDone = activeSearchDone;

                if (vm.ATareWeightQuery > 0)
                {
                    filteredActiveInventories = filteredActiveInventories.Where(i => 
                    i.TareWeight == vm.ATareWeightQuery).ToList();
                }

                if (vm.ARemainingNetWeightQuery > 0)
                {
                    filteredActiveInventories = filteredActiveInventories.Where(i =>
                    i.RemainingNetWeight == vm.ARemainingNetWeightQuery).ToList();
                }

                if (!string.IsNullOrEmpty(vm.APalletNumberQuery))
                {
                    filteredActiveInventories = filteredActiveInventories.Where(i =>
                    i.PalletNumber.ToLower().Contains(vm.APalletNumberQuery.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(vm.AProductQuery))
                    {
                        filteredActiveInventories = filteredActiveInventories.Where(i =>
                        i.ProductName.ToLower().Contains(vm.AProductQuery.ToLower())).ToList();
                    }

                if (!string.IsNullOrEmpty(vm.ALocationQuery))
                {
                    filteredActiveInventories = filteredActiveInventories.Where(i =>
                    i.LocationName.ToLower().Contains(vm.ALocationQuery.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(vm.AScanDateQuery))
                {
                    filteredActiveInventories = filteredActiveInventories.Where(i =>
                    i.ScanDateTime.ToLower().Contains(vm.AScanDateQuery.ToLower())).ToList();
                }

                // Pagination Active Inventory
                int totalActiveItems = filteredActiveInventories.Count();
                filteredActiveInventories = filteredActiveInventories.Skip((activePage - 1) * activePageSize).Take(activePageSize).ToList();

                ViewBag.ActivePage = activePage;
                ViewBag.ActivePageSize = activePageSize;
                ViewBag.TotalActiveItems = totalActiveItems;
                #endregion

                #region Deleted Inventory
                List<Inventory> filteredDeletedInventories = new List<Inventory>();
                filteredDeletedInventories = model.Where(i => i.DeleteFlag).ToList();

                vm.DPalletNumberQuery = vm.DPalletNumberQuery?.TrimStart() ?? "";
                vm.DProductQuery = vm.DProductQuery?.TrimStart() ?? "";
                vm.DScanDateQuery = vm.DScanDateQuery?.TrimStart() ?? "";
                vm.DReasonQuery = vm.DReasonQuery?.TrimStart() ?? "";

                bool deletedSearchDone = !string.IsNullOrEmpty(vm.DPalletNumberQuery) ||
                    !string.IsNullOrEmpty(vm.DProductQuery) ||
                    !string.IsNullOrEmpty(vm.DScanDateQuery) ||
                    !string.IsNullOrEmpty(vm.DReasonQuery);

                ViewBag.DeletedSearchDone = deletedSearchDone;

                if (!string.IsNullOrEmpty(vm.DPalletNumberQuery))
                {
                    filteredDeletedInventories = filteredDeletedInventories.Where(i =>
                    i.PalletNumber.ToLower().Contains(vm.DPalletNumberQuery.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(vm.DProductQuery))
                {
                    filteredDeletedInventories = filteredDeletedInventories.Where(i =>
                    i.ProductName.ToLower().Contains(vm.DProductQuery.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(vm.DScanDateQuery))
                {
                    filteredDeletedInventories = filteredDeletedInventories.Where(i =>
                    i.ScanDateTime.ToLower().Contains(vm.DScanDateQuery.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(vm.DReasonQuery))
                {
                    filteredDeletedInventories = filteredDeletedInventories.Where(i =>
                    i.DeleteReason.ToLower().Contains(vm.DReasonQuery.ToLower())).ToList();
                }

                // Pagination Deleted Inventory
                int totalDeletedItems = filteredDeletedInventories.Count();
                filteredDeletedInventories = filteredDeletedInventories.Skip((deletedPage - 1) * deletedPageSize).Take(deletedPageSize).ToList();

                ViewBag.DeletedPage = deletedPage;
                ViewBag.DeletedPageSize = deletedPageSize;
                ViewBag.TotalDeletedItems = totalDeletedItems;
                #endregion

                return View(new InventoryFilterViewModel
                {
                    ActiveInventory = filteredActiveInventories,
                    DeletedInventory = filteredDeletedInventories,
                });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the active and deleted inventory, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View();
            }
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
                    TempData["Success"] = "Inventory Location edited successfully.";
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

        public ActionResult ManageCurrentInventoryReports()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ManageCurrentInventoryReports(int type = 0)
        {
            if (type == 1)
            {
                return RedirectToAction("RawInventory");
            }
            else if (type == 2) { 

                return RedirectToAction("ProducedInventory");
            }
            ViewBag.Msg = "Please select an inventory type.";

            return View();
        }

        public ActionResult RawInventory()
        {
            List<Pallet> info = lookups.GetRawInventory();
            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateRawInventoryReport(info);

            return View("RawInventoryReport");
        }

        public ActionResult ProducedInventory()
        {
            List<Production> info = lookups.GetProducedInventory();
            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateProducedInventoryReport(info);

            return View("ProducedInventoryReport");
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

        private ReportViewer GenerateRawInventoryReport(List<Pallet> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\RawInventoryReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RawInventoryInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName","Raw Goods' Inventory");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }

        private ReportViewer GenerateProducedInventoryReport(List<Production> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProducedInventoryReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProducedInventoryInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Produced Goods' Inventory");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }
    }
}