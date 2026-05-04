using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClothingStore.Models
{
    public class Korzina
    {
        [Key, Column(Order = 0)]
        public int PolzovatelId { get; set; }
        public Polzovatel Polzovatel { get; set; } = null!;

        [Key, Column(Order = 1)]
        public int TovarId { get; set; }
        public Tovar Tovar { get; set; } = null!;

        public int Kolichestvo { get; set; }
    }
}
