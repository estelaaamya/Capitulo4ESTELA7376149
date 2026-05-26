using Capitulo4ESTELA7376149.Data;
using Capitulo4ESTELA7376149.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Capitulo4ESTELA7376149.Pages.Empleados
{
    public class IndexModel : PageModel
    {
        private readonly Capitulo4ESTELA7376149Context _context;

        public IndexModel(Capitulo4ESTELA7376149Context context)
        {
            _context = context;
        }

        public List<Empleado> Empleados { get; set; } = new List<Empleado>();

        public async Task OnGetAsync()
        {
            Empleados = await _context.Empleado.ToListAsync();
        }
    }
}
