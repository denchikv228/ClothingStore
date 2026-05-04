using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.Pages.Admin.Tovary
{
    public class IndexModel : PageModel
    {
        private readonly StoreContext _context;
        public IndexModel(StoreContext context) => _context = context;

        public List<Tovar> Tovary { get; set; } = new();

        public async Task OnGetAsync()
        {
            Tovary = await _context.Tovary
                .Include(t => t.Kategoria)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var tovar = await _context.Tovary.FindAsync(id);
            if (tovar != null)
            {
                _context.Tovary.Remove(tovar);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}