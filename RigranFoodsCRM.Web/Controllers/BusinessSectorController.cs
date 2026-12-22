using Microsoft.AspNetCore.Mvc;
using Entities;
using Business;

namespace RigranFoodsCRM.Web.Controllers
{
    public class BusinessSectorController : Controller
    {
        private readonly SectorBusinessService _service = new SectorBusinessService();
        public IActionResult Index()
        {
            var items = _service.GetAll();
            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BusinessSector sector)
        {
            if (!ModelState.IsValid)
            {
                return View(sector);
            }
            try
            {
                _service.Insert(sector);
                TempData["SuccessMessage"] = "Business Sector created successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while creating the business sector: {ex.Message}");
                return View(sector);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var sector = _service.GetById(id);
            if (sector == null)
            {
                return NotFound();
            }
            return View(sector);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, BusinessSector sector)
        {
            if (id != sector.ID)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(sector);
            }

            try
            {
                _service.Update(sector);
                TempData["SuccessMessage"] = "Business Sector updated successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while updating the business sector: {ex.Message}");
                return View(sector);
            }
        }
    }
}
