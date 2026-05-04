namespace ClothingStore.Models;

public class Kategoria
{
    public int KategoriaId { get; set; }
    public string Nazvanie { get; set; }

    public ICollection<Tovar> Tovary { get; set; }
}
