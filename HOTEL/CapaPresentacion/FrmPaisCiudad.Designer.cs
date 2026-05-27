namespace HOTEL.CapaPresentacion
{
    partial class FrmPaisCiudad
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
            this.btnEliminarPais = new System.Windows.Forms.Button();
            this.btnModificarPais = new System.Windows.Forms.Button();
            this.btnGuardarPais = new System.Windows.Forms.Button();
            this.txtPais = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvPaises = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgvCiudades = new System.Windows.Forms.DataGridView();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.cbPais = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnEliminarCiudad = new System.Windows.Forms.Button();
            this.btnModificarCiudad = new System.Windows.Forms.Button();
            this.btnGuardarCiudad = new System.Windows.Forms.Button();
            this.txtCiudad = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaises)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCiudades)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(210, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "GESTIÓN PAÍS Y CIUDAD";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnEliminarPais);
            this.groupBox1.Controls.Add(this.btnModificarPais);
            this.groupBox1.Controls.Add(this.btnGuardarPais);
            this.groupBox1.Controls.Add(this.txtPais);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 73);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(267, 173);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DATOS DEL PAÍS";
            // 
            // btnEliminarPais
            // 
            this.btnEliminarPais.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarPais.Location = new System.Drawing.Point(171, 110);
            this.btnEliminarPais.Name = "btnEliminarPais";
            this.btnEliminarPais.Size = new System.Drawing.Size(75, 23);
            this.btnEliminarPais.TabIndex = 4;
            this.btnEliminarPais.Text = "ELIMINAR";
            this.btnEliminarPais.UseVisualStyleBackColor = true;
            this.btnEliminarPais.Click += new System.EventHandler(this.btnEliminarPais_Click);
            // 
            // btnModificarPais
            // 
            this.btnModificarPais.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificarPais.Location = new System.Drawing.Point(90, 110);
            this.btnModificarPais.Name = "btnModificarPais";
            this.btnModificarPais.Size = new System.Drawing.Size(75, 23);
            this.btnModificarPais.TabIndex = 3;
            this.btnModificarPais.Text = "MODIFICAR";
            this.btnModificarPais.UseVisualStyleBackColor = true;
            this.btnModificarPais.Click += new System.EventHandler(this.btnModificarPais_Click);
            // 
            // btnGuardarPais
            // 
            this.btnGuardarPais.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarPais.Location = new System.Drawing.Point(9, 110);
            this.btnGuardarPais.Name = "btnGuardarPais";
            this.btnGuardarPais.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarPais.TabIndex = 2;
            this.btnGuardarPais.Text = "GUARDAR";
            this.btnGuardarPais.UseVisualStyleBackColor = true;
            this.btnGuardarPais.Click += new System.EventHandler(this.btnGuardarPais_Click);
            // 
            // txtPais
            // 
            this.txtPais.Location = new System.Drawing.Point(94, 23);
            this.txtPais.Name = "txtPais";
            this.txtPais.Size = new System.Drawing.Size(167, 20);
            this.txtPais.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Nombre del País: ";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvPaises);
            this.groupBox2.Location = new System.Drawing.Point(288, 73);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(267, 173);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "LISTA DE PAISES";
            // 
            // dgvPaises
            // 
            this.dgvPaises.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPaises.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPaises.Location = new System.Drawing.Point(3, 16);
            this.dgvPaises.Name = "dgvPaises";
            this.dgvPaises.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaises.Size = new System.Drawing.Size(261, 154);
            this.dgvPaises.TabIndex = 0;
            this.dgvPaises.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPaises_CellContentClick);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dgvCiudades);
            this.groupBox3.Location = new System.Drawing.Point(288, 265);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(267, 173);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "LISTA DE CIUDADES";
            // 
            // dgvCiudades
            // 
            this.dgvCiudades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCiudades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCiudades.Location = new System.Drawing.Point(3, 16);
            this.dgvCiudades.Name = "dgvCiudades";
            this.dgvCiudades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCiudades.Size = new System.Drawing.Size(261, 154);
            this.dgvCiudades.TabIndex = 0;
            this.dgvCiudades.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCiudades_CellContentClick);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cbPais);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.btnEliminarCiudad);
            this.groupBox4.Controls.Add(this.btnModificarCiudad);
            this.groupBox4.Controls.Add(this.btnGuardarCiudad);
            this.groupBox4.Controls.Add(this.txtCiudad);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Location = new System.Drawing.Point(12, 265);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(267, 173);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "DATOS DE LA CIUDAD";
            // 
            // cbPais
            // 
            this.cbPais.FormattingEnabled = true;
            this.cbPais.Location = new System.Drawing.Point(94, 27);
            this.cbPais.Name = "cbPais";
            this.cbPais.Size = new System.Drawing.Size(167, 21);
            this.cbPais.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(46, 57);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Ciudad: ";
            // 
            // btnEliminarCiudad
            // 
            this.btnEliminarCiudad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarCiudad.Location = new System.Drawing.Point(171, 110);
            this.btnEliminarCiudad.Name = "btnEliminarCiudad";
            this.btnEliminarCiudad.Size = new System.Drawing.Size(75, 23);
            this.btnEliminarCiudad.TabIndex = 4;
            this.btnEliminarCiudad.Text = "ELIMINAR";
            this.btnEliminarCiudad.UseVisualStyleBackColor = true;
            this.btnEliminarCiudad.Click += new System.EventHandler(this.btnEliminarCiudad_Click);
            // 
            // btnModificarCiudad
            // 
            this.btnModificarCiudad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificarCiudad.Location = new System.Drawing.Point(90, 110);
            this.btnModificarCiudad.Name = "btnModificarCiudad";
            this.btnModificarCiudad.Size = new System.Drawing.Size(75, 23);
            this.btnModificarCiudad.TabIndex = 3;
            this.btnModificarCiudad.Text = "MODIFICAR";
            this.btnModificarCiudad.UseVisualStyleBackColor = true;
            this.btnModificarCiudad.Click += new System.EventHandler(this.btnModificarCiudad_Click);
            // 
            // btnGuardarCiudad
            // 
            this.btnGuardarCiudad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarCiudad.Location = new System.Drawing.Point(9, 110);
            this.btnGuardarCiudad.Name = "btnGuardarCiudad";
            this.btnGuardarCiudad.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarCiudad.TabIndex = 2;
            this.btnGuardarCiudad.Text = "GUARDAR";
            this.btnGuardarCiudad.UseVisualStyleBackColor = true;
            this.btnGuardarCiudad.Click += new System.EventHandler(this.btnGuardarCiudad_Click);
            // 
            // txtCiudad
            // 
            this.txtCiudad.Location = new System.Drawing.Point(94, 53);
            this.txtCiudad.Name = "txtCiudad";
            this.txtCiudad.Size = new System.Drawing.Size(167, 20);
            this.txtCiudad.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(57, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "País: ";
            // 
            // FrmPaisCiudad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(567, 447);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "FrmPaisCiudad";
            this.Text = "FrmPaisCiudad";
            this.Load += new System.EventHandler(this.FrmPaisCiudad_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaises)).EndInit();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCiudades)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnEliminarPais;
        private System.Windows.Forms.Button btnModificarPais;
        private System.Windows.Forms.Button btnGuardarPais;
        private System.Windows.Forms.TextBox txtPais;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvPaises;
        private System.Windows.Forms.DataGridView dgvCiudades;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnEliminarCiudad;
        private System.Windows.Forms.Button btnModificarCiudad;
        private System.Windows.Forms.Button btnGuardarCiudad;
        private System.Windows.Forms.TextBox txtCiudad;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbPais;
        private System.Windows.Forms.Label label4;
    }
}