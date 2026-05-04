using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClothingStore.Pages.Zakaz
{
    public class UspeshnoModel : PageModel
    {
        public int ZakazId { get; set; }

        public void OnGet(int zakazId)
        {
            ZakazId = zakazId;
        }
    }
}
