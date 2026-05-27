using HOTEL.CapaDatos;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HOTEL.CapaPresentacion
{
    public partial class FrmAPI : Form
    {
        ApiDAO objetoApi = new ApiDAO(); //Objeto de la capa de datos para utilizar las funciones de envío de correos
        DataTable tablaReservaciones = new DataTable(); //Tabla temporal donde se almacenan las reservaciones obtenidas de la BD


        public FrmAPI()
        {
            InitializeComponent();
        }

        private void FrmAPI_Load(object sender, EventArgs e)
        {
            CargarReservaciones(); //Carga las reservaciones en el ComboBox

        }
        //Botón para iniciar los recordatorios automáticos
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            //Convierte el valor ingresado a minutos
            int minutos = Convert.ToInt32(txtIntervalo.Text);
            //Configura el intervalo del Timer
            timerCorreos.Interval = minutos * 60 * 1000;

            timerCorreos.Start(); //Inicia el temporizador

            lblEstado.Text = "Activo"; //Cambia estado visual

            MessageBox.Show("Recordatorios automáticos iniciados"); //Mensaje de confirmación
        }
        //Botón para detener los recordatorios
        private void btnDetener_Click(object sender, EventArgs e)
        {
            timerCorreos.Stop(); //Detiene el Timer

            lblEstado.Text = "Inactivo"; //Cambia el estado visual

            MessageBox.Show("Recordatorios detenidos"); //Mensaje al usuario
        }
        //Evento que se ejecuta cada vez que el temporizador cumple el tiempo indicado
        private void timerCorreos_Tick(object sender, EventArgs e)
        {
            objetoApi.EnviarRecordatorios(); //Envía los recordatorios automáticos

            lblUltimoCorreo.Text = "Última revisión: " + DateTime.Now.ToShortTimeString(); //Muestra la hora de la última revisión
        }

        //Método para cargar reservaciones en el ComboBox
        private void CargarReservaciones()
        {
            tablaReservaciones = objetoApi.ListaReservaciones();//Obtiene las reservaciones

            cmbReservaciones.DataSource = tablaReservaciones;//Asigna los datos al ComboBox

            cmbReservaciones.DisplayMember = "Reservacion";//El texto que es  visible

            cmbReservaciones.ValueMember = "id_reserva"; //Valor interno
        }

        //Evento que cambia cuando se selecciona otra reservación del ComboBox
        private void cmbReservaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Verifica que exista una selección
            if (cmbReservaciones.SelectedIndex >= 0)
            {
                DataRowView fila = (DataRowView)cmbReservaciones.SelectedItem; //Obtiene la fila seleccionada
                //Carga datos en controles
                txtCliente.Text = fila["Cliente"].ToString();

                txtCorreo.Text = fila["correo"].ToString();

                txtHotel.Text = fila["Hotel"].ToString();

                dtpIngreso.Value = Convert.ToDateTime( fila["fecha_ingreso"]);

                dtpSalida.Value = Convert.ToDateTime(fila["fecha_salida"]);
            }
        }
        //Botón para enviar confirmación manual
        private void btnEnviar_Click(object sender, EventArgs e)
        {
            try
            {
                // Llama método para enviar correo
                objetoApi.EnviarConfirmacion(txtCorreo.Text, txtCliente.Text, txtHotel.Text,  dtpIngreso.Value, dtpSalida.Value);

                MessageBox.Show("Correo enviado correctamente"); //Mensaje de q se envio con éxito

                DataRowView fila = (DataRowView)cmbReservaciones.SelectedItem; //Obtiene la fila seleccionada

                tablaReservaciones.Rows.Remove(fila.Row); //Elimina la reservación enviada de la lista visual
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);//Muestra error si ocurre problema
            }
        }
    }
}
