using Microsoft.AspNetCore.Mvc;

namespace PrototypingAndTestingRotoDST.Controllers.Warehouse
{
    public class WarehouseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
