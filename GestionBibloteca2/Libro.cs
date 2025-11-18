using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBibloteca2
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public int Anio { get; set; }
        public bool Prestado { get; set; }

        public override string ToString() =>
            $"{Id} - {Titulo} - {Autor} ({Anio})";
    }

    public class Prestamo
    {
        public int Id { get; set; }
        public string Libro { get; set; }
        public string PrestadoA { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }

        public override string ToString()
        {
            return $"{Id} - {Libro} → {PrestadoA} (Dev: {FechaDevolucion.ToShortDateString()})";
        }
    }

    public class Devolucion
    {
        public int LibroId { get; set; }
        public DateTime FechaDevolucion { get; set; }
    }

    public class Donacion
    {
        public string Libro { get; set; }
        public string Donante { get; set; }
        public DateTime Fecha { get; set; }
    }

    public class Historial
    {
        public string Tipo { get; set; }
        public string Detalle { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
    }

    public class BibliotecaData
    {
        public List<Libro> Libros { get; set; } = new List<Libro>();
        public List<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
        public List<Devolucion> Devueltos { get; set; } = new List<Devolucion>();
        public List<Donacion> Donaciones { get; set; } = new List<Donacion>();

        // CORREGIDO → Ahora usa la clase Historial correctamente.
        public List<Historial> Historial { get; set; } = new List<Historial>();
    }
}
