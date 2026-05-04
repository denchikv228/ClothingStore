namespace ClothingStore.Models;

public class RazmernyyRyad
{
    public int RazmernyyRyadId { get; set; }

    public int TovarId { get; set; }
    public Tovar Tovar { get; set; }

    public int RazmerId { get; set; }
    public Razmer Razmer { get; set; }

    public int KolichestvoNaSklade { get; set; }

    public ICollection<PozitsiyaZakaza> Pozitsii { get; set; }
}
