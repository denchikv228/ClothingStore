using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClothingStore.Data;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Models;

namespace ClothingStore.Pages.Admin.Zakazy
{
    public class IndexModel : PageModel
    {
        private readonly StoreContext _context;
        public IndexModel(StoreContext context) => _context = context;

        public List<ClothingStore.Models.Zakaz> Zakazy { get; set; } = new();
        [BindProperty(SupportsGet = true)]
        public string StatusFilter { get; set; } = "all";

        public async Task OnGetAsync()
        {
            var query = _context.Zakazy
                .Include(z => z.Polzovatel)
                .Include(z => z.Pozitsii)
                    .ThenInclude(p => p.RazmernyyRyad)
                        .ThenInclude(r => r.Tovar)
                .Include(z => z.Pozitsii)
                    .ThenInclude(p => p.RazmernyyRyad)
                        .ThenInclude(r => r.Razmer)
                .OrderByDescending(z => z.DataZakaza)
                .AsQueryable();

            // Применяем фильтр по статусу, если выбран
            if (!string.IsNullOrEmpty(StatusFilter) && StatusFilter != "all")
            {
                query = query.Where(z => z.Status == StatusFilter);
            }

            Zakazy = await query.ToListAsync();
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync(int id, string status)
        {
            var zakaz = await _context.Zakazy.FindAsync(id);
            if (zakaz != null && !string.IsNullOrEmpty(status))
            {
                zakaz.Status = status;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Статус заказа #{id} изменен на \"{status}\"";
            }
            return RedirectToPage(new { StatusFilter });
        }
    }
}