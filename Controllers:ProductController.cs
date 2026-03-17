using Microsoft.AspNetCore.Mvc;
using karlAssignment4.Models;

namespace karlAssignment4.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product model)
        {
            return View(model);
        }
    }
}