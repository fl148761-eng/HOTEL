namespace HOTEL
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnUsuario = new System.Windows.Forms.Button();
            this.btnHotel = new System.Windows.Forms.Button();
            this.btnReservacion = new System.Windows.Forms.Button();
            this.btnDash = new System.Windows.Forms.Button();
            this.btnApi = new System.Windows.Forms.Button();
            this.btnPaisCuidad = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnUsuario
            // 
            this.btnUsuario.Location = new System.Drawing.Point(34, 22);
            this.btnUsuario.Name = "btnUsuario";
            this.btnUsuario.Size = new System.Drawing.Size(130, 23);
            this.btnUsuario.TabIndex = 0;
            this.btnUsuario.Text = "Reporte usuario";
            this.btnUsuario.UseVisualStyleBackColor = true;
            this.btnUsuario.Click += new System.EventHandler(this.btnUsuario_Click);
            // 
            // btnHotel
            // 
            this.btnHotel.Location = new System.Drawing.Point(34, 68);
            this.btnHotel.Name = "btnHotel";
            this.btnHotel.Size = new System.Drawing.Size(130, 23);
            this.btnHotel.TabIndex = 1;
            this.btnHotel.Text = "Reporte Hotel";
            this.btnHotel.UseVisualStyleBackColor = true;
            this.btnHotel.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnReservacion
            // 
            this.btnReservacion.Location = new System.Drawing.Point(34, 118);
            this.btnReservacion.Name = "btnReservacion";
            this.btnReservacion.Size = new System.Drawing.Size(130, 23);
            this.btnReservacion.TabIndex = 2;
            this.btnReservacion.Text = "Reporte Reservación";
            this.btnReservacion.UseVisualStyleBackColor = true;
            this.btnReservacion.Click += new System.EventHandler(this.btnReservacion_Click);
            // 
            // btnDash
            // 
            this.btnDash.Location = new System.Drawing.Point(34, 166);
            this.btnDash.Name = "btnDash";
            this.btnDash.Size = new System.Drawing.Size(130, 23);
            this.btnDash.TabIndex = 3;
            this.btnDash.Text = "DashBoard";
            this.btnDash.UseVisualStyleBackColor = true;
            this.btnDash.Click += new System.EventHandler(this.btnDash_Click);
            // 
            // btnApi
            // 
            this.btnApi.Location = new System.Drawing.Point(34, 212);
            this.btnApi.Name = "btnApi";
            this.btnApi.Size = new System.Drawing.Size(130, 23);
            this.btnApi.TabIndex = 4;
            this.btnApi.Text = "API";
            this.btnApi.UseVisualStyleBackColor = true;
            this.btnApi.Click += new System.EventHandler(this.btnApi_Click);
            // 
            // btnPaisCuidad
            // 
            this.btnPaisCuidad.Location = new System.Drawing.Point(34, 257);
            this.btnPaisCuidad.Name = "btnPaisCuidad";
            this.btnPaisCuidad.Size = new System.Drawing.Size(130, 23);
            this.btnPaisCuidad.TabIndex = 5;
            this.btnPaisCuidad.Text = "Cuidad Y Pais";
            this.btnPaisCuidad.UseVisualStyleBackColor = true;
            this.btnPaisCuidad.Click += new System.EventHandler(this.btnPaisCuidad_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(184, 22);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 23);
            this.button1.TabIndex = 6;
            this.button1.Text = "Hoteles";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(184, 68);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(130, 23);
            this.button2.TabIndex = 7;
            this.button2.Text = "Reporte Disponibilidad";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(567, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnPaisCuidad);
            this.Controls.Add(this.btnApi);
            this.Controls.Add(this.btnDash);
            this.Controls.Add(this.btnReservacion);
            this.Controls.Add(this.btnHotel);
            this.Controls.Add(this.btnUsuario);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnUsuario;
        private System.Windows.Forms.Button btnHotel;
        private System.Windows.Forms.Button btnReservacion;
        private System.Windows.Forms.Button btnDash;
        private System.Windows.Forms.Button btnApi;
        private System.Windows.Forms.Button btnPaisCuidad;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}

