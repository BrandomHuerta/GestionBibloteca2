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
    public partial class fmrHistorialBiblioteca : Form
    {
        private BibliotecaData datos = new BibliotecaData();
        private string rutaJson = Path.Combine(Application.StartupPath, @"..\..\Data\biblioteca.json");

        public fmrHistorialBiblioteca()
        {
            InitializeComponent();
        }
        private void CargarDatos()
        {
            if (File.Exists(rutaJson))
            {
                string json = File.ReadAllText(rutaJson);
                datos = JsonConvert.DeserializeObject<BibliotecaData>(json)
                        ?? new BibliotecaData();
            }
        }

        private void MostrarHistorial()
        {
            dgvHistorial.DataSource = null;

            dgvHistorial.DataSource = datos.Historial
                .Select(h => new
                {
                    Tipo = h.Tipo,
                    Movimiento = h.Detalle,
                    Descripcion = h.Descripcion,
                    Fecha = h.Fecha.ToString("dd/MM/yyyy HH:mm")
                })
                .ToList();

            dgvHistorial.ClearSelection();

          
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvHistorial.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fmrHistorialBiblioteca_Load(object sender, EventArgs e)
        {
            CargarDatos();
            MostrarHistorial();
        }
    }
}
