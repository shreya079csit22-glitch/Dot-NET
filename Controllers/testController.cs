using Microsoft.AspNetCore.Mvc;

namespace To_Do_2.Controllers
{
    public class textController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}