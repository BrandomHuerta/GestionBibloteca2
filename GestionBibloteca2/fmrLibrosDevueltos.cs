using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace GestionBibloteca2
{
    public partial class fmrLibrosDevueltos : Form
    {
        private BibliotecaData datos = new BibliotecaData();
        private string rutaJson = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Data\biblioteca.json");


        public fmrLibrosDevueltos()
        {
            InitializeComponent();
            CargarDatos();
        }
        private void CargarDatos()
        {
            if (File.Exists(rutaJson))
            {
                string json = File.ReadAllText(rutaJson);
                datos = JsonConvert.DeserializeObject<BibliotecaData>(json)
                        ?? new BibliotecaData();
            }
            else
            {
                datos = new BibliotecaData();
            }
        }

        private void MostrarPrestados()
        {
            dgvPrestados.DataSource = null;

            dgvPrestados.DataSource = datos.Prestamos
                .Select(p => new
                {
                    p.Id,
                    Libro = p.Libro,
                    p.PrestadoA,
                    Prestado = p.FechaPrestamo.ToShortDateString(),
                    Devolucion = p.FechaDevolucion.ToShortDateString()
                })
                .ToList();

            dgvPrestados.ClearSelection();
        }


        private void btnDevolver_Click(object sender, EventArgs e)
        {
            string tituloBuscado = txtDevolver.Text.Trim();

            if (string.IsNullOrWhiteSpace(tituloBuscado))
            {
                MessageBox.Show("Ingresa un título válido.");
                return;
            }

            var prestamo = datos.Prestamos
                .FirstOrDefault(p => p.Libro.Equals(tituloBuscado, StringComparison.OrdinalIgnoreCase));

            if (prestamo == null)
            {
                MessageBox.Show("No se encontró un préstamo con ese título.");
                return;
            }

            var libro = datos.Libros.FirstOrDefault(l => l.Titulo == prestamo.Libro);
            if (libro != null)
                libro.Prestado = false;

            // Registrar devolución
            datos.Devueltos.Add(new Devolucion
            {
                LibroId = libro?.Id ?? 0,
                FechaDevolucion = DateTime.Now
            });

            // ✔ REGISTRO CORRECTO DEL HISTORIAL (COMPLETO)
            datos.Historial.Add(new Historial
            {
                Tipo = "Devolución",
                Detalle = $"Libro: {libro?.Titulo}",
                Descripcion =
                    $"Devuelto por: {prestamo.PrestadoA}\n" +
                    $"Fecha devolución real: {DateTime.Now:dd/MM/yyyy}",
                Fecha = DateTime.Now
            });

            // Eliminar préstamo activo
            datos.Prestamos.Remove(prestamo);

            // Guardar cambios en JSON
            GuardarDatos();

            // Actualizar tabla
            MostrarPrestados();

            // Limpiar campo
            txtDevolver.Clear();

            MessageBox.Show("Libro devuelto correctamente.");
        }
        private void GuardarDatos()
        {
            string json = JsonConvert.SerializeObject(datos, Formatting.Indented);
            File.WriteAllText(rutaJson, json);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fmrLibrosDevueltos_Load(object sender, EventArgs e)
        {
            CargarDatos();
            MostrarPrestados();
        }
    }
}
