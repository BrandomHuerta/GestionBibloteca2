using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GestionBibloteca2
{
    public partial class fmrSplashHogwarts : Form
    {
        SoundPlayer reproductor;
        double progreso = 0;
        public fmrSplashHogwarts()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.Opacity = 0.95;

            progressBar1 = new System.Windows.Forms.ProgressBar();
            progressBar1.Dock = DockStyle.Bottom;
            progressBar1.Height = 20;
            this.Controls.Add(progressBar1);

            timer1 = new Timer();
            timer1.Interval = 60;
            timer1.Tick += Timer1_Tick;
        }


        private void Timer1_Tick(object sender, EventArgs e)
        {
            progreso += 0.33; 
            if (progreso <= 100)
                progressBar1.Value = (int)progreso;

            if (progreso >= 100)
            {
                timer1.Stop();
                reproductor.Stop();
                this.Hide();
                fmrGestiondeLibros main = new fmrGestiondeLibros();
                main.Show();
            }
        }

        private void fmrSplashHogwarts_Load_1(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void wmpMusica_Enter(object sender, EventArgs e)
        {

            reproductor = new SoundPlayer(@"C:\Users\brand\Desktop\Voicy_Harry-Potter.wav");
            reproductor.PlayLooping();

            timer1.Start();
        }
    }
}
