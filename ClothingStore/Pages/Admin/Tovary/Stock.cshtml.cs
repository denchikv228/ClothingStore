using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages.Admin.Tovary
{
    public class StockModel : PageModel
    {
        private readonly StoreContext _context;
        public StockModel(StoreContext context) => _context = context;

        public List<Tovar> Tovary { get; set; } = new();

        [BindProperty]
        public int RazmernyyRyadId { get; set; }

        [BindProperty]
        public int Kolichestvo { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // ВРЕМЕННО ЗАКОММЕНТИРУЙ ПРОВЕРКУ АДМИНА
            // if (HttpContext.Session.GetString("UserRole") != "Админ")
            // {
            //     return RedirectToPage("/Vhod");
            // }

            // ДОБАВЬ ДЛЯ ДИАГНОСТИКИ
            Console.WriteLine("Stock page accessed!");

            Tovary = await _context.Tovary
                .Include(t => t.Kategoria)
                .Include(t => t.Razmery)
                    .ThenInclude(r => r.Razmer)
                .OrderBy(t => t.Nazvanie)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateStockAsync()
        {
            if (HttpContext.Session.GetString("UserRole") != "Админ")
            {
                return RedirectToPage("/Vhod");
            }

            if (RazmernyyRyadId > 0 && Kolichestvo >= 0)
            {
                var razmernyyRyad = await _context.RazmernyeRyady
                    .Include(r => r.Tovar)
                    .Include(r => r.Razmer)
                    .FirstOrDefaultAsync(r => r.RazmernyyRyadId == RazmernyyRyadId);

                if (razmernyyRyad != null)
                {
                    var oldQuantity = razmernyyRyad.KolichestvoNaSklade;
                    razmernyyRyad.KolichestvoNaSklade = Kolichestvo;
                    await _context.SaveChangesAsync();

                    TempData["Success"] = $"Количество товара \"{razmernyyRyad.Tovar.Nazvanie}\" " +
                                         $"(размер: {razmernyyRyad.Razmer.Znachenie}) " +
                                         $"изменено: {oldQuantity} → {Kolichestvo}";
                }
                else
                {
                    TempData["Error"] = "Размер товара не найден";
                }
            }
            else
            {
                TempData["Error"] = "Некорректные данные";
            }

            return RedirectToPage();
        }
    }
}