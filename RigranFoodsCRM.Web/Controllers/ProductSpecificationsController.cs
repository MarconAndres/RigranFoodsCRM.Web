
using Microsoft.AspNetCore.Mvc;
using Business;
using Entities;

namespace RigranFoodsCRM.Web.Controllers
{
    public class ProductSpecificationsController : Controller
    {
        private readonly ProductSpecificationsService _service = new ProductSpecificationsService();
        private readonly ProductMasterService _productMasterService = new ProductMasterService();
        public IActionResult Index()
        {
            LoadProductMasters();
            var Items = _service.GetAll();
            return View(Items);
        }

        private void LoadProductMasters()
        {
            var productMaster = _productMasterService.GetAll();
            ViewBag.ProductMasters = productMaster.ToDictionary(pm => pm.ID, pm => pm.Name);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadProductMasters();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductSpecifications productSpecification)
        {
            if (!productSpecification.IdProductMaster.HasValue || productSpecification.IdProductMaster.Value <= 0)
            {
                ModelState.AddModelError(nameof(productSpecification.IdProductMaster), "Please Select a Product Type.");
            }
            if (!ModelState.IsValid)
            {
                LoadProductMasters();
                return View(productSpecification);
            }
            try
            {
                _service.Insert(productSpecification);
                TempData["SuccessMessage"] = "Product Specification created successfully.";
                return RedirectToAction(nameof(Index));

            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while creating the product specification: {ex.Message}");
                LoadProductMasters();
                return View(productSpecification);
            }

            LoadProductMasters();
            return View(productSpecification);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            LoadProductMasters();
            var productSpecification = _service.GetById(id);
            if (productSpecification == null)
            {
                return NotFound();
            }
            return View(productSpecification);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ProductSpecifications productSpecification)
        {
            if (id != productSpecification.ID)
            {
                return NotFound();
            }

            if (!productSpecification.IdProductMaster.HasValue || productSpecification.IdProductMaster.Value <= 0)
            {
                ModelState.AddModelError(nameof(productSpecification.IdProductMaster), "Please Select a Product Type.");
            }

            if (!ModelState.IsValid)
            {
                LoadProductMasters();
                return View(productSpecification);
            }

            try
            {
                _service.Update(productSpecification);
                TempData["SuccessMessage"] = "Product Specification updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while updating the product specification: {ex.Message}");
                LoadProductMasters();
                return View(productSpecification);
            }
        }
    }
}
