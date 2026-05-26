using Capitulo4ESTELA7376149.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo4ESTELA7376149.Pages.Empleados
{
    public class AgregarEmpleadosModel : PageModel
    {
        [BindProperty]
        public Empleado Empleado { get; set; } = new Empleado();

        public IActionResult OnPost()
        {
            return RedirectToPage("/Empleados/Index", new
            {
                Empleado.Nombre,
                Empleado.Edad,
                Empleado.Email
            });
        }
    }
}
