using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages.Tovary
{
    public class DetailsModel : PageModel
    {
        private readonly StoreContext _context;
        public DetailsModel(StoreContext context) => _context = context;

        public Tovar Tovar { get; set; } = null!;
        public List<RazmernyyRyad> DostupnyeRazmery { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Tovar = await _context.Tovary
                .Include(t => t.Kategoria)
                .FirstOrDefaultAsync(t => t.TovarId == id);

            if (Tovar == null) return NotFound();

            DostupnyeRazmery = await _context.RazmernyeRyady
                .Include(r => r.Razmer)
                .Where(r => r.TovarId == id)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int tovarId, int kolichestvo)
        {
            Console.WriteLine($"=== ДОБАВЛЕНИЕ В КОРЗИНУ ===");
            Console.WriteLine($"TovarId: {tovarId}, Kolichestvo: {kolichestvo}");

            var userId = HttpContext.Session.GetInt32("PolzovatelId");
            Console.WriteLine($"UserId из сессии: {userId}");

            if (userId == null)
            {
                TempData["Error"] = "Сессия пользователя не установлена.";
                return RedirectToPage("/Vhod");
            }

            // Проверяем существует ли товар
            var tovar = await _context.Tovary.FindAsync(tovarId);
            if (tovar == null)
            {
                Console.WriteLine($"Товар с ID {tovarId} не найден!");
                TempData["Error"] = "Товар не найден";
                return RedirectToPage(new { id = tovarId });
            }
            Console.WriteLine($"Товар найден: {tovar.Nazvanie}");

            var existing = await _context.Korzina
                .FirstOrDefaultAsync(k => k.PolzovatelId == userId.Value && k.TovarId == tovarId);

            if (existing == null)
            {
                Console.WriteLine("Создаем новую запись в корзине");
                existing = new ClothingStore.Models.Korzina
                {
                    PolzovatelId = userId.Value,
                    TovarId = tovarId,
                    Kolichestvo = kolichestvo
                };
                _context.Korzina.Add(existing);
            }
            else
            {
                Console.WriteLine($"Обновляем существующую запись. Было: {existing.Kolichestvo}, добавляем: {kolichestvo}");
                existing.Kolichestvo += kolichestvo;
            }

            try
            {
                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"SaveChanges вернул: {result}");
                Console.WriteLine("УСПЕШНО добавлено в корзину!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ОШИБКА при сохранении: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                TempData["Error"] = "Ошибка при добавлении в корзину: " + ex.Message;
                return RedirectToPage(new { id = tovarId });
            }

            return RedirectToPage("/Korzina/Index");
        }
    }
}
