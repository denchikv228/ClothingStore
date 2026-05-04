using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages.Zakaz
{
    public class MoiZakazyModel : PageModel
    {
        private readonly StoreContext _context;

        public MoiZakazyModel(StoreContext context)
        {
            _context = context;
        }

        public List<Models.Zakaz> Zakazy { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = HttpContext.Session.GetInt32("PolzovatelId");
            if (userId == null)
            {
                return;
            }

            Zakazy = await _context.Zakazy
                .Where(z => z.PolzovatelId == userId)
                .Include(z => z.Pozitsii)
                    .ThenInclude(p => p.RazmernyyRyad)
                        .ThenInclude(r => r.Tovar)
                .Include(z => z.Pozitsii)
                    .ThenInclude(p => p.RazmernyyRyad)
                        .ThenInclude(r => r.Razmer)
                .OrderByDescending(z => z.DataZakaza)
                .ToListAsync();
        }
    }
}