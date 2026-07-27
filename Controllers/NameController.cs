using Microsoft.AspNetCore.Mvc;

namespace owen_oconnell_versioncontrol.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NameController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Ok(new {Name="Owen Oconnell"});
        }
    }
}
