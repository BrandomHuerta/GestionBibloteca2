namespace GestionBibloteca2
{
    partial class fmrHistorialLibros
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dtpPrestamo = new System.Windows.Forms.DateTimePicker();
            this.txtLibro = new System.Windows.Forms.TextBox();
            this.txtPrestadoA = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAgregarPrestamo = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnMostrarLibros = new System.Windows.Forms.Button();
            this.dtpDevolucion = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.btnOrdenarAutor = new System.Windows.Forms.Button();
            this.btnOrdenarAnio = new System.Windows.Forms.Button();
            this.dgLibros = new System.Windows.Forms.DataGridView();
            this.lblTitulo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgLibros)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpPrestamo
            // 
            this.dtpPrestamo.Location = new System.Drawing.Point(400, 180);
            this.dtpPrestamo.Name = "dtpPrestamo";
            this.dtpPrestamo.Size = new System.Drawing.Size(400, 20);
            this.dtpPrestamo.TabIndex = 25;
            // 
            // txtLibro
            // 
            this.txtLibro.Location = new System.Drawing.Point(400, 80);
            this.txtLibro.Name = "txtLibro";
            this.txtLibro.Size = new System.Drawing.Size(400, 20);
            this.txtLibro.TabIndex = 24;
            // 
            // txtPrestadoA
            // 
            this.txtPrestadoA.Location = new System.Drawing.Point(400, 130);
            this.txtPrestadoA.Name = "txtPrestadoA";
            this.txtPrestadoA.Size = new System.Drawing.Size(400, 20);
            this.txtPrestadoA.TabIndex = 23;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(95, 180);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 20);
            this.label3.TabIndex = 22;
            this.label3.Text = "Fecha préstamo:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(95, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 20);
            this.label2.TabIndex = 21;
            this.label2.Text = "Prestado a:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(95, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 20);
            this.label1.TabIndex = 20;
            this.label1.Text = "Libro";
            // 
            // btnAgregarPrestamo
            // 
            this.btnAgregarPrestamo.Location = new System.Drawing.Point(90, 289);
            this.btnAgregarPrestamo.Name = "btnAgregarPrestamo";
            this.btnAgregarPrestamo.Size = new System.Drawing.Size(120, 40);
            this.btnAgregarPrestamo.TabIndex = 26;
            this.btnAgregarPrestamo.Text = "Agregar préstamo";
            this.btnAgregarPrestamo.UseVisualStyleBackColor = true;
            this.btnAgregarPrestamo.Click += new System.EventHandler(this.btnAgregarPrestamo_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(767, 289);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(120, 40);
            this.btnSalir.TabIndex = 28;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnMostrarLibros
            // 
            this.btnMostrarLibros.Location = new System.Drawing.Point(261, 289);
            this.btnMostrarLibros.Name = "btnMostrarLibros";
            this.btnMostrarLibros.Size = new System.Drawing.Size(120, 40);
            this.btnMostrarLibros.TabIndex = 29;
            this.btnMostrarLibros.Text = "Mostrar Libros";
            this.btnMostrarLibros.UseVisualStyleBackColor = true;
            this.btnMostrarLibros.Click += new System.EventHandler(this.btnMostrarLibros_Click);
            // 
            // dtpDevolucion
            // 
            this.dtpDevolucion.Location = new System.Drawing.Point(400, 230);
            this.dtpDevolucion.Name = "dtpDevolucion";
            this.dtpDevolucion.Size = new System.Drawing.Size(400, 20);
            this.dtpDevolucion.TabIndex = 31;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(95, 230);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 20);
            this.label4.TabIndex = 30;
            this.label4.Text = "Fecha devolución:";
            // 
            // btnOrdenarAutor
            // 
            this.btnOrdenarAutor.Location = new System.Drawing.Point(433, 289);
            this.btnOrdenarAutor.Name = "btnOrdenarAutor";
            this.btnOrdenarAutor.Size = new System.Drawing.Size(120, 40);
            this.btnOrdenarAutor.TabIndex = 34;
            this.btnOrdenarAutor.Text = "Ordenar por autor";
            this.btnOrdenarAutor.UseVisualStyleBackColor = true;
            this.btnOrdenarAutor.Click += new System.EventHandler(this.btnOrdenarAutor_Click);
            // 
            // btnOrdenarAnio
            // 
            this.btnOrdenarAnio.Location = new System.Drawing.Point(603, 289);
            this.btnOrdenarAnio.Name = "btnOrdenarAnio";
            this.btnOrdenarAnio.Size = new System.Drawing.Size(120, 40);
            this.btnOrdenarAnio.TabIndex = 35;
            this.btnOrdenarAnio.Text = "Ordenar por año";
            this.btnOrdenarAnio.UseVisualStyleBackColor = true;
            this.btnOrdenarAnio.Click += new System.EventHandler(this.btnOrdenarAnio_Click);
            // 
            // dgLibros
            // 
            this.dgLibros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgLibros.Location = new System.Drawing.Point(67, 359);
            this.dgLibros.Name = "dgLibros";
            this.dgLibros.Size = new System.Drawing.Size(851, 423);
            this.dgLibros.TabIndex = 36;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Arial Narrow", 26.25F, System.Drawing.FontStyle.Italic);
            this.lblTitulo.ForeColor = System.Drawing.Color.Gold;
            this.lblTitulo.Location = new System.Drawing.Point(231, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(414, 42);
            this.lblTitulo.TabIndex = 37;
            this.lblTitulo.Text = "¿Qué libro le gustaria llevarse?";
            // 
            // fmrHistorialLibros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(984, 811);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.dgLibros);
            this.Controls.Add(this.btnOrdenarAnio);
            this.Controls.Add(this.btnOrdenarAutor);
            this.Controls.Add(this.dtpDevolucion);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnMostrarLibros);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnAgregarPrestamo);
            this.Controls.Add(this.dtpPrestamo);
            this.Controls.Add(this.txtLibro);
            this.Controls.Add(this.txtPrestadoA);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "fmrHistorialLibros";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "fmrHistorialLibros";
            ((System.ComponentModel.ISupportInitialize)(this.dgLibros)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpPrestamo;
        private System.Windows.Forms.TextBox txtLibro;
        private System.Windows.Forms.TextBox txtPrestadoA;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAgregarPrestamo;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnMostrarLibros;
        private System.Windows.Forms.DateTimePicker dtpDevolucion;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnOrdenarAutor;
        private System.Windows.Forms.Button btnOrdenarAnio;
        private System.Windows.Forms.DataGridView dgLibros;
        private System.Windows.Forms.Label lblTitulo;
    }
}