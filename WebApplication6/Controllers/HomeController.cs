using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{   
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ProductsRepository.GetProductsAsync();
            return View(ProductsRepository.products);
        }

        public IActionResult Details()
        {
            return View();
        }
        public IActionResult autorization()
        {
            return View();
        }
        public IActionResult account()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult products()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
