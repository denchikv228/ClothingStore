using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages.Korzina
{
    public class IndexModel : PageModel
    {
        private readonly StoreContext _context;

        public IndexModel(StoreContext context)
        {
            _context = context;
        }

        public List<KorzinaItemViewModel> Tovary { get; set; } = new();
        public decimal Itogo { get; set; }

        [BindProperty] public int? DeleteTovarId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            return await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = HttpContext.Session.GetInt32("PolzovatelId");
            if (userId == null)
                return RedirectToPage("/Vhod");

            if (DeleteTovarId.HasValue)
            {
                var item = await _context.Korzina
                    .FirstOrDefaultAsync(k => k.TovarId == DeleteTovarId.Value && k.PolzovatelId == userId);

                if (item != null)
                {
                    _context.Korzina.Remove(item);
                    await _context.SaveChangesAsync();
                }
            }

            return await LoadDataAsync();
        }

        private async Task<IActionResult> LoadDataAsync()
        {
            var userId = HttpContext.Session.GetInt32("PolzovatelId");
            if (userId == null)
                return RedirectToPage("/Vhod");

            Tovary = await _context.Korzina
                .Where(k => k.PolzovatelId == userId)
                .Include(k => k.Tovar)
                .Select(k => new KorzinaItemViewModel
                {
                    TovarId = k.TovarId,
                    Nazvanie = k.Tovar.Nazvanie,
                    Tsena = k.Tovar.Tsena,
                    Kolichestvo = k.Kolichestvo,
                    Summa = k.Tovar.Tsena * k.Kolichestvo
                })
                .ToListAsync();

            Itogo = Tovary.Sum(p => p.Summa);
            return Page();
        }

        public class KorzinaItemViewModel
        {
            public int TovarId { get; set; }
            public string Nazvanie { get; set; }
            public decimal Tsena { get; set; }
            public int Kolichestvo { get; set; }
            public decimal Summa { get; set; }
        }
    }
}
