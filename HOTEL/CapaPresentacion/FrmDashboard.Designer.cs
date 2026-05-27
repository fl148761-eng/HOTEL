namespace HOTEL.CapaPresentacion
{
    partial class FrmDashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtClientes = new System.Windows.Forms.TextBox();
            this.txtHoteles = new System.Windows.Forms.TextBox();
            this.txtIngresos = new System.Windows.Forms.TextBox();
            this.txtReservaciones = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtOcupadas = new System.Windows.Forms.TextBox();
            this.txtDisponibles = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtHotel = new System.Windows.Forms.TextBox();
            this.txtCiudad = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.chartHabitaciones = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartHoteles = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHabitaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHoteles)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(94, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Reservaciones: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(125, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ingresos: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(129, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Hoteles: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 52);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(155, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Ciudad Con Mayor Ocupación: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(224, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(177, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "DASHBOARD HOTEL FLORENCIA";
            // 
            // txtClientes
            // 
            this.txtClientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtClientes.Location = new System.Drawing.Point(181, 110);
            this.txtClientes.Name = "txtClientes";
            this.txtClientes.ReadOnly = true;
            this.txtClientes.Size = new System.Drawing.Size(100, 20);
            this.txtClientes.TabIndex = 8;
            this.txtClientes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtHoteles
            // 
            this.txtHoteles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHoteles.Location = new System.Drawing.Point(181, 84);
            this.txtHoteles.Name = "txtHoteles";
            this.txtHoteles.ReadOnly = true;
            this.txtHoteles.Size = new System.Drawing.Size(100, 20);
            this.txtHoteles.TabIndex = 7;
            this.txtHoteles.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtIngresos
            // 
            this.txtIngresos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIngresos.Location = new System.Drawing.Point(181, 58);
            this.txtIngresos.Name = "txtIngresos";
            this.txtIngresos.ReadOnly = true;
            this.txtIngresos.Size = new System.Drawing.Size(100, 20);
            this.txtIngresos.TabIndex = 6;
            this.txtIngresos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtReservaciones
            // 
            this.txtReservaciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReservaciones.Location = new System.Drawing.Point(181, 32);
            this.txtReservaciones.Name = "txtReservaciones";
            this.txtReservaciones.ReadOnly = true;
            this.txtReservaciones.Size = new System.Drawing.Size(100, 20);
            this.txtReservaciones.TabIndex = 5;
            this.txtReservaciones.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtClientes);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtReservaciones);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtHoteles);
            this.groupBox1.Controls.Add(this.txtIngresos);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 43);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(300, 161);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ESTADÍSTICAS GENERALES";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtDisponibles);
            this.groupBox2.Controls.Add(this.txtOcupadas);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Location = new System.Drawing.Point(12, 210);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(300, 102);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ESTADO DE HABITACIONES";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(111, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Disponibles: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(116, 52);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Ocupadas: ";
            // 
            // txtOcupadas
            // 
            this.txtOcupadas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOcupadas.Location = new System.Drawing.Point(181, 48);
            this.txtOcupadas.Name = "txtOcupadas";
            this.txtOcupadas.ReadOnly = true;
            this.txtOcupadas.Size = new System.Drawing.Size(100, 20);
            this.txtOcupadas.TabIndex = 9;
            this.txtOcupadas.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtDisponibles
            // 
            this.txtDisponibles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDisponibles.Location = new System.Drawing.Point(181, 22);
            this.txtDisponibles.Name = "txtDisponibles";
            this.txtDisponibles.ReadOnly = true;
            this.txtDisponibles.Size = new System.Drawing.Size(100, 20);
            this.txtDisponibles.TabIndex = 11;
            this.txtDisponibles.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtHotel);
            this.groupBox3.Controls.Add(this.txtCiudad);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Location = new System.Drawing.Point(12, 318);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(300, 102);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "INFORMACIÓN DESTACADA";
            // 
            // txtHotel
            // 
            this.txtHotel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHotel.Location = new System.Drawing.Point(181, 22);
            this.txtHotel.Name = "txtHotel";
            this.txtHotel.ReadOnly = true;
            this.txtHotel.Size = new System.Drawing.Size(100, 20);
            this.txtHotel.TabIndex = 11;
            this.txtHotel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtCiudad
            // 
            this.txtCiudad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCiudad.Location = new System.Drawing.Point(181, 48);
            this.txtCiudad.Name = "txtCiudad";
            this.txtCiudad.ReadOnly = true;
            this.txtCiudad.Size = new System.Drawing.Size(100, 20);
            this.txtCiudad.TabIndex = 9;
            this.txtCiudad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(128, 113);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 13);
            this.label8.TabIndex = 10;
            this.label8.Text = "Clientes: ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(77, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(101, 13);
            this.label9.TabIndex = 9;
            this.label9.Text = "Hotel más utilizado: ";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.chartHabitaciones);
            this.groupBox4.Location = new System.Drawing.Point(327, 42);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(405, 182);
            this.groupBox4.TabIndex = 13;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "GRÁFICA HABITACIONES DISPONIBLES VS OCUPADAS";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.chartHoteles);
            this.groupBox5.Location = new System.Drawing.Point(327, 238);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(405, 182);
            this.groupBox5.TabIndex = 14;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "RESERVACIONES POR HOTEL";
            // 
            // chartHabitaciones
            // 
            chartArea1.Name = "ChartArea1";
            this.chartHabitaciones.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartHabitaciones.Legends.Add(legend1);
            this.chartHabitaciones.Location = new System.Drawing.Point(6, 30);
            this.chartHabitaciones.Name = "chartHabitaciones";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartHabitaciones.Series.Add(series1);
            this.chartHabitaciones.Size = new System.Drawing.Size(393, 146);
            this.chartHabitaciones.TabIndex = 0;
            this.chartHabitaciones.Text = "chart1";
            // 
            // chartHoteles
            // 
            chartArea2.Name = "ChartArea1";
            this.chartHoteles.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartHoteles.Legends.Add(legend2);
            this.chartHoteles.Location = new System.Drawing.Point(6, 30);
            this.chartHoteles.Name = "chartHoteles";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartHoteles.Series.Add(series2);
            this.chartHoteles.Size = new System.Drawing.Size(393, 146);
            this.chartHoteles.TabIndex = 1;
            this.chartHoteles.Text = "chart2";
            // 
            // FrmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(744, 443);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Name = "FrmDashboard";
            this.Text = "FrmDashboard";
            this.Load += new System.EventHandler(this.FrmDashboard_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartHabitaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHoteles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtClientes;
        private System.Windows.Forms.TextBox txtHoteles;
        private System.Windows.Forms.TextBox txtIngresos;
        private System.Windows.Forms.TextBox txtReservaciones;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtDisponibles;
        private System.Windows.Forms.TextBox txtOcupadas;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtHotel;
        private System.Windows.Forms.TextBox txtCiudad;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHabitaciones;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHoteles;
    }
}