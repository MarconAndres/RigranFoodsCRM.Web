using Microsoft.AspNetCore.Mvc;
using Business;
using Entities;
using DataAccess;

namespace RigranFoodsCRM.Web.Controllers
{
    public class ProductTypeController : Controller
    {
        private readonly ProductTypeService _service = new ProductTypeService();
        public IActionResult Index()
        {
            var productTypes = _service.GetAll();
            return View(productTypes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ProductType());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductType productType)
        {
            try
            {
                _service.Insert(productType);
                return RedirectToAction("Index");

            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Create", productType);

            }           
         
        }
    }
}
