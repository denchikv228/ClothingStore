namespace ClothingStore.Models;

public class Razmer
{
    public int RazmerId { get; set; }
    public string Znachenie { get; set; }

    public ICollection<RazmernyyRyad> Razmery { get; set; }
}
