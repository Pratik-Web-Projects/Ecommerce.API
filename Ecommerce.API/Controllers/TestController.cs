using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("API is working test!");
        }

        [HttpGet("status")]
        public IActionResult Status()
        {
            return Ok(new
            {
                status = "success",
                message = "Everything is working fine"
            });
        }

        [HttpPost]
        public IActionResult Post()
        {
            return Ok("POST API is working!");
        }
    }
}
