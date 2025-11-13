using Parcial3.Data;
using Parcial3.Metodos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial3.Repos
{
    public class RepoPrestamo
    {

        public static void AgregarPrestamo(Prestamo prestamonuevo)
        {
            using(var context = new ApplicationDbContext())
            {

                context.Add(prestamonuevo);
                context.SaveChanges();


            }

        }

    }
}
