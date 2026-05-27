using HOTEL.CapaPresentacion;
using HOTEL.CapaPresentacion.Reportes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HOTEL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            //Abrir nuevo formulario
            FrmReporteUsuarios frm = new FrmReporteUsuarios();

            frm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmReporteHoteles frm = new FrmReporteHoteles();

            frm.Show();
            this.Hide();
        }

        private void btnReservacion_Click(object sender, EventArgs e)
        {
            FrmReporteReservaciones frm = new FrmReporteReservaciones();

            frm.Show();
            this.Hide();
        }

        private void btnDash_Click(object sender, EventArgs e)
        {
            FrmDashboard frm = new FrmDashboard();

            frm.Show();
            this.Hide();
        }

        private void btnApi_Click(object sender, EventArgs e)
        {
            FrmAPI frm = new FrmAPI();

            frm.Show();
            this.Hide();
        }

        private void btnPaisCuidad_Click(object sender, EventArgs e)
        {
            FrmPaisCiudad frm = new FrmPaisCiudad();

            frm.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            FrmHotel frm = new FrmHotel();

            frm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmReporteDisponibilidad frm = new FrmReporteDisponibilidad();

            frm.Show();
            this.Hide();
        }
    }
}
