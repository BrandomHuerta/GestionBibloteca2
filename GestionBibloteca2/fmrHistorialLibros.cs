using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace GestionBibloteca2
{
    public partial class fmrHistorialLibros : Form
    {
        private BibliotecaData datos = new BibliotecaData();
        private int contadorId = 1;
        private string rutaJson = Path.Combine(Application.StartupPath, @"..\..\Data\biblioteca.json");

        public fmrHistorialLibros()
        {
            InitializeComponent();
            ConfigurarTablas();
            CargarDatos();
        }
        private void ConfigurarTablas()
        {
            // -------------------------------- TABLA LIBROS --------------------------------
            dgLibros.ColumnCount = 5;
            dgLibros.Columns[0].Name = "ID";
            dgLibros.Columns[1].Name = "Título";
            dgLibros.Columns[2].Name = "Autor";
            dgLibros.Columns[3].Name = "Año";
            dgLibros.Columns[4].Name = "Estado";

            dgLibros.ReadOnly = true;
            dgLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgLibros.AllowUserToAddRows = false;

            // AUTO-AJUSTE COMPLETO
            dgLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgLibros.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        }

        private void CargarDatos()
        {
            string carpetaData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Data");
            Directory.CreateDirectory(carpetaData);

            if (!File.Exists(rutaJson))
            {
                var jsonInicial = JsonConvert.SerializeObject(new BibliotecaData(), Formatting.Indented);
                File.WriteAllText(rutaJson, jsonInicial);
            }

            string json = File.ReadAllText(rutaJson);
            datos = JsonConvert.DeserializeObject<BibliotecaData>(json);

            if (datos.Prestamos.Count > 0)
                contadorId = datos.Prestamos.Max(p => p.Id) + 1;
        }

        private void btnAgregarPrestamo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLibro.Text) ||
        string.IsNullOrWhiteSpace(txtPrestadoA.Text))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            var prestamo = new Prestamo
            {
                Id = contadorId++,
                Libro = txtLibro.Text,
                PrestadoA = txtPrestadoA.Text,
                FechaPrestamo = dtpPrestamo.Value,
                FechaDevolucion = dtpDevolucion.Value
            };

            datos.Prestamos.Add(prestamo);

            // ✔ REGISTRO CORRECTO DEL HISTORIAL
            datos.Historial.Add(new Historial
            {
                Tipo = "Préstamo",
                Detalle = $"Libro: {prestamo.Libro}",
                Descripcion =
                    $"Prestado a: {prestamo.PrestadoA}\n" +
                    $"Fecha préstamo: {prestamo.FechaPrestamo:dd/MM/yyyy}\n" +
                    $"Fecha devolución prevista: {prestamo.FechaDevolucion:dd/MM/yyyy}",
                Fecha = DateTime.Now
            });

            // ✔ Marcar libro como prestado
            var libroPrestado = datos.Libros.FirstOrDefault(l => l.Titulo == txtLibro.Text);
            if (libroPrestado != null)
                libroPrestado.Prestado = true;

            // ✔ Guardar JSON
            GuardarDatos();

            // ✔ Actualizar grilla
            MostrarLibrosEnTabla();

            // ✔ Limpiar campos
            LimpiarCampos();

            MessageBox.Show("Préstamo registrado correctamente.");
        }

       
        private void MostrarLibrosEnTabla()
        {
            dgLibros.Rows.Clear();

            foreach (var libro in datos.Libros)
            {
                dgLibros.Rows.Add(
                    libro.Id,
                    libro.Titulo,
                    libro.Autor,
                    libro.Anio,
                    libro.Prestado ? "PRESTADO" : "DISPONIBLE"
                );
            }

            // --- Ajustar en tiempo real ---
            dgLibros.AutoResizeColumns();
            dgLibros.AutoResizeRows();
        }


        private void LimpiarCampos()
        {
            txtLibro.Clear();
            txtPrestadoA.Clear();
        }

        private void btnMostrarLibros_Click(object sender, EventArgs e)
        {

            MostrarLibrosEnTabla();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void GuardarDatos()
        {
            string json = JsonConvert.SerializeObject(datos, Formatting.Indented);
            File.WriteAllText(rutaJson, json);
        }

        private void btnOrdenarAutor_Click(object sender, EventArgs e)
        {
            var ordenados = datos.Libros.OrderBy(l => l.Autor).ToList();

            dgLibros.Rows.Clear();

            foreach (var libro in ordenados)
            {
                dgLibros.Rows.Add(
                    libro.Id,
                    libro.Titulo,
                    libro.Autor,
                    libro.Anio,
                    libro.Prestado ? "PRESTADO" : "DISPONIBLE"
                );
            }

            dgLibros.AutoResizeColumns();
            dgLibros.AutoResizeRows();
        }

        private void btnOrdenarAnio_Click(object sender, EventArgs e)
        {
            var ordenados = datos.Libros.OrderBy(l => l.Anio).ToList();

            dgLibros.Rows.Clear();

            foreach (var libro in ordenados)
            {
                dgLibros.Rows.Add(
                    libro.Id,
                    libro.Titulo,
                    libro.Autor,
                    libro.Anio,
                    libro.Prestado ? "PRESTADO" : "DISPONIBLE"
                );
            }

            dgLibros.AutoResizeColumns();
            dgLibros.AutoResizeRows();
        }
    }
}
