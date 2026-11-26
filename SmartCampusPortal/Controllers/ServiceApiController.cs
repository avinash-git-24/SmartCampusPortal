using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DAL;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceApiController : ControllerBase
    {
        private readonly ServiceRequestDAL _dal;

        public ServiceApiController(ServiceRequestDAL dal)
        {
            _dal = dal;
        }

        [HttpGet]
        public IActionResult GetRequests()
        {
            return Ok(_dal.GetAll());
        }

        [HttpPost]
        public IActionResult CreateRequest(ServiceRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _dal.Insert(request);
            return Ok("Service request created successfully");
        }

        [HttpPut("UpdateStatus/{id:int}")]
        public IActionResult UpdateStatus(int id, [FromBody] string status)
        {
            int rows = _dal.UpdateStatus(id, status);
            if (rows == 0) return NotFound();
            return Ok("Status updated successfully");
        }
    }
}
