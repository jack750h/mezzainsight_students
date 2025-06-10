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

        public ActionResult ListSuppliers(int idQuery = 0, string nameQuery = "",
            string addressQuery = "", string phoneQuery = "", string emailQuery = "",
            bool showOnlyEnabled = false, int page = 1, int pageSize = 10)
        {
            try
            {
                if (Session["Username"] != null)
                {
                    List<Supplier> filteredSuppliers = new List<Supplier>();
                    filteredSuppliers = service.GetSuppliers();

                    bool searchDone = idQuery > 0 || 
                        !string.IsNullOrEmpty(nameQuery) || 
                        !string.IsNullOrEmpty(addressQuery) || 
                        !string.IsNullOrEmpty(phoneQuery) || 
                        !string.IsNullOrEmpty(emailQuery) 
                        || showOnlyEnabled;

                    ViewBag.SearchDone = searchDone;

                    if (idQuery > 0)
                    {
                        filteredSuppliers = filteredSuppliers.Where(s => 
                        s.SupplierID == idQuery).ToList();
                    }
                    else
                    {

                        if (!string.IsNullOrEmpty(nameQuery))
                        {
                            filteredSuppliers = filteredSuppliers.Where(s => 
                            s.SupplierName.ToLower().Contains(nameQuery.ToLower())).ToList();
                        }

                        if (!string.IsNullOrEmpty(addressQuery))
                        {
                            filteredSuppliers = filteredSuppliers.Where(s =>
                            s.SupplierAddress.ToLower().Contains(addressQuery.ToLower())).ToList();
                        }

                        if (!string.IsNullOrEmpty(phoneQuery))
                        {
                            filteredSuppliers = filteredSuppliers.Where(s =>
                            s.SupplierPhone.ToLower().Contains(phoneQuery.ToLower())).ToList();
                        }

                        if (!string.IsNullOrEmpty(emailQuery))
                        {
                            filteredSuppliers = filteredSuppliers.Where(s =>
                            s.SupplierEmail.ToLower().Contains(emailQuery.ToLower())).ToList();
                        }

                        if (showOnlyEnabled)
                        {
                            filteredSuppliers = filteredSuppliers.Where(s => 
                            s.Enabled).ToList();
                        }
                    }
                    // Pagination
                    int totalItems = filteredSuppliers.Count();
                    filteredSuppliers = filteredSuppliers.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                    ViewBag.Page = page;
                    ViewBag.PageSize = pageSize;
                    ViewBag.TotalItems = totalItems;

                    return View(new SupplierFilterViewModel
                    {
                        Suppliers = filteredSuppliers
                    });
                }

                return RedirectToAction("NoPermission", "Login");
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

        public ActionResult CreateSupplier()
        {
            if (Session["Username"] == null )
                return RedirectToAction("NoPermission", "Login");
            
            return View(new Supplier());
        }

        [HttpPost]
        public ActionResult CreateSupplier(Supplier info)
        {
            try 
            {
                if (Session["Username"] != null)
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
                    ViewBag.Msg = "There was a problem creating the supplier, " +
                        "please try again or contact your system administrators.";
                    return View(info);
                }

                return RedirectToAction("ListSuppliers");
            }
                
                return RedirectToAction("NoPermission", "Login");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem creating the supplier, " +
                    "please try again or contact your system administrators.";
                Console.Write(ex.ToString());

                return View(info);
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

            return View("ListProduct", service.GetProducts());

            //List<Device> device = lookups.GetScaleDevices();
            //List<ProdScaleAssingment> prodScaleAsg = lookups.GetProdScaleAsc();

            //return View(Tuple.Create(device, ));
        }

        public ActionResult ListProduct()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetProducts());
        }

        public ActionResult CreateProduct()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.MeasurementType = lookups.GetMeasurementTypes();
                ViewBag.Units = recipeService.GetUnitTypes();
                ViewBag.ProdCategory = lookups.GetProductCategorys();
                return View(new Product());
            }
        }

        [HttpPost]
        public ActionResult CreateProduct(Product info, int prodCategory, int measurementType, int unitID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.Product = lookups.GetProducts();
                ViewBag.Units = recipeService.GetUnitTypes();
                ViewBag.ProdCategory = lookups.GetProductCategorys();
                ViewBag.MeasurementType = lookups.GetMeasurementTypes();

                info.UnitID = unitID;
                info.MeasurementType = measurementType;
                info.ProductCategory = prodCategory;

                if (string.IsNullOrEmpty(info.ProductName) || string.IsNullOrWhiteSpace(info.ProductName) || info.ProductName.Length > 50)
                {
                    ViewBag.Msg = "Product Name is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.GroupType) || string.IsNullOrWhiteSpace(info.GroupType) || info.GroupType.Length > 50)
                {
                    ViewBag.Msg = "Group Type is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Allergen) || string.IsNullOrWhiteSpace(info.Allergen) || info.Allergen.Length > 50)
                {
                    ViewBag.Msg = "Allergen is required. enter a space or N/A if none";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.ProductCategory.ToString()))
                {
                    info.ProductCategory = 0;
                }
                if (string.IsNullOrEmpty(info.ProductCode))
                {
                    info.ProductCode = "";
                }
                if (string.IsNullOrEmpty(info.MeasurementType.ToString()))
                {
                    info.MeasurementType = 0;
                }
                if (string.IsNullOrEmpty(info.BBD.ToString()))
                {
                    info.BBD = 0;
                }
                if (string.IsNullOrEmpty(info.Tare.ToString()))
                {
                    info.Tare = 0;
                }
                if (string.IsNullOrEmpty(info.GroupType) || string.IsNullOrWhiteSpace(info.GroupType) || info.GroupType.Length > 50)
                {
                    info.GroupType = " ";
                    ViewBag.Msg = "Group Type is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Allergen) || info.Allergen.Length > 50)
                {
                    info.Allergen = " ";
                    ViewBag.Msg = "Allergen is required. enter a space or N/A if none";
                    return View(info);
                }
                if (!service.CreateProduct(info))
                {
                    ViewBag.Msg = "There was a problem saving that Product, please try again or contact your system administrators.";
                    return View(info);
                }

                return RedirectToAction("ListProduct");
            }
        }

        public ActionResult EditProduct(int ProductID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.MeasurementType = lookups.GetMeasurementTypes();
                ViewBag.Units = recipeService.GetUnitTypes();
                ViewBag.ProdCategory = lookups.GetProductCategorys();
                return View(service.GetProduct(ProductID));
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
                ViewBag.Product = lookups.GetProducts();
                ViewBag.Units = recipeService.GetUnitTypes();
                ViewBag.ProdCategory = lookups.GetProductCategorys();
                ViewBag.MeasurementType = lookups.GetMeasurementTypes();

                if (string.IsNullOrEmpty(info.ProductName) || string.IsNullOrWhiteSpace(info.ProductName) || info.ProductName.Length > 50)
                {
                    ViewBag.Msg = "Product Name is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.ProductCategory.ToString()))
                {
                    info.ProductCategory = 0;
                }
                if (string.IsNullOrEmpty(info.ProductCode))
                {
                    info.ProductCode = "";
                }
                if (string.IsNullOrEmpty(info.MeasurementType.ToString()))
                {
                    info.MeasurementType = 0;
                }
                if (string.IsNullOrEmpty(info.BBD.ToString()))
                {
                    info.BBD = 0;
                }
                if (string.IsNullOrEmpty(info.Tare.ToString()))
                {
                    info.Tare = 0;
                }
                if (string.IsNullOrEmpty(info.GroupType) || string.IsNullOrWhiteSpace(info.GroupType) || info.GroupType.Length > 50)
                {
                    info.GroupType = " ";
                    ViewBag.Msg = "Group Type is required.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Allergen) || info.Allergen.Length > 50)
                {
                    info.Allergen = " ";
                    ViewBag.Msg = "Allergen is required. enter a space or N/A if none";
                    return View(info);
                }
                if (!service.EditProduct(info))
                {
                    ViewBag.Msg = "There was a problem creating that Product, please try again or contact your system administrators.";
                    return View(info);
                }

                return RedirectToAction("ListProduct");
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

        public ActionResult EditCategory(int CategoryID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.ProdCategory = lookups.GetProductCategorys();
                return View(service.GetCategory(CategoryID));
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
                ViewBag.Category = lookups.GetProductCategorys();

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
        public ActionResult ListGrouping(int groupID, string groupName)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (groupID == 0)
            {
                ViewBag.Groups = service.GetGroups();
                return View();
            }
            return RedirectToAction("ListGroupingInfo", new { groupID, groupName});
        }

        public ActionResult ListGroupingInfo(int groupID, string groupName)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");
            ViewBag.GroupID = groupID;
            ViewBag.GroupName = groupName;
            return View(service.GetGrouping(groupID));
        }


        public ActionResult Edit(int groupID, string groupName, int productID, int value)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.EditGrouping(groupID, productID, value);

            return RedirectToAction("ListGroupingInfo", new { groupID, groupName });
        }
        #endregion
    }
}