using Microsoft.EntityFrameworkCore;
using StoreInventoryWeb.Data;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StoreInventoryWeb.Models;

namespace StoreInventoryWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
    ILogger<HomeController> logger,
    ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var lowStockProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Quantity <= 5)
                .OrderBy(p => p.Quantity)
                .ToListAsync();

            return View(lowStockProducts);
        }

        public IActionResult Privacy()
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
