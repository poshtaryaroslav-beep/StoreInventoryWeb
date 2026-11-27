using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreInventoryWeb.Data;

namespace StoreInventoryWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HistoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HistoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var history = await _context.ProductHistory
                .OrderByDescending(h => h.Date)
                .ToListAsync();

            return View(history);
        }
    }
}