using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DAL;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Controllers
{
    public class ServiceRequestController : Controller
    {
        private readonly ServiceRequestDAL _dal;

        public ServiceRequestController(ServiceRequestDAL dal)
        {
            _dal = dal;
        }

        public IActionResult Index()
        {
            var requests = _dal.GetAll();
            return View(requests);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServiceRequest request)
        {
            if (ModelState.IsValid)
            {
                _dal.Insert(request);
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        public IActionResult UpdateStatus(int id)
        {
            ViewBag.RequestId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            _dal.UpdateStatus(id, status);
            return RedirectToAction(nameof(Index));
        }
    }
}
