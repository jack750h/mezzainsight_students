using Microsoft.Reporting.WebForms;
using Model;
using Model.Entities;
using Newtonsoft.Json;
using Service;
using System;
using System.Collections.Generic;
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

        public ActionResult Details(string batchNumber)
        {
            if (batchNumber == null)
            {
                return RedirectToAction("Index");
            }

            var batch = batchService.GetBatchDetails(batchNumber);

            if (batch != null)
            {
                var vm = new BatchDetailsVM()
                {
                    Batch = batch,
                    BatchIngredients = batchService.GetIngredientCounts(batch.ProductID.Value, batch.RecipeQty.Value)
                };

                return View(vm);
            }

            TempData["Error"] = "Failed to find batch.";
            return RedirectToAction("Index");
        }

        [HttpPut]
        public JsonResult LockUnlockBatch (string batchNumber, bool lockUnlock)
        {
            if (batchService.LockUnlockBatch(batchNumber, lockUnlock))
            {
                var _batch = batchService.GetBatchDetails(batchNumber.ToString());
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
                return RedirectToAction("Index", "Home");
            }

            ViewBag.BatchNumber = batchNumber.Value;

            List<ConsumptionGoods> consInfo = batchService.GetDGMConsumptionByBatch(batchNumber.Value);
            List<ProductionGoods> prodInfo = batchService.GetDGMProductionByBatch(batchNumber.Value);

            if (prodInfo == null || consInfo == null)
            {
                return RedirectToAction("Index", "Home");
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

        private string GenerateBatchNumber()
        {
            DateTime date = DateTime.Now;
            string year = DateTime.Now.ToString("yy");
            int dayOfYear = date.DayOfYear;
            int count = batchService.GetBatchCountForDay();

            string batchNumber = $"{year}{dayOfYear:D3}9{count.ToString().PadLeft(3, '0')}";

            return batchNumber;
        }

        private ReportViewer GenerateProductionDGM(int batchNumber, List<ProductionGoods> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ID = "ProductionReportViewer",
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\DGMProduction.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionList", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Document Goods Movement");
            ReportParameter batchNum = new ReportParameter("batchNum", batchNumber.ToString());

            reportViewer.LocalReport.SetParameters(new ReportParameter[] { genDateTime, reportName, batchNum });


            return reportViewer;
        }

        private ReportViewer GenerateConsumptionDGM(int batchNumber, List<ConsumptionGoods> info)
        {
            ReportViewer reportViewer2 = new ReportViewer
            {
                ID = "ConsumptionReportViewer",
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer2.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\DGMConsumption.rdlc";
            reportViewer2.LocalReport.DataSources.Add(new ReportDataSource("ConsumptionList", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Document Goods Movement");
            ReportParameter batchNum = new ReportParameter("batchNum", batchNumber.ToString());

            reportViewer2.LocalReport.SetParameters(new ReportParameter[] { genDateTime, reportName, batchNum });

            return reportViewer2;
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
    }
}