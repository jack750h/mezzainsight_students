using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using WebFrontEnd.Models;

namespace WebFrontEnd.Controllers
{
    public class SetupController : Controller
    {
        private readonly SetupService service = new SetupService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly RecipeService recipeService = new RecipeService();

        public ActionResult Index()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        #region Suppliers

        public ActionResult ListSuppliers()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");


            return View(service.GetSuppliers());
        }

        public ActionResult CreateSupplier()
        {
            if (Session["Username"] == null )
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                return View(new Supplier());
            }
        }

        [HttpPost]
        public ActionResult CreateSupplier(Supplier info)
        {
            if (Session["Username"] == null )
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.Supplier = lookups.GetSuppliers();

                if (string.IsNullOrEmpty(info.SupplierName) || string.IsNullOrWhiteSpace(info.SupplierName) || info.SupplierName.Length > 50)
                {
                    ViewBag.Msg = "Supplier Name is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.SupplierAddress))
                {
                    info.SupplierAddress = "";
                }
                if (string.IsNullOrEmpty(info.SupplierPhone))
                {
                    info.SupplierPhone = "";
                }
                if (string.IsNullOrEmpty(info.SupplierEmail))
                {
                    info.SupplierEmail = "";
                }
                if (!service.CreateSupplier(info))
                {
                    ViewBag.Msg = "There was a problem saving that Supplier, please try again or contact your system administrators.";
                    return View(info);
                }

                return RedirectToAction("ListSuppliers");
            }
        }

        public ActionResult EditSupplier(int supplierID)
        {
            if (Session["Username"] == null )
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.Supplier = lookups.GetSuppliers();
                return View(service.GetSupplier(supplierID));
            }
        }

        [HttpPost]
        public ActionResult EditSupplier(Supplier info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.Suppliers = lookups.GetSuppliers();

                if (string.IsNullOrEmpty(info.SupplierName) || string.IsNullOrWhiteSpace(info.SupplierName) || info.SupplierName.Length > 50)
                {
                    ViewBag.Msg = "Supplier Name is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.SupplierAddress))
                {
                    info.SupplierAddress = "";
                }
                if (string.IsNullOrEmpty(info.SupplierPhone))
                {
                    info.SupplierPhone = "";
                }
                if (string.IsNullOrEmpty(info.SupplierEmail))
                {
                    info.SupplierEmail = "";
                }
                if (!service.EditSupplier(info))
                {
                    ViewBag.Msg = "There was a problem editing that Supplier, please try again or contact your system administrators.";
                    return View(info);
                }

                return RedirectToAction("ListSuppliers");
            }
        }

        public ActionResult GetSupplierDetails(int supplierID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                Supplier info = service.GetSupplier(supplierID);

                return View();
            }
        }

        [HttpPost]
        public ActionResult GetSupplierDetails(Supplier info)
        {
            if (Session["UUsername"] == null )
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(info.SupplierName) || string.IsNullOrWhiteSpace(info.SupplierName) || info.SupplierName.Length > 50)
                {
                    ViewBag.Msg = "Supplier Name is required!";
                    return View(info);
                }
                if (info.Enabled != true)
                {
                    ViewBag.Msg = "Enabled is required!";
                    return View(info);
                }
                if (!service.EditSupplier(info))
                {
                    ViewBag.Msg = "There was a problem!";
                    return View(info);
                }

                return RedirectToAction("Index", "Setup");
            }
        }
        #endregion

        #region Clients

        public ActionResult ListClients()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");


            return View(service.GetClients());
        }

        public ActionResult CreateClient()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                return View(new Client());
            }
        }

        [HttpPost]
        public ActionResult CreateClient(Client info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.Client = lookups.GetClients();

                if (string.IsNullOrEmpty(info.ClientName) || string.IsNullOrWhiteSpace(info.ClientName) || info.ClientName.Length > 50)
                {
                    ViewBag.Msg = "Client Name is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.ClientAddress))
                {
                    info.ClientAddress = "";
                }
                if (string.IsNullOrEmpty(info.ClientPhone))
                {
                    info.ClientPhone = "";
                }
                if (string.IsNullOrEmpty(info.ClientEmail))
                {
                    info.ClientEmail = "";
                }
                if (!service.CreateClient(info))
                {
                    ViewBag.Msg = "There was a problem saving that Client, please try again or contact your system administrators.";
                    return View(info);
                }

                return RedirectToAction("ListClients");
            }
        }

        public ActionResult EditClient(int ClientID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.Client = lookups.GetClients();
                return View(service.GetClient(ClientID));
            }
        }

        [HttpPost]
        public ActionResult EditClient(Client info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.Clients = lookups.GetClients();

                if (string.IsNullOrEmpty(info.ClientName) || string.IsNullOrWhiteSpace(info.ClientName) || info.ClientName.Length > 50)
                {
                    ViewBag.Msg = "Client Name is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.ClientAddress))
                {
                    info.ClientAddress = "";
                }
                if (string.IsNullOrEmpty(info.ClientPhone))
                {
                    info.ClientPhone = "";
                }
                if (string.IsNullOrEmpty(info.ClientEmail))
                {
                    info.ClientEmail = "";
                }
                if (!service.EditClient(info))
                {
                    ViewBag.Msg = "There was a problem editing that Client, please try again or contact your system administrators.";
                    return View(info);
                }

                return RedirectToAction("ListClients");
            }
        }

        public ActionResult GetClientDetails(int ClientID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                Client info = service.GetClient(ClientID);

                return View();
            }
        }

        [HttpPost]
        public ActionResult GetClientDetails(Client info)
        {
            if (Session["UUsername"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(info.ClientName) || string.IsNullOrWhiteSpace(info.ClientName) || info.ClientName.Length > 50)
                {
                    ViewBag.Msg = "Client Name is required!";
                    return View(info);
                }
                if (info.Enabled != true)
                {
                    ViewBag.Msg = "Enabled is required!";
                    return View(info);
                }
                if (!service.EditClient(info))
                {
                    ViewBag.Msg = "There was a problem!";
                    return View(info);
                }

                return RedirectToAction("Index", "Setup");
            }
        }
        #endregion

        #region Product
        public ActionResult ProductSetup()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }
                            
        public ActionResult ProductLoadToScales()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.LoadProdToScales();

            return RedirectToAction("ListProduct");

            //List<Device> device = lookups.GetScaleDevices();
            //List<ProdScaleAssingment> prodScaleAsg = lookups.GetProdScaleAsc();

            //return View(Tuple.Create(device, ));
        }

        public ActionResult ListProduct(int? productIDQuery, string productNameQuery, int? categoryQuery, string enabledQuery)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            var products = service.GetProducts();
            
            if (productIDQuery != null)
            {
                products = products.Where(prod => prod.ProductID == productIDQuery).ToList();
            }

            if (!string.IsNullOrWhiteSpace(productNameQuery))
            {
                products = products.Where(prod => prod.ProductName.ToLower().Contains(productNameQuery.ToLower())).ToList();
            }

            if (categoryQuery != null)
            {
                products = products.Where(prod => prod.ProductCategory == categoryQuery).ToList();
            }

            if (!string.IsNullOrWhiteSpace(enabledQuery))
            {
                products = products.Where(prod => prod.Enabled == (enabledQuery == "Y")).ToList();
            }

            ProductListVM vm = new ProductListVM()
            {
                ProductIDQuery = productIDQuery,
                ProductNameQuery = productNameQuery,
                CategoryQuery = categoryQuery,
                EnabledQuery = enabledQuery,

                Products = products
            };

            ViewBag.Categories = service.GetCategorys().OrderBy(o => o.ProductCategory);

            return View(vm);
        }

        public ActionResult CreateProduct()
        {
            //if (Session["Username"] == null)
            //{
            //    return RedirectToAction("NoPermission", "Login");
            //}
            //else
            {
                ViewBag.MeasurementTypes = lookups.GetMeasurementTypes();
                ViewBag.Units = recipeService.GetUnitTypes();
                ViewBag.ProdCategory = lookups.GetProductCategorys().Where(c => c.Enabled);
                return View(new Product());
            }
        }

        [HttpPost]
        public ActionResult CreateProduct(Product info)
        {
            //if (Session["Username"] == null)
            //{
            //    return RedirectToAction("NoPermission", "Login");
            //}
            //else
            {
                ViewBag.Units = recipeService.GetUnitTypes();
                ViewBag.ProdCategory = lookups.GetProductCategorys().Where(c => c.Enabled);
                ViewBag.MeasurementType = lookups.GetMeasurementTypes();

                //if (string.IsNullOrEmpty(info.ProductName) || string.IsNullOrWhiteSpace(info.ProductName) || info.ProductName.Length > 50)
                //{
                //    ViewBag.Msg = "Product Name is required.";
                //    return View(info);
                //}
                //if (string.IsNullOrEmpty(info.GroupType) || string.IsNullOrWhiteSpace(info.GroupType) || info.GroupType.Length > 50)
                //{
                //    ViewBag.Msg = "Group Type is required.";
                //    return View(info);
                //}
                //if (string.IsNullOrEmpty(info.Allergen) || string.IsNullOrWhiteSpace(info.Allergen) || info.Allergen.Length > 50)
                //{
                //    ViewBag.Msg = "Allergen is required. enter a space or N/A if none";
                //    return View(info);
                //}
                //if (string.IsNullOrEmpty(info.ProductCategory.ToString()))
                //{
                //    info.ProductCategory = 0;
                //}
                //if (string.IsNullOrEmpty(info.ProductCode))
                //{
                //    info.ProductCode = "";
                //}
                //if (string.IsNullOrEmpty(info.MeasurementType.ToString()))
                //{
                //    info.MeasurementType = 0;
                //}
                //if (string.IsNullOrEmpty(info.BBD.ToString()))
                //{
                //    info.BBD = 0;
                //}
                //if (string.IsNullOrEmpty(info.Tare.ToString()))
                //{
                //    info.Tare = 0;
                //}
                //if (string.IsNullOrEmpty(info.GroupType) || string.IsNullOrWhiteSpace(info.GroupType) || info.GroupType.Length > 50)
                //{
                //    info.GroupType = " ";
                //    ViewBag.Msg = "Group Type is required.";
                //    return View(info);
                //}
                //if (string.IsNullOrEmpty(info.Allergen) || info.Allergen.Length > 50)
                //{
                //    info.Allergen = " ";
                //    ViewBag.Msg = "Allergen is required. enter a space or N/A if none";
                //    return View(info);
                //}

                if (ModelState.IsValid)
                {
                    if (!service.CreateProduct(info))
                    {
                        ViewBag.Msg = "There was a problem saving that Product, please try again or contact your system administrators.";
                        return View(info);
                    }

                    return RedirectToAction("ListProduct");
                }

                return View(info);
            }
        }

        public ActionResult EditProduct(int? productID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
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
        }

        [HttpPost]
        public ActionResult EditProduct(Product info, string prodCategory, string measurementType)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.Units = recipeService.GetUnitTypes();
                ViewBag.ProdCategory = lookups.GetProductCategorys();
                ViewBag.MeasurementType = lookups.GetMeasurementTypes();

                //if (string.IsNullOrEmpty(info.ProductName) || string.IsNullOrWhiteSpace(info.ProductName) || info.ProductName.Length > 50)
                //{
                //    ViewBag.Msg = "Product Name is required.";
                //    return View(info);
                //}
                //if (string.IsNullOrEmpty(info.ProductCategory.ToString()))
                //{
                //    info.ProductCategory = 0;
                //}
                //if (string.IsNullOrEmpty(info.ProductCode))
                //{
                //    info.ProductCode = "";
                //}
                //if (string.IsNullOrEmpty(info.MeasurementType.ToString()))
                //{
                //    info.MeasurementType = 0;
                //}
                //if (string.IsNullOrEmpty(info.BBD.ToString()))
                //{
                //    info.BBD = 0;
                //}
                //if (string.IsNullOrEmpty(info.Tare.ToString()))
                //{
                //    info.Tare = 0;
                //}
                //if (string.IsNullOrEmpty(info.GroupType) || string.IsNullOrWhiteSpace(info.GroupType) || info.GroupType.Length > 50)
                //{
                //    info.GroupType = " ";
                //    ViewBag.Msg = "Group Type is required.";
                //    return View(info);
                //}
                //if (string.IsNullOrEmpty(info.Allergen) || info.Allergen.Length > 50)
                //{
                //    info.Allergen = " ";
                //    ViewBag.Msg = "Allergen is required. enter a space or N/A if none";
                //    return View(info);
                //}
                if (ModelState.IsValid)
                {
                    if (!service.EditProduct(info))
                    {
                        ViewBag.Msg = "There was a problem creating that Product, please try again or contact your system administrators.";
                        return View(info);
                    }

                    return RedirectToAction("EditProduct", new { productID = info.ProductID });
                }

                return View(info);
            }
        }
        #endregion

        #region Category
        public ActionResult ListCategory()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetCategorys());
        }

        public ActionResult CreateCategory()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.ProdCategory = lookups.GetProductCategorys();
                return View(new Category());
            }
        }

        [HttpPost]
        public ActionResult CreateCategory(Category info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.Category = lookups.GetProductCategorys();


                if (string.IsNullOrEmpty(info.ProductCategory) || string.IsNullOrWhiteSpace(info.ProductCategory) || info.ProductCategory.Length > 50)
                {
                    ViewBag.Msg = "Category Name is required.";
                    return View(info);
                }


                if (!service.CreateCategory(info))
                {
                    ViewBag.Msg = "There was a problem saving that Category, please try again or contact your system administrators.";
                    return View(info);
                }

                return RedirectToAction("ListCategory");
            }
        }

        public ActionResult EditCategory(int? CategoryID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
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
        }

        [HttpPost]
        public ActionResult EditCategory(Category info, string prodCategory, string measurementType)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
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
        }

        public ActionResult EnableDisableCategory(int categoryID, bool enableDisable)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }

            if (service.EnableDisableCategory(categoryID, enableDisable))
            {
                return RedirectToAction("ListCategory");
            }

            return RedirectToAction("ListCategory");
        }

        #endregion

        #region Grouping

        public ActionResult ListGrouping()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");
            ViewBag.Groups = service.GetGroups();
            return View();
        }

        [HttpPost]
        public ActionResult ListGrouping(Groups group)
           {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (ModelState.IsValid)
            {
                if (service.CreateGroup(group))
                {
                    ViewBag.SuccessMsg = $"The group {group.GroupName} has been successfully created!";
                }
            }

            ViewBag.Groups = service.GetGroups();
            return View();
        }

        public ActionResult ListGroupingInfo(int groupID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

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
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.EditGrouping(groupID, productID, value);

            return RedirectToAction("ListGroupingInfo", new { groupID, groupName });
        }

        public ActionResult AddRemoveFromGrouping(int productID, int groupID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.AddRemoveFromGroup(productID, groupID,
                !service.IsProductInGroup(productID, groupID));

            return RedirectToAction("ListGroupingInfo", new { groupID });
        }

        #endregion
    }
}