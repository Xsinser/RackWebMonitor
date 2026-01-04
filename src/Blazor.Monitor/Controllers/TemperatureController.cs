using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blazor.Monitor.Controllers
{
    [ApiController]
    public class TemperatureController : Controller
    {
        [HttpGet]
        [Route("/api/temperature/get-temp")]
        public IActionResult GetTemp()
        {
           
            return Ok(1);
        }
    }
}
