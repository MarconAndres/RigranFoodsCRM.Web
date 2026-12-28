using Business;
using Microsoft.AspNetCore.Mvc;

namespace RigranFoodsCRM.Web.Controllers
{
    public class SalesController : Controller
    {
        private readonly SalesService _service = new SalesService();
        private readonly CustomerService _customerService = new CustomerService();
        private readonly ProductMasterService _productService = new ProductMasterService();
        private readonly ProductSpecificationsService _productSpecificationsService = new ProductSpecificationsService();
        private readonly StatusService _statusService = new StatusService();
        private readonly CurrencyService _currencyService = new CurrencyService();
        private readonly IncoTermService _incoTermService = new IncoTermService();
        private readonly MethodOfPaymentService _methodOfPaymentService = new MethodOfPaymentService();
        private readonly PortsService _portService = new PortsService();

        private void LoadDropdowns()
        {
            ViewBag.Customers = _customerService.GetAll().ToDictionary(c => c.ID, c => c.Name);
            ViewBag.Products = _productService.GetAll().ToDictionary(p => p.ID, p => p.Name);
            ViewBag.ProductSpecifications = _productSpecificationsService.GetAll().ToDictionary(ps => ps.ID, ps => ps.Size);
            ViewBag.Statuses = _statusService.GetAll().ToDictionary(s => s.ID, s => s.Name);
            ViewBag.Currencies = _currencyService.GetAll().ToDictionary(c => c.ID, c => c.Code);
            ViewBag.IncoTerms = _incoTermService.GetAll().ToDictionary(it => it.ID, it => it.Code);
            ViewBag.MethodOfPayment = _methodOfPaymentService.GetAll().ToDictionary(mp => mp.ID, mp => mp.Description);
            ViewBag.Ports = _portService.GetAll().ToDictionary(p => p.ID, p => p.Name);
        }
        public IActionResult Index()
        {
            LoadDropdowns();
            var items = _service.GetAll();
            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdowns();
            return View(new Entities.Sales());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Entities.Sales sales)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(sales);
            }
            try
            {
                _service.Insert(sales);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadDropdowns();
                return View(sales);
            }
        }
        [HttpGet]   
        public IActionResult Edit(int Id)
        {
            LoadDropdowns();
            var sales = _service.GetById(Id);
            if (sales == null)
            {
                return NotFound();
            }
            return View(sales);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int Id, Entities.Sales sale)
        {
            if (Id != sale.ID)
	        {
                return NotFound();    
	        }
            try
            {
                _service.Update(sale);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadDropdowns();
                return View("Edit", sale);
            }
        }

        [HttpGet]
        public IActionResult GetSpecsByProduct(int idProductMaster)
        {
            var specs = _productSpecificationsService.GetAll()
            .Where(ps => ps.IdProductMaster == idProductMaster)
            .Select(ps => new
            {
                id = ps.ID,
                text = BuildSpecificationText(ps)
            })
            .ToList();
            return Json(specs);
        }

        private static string BuildSpecificationText(Entities.ProductSpecifications ps)
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(ps.Size))
                parts.Add(ps.Size.Trim());

            if (!string.IsNullOrWhiteSpace(ps.Purity))
                parts.Add($"Purity {ps.Purity.Trim()}");

            if (!string.IsNullOrWhiteSpace(ps.Moisture))
                parts.Add($"Moisture {ps.Moisture.Trim()}");

            if (!string.IsNullOrWhiteSpace(ps.AddSpecs))
                parts.Add(ps.AddSpecs.Trim());

            return parts.Count > 0 ? string.Join(" | ", parts) : $"Spec #{ps.ID}";
        }
       
    }
}
