using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Capitulo4ESTELA7376149.Data;
using Capitulo4ESTELA7376149.Models;

namespace Capitulo4ESTELA7376149.Pages
{
    public class CrearEmpleadosModel : PageModel
    {
        private readonly Capitulo4ESTELA7376149.Data.Capitulo4ESTELA7376149Context _context;

        public CrearEmpleadosModel(Capitulo4ESTELA7376149.Data.Capitulo4ESTELA7376149Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Empleado Empleado { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Empleado.Add(Empleado);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Empleados/Index");
        }
    }
}
