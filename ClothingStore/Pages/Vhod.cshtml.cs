using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages
{
    public class VhodModel : PageModel
    {
        private readonly StoreContext _context;

        public VhodModel(StoreContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Parol { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Parol))
            {
                ModelState.AddModelError(string.Empty, "Заполните все поля");
                return Page();
            }

            var user = await _context.Polzovateli
                .FirstOrDefaultAsync(u => u.Pochta == Email && u.Parol == Parol);

            if (user != null)
            {
                // ✅ Сохраняем ID и роль в сессии
                HttpContext.Session.SetInt32("PolzovatelId", user.PolzovatelId);
                HttpContext.Session.SetString("UserRole", user.Rol ?? "Пользователь");

                return RedirectToPage("/Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Неверный email или пароль");
                return Page();
            }
        }
    }
}
