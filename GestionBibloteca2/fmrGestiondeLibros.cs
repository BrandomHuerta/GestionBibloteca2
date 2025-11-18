using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionBibloteca2
{
    public partial class fmrGestiondeLibros : Form
    {
        public fmrGestiondeLibros()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            this.Hide();
            fmrRegistrarLibros f = new fmrRegistrarLibros();
            f.ShowDialog();
            this.Show();
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            this.Hide();
            fmrHistorialLibros f = new fmrHistorialLibros();
            f.ShowDialog();
            this.Show();
        }

        private void btnDonados_Click(object sender, EventArgs e)
        {
            this.Hide();
            fmrLibrosDevueltos f = new fmrLibrosDevueltos();
            f.ShowDialog();
            this.Show();
        }

        private void btnIntercambiar_Click(object sender, EventArgs e)
        {
            this.Hide();
            fmrHistorialBiblioteca f = new fmrHistorialBiblioteca();
            f.ShowDialog();
            this.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
