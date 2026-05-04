namespace ClothingStore.Models;

public class PozitsiyaZakaza
{
    public int PozitsiyaZakazaId { get; set; }

    public int ZakazId { get; set; }
    public Zakaz Zakaz { get; set; }

    public int RazmernyyRyadId { get; set; }
    public RazmernyyRyad RazmernyyRyad { get; set; }

    public int Kolichestvo { get; set; }
    public decimal TsenaNaMomentPokupki { get; set; }
}
