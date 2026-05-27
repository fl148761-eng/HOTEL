using HOTEL.CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting; //Librería para trabajar gráficas

namespace HOTEL.CapaPresentacion
{
    public partial class FrmDashboard : Form
    {
        //Objeto de capa negocio para obtener los datos estadísticos del sistema
        DashboardCN objetoCN = new DashboardCN();

        public FrmDashboard()
        {
            InitializeComponent();
        }
        //Método para cargar información general del dashboard
        private void CargarDashboard()
        {
            txtReservaciones.Text = objetoCN.TotalReservaciones().ToString(); //Total de reservaciones

            txtIngresos.Text = "Q " + objetoCN.TotalIngresos().ToString();//Ingresos acumulados

            txtHoteles.Text = objetoCN.TotalHoteles().ToString();//Cantidad total de hoteles

            txtClientes.Text = objetoCN.TotalClientes().ToString();//Cantidad total de clientes

            txtDisponibles.Text = objetoCN.HabitacionesDisponibles().ToString();//Habitaciones disponibles

            txtOcupadas.Text = objetoCN.HabitacionesOcupadas().ToString();//Habitaciones ocupadas

            txtHotel.Text = objetoCN.HotelMasUtilizado();//Hotel más utilizado

            txtCiudad.Text = objetoCN.CiudadMayorOcupacion();//Ciudad con mayor ocupación

        }

        //GRÁFICA DE HABITACIONES
        private void GraficaHabitaciones()
        {
            chartHabitaciones.Series.Clear(); //Limpia lass gráficas anteriores

            Series serie = new Series("Habitaciones"); //Crea nueva serie de datos

            serie.ChartType = SeriesChartType.Pie;

            serie.Points.AddXY("Disponibles", objetoCN.HabitacionesDisponibles()); //Agrega habitaciones disponibles

            serie.Points.AddXY("Ocupadas", objetoCN.HabitacionesOcupadas()); //Agrega habitaciones ocupadas

            chartHabitaciones.Series.Add(serie); //Agrega serie a la gráfica
        }

        //GRAFICA RESERVACIONES POR HOTEL
        private void GraficaHoteles()
        {
            chartHoteles.Series.Clear(); //Limpia la gráfica anterior

            Series serie = new Series("Reservaciones"); //Nueva serie de datos

            serie.ChartType = SeriesChartType.Bar;  //Tipo barras

            DataTable tabla = objetoCN.ReservacionesPorHotel();//Obtiene la información desde el SQL
            //Recorre registros obtenidos
            foreach (DataRow fila in tabla.Rows)
            {
                serie.Points.AddXY(fila["nombre"].ToString(), fila["Total"]); //Agrega datos a gráfica
            }

            chartHoteles.Series.Add(serie); //Agrega la serie a la gráfica
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            CargarDashboard(); //Carga información general

            GraficaHabitaciones();//Carga gráfica habitaciones

            GraficaHoteles();//Carga gráfica hoteles
        }
    }
}
