using Capitulo4ESTELA7376149.Data;
using Capitulo4ESTELA7376149.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Capitulo4ESTELA7376149.Pages.Oficinas
{
    public class IndexModel : PageModel
    {
        private readonly Capitulo4ESTELA7376149Context _context;

        public IndexModel(Capitulo4ESTELA7376149Context context)
        {
            _context = context;
        }

        public List<Oficina> Oficinas { get; set; } = new List<Oficina>();

        public async Task OnGetAsync()
        {
            Oficinas = await _context.Oficina.ToListAsync();
        }
    }
}
