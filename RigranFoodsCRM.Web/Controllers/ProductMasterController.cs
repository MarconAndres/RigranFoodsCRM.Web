using Microsoft.AspNetCore.Mvc;
using Business;
using Entities;


namespace RigranFoodsCRM.Web.Controllers
{
    public class ProductMasterController : Controller
    {
        private readonly ProductMasterService _service = new ProductMasterService();
        private readonly ProductTypeService _productTypeService = new ProductTypeService();

        private void LoadProductTypes()
        {
            var productTypes = _productTypeService.GetAll();
            ViewBag.ProductTypes = productTypes.ToDictionary(pt => pt.ID, pt => pt.Name);
        }

        public IActionResult Index()
        {
            var Items = _service.GetAll();
            var productTypes = _productTypeService.GetAll();

            ViewBag.ProductTypes = productTypes.ToDictionary(pt => pt.ID, pt => pt.Name);

            return View(Items);
        }


        [HttpGet]
        public IActionResult Create()
        {
            LoadProductTypes();
            return View(new Entities.ProductMaster());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductMaster productMaster)
        {
            try
            {
                _service.Insert(productMaster);
                TempData["SuccessMessage"] = "Product Master created successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadProductTypes();
                return View(productMaster);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var productMaster = _service.GetById(id);
                if (productMaster == null)
                {
                    return NotFound();
                }
                LoadProductTypes();
                return View(productMaster);

            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductMaster productMaster)
        {            
            try
            {
                _service.Update(productMaster);
                TempData["SuccessMessage"] = "Product Master updated successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadProductTypes();
                return View(productMaster);
            }
        }
    }
}
