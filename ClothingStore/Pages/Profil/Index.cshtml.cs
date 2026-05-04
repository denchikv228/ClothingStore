using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;
using System.Security.Cryptography;
using System.Text;

namespace ClothingStore.Pages.Profil
{
    public class IndexModel : PageModel
    {
        private readonly StoreContext _context;

        public IndexModel(StoreContext context)
        {
            _context = context;
        }

        public Polzovatel Polzovatel { get; set; }
        public List<ZakazViewModel> Zakazy { get; set; } = new();
        public int ActiveOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int CartItemsCount { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetInt32("PolzovatelId");
            if (userId == null)
                return RedirectToPage("/Vhod");

            Polzovatel = await _context.Polzovateli.FindAsync(userId);
            if (Polzovatel == null)
                return RedirectToPage("/Vhod");

            // Получаем заказы пользователя
            Zakazy = await _context.Zakazy
                .Where(z => z.PolzovatelId == userId)
                .Include(z => z.Pozitsii)
                    .ThenInclude(p => p.RazmernyyRyad)
                        .ThenInclude(r => r.Tovar)
                .Include(z => z.Pozitsii)
                    .ThenInclude(p => p.RazmernyyRyad)
                        .ThenInclude(r => r.Razmer)
                .OrderByDescending(z => z.DataZakaza)
                .Select(z => new ZakazViewModel
                {
                    ZakazId = z.ZakazId,
                    Data = z.DataZakaza,
                    Status = z.Status,
                    Stoimost = z.Stoimost,
                    Pozitsii = z.Pozitsii.Select(p => new PozitsiyaViewModel
                    {
                        Nazvanie = p.RazmernyyRyad.Tovar.Nazvanie,
                        Razmer = p.RazmernyyRyad.Razmer.Znachenie,
                        Kolichestvo = p.Kolichestvo,
                        Tsena = p.TsenaNaMomentPokupki
                    }).ToList()
                })
                .ToListAsync();

            // Статистика
            ActiveOrders = Zakazy.Count(z => z.Status != "Выполнен" && z.Status != "Отменен");
            TotalSpent = Zakazy.Sum(z => z.Stoimost);

            // Для примера - дата регистрации (если есть поле CreatedAt)
            RegistrationDate = DateTime.Now.AddMonths(-2); // Примерная дата

            // Количество товаров в корзине
            CartItemsCount = await _context.Korzina
                .Where(k => k.PolzovatelId == userId)
                .SumAsync(k => k.Kolichestvo);

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateProfileAsync(
            string name, string email, string city, string street,
            string house, string apartment, string index)
        {
            var userId = HttpContext.Session.GetInt32("PolzovatelId");
            if (userId == null)
                return Unauthorized();

            var polzovatel = await _context.Polzovateli.FindAsync(userId);
            if (polzovatel == null)
                return NotFound();

            // Обновляем данные
            polzovatel.Imya = name;
            polzovatel.Pochta = email;
            polzovatel.Gorod = city;
            polzovatel.Ulitsa = street;
            polzovatel.Dom = house;
            polzovatel.Kvartira = apartment;
            polzovatel.Indeks = index;

            _context.Polzovateli.Update(polzovatel);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Профиль успешно обновлен!";
            return RedirectToPage();
        }

        public class ZakazViewModel
        {
            public int ZakazId { get; set; }
            public DateTime Data { get; set; }
            public string Status { get; set; }
            public decimal Stoimost { get; set; }
            public List<PozitsiyaViewModel> Pozitsii { get; set; }
        }

        public class PozitsiyaViewModel
        {
            public string Nazvanie { get; set; }
            public string Razmer { get; set; }
            public int Kolichestvo { get; set; }
            public decimal Tsena { get; set; }
        }
    }
}