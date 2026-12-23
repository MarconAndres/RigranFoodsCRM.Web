using Microsoft.AspNetCore.Mvc;
using Entities;
using Business;

namespace RigranFoodsCRM.Web.Controllers
{
    public class CustomerContactController : Controller
    {
        private readonly CustomerContactService _service = new CustomerContactService();
        private readonly CustomerService _customerService = new CustomerService();

        private void LoadCustomers()
        {
            var customers = _customerService.GetAll();
            ViewBag.Customers = customers.ToDictionary(c => c.ID, c => c.Name);
        }
        public IActionResult Index()
        {
            LoadCustomers();
            var items = _service.GetAll();
            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadCustomers();
            return View(new Entities.CustomerContact());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Entities.CustomerContact customerContact)
        {
           if (!ModelState.IsValid)
            {
                    LoadCustomers();
                    return View(customerContact);
            }
            try
            {
             _service.Insert(customerContact);
             TempData["SuccesMessage"] = "Customer contact created succefully.";
             return RedirectToAction(nameof(Index));

            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while creating the customer contact: {ex.Message}");
                LoadCustomers();
                return View(customerContact);
                
            }

        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            LoadCustomers();
            var customerContact = _service.GetById(id);
            if (customerContact == null)
            {
                return NotFound();
            }
            return View(customerContact);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Entities.CustomerContact customerContact)
        {
            if (id != customerContact.ID)
            {
                return NotFound();
            }

            try
            {
                _service.Update(customerContact);
                TempData["SuccessMessage"] = "Customer contact updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while updating the customer contact: {ex.Message}");
                LoadCustomers();
                return View(customerContact);
            }
        }
    }
}
