using Microsoft.AspNetCore.Mvc;

namespace net_mvc.Controllers.AccountController
{
    [Route("auth")]
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/Auth/Index.cshtml");
        }
    }
}