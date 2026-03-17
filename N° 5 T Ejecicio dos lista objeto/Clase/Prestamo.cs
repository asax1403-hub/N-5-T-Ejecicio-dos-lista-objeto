using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N__5_T_Ejecicio_dos_lista_objeto.Clase
{
    internal class Prestamo
    {
        /// <summary>
        /// ASA
        /// 16/03/2026
        /// Aqui se muestra si es pretamo o no 
        /// El nombre del usuario, la fecha de prestamo y la fecha de devolucion si es que se devolvio el libro
        /// </summary>
      
        public int Id;
        public int IdLibro;
        public string NombreUsuario;
        public DateTime FechaPrestamo;
        public DateTime? FechaDevolucion;

        public Prestamo(int id, int idLibro, string nombreUsuario, DateTime fechaPrestamo)
        {
            Id = id;
            IdLibro = idLibro;
            NombreUsuario = nombreUsuario;
            FechaPrestamo = fechaPrestamo;
            FechaDevolucion = null;
        }

        public void MostrarInfo()
        {
            Console.WriteLine("ID del préstamo: " + Id);
            Console.WriteLine("ID del libro: " + IdLibro);
            Console.WriteLine("Usuario: " + NombreUsuario);
            Console.WriteLine("Fecha de préstamo: " + FechaPrestamo.ToShortDateString());

            if (FechaDevolucion == null)
                Console.WriteLine("Fecha de devolución: No devuelto");
            else
                Console.WriteLine("Fecha de devolución: " + FechaDevolucion.Value.ToShortDateString());
        }
    }
}
