using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N__5_T_Ejecicio_dos_lista_objeto.Clase
{
    internal class Libro
    {
        /// <summary>
        /// ASA
        /// 16/03/2026
        /// Aqui se define la clase libro con los atributos necesarios 
        /// para el prgrama principal.
        /// </summary>

        public int Id;
        public string Titulo;
        public string Autor;
        public int AñoPublicacion;
        public bool Disponible;

        public Libro(int id, string titulo, string autor, int añoPublicacion, bool disponible)
        {
            Id = id;
            Titulo = titulo;
            Autor = autor;
            AñoPublicacion = añoPublicacion;
            Disponible = disponible;
        }
        public void MostrarInfo()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Título: " + Titulo);
            Console.WriteLine("Autor: " + Autor);
            Console.WriteLine("Año de Publicación: " + AñoPublicacion);
            Console.WriteLine("Disponible: " + (Disponible ? "Sí" : "No"));
        }
    }
}
