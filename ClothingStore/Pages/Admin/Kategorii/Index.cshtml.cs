using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages.Admin.Kategorii
{
    public class IndexModel : PageModel
    {
        private readonly StoreContext _context;
        public IndexModel(StoreContext context) => _context = context;

        public List<Kategoria> Kategorii { get; set; } = new();

        [BindProperty]
        public string NewNazvanie { get; set; } = string.Empty;

        [BindProperty]
        public int EditId { get; set; }

        [BindProperty]
        public string EditNazvanie { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            await LoadCategories();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            if (!string.IsNullOrWhiteSpace(NewNazvanie))
            {
                _context.Kategorii.Add(new Kategoria { Nazvanie = NewNazvanie.Trim() });
                await _context.SaveChangesAsync();
                TempData["Success"] = "Категория успешно добавлена";
                NewNazvanie = string.Empty; // Очищаем поле
            }
            else
            {
                TempData["Error"] = "Название категории не может быть пустым";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            if (!string.IsNullOrWhiteSpace(EditNazvanie))
            {
                var kat = await _context.Kategorii.FindAsync(EditId);
                if (kat != null)
                {
                    kat.Nazvanie = EditNazvanie.Trim();
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Категория успешно обновлена";
                }
                else
                {
                    TempData["Error"] = "Категория не найдена";
                }
            }
            else
            {
                TempData["Error"] = "Название категории не может быть пустым";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var kat = await _context.Kategorii
                .Include(k => k.Tovary)
                .FirstOrDefaultAsync(k => k.KategoriaId == id);

            if (kat != null)
            {
                if (kat.Tovary?.Any() == true)
                {
                    TempData["Error"] = "Нельзя удалить категорию, в которой есть товары";
                }
                else
                {
                    _context.Kategorii.Remove(kat);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Категория успешно удалена";
                }
            }
            else
            {
                TempData["Error"] = "Категория не найдена";
            }
            return RedirectToPage();
        }

        private async Task LoadCategories()
        {
            Kategorii = await _context.Kategorii.AsNoTracking().ToListAsync();
        }
    }
}