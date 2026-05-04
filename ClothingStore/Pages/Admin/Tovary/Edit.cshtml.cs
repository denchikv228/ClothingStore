using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;

namespace ClothingStore.Pages.Admin.Tovary
{
    public class EditModel : PageModel
    {
        private readonly StoreContext _context;
        private readonly IWebHostEnvironment _env;

        public EditModel(StoreContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty] public Tovar Tovar { get; set; } = new();
        [BindProperty] public IFormFile? FotoFile { get; set; }
        public SelectList Kategorii { get; set; } = null!;

        // ДОБАВИТЬ ЭТО СВОЙСТВО
        [TempData]
        public string Message { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Админ")
                return RedirectToPage("/Vhod");

            Tovar = await _context.Tovary.FirstOrDefaultAsync(t => t.TovarId == id);
            if (Tovar == null) return NotFound();

            Kategorii = new SelectList(
                await _context.Kategorii
                    .Select(k => new { k.KategoriaId, k.Nazvanie })
                    .ToListAsync(),
                "KategoriaId", "Nazvanie", Tovar.KategoriaId);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (HttpContext.Session.GetString("UserRole") != "Админ")
                return RedirectToPage("/Vhod");

            if (!ModelState.IsValid)
            {
                // ДОБАВИТЬ СООБЩЕНИЕ ОБ ОШИБКЕ
                Message = "Пожалуйста, исправьте ошибки в форме";

                Kategorii = new SelectList(
                    await _context.Kategorii
                        .Select(k => new { k.KategoriaId, k.Nazvanie })
                        .ToListAsync(),
                    "KategoriaId", "Nazvanie", Tovar.KategoriaId);
                return Page();
            }

            // КЛЮЧЕВОЕ ИСПРАВЛЕНИЕ: загружаем текущий товар из БД
            var tovarInDb = await _context.Tovary.FirstOrDefaultAsync(t => t.TovarId == Tovar.TovarId);
            if (tovarInDb == null)
            {
                Message = "Товар не найден";
                return Page();
            }

            // Обновляем только текстовые поля
            tovarInDb.Nazvanie = Tovar.Nazvanie;
            tovarInDb.Opisanie = Tovar.Opisanie;
            tovarInDb.Tsena = Tovar.Tsena;
            tovarInDb.Tsvet = Tovar.Tsvet;
            tovarInDb.KategoriaId = Tovar.KategoriaId;

            // ЕСЛИ пользователь загрузил новое фото — заменяем
            if (FotoFile != null && FotoFile.Length > 0)
            {
                // Проверяем тип файла
                if (!FotoFile.ContentType.StartsWith("image/"))
                {
                    Message = "Пожалуйста, загрузите файл изображения";
                    Kategorii = new SelectList(
                        await _context.Kategorii
                            .Select(k => new { k.KategoriaId, k.Nazvanie })
                            .ToListAsync(),
                        "KategoriaId", "Nazvanie", Tovar.KategoriaId);
                    return Page();
                }

                // Удаляем старое фото (по желанию)
                if (!string.IsNullOrEmpty(tovarInDb.Foto))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, tovarInDb.Foto.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var fileName = Path.GetRandomFileName() + Path.GetExtension(FotoFile.FileName);
                var path = Path.Combine(_env.WebRootPath, "img", fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await FotoFile.CopyToAsync(stream);

                tovarInDb.Foto = "/img/" + fileName;
            }
            // ИНАЧЕ — ОСТАВЛЯЕМ СТАРОЕ ФОТО БЕЗ ИЗМЕНЕНИЙ

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Товар успешно обновлен";
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                Message = $"Ошибка при сохранении: {ex.Message}";
                Kategorii = new SelectList(
                    await _context.Kategorii
                        .Select(k => new { k.KategoriaId, k.Nazvanie })
                        .ToListAsync(),
                    "KategoriaId", "Nazvanie", Tovar.KategoriaId);
                return Page();
            }
        }
    }
}