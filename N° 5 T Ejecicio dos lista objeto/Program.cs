using N__5_T_Ejecicio_dos_lista_objeto.Clase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N__5_T_Ejecicio_dos_lista_objeto
{
    internal class Program
    {
        /// <summary>
        /// ASA
        /// 16/03/2026
        /// Este es el programa principal y primero te muestra el menu y de acuerdo de la opcion que eligas
        /// se muestra la informacion de los libros o de los prestamos, tambien se pueden buscar por titulo, autor o usuario
        /// </summary>
        static void Main(string[] args)
        {
            List<Libro> libros = new List<Libro>()
    {
        new Libro(1,"Harry Potter","J.K.Rowling",1997,true),
        new Libro(2,"Don Quijote de la Mancha","Miguel de Cervantes",1605,false),
        new Libro(3,"El principito","Antoine de Saint-Exupéry",1943,true),
        new Libro(4,"Los juegos del hambre","Suzanne Collins",2008,false),
        new Libro(5,"La Odisea","Homero",-800,true),
        new Libro(6,"Hamlet","William Shakespeare",1603,false)
    };

            List<Prestamo> prestamos = new List<Prestamo>()
    {
        new Prestamo(1,2,"Alexis",DateTime.Now.AddDays(-10)),
        new Prestamo(2,4,"Marcos",DateTime.Now.AddDays(-5)),
        new Prestamo(3,6,"Mauro",DateTime.Now.AddDays(-7)),
        new Prestamo(4,1,"Diego",DateTime.Now.AddDays(-20)),
        new Prestamo(5,3,"Michelle",DateTime.Now.AddDays(-2))
    };

            prestamos[3].FechaDevolucion = DateTime.Now.AddDays(-10);
            prestamos[4].FechaDevolucion = DateTime.Now.AddDays(-1);

            int opcion = 0;

            do
            {
                Console.WriteLine("Sistema de biblioteca");
                Console.WriteLine("1. Ver todos los libros");
                Console.WriteLine("2. Ver libros disponibles");
                Console.WriteLine("3. Ver libros prestados");
                Console.WriteLine("4. Ver todos los préstamos");
                Console.WriteLine("5. Ver préstamos activos");
                Console.WriteLine("6. Buscar libros por título");
                Console.WriteLine("7. Buscar libros por autor");
                Console.WriteLine("8. Buscar préstamos por usuario");
                Console.WriteLine("9. Salir");

                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        foreach (var libro in libros)
                            libro.MostrarInfo();
                        break;

                    case 2:
                        var disponibles = libros.Where(l => l.Disponible);
                        foreach (var libro in disponibles)
                            libro.MostrarInfo();
                        break;

                    case 3:
                        var prestados = libros.Where(l => !l.Disponible);
                        foreach (var libro in prestados)
                            libro.MostrarInfo();
                        break;

                    case 4:
                        foreach (var p in prestamos)
                            p.MostrarInfo();
                        break;

                    case 5:
                        var activos = prestamos.Where(p => p.FechaDevolucion == null);
                        foreach (var p in activos)
                            p.MostrarInfo();
                        break;

                    case 6:
                        Console.Write("Ingrese título: ");
                        string titulo = Console.ReadLine();

                        var buscarTitulo = libros.Where(l => l.Titulo.ToLower().Contains(titulo.ToLower()));

                        foreach (var libro in buscarTitulo)
                            libro.MostrarInfo();
                        break;

                    case 7:
                        Console.Write("Ingrese autor: ");
                        string autor = Console.ReadLine();

                        var buscarAutor = libros.Where(l => l.Autor.ToLower().Contains(autor.ToLower()));

                        foreach (var libro in buscarAutor)
                            libro.MostrarInfo();
                        break;

                    case 8:
                        Console.Write("Ingrese nombre del usuario: ");
                        string usuario = Console.ReadLine();

                        var buscarUsuario = prestamos.Where(p => p.NombreUsuario.ToLower().Contains(usuario.ToLower()));

                        foreach (var p in buscarUsuario)
                            p.MostrarInfo();
                        break;
                }

            } while (opcion != 9);
        }

    }
}

