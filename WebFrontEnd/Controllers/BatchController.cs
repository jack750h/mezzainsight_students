using Microsoft.Reporting.WebForms;
using Model;
using Model.Entities;
using Newtonsoft.Json;
using Service;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using WebFrontEnd.Models;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class BatchController : Controller
    {
        private readonly BatchService batchService = new BatchService();
        private readonly RecipeService recipeService = new RecipeService();
        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult Index()
        {
            var batchList = batchService.GetBatchList();

            return View(batchList);
        }

        public ActionResult Create()
        {
            ViewBag.Recipes = recipeService.GetRecipes();

            return View(new BatchInfo());
        }

        [HttpPost]
        public ActionResult Create(BatchInfo batch)
        {
            if (ModelState.IsValid)
            {

                if (batch.PickDate < DateTime.Today)
                {
                    TempData["Error"] = "Failed to create batch. Date cannot be in the past.";
                    ViewBag.Recipes = recipeService.GetRecipes();

                    return View(batch);
                }
                batch.BatchNumber = GenerateBatchNumber();
                batch.Tag = "00";

                if (batchService.Create(batch))
                {
                    TempData["Success"] = $"Batch #{batch.BatchNumber} was created successfully!";
                    return RedirectToAction("Index");
                }

                TempData["Error"] = "Failed to create batch. Please try again later.";
            }

            ViewBag.Recipes = recipeService.GetRecipes();

            return View(batch);
        }

        public ActionResult BatchShortFalls(string batchNumber)
        {
            if (batchNumber == null)
            {
                return RedirectToAction("Index");
            }



            var batch = batchService.GetBatchList().FirstOrDefault(bl => bl.BatchNumber == batchNumber);

            if (batch != null)
            {
                ViewBag.BatchNumber = batchNumber;
                ViewBag.ProductName = batch.ProductName;
                ViewBag.RecipeQty = batch.RecipeQty;

                var shortFalls = batchService.GetShortFalls(batchNumber).Where(b => b.Difference < 0 && b.TotalInventory != -1).ToList();

                return View(shortFalls);
            }

            TempData["Error"] = "Failed to find batch.";
            return RedirectToAction("Index");
        }

        public ActionResult DateRangeShortFalls(DateTime? startDate, DateTime? endDate)
        {
            if (startDate != null || endDate != null)
            {
                ViewBag.StartDate = startDate;
                ViewBag.EndDate = endDate;

                var shortFalls = batchService.GetShortFalls(startDate, endDate);

                return View(shortFalls);
            }

            return View();
        }

        [HttpPut]
        public JsonResult LockUnlockBatch (string batchNumber, bool lockUnlock)
        {
            if (batchService.LockUnlockBatch(batchNumber, lockUnlock))
            {
                var _batch = batchService.GetBatchList().FirstOrDefault(b => b.BatchNumber == batchNumber);
                return Json(_batch);
            }

            var errorResponse = new
            {
                Success = false,
                Message = "Failed to update batch status."
            };

            Response.StatusCode = 500;
            return Json(errorResponse, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DocumentGoodsMovement(int? batchNumber)
        {
            if (batchNumber == null || batchNumber == 0)
            {
                return RedirectToAction("Index", "Batch");
            }

            ViewBag.BatchNumber = batchNumber.Value;

            List<ConsumptionGoods> consInfo = batchService.GetDGMConsumptionByBatch(batchNumber.Value);
            List<ProductionGoods> prodInfo = batchService.GetDGMProductionByBatch(batchNumber.Value);

            if (prodInfo == null || consInfo == null)
            {
                return RedirectToAction("Index", "Batch");
            }

            ViewBag.ProdCount = prodInfo.Count;
            ViewBag.ConsCount = consInfo.Count;

            //var productionReportViewer = GenerateProductionDGM(batchNumber.Value, prodInfo);
            //var consumptionReportViewer = GenerateConsumptionDGM(batchNumber.Value, consInfo);

            //productionReportViewer.ID = "ProductionReportViewer";
            //consumptionReportViewer.ID = "ConsumptionReportViewer";

            var combinedReportViewer = GenerateCombinedDGM(batchNumber.Value, prodInfo, consInfo);

            ViewBag.CombinedReportViewer = combinedReportViewer;
            //ViewBag.ProductionReportViewer = productionReportViewer;
            //ViewBag.ConsumptionReportViewer = consumptionReportViewer;

            return View();
        }

        public ActionResult Yield(int? batchNumber)
        {
            if (batchNumber == null)
            {
                return RedirectToAction("Index", "Batch");
            }

            List<YieldReportItem2> info = batchService.GetYieldReportItems2(batchNumber.Value);

            List<YieldReportItem3> info3 = batchService.GetYieldReportItems3(batchNumber.Value);
            if (info == null)
            {
                return RedirectToAction("Index", "Batch");
            }

            ViewBag.Count = info.Count;
            ViewBag.BatchNumber = batchNumber.Value;
            ViewBag.ProdID = batchService.GetBatchProdID(ViewBag.BatchNumber);
            ViewBag.ProdName = batchService.GetBatchProdName(ViewBag.BatchNumber);

            //var reportViewer = GenerateYieldReport(batchNumber.Value, info, ViewBag.ProdName);

            var reportViewer = GenerateYieldReport2(batchNumber.Value, info, ViewBag.ProdName);
            
            if (ViewBag.ProdID == 435 || ViewBag.ProdID == 436)
            {
                 reportViewer = GenerateYieldReport3(batchNumber.Value, info3, ViewBag.ProdName);
            }
            
                
            ViewBag.ReportViewer = reportViewer;

            return View();
        }

        public ActionResult YieldByDateRange(DateTime? startDate, DateTime? endDate, int? recipeID)
        {
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.Recipes = recipeService.GetRecipes();
            

            if (startDate != null || endDate != null)
            {

                var recpName = recipeService.GetRecipe(recipeID);
                List<YieldReportItem2> info = batchService.GetYieldReportItemsByDateRange(startDate, endDate, recipeID);

                ViewBag.Count = info.Count;

                var reportViewer = GenerateYieldReportByDateRange(info, startDate, endDate, recpName.ProductName);

                ViewBag.ReportViewer = reportViewer;
            }

            return View();
        }

        public ActionResult LoadAllBatches()
        {
            batchService.LoadAllBatches();

            TempData["Success"] = "All batches loaded successfully.";
            return RedirectToAction("Index");
        }

        private string GenerateBatchNumber()
        {
            DateTime date = DateTime.Now;
            string year = DateTime.Now.ToString("yy");
            int dayOfYear = date.DayOfYear;
            int count = batchService.GetBatchCountForDay();

            string batchNumber = $"{year}{dayOfYear:D3}9{count.ToString().PadLeft(3, '0')}";

            return batchNumber;
        }

        private ReportViewer GenerateCombinedDGM(int batchNumber, List<ProductionGoods> productionInfo, List<ConsumptionGoods> consumptionInfo)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ID = "CombinedReportViewer",
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\DGMCombined.rdlc";

            // Add both data sources
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionList", productionInfo));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ConsumptionList", consumptionInfo));

            // Set parameters
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Document Goods Movement");
            ReportParameter batchNum = new ReportParameter("batchNum", batchNumber.ToString());

            reportViewer.LocalReport.SetParameters(new ReportParameter[] { genDateTime, reportName, batchNum });

            // Handle subreport processing
            reportViewer.LocalReport.SubreportProcessing += (sender, e) =>
            {
                switch (e.ReportPath)
                {
                    case "DGMProduction":
                        e.DataSources.Add(new ReportDataSource("ProductionList", productionInfo));
                        break;
                    case "DGMConsumption":
                        e.DataSources.Add(new ReportDataSource("ConsumptionList", consumptionInfo));
                        break;
                }
            };

            return reportViewer;
        }

        private ReportViewer GenerateYieldReport(int batchNumber, List<YieldReportItem> info, string prodName)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\YieldReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("YieldList", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "YieldReport");
            ReportParameter batchNum = new ReportParameter("batchNum", batchNumber.ToString());
            ReportParameter recpName = new ReportParameter("recpName", prodName);

            reportViewer.LocalReport.SetParameters(new ReportParameter[] { genDateTime, reportName, batchNum, recpName });

            return reportViewer;
        }

        private ReportViewer GenerateYieldReport2(int batchNumber, List<YieldReportItem2> info, string prodName)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\YieldReport2.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("YieldList2", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "YieldReport");
            ReportParameter batchNum = new ReportParameter("batchNum", batchNumber.ToString());
            ReportParameter recpName = new ReportParameter("recpName", prodName);

            reportViewer.LocalReport.SetParameters(new ReportParameter[] { genDateTime, reportName, batchNum, recpName });

            return reportViewer;
        }

        private ReportViewer GenerateYieldReport3(int batchNumber, List<YieldReportItem3> info, string prodName)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\YieldReport3.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("YieldList3", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "YieldReport");
            ReportParameter batchNum = new ReportParameter("batchNum", batchNumber.ToString());
            ReportParameter recpName = new ReportParameter("recpName", prodName);

            reportViewer.LocalReport.SetParameters(new ReportParameter[] { genDateTime, reportName, batchNum, recpName });

            return reportViewer;
        }

        private ReportViewer GenerateYieldReportByDateRange(List<YieldReportItem2> info, DateTime? start, DateTime? end, string recpName)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\DateRangeYieldReport2.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("YieldList2", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "YieldReport");
            ReportParameter recipeName = new ReportParameter("RecipeName", recpName);
            ReportParameter startDate = new ReportParameter("startDate", start?.ToString("yyyy-MM-dd") ?? "");
            ReportParameter endDate = new ReportParameter("endDate", end?.ToString("yyyy-MM-dd") ?? "");

            reportViewer.LocalReport.SetParameters(new ReportParameter[] { genDateTime, reportName, startDate, endDate, recipeName });

            return reportViewer;
        }
    }
}