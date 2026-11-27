using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using StoreInventoryWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreInventoryWeb.Data;

namespace StoreInventoryWeb.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin,Viewer")]
        public async Task<IActionResult> Index(
    string searchString,
    int? categoryId,
    string sortOrder)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            // Пошук товару за назвою
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p =>
                    p.Name.Contains(searchString));
            }

            // Фільтрація за категорією
            if (categoryId.HasValue)
            {
                query = query.Where(p =>
                    p.CategoryID == categoryId.Value);
            }

            // Сортування товарів
            switch (sortOrder)
            {
                case "name_desc":
                    query = query.OrderByDescending(p => p.Name);
                    break;

                case "price_asc":
                    query = query.OrderBy(p => p.Price);
                    break;

                case "price_desc":
                    query = query.OrderByDescending(p => p.Price);
                    break;

                case "quantity_asc":
                    query = query.OrderBy(p => p.Quantity);
                    break;

                case "quantity_desc":
                    query = query.OrderByDescending(p => p.Quantity);
                    break;

                default:
                    query = query.OrderBy(p => p.Name);
                    break;
            }

            var products = await query.ToListAsync();

            // Передаємо категорії у представлення
            ViewBag.Categories = new SelectList(
                _context.Categories,
                "CategoryID",
                "Name",
                categoryId
            );

            ViewBag.SearchString = searchString;
            ViewBag.CategoryId = categoryId;
            ViewBag.SortOrder = sortOrder;

            return View(products);
        }


        [Authorize(Roles = "Admin,Viewer")]
        public async Task<IActionResult> Statistics()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            // Загальна кількість товарів
            ViewBag.TotalProducts = products.Count;

            // Загальна кількість одиниць товару на складі
            ViewBag.TotalQuantity = products.Sum(p => p.Quantity);

            // Кількість категорій
            ViewBag.TotalCategories = await _context.Categories.CountAsync();

            // Загальна вартість усіх товарів на складі
            ViewBag.TotalValue = products.Sum(p => p.Price * p.Quantity);

            // Найдорожчий товар
            ViewBag.MostExpensive = products
                .OrderByDescending(p => p.Price)
                .FirstOrDefault();

            // Найдешевший товар
            ViewBag.Cheapest = products
                .OrderBy(p => p.Price)
                .FirstOrDefault();


            // Кількість товарів у кожній категорії
            var categoryStats = await _context.Products
                .Include(p => p.Category)
                .GroupBy(p => p.Category.Name)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    ProductCount = g.Count()
                })
                .ToListAsync();

            // Передаємо дані у представлення
            ViewBag.CategoryLabels = categoryStats
                .Select(x => x.CategoryName)
                .ToArray();

            ViewBag.CategoryCounts = categoryStats
                .Select(x => x.ProductCount)
                .ToArray();


            // Кількість одиниць товару на складі за категоріями
            var quantityStats = await _context.Products
                .Include(p => p.Category)
                .GroupBy(p => p.Category.Name)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    TotalQuantity = g.Sum(p => p.Quantity)
                })
                .ToListAsync();

            // Передаємо дані у представлення
            ViewBag.QuantityLabels = quantityStats
                .Select(x => x.CategoryName)
                .ToArray();

            ViewBag.QuantityCounts = quantityStats
                .Select(x => x.TotalQuantity)
                .ToArray();


            return View();
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(
                _context.Categories,
                "CategoryID",
                "Name"
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                var history = new ProductHistory
                {
                    UserName = User.Identity?.Name ?? "Невідомий користувач",
                    Action = "Додавання",
                    ProductName = product.Name,
                    Details = $"Додано товар. Ціна: {product.Price} грн, кількість: {product.Quantity}.",
                    Date = DateTime.Now
                };

                _context.ProductHistory.Add(history);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(
                _context.Categories,
                "CategoryID",
                "Name",
                product.CategoryID
            );

            return View(product);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(
                _context.Categories,
                "CategoryID",
                "Name",
                product.CategoryID
            );

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.ProductID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingProduct = await _context.Products.FindAsync(id);

                if (existingProduct == null)
                {
                    return NotFound();
                }

                // Зберігаємо попередні значення
                var oldName = existingProduct.Name;
                var oldPrice = existingProduct.Price;
                var oldQuantity = existingProduct.Quantity;

                // Оновлюємо товар
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Quantity = product.Quantity;
                existingProduct.CategoryID = product.CategoryID;

                // Створюємо запис історії
                var history = new ProductHistory
                {
                    UserName = User.Identity?.Name ?? "Невідомий користувач",
                    Action = "Редагування",
                    ProductName = product.Name,
                    Details = $"Назва: {oldName} → {product.Name}; " +
                              $"Ціна: {oldPrice} → {product.Price} грн; " +
                              $"Кількість: {oldQuantity} → {product.Quantity}.",
                    Date = DateTime.Now
                };

                _context.ProductHistory.Add(history);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(
                _context.Categories,
                "CategoryID",
                "Name",
                product.CategoryID
            );

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            // Створюємо запис історії перед видаленням
            var history = new ProductHistory
            {
                UserName = User.Identity?.Name ?? "Невідомий користувач",
                Action = "Видалення",
                ProductName = product.Name,
                Details = $"Видалено товар. Ціна: {product.Price} грн, кількість: {product.Quantity}.",
                Date = DateTime.Now
            };

            _context.ProductHistory.Add(history);

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}