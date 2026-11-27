
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StoreInventoryWeb.Models;

namespace StoreInventoryWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();

            var userList = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                userList.Add(new UserViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? "",
                    Role = roles.FirstOrDefault() ?? "Без ролі",
                    IsMainAdmin = user.IsMainAdmin
                });
            }

            var currentUser = await _userManager.GetUserAsync(User);

            ViewBag.IsMainAdmin = currentUser?.IsMainAdmin == true;
            ViewBag.CurrentUserId = currentUser?.Id;

            return View(userList);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(string userId, string newRole)
        {
            // Перевіряємо допустимість нової ролі
            if (newRole != "None" &&
                newRole != "Admin" &&
                newRole != "Viewer")
            {
                return BadRequest();
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Unauthorized();
            }

            bool isMainAdmin = currentUser.IsMainAdmin;

            // Не дозволяємо змінювати роль головного адміністратора
            if (user.IsMainAdmin)
            {
                return BadRequest("Не можна змінювати роль головного адміністратора.");
            }

            // Забороняємо змінювати власну роль
            if (user.Id == currentUser.Id)
            {
                return BadRequest("Не можна змінювати власну роль.");
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            // Звичайний адміністратор не може керувати іншими адміністраторами
            if (!isMainAdmin &&
                (currentRoles.Contains("Admin") || newRole == "Admin"))
            {
                return BadRequest(
                    "Тільки головний адміністратор може керувати ролями адміністраторів.");
            }

            // Видаляємо попередні ролі
            var removeResult = await _userManager.RemoveFromRolesAsync(
                user, currentRoles);

            if (!removeResult.Succeeded)
            {
                return BadRequest();
            }

            // Призначаємо нову роль, якщо вона не None
            if (newRole != "None")
            {
                var addResult = await _userManager.AddToRoleAsync(user, newRole);

                if (!addResult.Succeeded)
                {
                    return BadRequest();
                }
            }

            return RedirectToAction(nameof(Index));
        }


    }
}
