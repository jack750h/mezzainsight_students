using Microsoft.Reporting.WebForms;
using Microsoft.ReportingServices.RdlExpressions.ExpressionHostObjectModel;
using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using Model;
using Model.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Web.UI.WebControls;
using System.Windows.Controls.Primitives;
using WebFrontEnd.Models;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AllUsersAuthorize]
    public class SetupController : Controller
    {
        private readonly SetupService service = new SetupService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly RecipeService recipeService = new RecipeService();

        private readonly ITimeZoneDateTimeProvider _timeProvider = new AtlanticDateTimeProvider();

        public ActionResult Index()
        {
            return View();
        }

        #region Suppliers

        public ActionResult ListSuppliers()
        {
            try
            {
                var suppliers = service.GetSuppliers();

                SupplierListVM vm = new SupplierListVM()
                {
                    DisplaySupplier = new Supplier(),
                    Suppliers = suppliers
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the suppliers, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());
                return View();
            }
        }

        public ActionResult SupplierLoadToScales()
        {
            service.LoadSupplierToScales();

            TempData["Success"] = "Suppliers loaded to scales successfully.";
            return RedirectToAction("ListSuppliers");
        }

        public ActionResult CreateSupplier()
        {
            return View(new Supplier());
        }

        [HttpPost]
        public ActionResult CreateSupplier(Supplier info)
        {
            try
            {
                ModelHelpers.ReplaceNullStringsWithEmpty(info);

                info = service.CreateSupplier(info);

                if (info.Errors.Count == 0)
                {
                    TempData["Success"] = "Supplier created successfully.";
                    return RedirectToAction("ListSuppliers");
                }

                return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem creating the supplier, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
        }

        public ActionResult EditSupplier(int supplierID)
        {
            try
            {
                return View(service.GetSupplier(supplierID));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the supplier, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return RedirectToAction("ListSuppliers");
            }
        }

        [HttpPost]
        public ActionResult EditSupplier(Supplier info)
        {
            try
            {
                ModelHelpers.ReplaceNullStringsWithEmpty(info);

                info = service.EditSupplier(info);

                if (info.Errors.Count == 0)
                {
                    TempData["Success"] = "Supplier edited successfully.";
                    return RedirectToAction("ListSuppliers");
                }

                return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem editing the supplier, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
        }

        [HttpPut]
        public JsonResult EnableDisableSupplier(int supplierID, bool enableDisable)
        {
            if (service.EnableDisableSupplier(supplierID, enableDisable))
            {
                var _supplier = service.GetSupplier(supplierID);
                return Json(_supplier);
            }

            var errorResponse = new
            {
                Success = false,
                Message = "Failed to update supplier status."
            };

            Response.StatusCode = 500;
            return Json(errorResponse, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Clients

        public ActionResult ListClients()
        {
            try
            {
                var clients = service.GetClients();

                ClientListVM vm = new ClientListVM()
                {
                    DisplayClient = new Client(),
                    Clients = clients
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the clients, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());
                return View();
            }
        }

        public ActionResult CreateClient()
        {
            return View(new Client());
        }

        [HttpPost]
        public ActionResult CreateClient(Client info)
        {
            try
            {
                ModelHelpers.ReplaceNullStringsWithEmpty(info);

                info = service.CreateClient(info);

                if (info.Errors.Count == 0)
                {
                    TempData["Success"] = "Client created successfully.";
                    return RedirectToAction("ListClients");
                }

                return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem creating the client, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
        }

        public ActionResult EditClient(int clientID)
        {
            try
            {
                return View(service.GetClient(clientID));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the client, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return RedirectToAction("ListClients");
            }
        }

        [HttpPost]
        public ActionResult EditClient(Client info)
        {
            try
            {
                ModelHelpers.ReplaceNullStringsWithEmpty(info);

                info = service.EditClient(info);

                if (info.Errors.Count == 0)
                {
                    TempData["Success"] = "Client edited successfully.";
                    return RedirectToAction("ListClients");
                }

                return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem editing the client, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
        }
        #endregion

        #region Product
        public ActionResult ProductSetup()
        {
            return View();
        }

        public ActionResult ProductLoadToScales()
        {
            service.LoadProdToScales();

            TempData["Success"] = "Products loaded to scales successfully.";
            return RedirectToAction("ListProduct");
        }

        public ActionResult ListProduct()
        {
            try
            {
                var products = service.GetProducts();

                ProductListVM vm = new ProductListVM()
                {
                    DisplayProduct = new Product(),
                    Products = products
                };

                ViewBag.Categories = lookups.GetProductCategorys();

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the products, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());
                return View();
            }
        }

        public ActionResult ProductListReport()
        {
            List<Product> info = service.GetProducts();

            if (info == null)
            {
                return RedirectToAction("ListProducts", "Setup");
            }

            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateProdReport(info);

            return View();
        }

        public ActionResult CreateProduct()
        {
            ViewBag.MeasurementType = lookups.GetMeasurementTypes();
            ViewBag.Units = recipeService.GetUnitTypes();
            ViewBag.ProdCategory = lookups.GetProductCategorys().Where(c => c.Enabled);
            var product = new Product();
            product.Traceable = true;

            return View(product);
        }

        [HttpPost]
        public ActionResult CreateProduct(Product info, string selectedGroups)
        {
            ViewBag.Units = recipeService.GetUnitTypes();
            ViewBag.ProdCategory = lookups.GetProductCategorys().Where(c => c.Enabled);
            ViewBag.MeasurementType = lookups.GetMeasurementTypes();

            if (ModelState.IsValid)
            {
                int newProductID = service.CreateProduct(info);

                if (newProductID == -1)
                {
                    TempData["Error"] = "Failed to create product.";
                    return View(info);
                }

                List<int> selectedGroupIDs = new List<int>();

                if (selectedGroups.Length > 0)
                {
                    selectedGroupIDs = selectedGroups.Split(',')
                    .Select(id => int.Parse(id)).ToList();
                }

                foreach (var selected in selectedGroupIDs)
                {
                    service.EditGrouping(selected, newProductID, 1);
                }

                TempData["Success"] = $"New Product: {info.ProductName} was successfully created!";
                return RedirectToAction("ListProduct");
            }

            return View(info);
        }

        public ActionResult EditProduct(int? productID)
        {
            if (productID == null)
            {
                return RedirectToAction("ListProduct");
            }

            ViewBag.MeasurementType = lookups.GetMeasurementTypes();
            ViewBag.Units = recipeService.GetUnitTypes();
            ViewBag.ProdCategory = lookups.GetProductCategorys();
            return View(service.GetProduct(productID.Value));
        }

        [HttpPost]
        public ActionResult EditProduct(Product info, string selectedGroups)
        {
            ViewBag.Units = recipeService.GetUnitTypes();
            ViewBag.ProdCategory = lookups.GetProductCategorys();
            ViewBag.MeasurementType = lookups.GetMeasurementTypes();

            if (ModelState.IsValid)
            {
                if (!service.EditProduct(info))
                {
                    TempData["Error"] = $"Failed to edit product #{info.ProductID}: {info.ProductName}.";
                    return View(info);
                }

                List<int> selectedGroupIDs = new List<int>();

                if (selectedGroups.Length > 0)
                {
                    selectedGroupIDs = selectedGroups.Split(',')
                    .Select(id => int.Parse(id)).ToList();
                }

                List<int> existingGroupings = service.GetGroupsByProduct(info.ProductID)
                    .Select(grp => grp.GroupID).ToList();

                foreach (var selected in selectedGroupIDs)
                {
                    if (existingGroupings.IndexOf(selected) == -1)
                    {
                        service.EditGrouping(selected, info.ProductID, 1);
                    }
                }

                foreach (var existing in existingGroupings)
                {
                    if (selectedGroupIDs.IndexOf(existing) == -1)
                    {
                        service.EditGrouping(existing, info.ProductID, 0);
                    }
                }

                TempData["Success"] = $"Product #{info.ProductID}: {info.ProductName} was successfully edited!";
                return RedirectToAction("ListProduct");
            }

            return View(info);
        }

        public ActionResult DeleteProduct(int? productID)
        {
            if (productID == null)
            {
                return RedirectToAction("ListProduct", "Setup");
            }

            var product = service.GetProduct(productID.Value);

            var user = User.Identity;

            if (user != null && service.DeleteProduct(productID.Value, user.Name))
            {
                TempData["Success"] = $"Product #{productID.Value}: {product.ProductName} was successfully deleted.";
            }
            else
            {
                TempData["Error"] = $"Failed to delete product #{productID.Value}: {product.ProductName}.";
            }

            return RedirectToAction("ListProduct", "Setup");
        }

        public ActionResult EnableDisableProduct(int? productID, bool enableDisable)
        {
            if (productID != null)
            {
                var product = service.GetProduct(productID.Value);

                if (product != null)
                {
                    if (service.EnableDisableProduct(productID.Value, enableDisable))
                    {
                        TempData["Success"] = $"Product #{productID.Value}: {product.ProductName} was successfully " + (enableDisable ? "enabled" : "disabled") + "!";
                    }
                    else
                    {
                        TempData["Error"] = $"Failed to" + (enableDisable ? "enable" : "disable") + $"product #{productID.Value}: {product.ProductName}.";
                    }
                }
            }

            return RedirectToAction("ListProduct");
        }

        [HttpGet]
        public JsonResult LoadProductList(int? productID, string productName, char? enabled)
        {
            var products = service.GetProducts();

            if (productID != null)
            {
                products = products.Where(p => p.ProductID == productID.Value).ToList();
            }

            if (productName != null && productName.Trim().Length > 0)
            {
                products = products.Where(p => p.ProductName.ToLower().Contains(productName.ToLower())).ToList();
            }

            if (enabled != null)
            {
                products = products.Where(p => p.Enabled == (enabled.ToString().ToLower() == "y")).ToList();
            }
            
            return Json(products, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetGroups(List<Groups> allGroups, List<Groups> selectedGroups, string query)
        {
            var groups = new List<Groups>();

            if (allGroups == null || allGroups.Count == 0)
            {
                groups = service.GetGroups();
            }
            else
            {
                groups = allGroups;
            }

            if (query != null && query.Length > 0)
            {
                groups = groups.Where(g => g.GroupName.ToLower().Contains(query.ToLower())).ToList();
            }

            return Json(groups.OrderBy(g => g.GroupName),
                JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetGroupsByProduct(int productID)
        {
            var groups = service.GetGroupsByProduct(productID);

            return Json(groups, JsonRequestBehavior.AllowGet);
        }

        [HttpPut]
        public JsonResult EnableDisableProduct(int productID, bool enableDisable)
        {
            if (service.EnableDisableProduct(productID, enableDisable))
            {
                var _product = service.GetProduct(productID);
                return Json(_product);
            }

            var errorResponse = new
            {
                Success = false,
                Message = "Failed to update product status."
            };

            Response.StatusCode = 500;
            return Json(errorResponse, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Category
        public ActionResult ListCategory()
        {
            try
            {
                var categories = service.GetCategorys();

                CategoryListVM vm = new CategoryListVM()
                {
                    DisplayCategory = new Category(),
                    Categories = categories
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the suppliers, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());
                return View();
            }
        }

        public ActionResult CreateCategory()
        {
            ViewBag.ProdCategory = lookups.GetProductCategorys();
            return View(new Category());
        }

        //[HttpPost]
        //public ActionResult CreateCategory(Category info)
        //{
        //    ViewBag.Category = lookups.GetProductCategorys();


        //    if (string.IsNullOrEmpty(info.ProductCategory) || string.IsNullOrWhiteSpace(info.ProductCategory) || info.ProductCategory.Length > 50)
        //    {
        //        ViewBag.Msg = "Category Name is required.";
        //        return View(info);
        //    }


        //    if (service.CreateCategory(info) == 0)
        //    {
        //        ViewBag.Msg = "There was a problem saving that Category, please try again or contact your system administrators.";
        //        return View(info);
        //    }

        //    return RedirectToAction("ListCategory");
        //}

        public ActionResult EditCategory(int? CategoryID)
        {
            if (CategoryID == null)
            {
                return RedirectToAction("ListCategory");
            }

            var category = service.GetCategory(CategoryID.Value);

            if (category == null)
            {
                return RedirectToAction("ListCategory");
            }

            ViewBag.ProdCategory = lookups.GetProductCategorys();
            return View(category);
        }

        [HttpPost]
        public ActionResult EditCategory(Category info, string prodCategory, string measurementType)
        {
            ViewBag.Category = lookups.GetProductCategorys().Where(c => c.Enabled);

            if (string.IsNullOrEmpty(info.ProductCategory) || string.IsNullOrWhiteSpace(info.ProductCategory) || info.ProductCategory.Length > 50)
            {
                ViewBag.Msg = "Category Name is required.";
                return View(info);
            }
            if (!service.EditCategory(info))
            {
                ViewBag.Msg = "There was a problem creating that Category, please try again or contact your system administrators.";
                return View(info);
            }

            return RedirectToAction("ListCategory");
        }

        //public ActionResult EnableDisableCategory(int categoryID, bool enableDisable)
        //{
        //    if (service.EnableDisableCategory(categoryID, enableDisable))
        //    {
        //        return RedirectToAction("ListCategory");
        //    }

        //    return RedirectToAction("ListCategory");
        //}

        [HttpGet]
        public JsonResult LoadCategoryList()
        {
            var categories = service.GetCategorys();

            return Json(categories, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult CreateCategory(Category category)
        {
            if (!ModelState.IsValid)
            {
                Response.StatusCode = 500;
                return PartialView("_CreateCategoryForm", category);
            }

            category.Enabled = true;

            int newCategoryID = service.CreateCategory(category);
            if (newCategoryID != -1)
            {
                TempData["Success"] = $"New Category #{newCategoryID}: {category.ProductCategory} was successfully created!";
            }
            else
            {
                TempData["Error"] = "Failed to create Category.";
            }

            return RedirectToAction("ListCategory");
        }

        [HttpPut]
        public JsonResult EnableDisableCategory(int categoryID, bool enableDisable)
        {
            if (service.EnableDisableCategory(categoryID, enableDisable))
            {
                var _category = service.GetCategory(categoryID);
                return Json(_category);
            }

            var errorResponse = new
            {
                Success = false,
                Message = "Failed to update category status."
            };

            Response.StatusCode = 500;
            return Json(errorResponse, JsonRequestBehavior.AllowGet);
        }

        [HttpPut]
        public JsonResult DeleteCategory(int categoryID, string username)
        {
            if (service.DeleteCategory(categoryID, username))
            {
                var _category = service.GetCategory(categoryID);
                return Json(_category);
            }

            var errorResponse = new
            {
                Success = false,
                Message = "Failed to delete category."
            };

            Response.StatusCode = 500;
            return Json(errorResponse, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Grouping

        public ActionResult ListGrouping()
        {
            ViewBag.Groups = service.GetGroups();
            return View();
        }

        //[HttpPost]
        //public ActionResult ListGrouping(Groups group)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        if (service.CreateGroup(group))
        //        {
        //            ViewBag.SuccessMsg = $"The group {group.GroupName} has been successfully created!";
        //        }
        //    }

        //    ViewBag.Groups = service.GetGroups();
        //    return View();
        //}

        [HttpPost]
        public ActionResult ListGrouping(string groupName)
        {
            if (ModelState.IsValid)
            {
                if (service.CreateGroup(groupName))
                {
                    ViewBag.SuccessMsg = $"The group {groupName} has been successfully created!";
                }
            }

            ViewBag.Groups = service.GetGroups();
            return View();
        }

        public ActionResult ListGroupingInfo(int groupID)
        {
            if (groupID == 0)
                return RedirectToAction("ListGrouping");

            var group = service.GetGroup(groupID);

            if (group == null)
                return RedirectToAction("ListGrouping");

            var vm = new GroupingListVM()
            {
                Group = group,
                Groupings = service.GetGrouping(group.GroupID)
            };

            return View(vm);
        }

        public ActionResult Edit(int groupID, string groupName, int productID, int value)
        {
            service.EditGrouping(groupID, productID, value);

            return RedirectToAction("ListGroupingInfo", new { groupID, groupName });
        }

        public ActionResult AddRemoveFromGrouping(int productID, int groupID)
        {
            service.AddRemoveFromGroup(productID, groupID,
                !service.IsProductInGroup(productID, groupID));

            return RedirectToAction("ListGroupingInfo", new { groupID });
        }

        #endregion
        private ReportViewer GenerateProdReport(List<Product> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            Debug.WriteLine(info.Count);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductListReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductList", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", _timeProvider.NowInAtlantic().ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", "Product List");
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }

    }
}