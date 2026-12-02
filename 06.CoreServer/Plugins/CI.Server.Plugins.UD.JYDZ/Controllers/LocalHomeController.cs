using Microsoft.AspNetCore.Mvc;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    public class LocalHomeController : ControllerBase
    {
        [HttpGet("/")]
        public IActionResult Index()
        {
            return Redirect("/swagger/index.html");
        }
    }
}
