using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ClothingStore.Data;
using ClothingStore.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace ClothingStore.Pages.Admin.Tovary
{
    public class CreateModel : PageModel
    {
        private readonly StoreContext _context;
        private readonly IWebHostEnvironment _environment;  // Для работы с файлами (wwwroot)

        public CreateModel(StoreContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Tovar Tovar { get; set; }

        [BindProperty]
        public IFormFile FotoFile { get; set; }  // Для загрузки фото

        public List<SelectListItem> Kategorii { get; set; }

        public string Message { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Проверка роли админа
            if (HttpContext.Session.GetString("UserRole") != "Админ")
            {
                return RedirectToPage("/Vhod");  // Или на главную
            }

            // Загружаем категории для dropdown
            Kategorii = await _context.Kategorii
                .Select(c => new SelectListItem
                {
                    Value = c.KategoriaId.ToString(),
                    Text = c.Nazvanie
                })
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // 1. Сразу пишем в консоль, что мы сюда попали
            Console.WriteLine("=== OnPostAsync START ===");
            Console.WriteLine($"Tovar.Nazvanie = {Tovar?.Nazvanie}");
            Console.WriteLine($"FotoFile = {(FotoFile != null ? FotoFile.FileName : "null")}");

            // Проверка роли админа
            var role = HttpContext.Session.GetString("UserRole");
            Console.WriteLine($"UserRole = {role}");
            if (role != "Админ")
            {
                Console.WriteLine("Не админ — редирект на вход");
                return RedirectToPage("/Vhod");
            }

            // 2. Если ModelState невалидный — тоже пишем
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}");
                Console.WriteLine("ModelState НЕ валиден:");
                foreach (var err in errors) Console.WriteLine(err);

                // Перезагружаем категории, чтобы dropdown не пропал
                Kategorii = await _context.Kategorii
                    .Select(c => new SelectListItem
                    {
                        Value = c.KategoriaId.ToString(),
                        Text = c.Nazvanie
                    })
                    .ToListAsync();

                return Page();
            }

            try
            {
                // 3. Обработка фото
                if (FotoFile != null && FotoFile.Length > 0)
                {
                    var fileName = Path.GetRandomFileName() + Path.GetExtension(FotoFile.FileName);
                    var filePath = Path.Combine(_environment.WebRootPath, "img", fileName);

                    Console.WriteLine($"Сохраняем фото: {filePath}");

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await FotoFile.CopyToAsync(stream);
                    }
                    Tovar.Foto = "/img/" + fileName;
                }
                else
                {
                    Tovar.Foto = "/img/no-photo.jpg"; // или оставь null, если разрешено
                }

                Console.WriteLine("Добавляем товар в БД...");
                _context.Tovary.Add(Tovar);
                await _context.SaveChangesAsync();
                Console.WriteLine($"Товар добавлен! ID = {Tovar.TovarId}");

                return RedirectToPage("/Admin/Tovary/Index");
            }
            catch (Exception ex)
            {
                // 4. Любая ошибка — выводим в консоль
                Console.WriteLine("ОШИБКА в OnPostAsync:");
                Console.WriteLine(ex.ToString());
                Message = "Ошибка при сохранении: " + ex.Message;

                // Перезагружаем категории, чтобы снова показать форму
                Kategorii = await _context.Kategorii
                    .Select(c => new SelectListItem
                    {
                        Value = c.KategoriaId.ToString(),
                        Text = c.Nazvanie
                    })
                    .ToListAsync();

                return Page();
            }
        }
    }
}