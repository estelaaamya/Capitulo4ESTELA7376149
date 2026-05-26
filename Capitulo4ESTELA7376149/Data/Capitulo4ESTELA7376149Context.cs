using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Capitulo4ESTELA7376149.Models;

namespace Capitulo4ESTELA7376149.Data
{
    public class Capitulo4ESTELA7376149Context : DbContext
    {
        public Capitulo4ESTELA7376149Context(DbContextOptions<Capitulo4ESTELA7376149Context> options)
            : base(options)
        {
        }

        public DbSet<Capitulo4ESTELA7376149.Models.Empleado> Empleado { get; set; } = default!;
        public DbSet<Capitulo4ESTELA7376149.Models.Oficina> Oficina { get; set; } = default!;

    }
}
