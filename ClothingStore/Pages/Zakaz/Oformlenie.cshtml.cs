using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages.Zakaz
{
    public class OformlenieModel : PageModel
    {
        private readonly StoreContext _context;

        public OformlenieModel(StoreContext context)
        {
            _context = context;
        }

        // модель для отображения позиции корзины + список доступных размеров
        public class CartItemWithSizes
        {
            public int TovarId { get; set; }
            public string Nazvanie { get; set; } = "";
            public decimal Tsena { get; set; }
            public int Kolichestvo { get; set; }
            public List<RazmernyyRyad> AvailableSizes { get; set; } = new();
        }

        public List<CartItemWithSizes> Items { get; set; } = new();
        public decimal Itogo { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetInt32("PolzovatelId");
            if (userId == null) return RedirectToPage("/Vhod");

            var korzItems = await _context.Korzina
                .Where(k => k.PolzovatelId == userId)
                .Include(k => k.Tovar)
                .ToListAsync();

            if (!korzItems.Any())
            {
                Items = new List<CartItemWithSizes>();
                Itogo = 0;
                return Page();
            }

            foreach (var k in korzItems)
            {
                var sizes = await _context.RazmernyeRyady
                    .Include(r => r.Razmer)
                    .Where(r => r.TovarId == k.TovarId)
                    .ToListAsync();

                Items.Add(new CartItemWithSizes
                {
                    TovarId = k.TovarId,
                    Nazvanie = k.Tovar.Nazvanie,
                    Tsena = k.Tovar.Tsena,
                    Kolichestvo = k.Kolichestvo,
                    AvailableSizes = sizes
                });
            }

            Itogo = Items.Sum(i => i.Tsena * i.Kolichestvo);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = HttpContext.Session.GetInt32("PolzovatelId");
            if (userId == null) return RedirectToPage("/Vhod");

            var korzItems = await _context.Korzina
                .Where(k => k.PolzovatelId == userId)
                .Include(k => k.Tovar)
                .ToListAsync();

            if (!korzItems.Any())
            {
                TempData["Error"] = "Ваша корзина пуста";
                return RedirectToPage("/Korzina/Index");
            }

            var zakaz = new ClothingStore.Models.Zakaz
            {
                PolzovatelId = userId.Value,
                DataZakaza = DateTime.Now,
                Status = "Оформлен",
                Stoimost = 0m,
                Pozitsii = new List<PozitsiyaZakaza>()
            };

            var errors = new List<string>();
            decimal total = 0m;
            int addedPositions = 0;

            foreach (var item in korzItems)
            {
                // читаем выбранный размер из формы
                var formKey = $"selectedSize_{item.TovarId}";
                var selectedValue = Request.Form[formKey].FirstOrDefault();

                if (string.IsNullOrWhiteSpace(selectedValue) || !int.TryParse(selectedValue, out var selectedRazmernyyRyadId))
                {
                    errors.Add($"Не выбран размер для товара \"{item.Tovar.Nazvanie}\"");
                    continue;
                }

                // проверяем, что размер соответствует товару и есть на складе
                var ryad = await _context.RazmernyeRyady
                    .Include(r => r.Razmer)
                    .FirstOrDefaultAsync(r => r.RazmernyyRyadId == selectedRazmernyyRyadId && r.TovarId == item.TovarId);

                if (ryad == null)
                {
                    errors.Add($"Для товара \"{item.Tovar.Nazvanie}\" выбран недоступный размер.");
                    continue;
                }

                if (ryad.KolichestvoNaSklade < item.Kolichestvo)
                {
                    errors.Add($"Недостаточно товара \"{item.Tovar.Nazvanie}\" в размере {ryad.Razmer.Znachenie}. Доступно {ryad.KolichestvoNaSklade}, нужно {item.Kolichestvo}.");
                    continue;
                }

                // создаём позицию заказа
                var poz = new PozitsiyaZakaza
                {
                    RazmernyyRyadId = ryad.RazmernyyRyadId,
                    Kolichestvo = item.Kolichestvo,
                    TsenaNaMomentPokupki = item.Tovar.Tsena
                };

                zakaz.Pozitsii.Add(poz);

                // уменьшаем склад
                ryad.KolichestvoNaSklade -= item.Kolichestvo;

                total += item.Tovar.Tsena * item.Kolichestvo;
                addedPositions++;
            }

            if (addedPositions == 0)
            {
                TempData["Error"] = errors.Any() ? $"Не удалось оформить заказ: {string.Join("; ", errors)}" : "Не удалось оформить заказ.";
                return RedirectToPage("/Korzina/Index");
            }

            zakaz.Stoimost = total;

            // сохраняем заказ и позиции
            _context.Zakazy.Add(zakaz);

            // удаляем элементы корзины
            _context.Korzina.RemoveRange(korzItems);

            await _context.SaveChangesAsync();

            // формируем сообщения пользователю
            if (errors.Any())
            {
                TempData["Warning"] = $"Заказ оформлен с оговорками: {string.Join("; ", errors)}";
            }
            else
            {
                TempData["Success"] = "Заказ успешно оформлен!";
            }

            // перенаправляем на профиль или страницу детализации заказа
            return RedirectToPage("/Zakaz/Uspeshno", new { zakazId = zakaz.ZakazId });
        }
    }
}
