using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly StoreContext _context;

        public IndexModel(StoreContext context)
        {
            _context = context;
        }

        // Свойства для статистики
        public int TovaryCount { get; set; }
        public int ZakazyCount { get; set; }
        public int KategoriiCount { get; set; }
        public int PolzovateliCount { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Админ")
                return RedirectToPage("/Index");

            // Получаем статистику
            TovaryCount = await _context.Tovary.CountAsync();
            ZakazyCount = await _context.Zakazy.CountAsync();
            KategoriiCount = await _context.Kategorii.CountAsync();
            PolzovateliCount = await _context.Polzovateli.CountAsync();

            return Page();
        }
    }
}