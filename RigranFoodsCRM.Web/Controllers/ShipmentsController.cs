using Microsoft.AspNetCore.Mvc;
using Business;

namespace RigranFoodsCRM.Web.Controllers
{
    public class ShipmentsController : Controller
    {
        private readonly ShipmentsService _service = new ShipmentsService();
        private readonly SalesService _salesService = new SalesService();
        private readonly ShipmentStatusService _shipmentStatusService = new ShipmentStatusService();
        private readonly ContainerTypeService _containerTypeService = new ContainerTypeService();
        private readonly PortsService _portService = new PortsService();
        private void LoadDropdowns()
        {
            ViewBag.Sales = _salesService.GetAll().ToDictionary(s => s.ID, s => s.ID.ToString());
            ViewBag.ShipmentStatuses = _shipmentStatusService.GetAll().ToDictionary(s => s.ID, s => s.Name);
            ViewBag.ContainerTypes = _containerTypeService.GetAll().ToDictionary(c => c.ID, c => c.Code);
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
            return View(new Entities.Shipments());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Entities.Shipments shipments)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(shipments);
            }
            try
            {
                _service.Insert(shipments);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadDropdowns();
                return View(shipments);
            }

        }
            [HttpGet]
            public IActionResult Edit(int id)
            {
                LoadDropdowns();
                var shipment = _service.GetById(id);
                if (shipment == null)
                {
                    return NotFound();
                }
                return View(shipment);
            }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Entities.Shipments shipment)
        {
            if (id != shipment.ID)
            {
                return NotFound();
            }
            try
            {
                _service.Update(shipment);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadDropdowns();
                return View(shipment);
            }
        }
    }
}
