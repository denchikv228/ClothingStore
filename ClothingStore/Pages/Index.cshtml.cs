using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages
{
    public class IndexModel : PageModel
    {
        private readonly StoreContext _context;

        public IndexModel(StoreContext context)
        {
            _context = context;
        }

        // ВОТ ЭТО СВОЙСТВО НУЖНО БЫЛО!
        public List<Tovar> Tovary { get; set; } = new();

        public async Task OnGetAsync()
        {
            // Показываем 8 популярных товаров (можно поменять сортировку)
            Tovary = await _context.Tovary
                .Include(t => t.Kategoria)
                .OrderBy(t => t.TovarId)
                .Take(8)
                .ToListAsync();
        }
    }
}