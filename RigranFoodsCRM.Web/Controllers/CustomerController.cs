    using Microsoft.AspNetCore.Mvc;
using Business;
using Entities;

namespace RigranFoodsCRM.Web.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CustomerService _service = new CustomerService();
        private readonly SectorBusinessService _businessSectorService = new SectorBusinessService();
        private readonly CountryService _countryService = new CountryService();

        private void LoadBusinessSectors()
        {
            var businessSectors = _businessSectorService.GetAll();
            ViewBag.BusinessSectors = businessSectors.ToDictionary(bs => bs.ID, bs => bs.Description);
        }

        private void LoadCountries()
        {
            var countries = _countryService.GetAll();
            ViewBag.Countries = countries.ToDictionary(c => c.ID, c => c.Name);
        }

        public IActionResult Index()
        {
            LoadBusinessSectors();
            LoadCountries();
            var items = _service.GetAll();
            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadBusinessSectors();
            LoadCountries();
            return View(new Entities.Customer());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Entities.Customer customer)
        {
           if (!ModelState.IsValid)
           {
                LoadBusinessSectors();
                LoadCountries();
                return View(customer);
           }
            try
            {
                    _service.Insert(customer);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadBusinessSectors();
                LoadCountries();
                return View(customer);
            }
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            LoadBusinessSectors();
            LoadCountries();
            var customer = _service.GetById(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Entities.Customer customer)
        {
            if (id != customer.ID)
            {
                return NotFound();
            }

            try
            {
                _service.Update(customer);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadBusinessSectors();
                LoadCountries();
                return View("Edit", customer);
            }
        }
    }
}
