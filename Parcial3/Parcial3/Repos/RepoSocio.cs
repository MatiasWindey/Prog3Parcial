using Parcial3.Data;
using Parcial3.Metodos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial3.Repos
{
    public class RepoSocio
    {
        public static void AgregarSocio(Socio socionuevo)
        {

            using(var context = new ApplicationDbContext())
            {

                context.Add(socionuevo);
                context.SaveChanges();


            }

        }


    }
}
