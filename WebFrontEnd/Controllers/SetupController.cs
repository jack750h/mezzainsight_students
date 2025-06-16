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
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [RequiredUser]
    public class SetupController : Controller
    {
        private readonly SetupService service = new SetupService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly RecipeService recipeService = new RecipeService();

        public ActionResult Index()
        {
            return View();
        }

        #region Suppliers

        public ActionResult ListSuppliers(int idQuery = 0, string nameQuery = "",
            string addressQuery = "", string phoneQuery = "", string emailQuery = "",
            bool showOnlyEnabled = false, int page = 1, int pageSize = 10)
        {
            try
            {
                    List<Supplier> filteredSuppliers = new List<Supplier>();
                    filteredSuppliers = service.GetSuppliers();

                    nameQuery = nameQuery?.TrimStart() ?? "";
                    addressQuery = addressQuery?.TrimStart() ?? ""; 
                    phoneQuery = phoneQuery?.Trim() ?? "";
                    emailQuery = emailQuery?.Trim() ?? "";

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
            try
            {
                    service.LoadSupplierToScales();

                    TempData["Success"] = "Suppliers loaded to scales successfully.";
                    return RedirectToAction("ListSuppliers");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem loading the suppliers to scales, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());
                return RedirectToAction("ListSuppliers");
            }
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
            try {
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
        #endregion

        #region Clients

        public ActionResult ListClients(int idQuery = 0, string nameQuery = "",
            string addressQuery = "", string phoneQuery = "", string emailQuery = "",
            bool showOnlyEnabled = false, int page = 1, int pageSize = 10)
        {
            try
            {
                    List<Client> filteredClients = new List<Client>();
                    filteredClients = service.GetClients();

                    nameQuery = nameQuery?.TrimStart() ?? "";
                    addressQuery = addressQuery?.TrimStart() ?? "";
                    phoneQuery = phoneQuery?.Trim() ?? "";
                    emailQuery = emailQuery?.Trim() ?? "";

                    bool searchDone = idQuery > 0 ||
                        !string.IsNullOrEmpty(nameQuery) ||
                        !string.IsNullOrEmpty(addressQuery) ||
                        !string.IsNullOrEmpty(phoneQuery) ||
                        !string.IsNullOrEmpty(emailQuery)
                        || showOnlyEnabled;

                    ViewBag.SearchDone = searchDone;

                    if (idQuery > 0)
                    {
                        filteredClients = filteredClients.Where(c =>
                        c.ClientID == idQuery).ToList();
                    }
                    else
                    {

                        if (!string.IsNullOrEmpty(nameQuery))
                        {
                            filteredClients = filteredClients.Where(c =>
                            c.ClientName.ToLower().Contains(nameQuery.ToLower())).ToList();
                        }

                        if (!string.IsNullOrEmpty(addressQuery))
                        {
                            filteredClients = filteredClients.Where(c =>
                            c.ClientAddress.ToLower().Contains(addressQuery.ToLower())).ToList();
                        }

                        if (!string.IsNullOrEmpty(phoneQuery))
                        {
                            filteredClients = filteredClients.Where(c =>
                            c.ClientPhone.ToLower().Contains(phoneQuery.ToLower())).ToList();
                        }

                        if (!string.IsNullOrEmpty(emailQuery))
                        {
                            filteredClients = filteredClients.Where(c =>
                            c.ClientEmail.ToLower().Contains(emailQuery.ToLower())).ToList();
                        }

                        if (showOnlyEnabled)
                        {
                            filteredClients = filteredClients.Where(s =>
                            s.Enabled).ToList();
                        }
                    }
                    // Pagination
                    int totalItems = filteredClients.Count();
                    filteredClients = filteredClients.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                    ViewBag.Page = page;
                    ViewBag.PageSize = pageSize;
                    ViewBag.TotalItems = totalItems;

                    return View(new ClientFilterViewModel
                    {
                        Clients = filteredClients
                    });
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