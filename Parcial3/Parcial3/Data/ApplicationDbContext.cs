using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Parcial3.Metodos;

namespace Parcial3.Data
{
    public class ApplicationDbContext : DbContext
    {

        public DbSet<Libro> libros {  get; set; }

        public DbSet<Prestamo> prestamos { get; set; }

        public DbSet<Socio> socios { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost\\SQLEXPRESS;Database=Libreria;Trusted_Connection=True;TrustServerCertificate=True"
                );
        }
    }
}
