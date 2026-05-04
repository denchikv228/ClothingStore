using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages.Tovary
{
    public class IndexModel : PageModel
    {
        private readonly StoreContext _context;

        public IndexModel(StoreContext context)
        {
            _context = context;
        }

        public IList<Tovar> Tovary { get; set; } = new List<Tovar>();
        public List<string> Categories { get; set; } = new List<string>();

        [BindProperty(SupportsGet = true)]
        public string Category { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            // Получаем все категории для фильтров
            Categories = await _context.Kategorii
                .Select(k => k.Nazvanie)
                .ToListAsync();

            var query = _context.Tovary
                .Include(t => t.Kategoria)
                .AsQueryable();

            // Фильтрация по категории
            if (!string.IsNullOrEmpty(Category) && Category != "Все товары")
            {
                query = query.Where(t => t.Kategoria != null && t.Kategoria.Nazvanie == Category);
            }

            Tovary = await query
                .OrderBy(t => t.TovarId)
                .ToListAsync();

            ViewData["CurrentCategory"] = Category;
        }
    }
}