using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        static List<Product> products = new()
        {
            new Product { Id = 1, Title = "Smartphone", Price = 10000, Quantity = 5, Category = 1 },
            new Product { Id = 2, Title = "Laptop", Price = 25000, Quantity = 3, Category = 2 },
            new Product { Id = 3, Title = "Headphones", Price = 3000, Quantity = 10, Category = 1 },
            new Product { Id = 4, Title = "Tablet", Price = 12000, Quantity = 2, Category = 3 },
            new Product { Id = 5, Title = "Smartwatch", Price = 7000, Quantity = 6, Category = 2 }
        };

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AdminPanel()
        {
            return View(products);
        }

        public IActionResult Delete(int id)
        {
            // delete logic
            var item = products.Find(x => x.Id == id);

            if (item == null)
                return NotFound(); // 404

            products.Remove(item);

            return RedirectToAction("AdminPanel");
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Products()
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
