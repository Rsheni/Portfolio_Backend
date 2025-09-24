using Application.Interfaces; // Important: using the Application layer
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // This will make the URL /api/ping
    public class PingController : ControllerBase
    {
        private readonly IPingService _pingService;

        // The service is "injected" into the controller's constructor
        public PingController(IPingService pingService)
        {
            _pingService = pingService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var result = _pingService.GetPong();
            return Ok(result);
        }
    }
}