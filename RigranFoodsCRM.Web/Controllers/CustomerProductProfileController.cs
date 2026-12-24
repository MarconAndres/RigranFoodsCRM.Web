using Microsoft.AspNetCore.Mvc;
using Entities;
using Business;

namespace RigranFoodsCRM.Web.Controllers
{
    public class CustomerProductProfileController : Controller
    {
        private readonly CustomerProductProfileService _service = new CustomerProductProfileService();
        private readonly CustomerService _customerService = new CustomerService();
        private readonly ProductMasterService _productMasterService = new ProductMasterService();
        private readonly PreferredPackagingService _preferredPackagingService = new PreferredPackagingService();
        private readonly PurchaseFrequencyService _purchaseFrequencyService = new PurchaseFrequencyService();
        private readonly PriceSensitivityService _priceSensitivityService = new PriceSensitivityService();
        private readonly QualityStandartService _qualityStandartService = new QualityStandartService();
        private void LoadCustomers()
        {
            var customers = _customerService.GetAll();
            ViewBag.Customers = customers.ToDictionary(c => c.ID, c => c.Name);
        }

        private void LoadProducts()
        {
            var products = _productMasterService.GetAll();
            ViewBag.Products = products.ToDictionary(p => p.ID, p => p.Name);
        }
        private void LoadPreferredPackagings()
        {
            var preferredPackagings = _preferredPackagingService.GetAll();
            ViewBag.PreferredPackagings = preferredPackagings.ToDictionary(p => p.ID, p => p.Name);
        }
        private void LoadPurchaseFrequencies()
        {
            var purchaseFrequencies = _purchaseFrequencyService.GetAll();
            ViewBag.PurchaseFrequencies = purchaseFrequencies.ToDictionary(p => p.ID, p => p.Name);
        }
        private void LoadPriceSensitivities()
        {
            var priceSensitivities = _priceSensitivityService.GetAll();
            ViewBag.PriceSensitivities = priceSensitivities.ToDictionary(p => p.ID, p => p.Level);
        }
        private void LoadQualityStandarts()
        {
            var qualityStandarts = _qualityStandartService.GetAll();
            ViewBag.QualityStandarts = qualityStandarts.ToDictionary(q => q.ID, q => q.Name);
        }


        public IActionResult Index()
        {
            LoadCustomers();
            LoadProducts();
            LoadPreferredPackagings();
            LoadPurchaseFrequencies();
            LoadPriceSensitivities();
            LoadQualityStandarts();

            var items = _service.GetAll();
            return View(items);
        }
        [HttpGet]
        public IActionResult Create()
        {
            LoadCustomers();
            LoadProducts();
            LoadPreferredPackagings();
            LoadPurchaseFrequencies();
            LoadPriceSensitivities();
            LoadQualityStandarts();

            return View(new Entities.CustomerProductProfile());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CustomerProductProfile model)
        {
            if (!ModelState.IsValid)
            {
                LoadCustomers();
                LoadProducts();
                LoadPreferredPackagings();
                LoadPurchaseFrequencies();
                LoadPriceSensitivities();
                LoadQualityStandarts();
                return View(model);
            }
            try
            {
                _service.Insert(model);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadCustomers();
                LoadProducts();
                LoadPreferredPackagings();
                LoadPurchaseFrequencies();
                LoadPriceSensitivities();
                LoadQualityStandarts();
                return View(model);                
            }     
        }
        [HttpGet]
        public IActionResult Edit(int IdCustomer, int IdProductMaster)
        {
            LoadCustomers();
            LoadProducts();
            LoadPreferredPackagings();
            LoadPurchaseFrequencies();
            LoadPriceSensitivities();
            LoadQualityStandarts();
            var item = _service.GetByKey(IdCustomer, IdProductMaster);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int IdCustomer, int IdProductMaster, CustomerProductProfile model)
        {
            if (IdCustomer != model.IdCustomer || IdProductMaster != model.IdProductMaster)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                LoadCustomers();
                LoadProducts();
                LoadPreferredPackagings();
                LoadPurchaseFrequencies();
                LoadPriceSensitivities();
                LoadQualityStandarts();
                return View(model);
            }

            try
            {
                _service.Update(model);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadCustomers();
                LoadProducts();
                LoadPreferredPackagings();
                LoadPurchaseFrequencies();
                LoadPriceSensitivities();
                LoadQualityStandarts();
                return View(model);
            }
        }
    }
}
