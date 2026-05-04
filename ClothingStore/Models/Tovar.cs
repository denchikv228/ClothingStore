using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClothingStore.Models
{
    public class Tovar
    {
        public int TovarId { get; set; }

        public string Nazvanie { get; set; } = null!;

        public string? Opisanie { get; set; }

        public decimal Tsena { get; set; }

        public string? Tsvet { get; set; }

        // Делаем nullable и убираем [Required], если есть
        public string? Foto { get; set; }                     // ← было без ?

        public int? KategoriaId { get; set; }                  // ← было int без ?
        public Kategoria? Kategoria { get; set; }             // ← навигационное свойство тоже nullable

        // Если у тебя есть коллекция размеров — тоже nullable
        public List<RazmernyyRyad>? Razmery { get; set; }     // ← было без ?
    }
}