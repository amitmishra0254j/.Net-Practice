using Microsoft.AspNetCore.Mvc;

namespace Khushmendra.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class KhushmendraController : ControllerBase
    {

        [HttpGet(Name = "maaro-mujhe-maaro")]
        public IActionResult MaaroMujheMaaro()
        {
            return Ok("Earn It.");
        }
    }
}
