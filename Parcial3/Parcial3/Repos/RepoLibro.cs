using Parcial3.Data;
using Parcial3.Metodos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial3.Repos
{
    public class RepoLibro
    {
        public static void AgregarLibro(Libro libronuevo)
        {

            using (var context = new ApplicationDbContext())
            {

                context.Add(libronuevo);
                context.SaveChanges();


            }


        }

        public static void descontarstock(string titulo,int stock)
        {
            using (var context = new ApplicationDbContext())
            {

                var titulobuscado = context.libros.FirstOrDefault(t => t.Titulo ==  titulo);
                if (titulobuscado != null)
                {

                    titulobuscado.Stock -= stock;
                    context.SaveChanges();

                }

            }
        }



    }
}
