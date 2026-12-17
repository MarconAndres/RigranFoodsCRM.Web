using Microsoft.AspNetCore.Mvc;
using Business;
using Entities;

namespace RigranFoodsCRM.Web.Controllers
{
    public class PortsController : Controller
    {
        public IActionResult Index()
        {
            var portsService = new PortsService();
            var ports = portsService.GetAll();

            var countriesService = new CountryService();
            var countries = countriesService.GetAll();

            ViewBag.Countries = countries.ToDictionary(c => c.ID, c => c.Name); ;

            return View(ports);
        }

        private void LoadCountriesViewBag()
        {
            var countriesService = new CountryService();
            var countries = countriesService.GetAll();
            ViewBag.Countries = countries.ToDictionary(c => c.ID, c => c.Name);
        }

        [HttpGet]
        public IActionResult Insert()
        {
            LoadCountriesViewBag();
            return View(new Entities.Ports());
        }

        [HttpPost]
        public IActionResult Insert(Ports port)
        {
            try
            {
                var portService = new PortsService();
                portService.Insert(port);

                return RedirectToAction(nameof(Index));

            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadCountriesViewBag();
                return View("Insert", port);

            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Ports port)
        {
            try
            {
                var portService = new PortsService();
                portService.Insert(port);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadCountriesViewBag();
                return View("Insert", port);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var portService = new PortsService();
            var port = portService.GetById(id);

            if (port == null)
            {
                return NotFound();
            }

            LoadCountriesViewBag();
            return View(port);
        }

        [HttpPost]
        public IActionResult Edit(Ports port)
        {
            try
            {
                var portService = new PortsService();
                portService.Update(port);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadCountriesViewBag();
                return View(port);
            }
        }
    }
}
