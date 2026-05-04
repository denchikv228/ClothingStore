namespace ClothingStore.Models;

public class Zakaz
{
    public int ZakazId { get; set; }

    public DateTime DataZakaza { get; set; }
    public string Status { get; set; }
    public decimal Stoimost { get; set; }

    public int PolzovatelId { get; set; }
    public Polzovatel Polzovatel { get; set; }

    public ICollection<PozitsiyaZakaza> Pozitsii { get; set; }
}
