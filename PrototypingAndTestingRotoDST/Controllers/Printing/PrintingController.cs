using Microsoft.AspNetCore.Mvc;

namespace PrototypingAndTestingRotoDST.Controllers.Printing
{
    public class PrintingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
