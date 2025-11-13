using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Parcial3.Metodos
{
    public class Prestamo
    {
        public int Id { get; set; }

        public string DniSocio { get; set; }

        public List<Libro> libros { get; set; }

        

        public Prestamo() { }

        public Prestamo(string DniSocio, List<Libro> Libros)
        {

            this.DniSocio = DniSocio;
            this.libros = new List<Libro>();


        }
    }
}
