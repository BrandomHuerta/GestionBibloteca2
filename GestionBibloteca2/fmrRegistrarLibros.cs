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
using System.Xml;
using Newtonsoft.Json;

namespace GestionBibloteca2
{
    public partial class fmrRegistrarLibros : Form
    {
        private BibliotecaData datos = new BibliotecaData();
        private int contadorId = 1;
        private string rutaJson = Path.Combine(Application.StartupPath, @"..\..\Data\biblioteca.json");

        public fmrRegistrarLibros()
        {
            InitializeComponent();
            CargarLibrosExistentes();
        }

        private void CargarLibrosExistentes()
        {
            string carpetaData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Data");
            Directory.CreateDirectory(carpetaData);

            if (!File.Exists(rutaJson))
            {
                var jsonInicial = JsonConvert.SerializeObject(new BibliotecaData(), Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(rutaJson, jsonInicial);
            }

            string json = File.ReadAllText(rutaJson);
            datos = JsonConvert.DeserializeObject<BibliotecaData>(json);

            if (datos.Donaciones.Count > 0)
                contadorId = datos.Donaciones.Max(l => l.Id) + 1;

            MostrarLibros();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text.Trim()) ||
                 string.IsNullOrWhiteSpace(txtAutor.Text.Trim()) ||
                 string.IsNullOrWhiteSpace(txtAnio.Text.Trim()) ||
                 string.IsNullOrWhiteSpace(txtDonante.Text.Trim()))
            {
                MessageBox.Show("Completa todos los campos correctamente.");
                return;
            }

            if (!int.TryParse(txtAnio.Text.Trim(), out int año))
            {
                MessageBox.Show("El año solo puede contener números.");
                return;
            }

            Libro nuevo = new Libro
            {
                Id = contadorId++,
                Titulo = txtTitulo.Text.Trim(),
                Autor = txtAutor.Text.Trim(),
                Anio = año
            };

            if (año < 1400)
            {
                MessageBox.Show("El año es demasiado antiguo. Solo se permiten libros posterior a 1400.");
                return;
            }

            int añoActual = DateTime.Now.Year;

            if (año > añoActual)
            {
                MessageBox.Show($"El año no puede ser mayor al actual ({añoActual}).");
                return;
            }

            // ✔ Guardar el libro como donación
            datos.Donaciones.Add(nuevo);

            // ✔ AGREGAR HISTORIAL CORRECTO (OBJETO COMPLETO)
            datos.Historial.Add(new Historial
            {
                Tipo = "Donación",
                Detalle = $"Libro: {nuevo.Titulo}",
                Descripcion =
                    $"Autor: {nuevo.Autor}\n" +
                    $"Año: {nuevo.Anio}\n" +
                    $"Donante: {txtDonante.Text.Trim()}",
                Fecha = DateTime.Now
            });

            GuardarDatos();
            MostrarLibros();
            LimpiarCampos();

            MessageBox.Show("Libro registrado como donación correctamente.");
        }


        private void MostrarLibros()
        {
            lstLibros.Items.Clear();

            // 🔥 Mostrar las donaciones en la lista
            foreach (var libro in datos.Donaciones)
                lstLibros.Items.Add(libro.ToString());
        }

        private void LimpiarCampos()
        {
            txtTitulo.Clear();
            txtAutor.Clear();
            txtAnio.Clear();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    
        public class BibliotecaData
        {
            public List<Libro> Libros { get; set; } = new List<Libro>();
            public List<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
            public List<Devolucion> Devueltos { get; set; } = new List<Devolucion>();
            public List<Libro> Donaciones { get; set; } = new List<Libro>();

            public List<Historial> Historial { get; set; } = new List<Historial>();
        }
        private void GuardarDatos()
        {
            string json = JsonConvert.SerializeObject(datos, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(rutaJson, json);
        }
        private void fmrRegistrarLibros_Load(object sender, EventArgs e)
        {

        }
    }

}
