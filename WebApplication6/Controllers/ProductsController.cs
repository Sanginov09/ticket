using Microsoft.AspNetCore.Mvc;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    public class ProductsController : Controller
    { 

        public async Task<IActionResult> Index()
        {
            return View();
        }
    }

}
