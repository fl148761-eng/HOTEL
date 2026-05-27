namespace HOTEL.CapaPresentacion
{
    partial class FrmHotel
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
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnEliminarHotel = new System.Windows.Forms.Button();
            this.btnModificarHotel = new System.Windows.Forms.Button();
            this.btnGuardarHotel = new System.Windows.Forms.Button();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.txtCategoria = new System.Windows.Forms.TextBox();
            this.cbCiudadHotel = new System.Windows.Forms.ComboBox();
            this.txtNombreHotel = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnBuscarHotel = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.cbFiltroCiudad = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnMostrarTodos = new System.Windows.Forms.Button();
            this.cbFiltroPais = new System.Windows.Forms.ComboBox();
            this.txtBuscarHotel = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgvHoteles = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoteles)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(235, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "GESTIÓN HOTELES";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnEliminarHotel);
            this.groupBox1.Controls.Add(this.btnModificarHotel);
            this.groupBox1.Controls.Add(this.btnGuardarHotel);
            this.groupBox1.Controls.Add(this.txtCorreo);
            this.groupBox1.Controls.Add(this.txtTelefono);
            this.groupBox1.Controls.Add(this.txtDireccion);
            this.groupBox1.Controls.Add(this.txtCategoria);
            this.groupBox1.Controls.Add(this.cbCiudadHotel);
            this.groupBox1.Controls.Add(this.txtNombreHotel);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(19, 44);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(276, 257);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DATOS DEL HOTEL";
            // 
            // btnEliminarHotel
            // 
            this.btnEliminarHotel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarHotel.Location = new System.Drawing.Point(190, 213);
            this.btnEliminarHotel.Name = "btnEliminarHotel";
            this.btnEliminarHotel.Size = new System.Drawing.Size(75, 23);
            this.btnEliminarHotel.TabIndex = 14;
            this.btnEliminarHotel.Text = "ELIMINAR";
            this.btnEliminarHotel.UseVisualStyleBackColor = true;
            this.btnEliminarHotel.Click += new System.EventHandler(this.btnEliminarHotel_Click);
            // 
            // btnModificarHotel
            // 
            this.btnModificarHotel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificarHotel.Location = new System.Drawing.Point(95, 213);
            this.btnModificarHotel.Name = "btnModificarHotel";
            this.btnModificarHotel.Size = new System.Drawing.Size(75, 23);
            this.btnModificarHotel.TabIndex = 13;
            this.btnModificarHotel.Text = "MODIFICAR";
            this.btnModificarHotel.UseVisualStyleBackColor = true;
            this.btnModificarHotel.Click += new System.EventHandler(this.btnModificarHotel_Click);
            // 
            // btnGuardarHotel
            // 
            this.btnGuardarHotel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarHotel.Location = new System.Drawing.Point(6, 213);
            this.btnGuardarHotel.Name = "btnGuardarHotel";
            this.btnGuardarHotel.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarHotel.TabIndex = 12;
            this.btnGuardarHotel.Text = "GUARDAR";
            this.btnGuardarHotel.UseVisualStyleBackColor = true;
            this.btnGuardarHotel.Click += new System.EventHandler(this.btnGuardarHotel_Click);
            // 
            // txtCorreo
            // 
            this.txtCorreo.Location = new System.Drawing.Point(73, 164);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(192, 20);
            this.txtCorreo.TabIndex = 11;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(73, 138);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(192, 20);
            this.txtTelefono.TabIndex = 10;
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(73, 112);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(192, 20);
            this.txtDireccion.TabIndex = 9;
            // 
            // txtCategoria
            // 
            this.txtCategoria.Location = new System.Drawing.Point(73, 86);
            this.txtCategoria.Name = "txtCategoria";
            this.txtCategoria.Size = new System.Drawing.Size(192, 20);
            this.txtCategoria.TabIndex = 8;
            // 
            // cbCiudadHotel
            // 
            this.cbCiudadHotel.FormattingEnabled = true;
            this.cbCiudadHotel.Location = new System.Drawing.Point(73, 59);
            this.cbCiudadHotel.Name = "cbCiudadHotel";
            this.cbCiudadHotel.Size = new System.Drawing.Size(192, 21);
            this.cbCiudadHotel.TabIndex = 7;
            // 
            // txtNombreHotel
            // 
            this.txtNombreHotel.Location = new System.Drawing.Point(73, 33);
            this.txtNombreHotel.Name = "txtNombreHotel";
            this.txtNombreHotel.Size = new System.Drawing.Size(192, 20);
            this.txtNombreHotel.TabIndex = 6;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(24, 168);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 13);
            this.label7.TabIndex = 5;
            this.label7.Text = "Correo:  ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 142);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "Teléfono:  ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 116);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Dirección: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Categoría: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Ciudad: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Nombre: ";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnBuscarHotel);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.cbFiltroCiudad);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.btnMostrarTodos);
            this.groupBox2.Controls.Add(this.cbFiltroPais);
            this.groupBox2.Controls.Add(this.txtBuscarHotel);
            this.groupBox2.Location = new System.Drawing.Point(311, 44);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(276, 257);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "FILTROS";
            // 
            // btnBuscarHotel
            // 
            this.btnBuscarHotel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarHotel.Location = new System.Drawing.Point(30, 213);
            this.btnBuscarHotel.Name = "btnBuscarHotel";
            this.btnBuscarHotel.Size = new System.Drawing.Size(75, 23);
            this.btnBuscarHotel.TabIndex = 15;
            this.btnBuscarHotel.Text = "BUSCAR";
            this.btnBuscarHotel.UseVisualStyleBackColor = true;
            this.btnBuscarHotel.Click += new System.EventHandler(this.btnBuscarHotel_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(45, 118);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(46, 13);
            this.label10.TabIndex = 18;
            this.label10.Text = "Ciudad: ";
            // 
            // cbFiltroCiudad
            // 
            this.cbFiltroCiudad.FormattingEnabled = true;
            this.cbFiltroCiudad.Location = new System.Drawing.Point(93, 114);
            this.cbFiltroCiudad.Name = "cbFiltroCiudad";
            this.cbFiltroCiudad.Size = new System.Drawing.Size(177, 21);
            this.cbFiltroCiudad.TabIndex = 17;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(55, 91);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(35, 13);
            this.label9.TabIndex = 16;
            this.label9.Text = "País: ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(5, 65);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "Buscar Nombre: ";
            // 
            // btnMostrarTodos
            // 
            this.btnMostrarTodos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMostrarTodos.Location = new System.Drawing.Point(120, 213);
            this.btnMostrarTodos.Name = "btnMostrarTodos";
            this.btnMostrarTodos.Size = new System.Drawing.Size(125, 23);
            this.btnMostrarTodos.TabIndex = 13;
            this.btnMostrarTodos.Text = "MOSTRAR TODOS";
            this.btnMostrarTodos.UseVisualStyleBackColor = true;
            this.btnMostrarTodos.Click += new System.EventHandler(this.btnMostrarTodos_Click);
            // 
            // cbFiltroPais
            // 
            this.cbFiltroPais.FormattingEnabled = true;
            this.cbFiltroPais.Location = new System.Drawing.Point(93, 87);
            this.cbFiltroPais.Name = "cbFiltroPais";
            this.cbFiltroPais.Size = new System.Drawing.Size(177, 21);
            this.cbFiltroPais.TabIndex = 7;
            // 
            // txtBuscarHotel
            // 
            this.txtBuscarHotel.Location = new System.Drawing.Point(93, 61);
            this.txtBuscarHotel.Name = "txtBuscarHotel";
            this.txtBuscarHotel.Size = new System.Drawing.Size(177, 20);
            this.txtBuscarHotel.TabIndex = 6;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dgvHoteles);
            this.groupBox3.Location = new System.Drawing.Point(19, 316);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(568, 215);
            this.groupBox3.TabIndex = 16;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "LISTA DE HOTELES";
            // 
            // dgvHoteles
            // 
            this.dgvHoteles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHoteles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHoteles.Location = new System.Drawing.Point(3, 16);
            this.dgvHoteles.MultiSelect = false;
            this.dgvHoteles.Name = "dgvHoteles";
            this.dgvHoteles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoteles.Size = new System.Drawing.Size(562, 196);
            this.dgvHoteles.TabIndex = 0;
            this.dgvHoteles.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHoteles_CellContentClick);
            // 
            // FrmHotel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(606, 545);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "FrmHotel";
            this.Text = "FrmHotel";
            this.Load += new System.EventHandler(this.FrmHotel_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoteles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtCategoria;
        private System.Windows.Forms.ComboBox cbCiudadHotel;
        private System.Windows.Forms.TextBox txtNombreHotel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnEliminarHotel;
        private System.Windows.Forms.Button btnModificarHotel;
        private System.Windows.Forms.Button btnGuardarHotel;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnMostrarTodos;
        private System.Windows.Forms.ComboBox cbFiltroPais;
        private System.Windows.Forms.TextBox txtBuscarHotel;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbFiltroCiudad;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnBuscarHotel;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dgvHoteles;
    }
}