using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo4ESTELA7376149.Pages
{
    public class IndexModel : PageModel
    {
        public string NombreVisitante { get; set; } = string.Empty;
        public void OnGet()
        {
            NombreVisitante = "Estela";
        }
    }
}
