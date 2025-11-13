using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.IdentityModel.Tokens;
using Parcial3.Data;
using Parcial3.Metodos;
using Parcial3.Migrations;
using Parcial3.Repos;


bool ConsolaActia = true;

while (ConsolaActia)
{
    Console.WriteLine("ingrese una de las siguientes opciones: \n\r 1.Registrar libro.\n\r 2.Registrar nuevo socio.\n\r 3.Registrar nuevo prestamo. \n\r 4. Mostrar reporte por Socio.\n\r 5.Salir.\n\r");
    int OpcionSeleccionada = int.Parse(Console.ReadLine());

    switch (OpcionSeleccionada)
    {

            case 1:
            if (OpcionSeleccionada == 1)
            {
                Console.WriteLine("ingrese el titulo del libro");
                string titulo = Console.ReadLine();
                using (var context = new ApplicationDbContext())
                {
                    var TituloBuscado = context.libros.FirstOrDefault(c => c.Titulo == titulo);
                    if (TituloBuscado != null)
                    {

                        Console.WriteLine("El libro ya esta dado de alta, intente nuevamente");

                    }
                    else
                    {

                        Console.WriteLine("ingrese el Nombre del autor");
                        string autor = Console.ReadLine();
                        Console.WriteLine("ingrese la cantidad del stock");
                        int stock = int.Parse(Console.ReadLine());

                        Libro libronuevo = new Libro(titulo, autor, stock);

                       RepoLibro.AgregarLibro(libronuevo);
                    }

                }
            }
                
                break;

            case 2:
                if(OpcionSeleccionada == 2)
                {
                Console.WriteLine("Ingrese el Dni del socio nuevo");
                string Dni = Console.ReadLine();
                using (var context = new ApplicationDbContext())
                {
                    var DniBuscado = context.socios.FirstOrDefault(c =>c.Dni == Dni);
                    if( DniBuscado != null)
                    {


                        Console.WriteLine("El socio con dicho Dni ya esta registrado, intente nuevamente");

                    }
                    else
                    {

                        Console.WriteLine("ingrese el Nombre del socio");
                        string nombre = Console.ReadLine();
                        Console.WriteLine("ingrese el Apellido del socio");
                        string apellido = Console.ReadLine();

                        Socio socionuevo = new Socio(nombre,apellido,Dni);

                        RepoSocio.AgregarSocio(socionuevo);



                    }

                }
                }
                break;

            case 3:
                if(OpcionSeleccionada == 3)
                {

                    List<Libro> agglibros = new List<Libro>();

                    Console.WriteLine("ingrese el Dni del socio");
                    string Dni = Console.ReadLine();
                    using (var context = new ApplicationDbContext())
                    {

                        var clientebuscado = context.socios.FirstOrDefault(c => c.Dni == Dni);
                        if ( clientebuscado != null)
                        {
                            
                            bool WhileActivo = true;
                            

                            while ( WhileActivo)
                            {
                                Console.WriteLine("Ingrese los libros a prestar , si no quiere agregar mas oprima enter");
                                string titulos = Console.ReadLine();

                                var titulobuscado = context.libros.FirstOrDefault(l => l.Titulo == titulos);
                            
                                if (!titulos.IsNullOrEmpty())
                                {

                                    Console.WriteLine("ingrese la cantidad del copias a prestar");
                                    int Cantidad = int.Parse(Console.ReadLine());
                                    foreach ( Libro libro in context.libros)
                                    {
                                        if (libro.Titulo == titulos)
                                        {
                                            if (libro.Stock >= Cantidad)
                                            {
                                            RepoLibro.descontarstock(titulos, Cantidad);

                                            }
                                            else
                                            {
                                                Console.WriteLine("La cantidad de stock del libro es inferiror a la requerida");
                                            }
                                        }



                                    }

                                }
                                else
                                {

                                    WhileActivo = false;
                                    break;

    
                                }


                            
                            
                            

                            }

                            

                        }
                        else
                        {

                        Console.WriteLine("el cliente seleccionado no existe intente otra vez.");

                        }

                    }
                Prestamo prestamo = new Prestamo(Dni, agglibros);

                RepoPrestamo.AgregarPrestamo(prestamo);

            }
            break;

            case 4:
                if(OpcionSeleccionada == 4)
            {
                using(var context = new ApplicationDbContext())
                {

                    foreach (Prestamo prestamo in context.prestamos)
                    {

                        Console.WriteLine($"El cliente con el Dni {prestamo.DniSocio} saco los siguientes libros {prestamo.libros}");

                    }

                }

            }
                break;

            case 5:
                if(OpcionSeleccionada == 5)
                {

                    ConsolaActia = false;
               

                }
                break;


    }



}