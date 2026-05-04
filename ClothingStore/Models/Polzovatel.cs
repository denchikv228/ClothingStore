namespace ClothingStore.Models;


public class Polzovatel
{
    public int PolzovatelId { get; set; }

    public string Imya { get; set; }
    public string Parol { get; set; }
    public string Pochta { get; set; }
    public string Rol { get; set; }

    public string Gorod { get; set; }
    public string Ulitsa { get; set; }
    public string Dom { get; set; }
    public string Kvartira { get; set; }
    public string Indeks { get; set; }

    public ICollection<Zakaz> Zakazy { get; set; }
    public ICollection<Korzina> Korzina { get; set; }
}

