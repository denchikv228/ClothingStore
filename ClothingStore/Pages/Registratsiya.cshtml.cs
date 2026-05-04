using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClothingStore.Data;
using ClothingStore.Models;
using System.ComponentModel.DataAnnotations;

namespace ClothingStore.Pages
{
    public class RegistratsiyaModel : PageModel
    {
        private readonly StoreContext _context;

        public RegistratsiyaModel(StoreContext context)
        {
            _context = context;
        }

        [BindProperty]
        public RegistrationForm Form { get; set; } = new RegistrationForm();

        public string Message { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Errors.Clear();

            // Детальная проверка всех полей
            ValidateForm();

            if (Errors.Any())
            {
                Message = "Исправьте следующие ошибки:";
                IsSuccess = false;
                return Page();
            }

            // Проверяем, нет ли уже пользователя с такой почтой
            var existingUser = await _context.Polzovateli
                .FirstOrDefaultAsync(u => u.Pochta == Form.Pochta);

            if (existingUser != null)
            {
                Message = "Ошибка регистрации";
                Errors.Add("Пользователь с такой почтой уже существует");
                IsSuccess = false;
                return Page();
            }

            try
            {
                // Создаем нового пользователя
                var newUser = new Polzovatel
                {
                    Imya = Form.Imya.Trim(),
                    Pochta = Form.Pochta.Trim().ToLower(),
                    Parol = Form.Parol,
                    Gorod = Form.Gorod?.Trim() ?? "",
                    Ulitsa = Form.Ulitsa?.Trim() ?? "",
                    Dom = Form.Dom?.Trim() ?? "",
                    Kvartira = Form.Kvartira?.Trim() ?? "",
                    Indeks = Form.Indeks?.Trim() ?? "",
                    Rol = "Пользователь"
                };

                _context.Polzovateli.Add(newUser);
                await _context.SaveChangesAsync();

                Message = "Регистрация прошла успешно!";
                IsSuccess = true;
                Errors.Clear();
                Form = new RegistrationForm(); // Очищаем форму

                // Можно добавить автоматический вход после регистрации
                // HttpContext.Session.SetInt32("PolzovatelId", newUser.PolzovatelId);
                // HttpContext.Session.SetString("UserRole", newUser.Rol);
                // return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                Message = "Произошла ошибка при регистрации";
                Errors.Add($"Системная ошибка: {ex.Message}");
                IsSuccess = false;
            }

            return Page();
        }

        private void ValidateForm()
        {
            // Проверка имени
            if (string.IsNullOrWhiteSpace(Form.Imya))
            {
                Errors.Add("• Имя является обязательным полем");
            }
            else if (Form.Imya.Trim().Length < 2)
            {
                Errors.Add("• Имя должно содержать минимум 2 символа");
            }
            else if (Form.Imya.Trim().Length > 50)
            {
                Errors.Add("• Имя не должно превышать 50 символов");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(Form.Imya.Trim(), @"^[a-zA-Zа-яА-ЯёЁ\s\-]+$"))
            {
                Errors.Add("• Имя может содержать только буквы, пробелы и дефисы");
            }

            // Проверка почты
            if (string.IsNullOrWhiteSpace(Form.Pochta))
            {
                Errors.Add("• Email является обязательным полем");
            }
            else if (!IsValidEmail(Form.Pochta.Trim()))
            {
                Errors.Add("• Введите корректный email адрес (например: user@example.com)");
            }
            else if (Form.Pochta.Trim().Length > 100)
            {
                Errors.Add("• Email не должен превышать 100 символов");
            }

            // Проверка пароля
            if (string.IsNullOrWhiteSpace(Form.Parol))
            {
                Errors.Add("• Пароль является обязательным полем");
            }
            else if (Form.Parol.Length < 4)
            {
                Errors.Add("• Пароль должен содержать минимум 4 символа");
            }
            else if (Form.Parol.Length > 50)
            {
                Errors.Add("• Пароль не должен превышать 50 символов");
            }
            else if (Form.Parol.Contains(" "))
            {
                Errors.Add("• Пароль не должен содержать пробелы");
            }

            // Проверка необязательных полей (если заполнены)
            if (!string.IsNullOrWhiteSpace(Form.Gorod) && Form.Gorod.Trim().Length > 50)
                Errors.Add("• Название города не должно превышать 50 символов");

            if (!string.IsNullOrWhiteSpace(Form.Ulitsa) && Form.Ulitsa.Trim().Length > 100)
                Errors.Add("• Название улицы не должно превышать 100 символов");

            if (!string.IsNullOrWhiteSpace(Form.Dom) && Form.Dom.Trim().Length > 10)
                Errors.Add("• Номер дома не должен превышать 10 символов");

            if (!string.IsNullOrWhiteSpace(Form.Kvartira) && Form.Kvartira.Trim().Length > 10)
                Errors.Add("• Номер квартиры не должен превышать 10 символов");

            if (!string.IsNullOrWhiteSpace(Form.Indeks))
            {
                if (Form.Indeks.Trim().Length != 6 || !Form.Indeks.Trim().All(char.IsDigit))
                    Errors.Add("• Почтовый индекс должен состоять из 6 цифр");
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public class RegistrationForm
        {
            [Required(ErrorMessage = "Имя обязательно")]
            public string Imya { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email обязателен")]
            [EmailAddress(ErrorMessage = "Некорректный формат email")]
            public string Pochta { get; set; } = string.Empty;

            [Required(ErrorMessage = "Пароль обязателен")]
            public string Parol { get; set; } = string.Empty;

            public string? Gorod { get; set; }
            public string? Ulitsa { get; set; }
            public string? Dom { get; set; }
            public string? Kvartira { get; set; }
            public string? Indeks { get; set; }
        }
    }
}