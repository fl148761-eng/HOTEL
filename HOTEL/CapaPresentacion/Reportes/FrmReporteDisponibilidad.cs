using HOTEL.CapaNegocio.ReportesCN;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HOTEL.CapaPresentacion.Reportes
{
    public partial class FrmReporteDisponibilidad : Form
    {
        //Objeto de la capa de negocio q permite realizar consultas de disponibilidad
        ReporteDisponibilidadCN objetoCN = new ReporteDisponibilidadCN();
        public FrmReporteDisponibilidad()
        {
            InitializeComponent();
        }
        //Metodo para mostrar todas las habitaciones disponibles
        private void MostrarDisponibles()
        {
            //Carga los datos en el DataGridView
            dgvDisponibilidad.DataSource = objetoCN.MostrarDisponibles();
        }

        //Metodo para cargar la lista de hoteles en el ComboBox
        private void CargarHoteles()
        {
            DataTable tabla = objetoCN.ListaHoteles(); //Obtiene la lista de hoteles

            cmbHotel.Items.Clear(); //Limpia los elementos actuales

            cmbHotel.Items.Add("Todos"); //Agrega la opcion Todos

            //Recorre la tabla y agrega los nombres de hoteles
            foreach (DataRow fila in tabla.Rows) 
            {
                cmbHotel.Items.Add(fila["nombre"].ToString());
            }

            cmbHotel.SelectedIndex = 0; //Selecciona la primera opcion
        }

        private void FrmReporteHabitaciones_Load(object sender, EventArgs e)
        {
            MostrarDisponibles(); //Muestra las habitaciones disponibles
            CargarHoteles();//Carga los hoteles en el ComboBox
        }

        //Evento para buscar habitaciones segun el texto ingresado
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvDisponibilidad.DataSource = objetoCN.BuscarDisponibilidad(txtBuscar.Text.Trim());
        }

        //Evento para volver a mostrar todos los registros
        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            dgvDisponibilidad.DataSource = objetoCN.BuscarDisponibilidad(txtBuscar.Text.Trim());
        }
        //Evento que filtra por hotel seleccionado
        private void cmbHotel_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvDisponibilidad.DataSource = objetoCN.FiltrarDisponibilidad(cmbHotel.Text, dtpFecha.Value);
        }

        //Evento que filtra por fecha seleccionada
        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            dgvDisponibilidad.DataSource = objetoCN.FiltrarDisponibilidad(cmbHotel.Text, dtpFecha.Value);
        }

        //Evento que realiza busqueda automatica mientras se escribe
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            dgvDisponibilidad.DataSource = objetoCN.BuscarDisponibilidad(txtBuscar.Text.Trim());
        }
        //Evento para exportar el reporte en PDF
        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog guardar = new SaveFileDialog(); //Ventana para guardar el archivo PDF

            //Nombre automatico del archivo
            guardar.FileName = "ReporteDisponibilidad_" + DateTime.Now.ToString("dd-MM-yyyy_HH-mm") + ".pdf";

            guardar.Filter = "PDF (*.pdf)|*.pdf"; //Filtro para guardar como PDF

            //Verifica si el usuario selecciono una ubicacion
            if (guardar.ShowDialog() == DialogResult.OK)
            {
                //Crea el documento PDF
                Document documento = new Document(PageSize.A4.Rotate(), 10, 10, 20, 20);
                //Crea el archivo PDF
                PdfWriter.GetInstance(documento, new FileStream(guardar.FileName, FileMode.Create));

                documento.Open();

                //Ruta del logo del hotel
                string rutaLogo = Application.StartupPath + @"\Imagenes\logo.jpeg";
                //Verifica si existe la imagen
                if (File.Exists(rutaLogo))
                {
                    //Carga la imagen
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(rutaLogo);

                    logo.ScaleToFit(100f, 100f);  //Ajusta el tamaño del logo

                    logo.Alignment = Element.ALIGN_CENTER; //Centra la imagen

                    documento.Add(logo);  //Agrega el logo al PDF
                }

                //Titulo principal del reporte
                Paragraph titulo = new Paragraph("HOTEL FLORENCIA\n" + "REPORTE DE DISPONIBILIDAD\n\n",

                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20));

                titulo.Alignment = Element.ALIGN_CENTER; //Centra el titulo

                documento.Add(titulo);

                //Muestra la Fecha y hora actual
                Paragraph fecha = new Paragraph("Fecha: " + DateTime.Now.ToShortDateString() + "\nHora: " + DateTime.Now.ToShortTimeString() + "\n\n");

                fecha.Alignment = Element.ALIGN_RIGHT; //Alinea a la derecha

                documento.Add(fecha);

                //Crea la tabla del PDF
                PdfPTable tabla = new PdfPTable(dgvDisponibilidad.Columns.Count);

                tabla.WidthPercentage = 100;

                //Recorre las columnas para crear encabezados
                foreach (DataGridViewColumn columna in dgvDisponibilidad.Columns)
                {
                    PdfPCell celda = new PdfPCell(new Phrase(columna.HeaderText));

                    celda.BackgroundColor = BaseColor.LIGHT_GRAY; //Color del encabezado

                    tabla.AddCell(celda);
                }

                //Recorre las filas del DataGridView
                foreach (DataGridViewRow fila in dgvDisponibilidad.Rows)
                {
                    foreach (DataGridViewCell celda in fila.Cells)
                    {
                        //Verifica si la celda contiene informacion
                        if (celda.Value != null)
                        {
                            tabla.AddCell(celda.Value.ToString());
                        }
                    }
                }

                documento.Add(tabla);  //Agrega la tabla al documento

                //Mensaje final del reporte
                Paragraph final = new Paragraph("\n\nGenerado automáticamente " + "por el Sistema Hotel Florencia.");

                final.Alignment = Element.ALIGN_CENTER; //Centra el mensaje final

                documento.Add(final); 

                documento.Close(); //Cierra el documento PDF

                MessageBox.Show("PDF exportado correctamente"); //Mensaje de confirmación
            }
        }
    }
}
