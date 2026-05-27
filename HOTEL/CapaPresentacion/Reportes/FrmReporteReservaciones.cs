using HOTEL.CapaNegocio.ReportesCN;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace HOTEL.CapaPresentacion.Reportes
{
    public partial class FrmReporteReservaciones : Form
    {
        //Objeto de capa negocio encargado de las operaciones del reporte
        ReporteReservacionesCN objetoCN = new ReporteReservacionesCN();
        public FrmReporteReservaciones()
        {
            InitializeComponent();
        }
        //Metodo para mostrar todas las reservaciones
        private void MostrarReservaciones()
        {
            //Carga la información en el DataGridView
            dgvReservaciones.DataSource = objetoCN.MostrarReservaciones();
        }

        private void FrmReporteReservaciones_Load(object sender, EventArgs e)
        {
            MostrarReservaciones();//Muestra todas las reservaciones
            CargarEstados(); //Carga los estados en el ComboBox
        }
        //Evento para buscar reservaciones
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvReservaciones.DataSource = objetoCN.BuscarReservaciones(txtBuscar.Text.Trim());
        }
        //Evento para mostrar todos los registros
        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            MostrarReservaciones();
        }
        //Evento para exportar el reporte a PDF
        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog guardar = new SaveFileDialog(); //Ventana para guardar PDF
            //Nombre automatico del archivo
            guardar.FileName = "ReporteReservaciones_" + DateTime.Now.ToString("dd-MM-yyyy_HH-mm") +".pdf";

            guardar.Filter = "PDF (*.pdf)|*.pdf";//Filtro PDF
            //Verifica si el usuario selecciono una ubicacion
            if (guardar.ShowDialog() == DialogResult.OK)
            {
                //Crear documento PDF
                Document documento = new Document(PageSize.A4.Rotate(),10, 10, 20, 20);
                //Crear archivo PDF
                PdfWriter.GetInstance(documento, new FileStream(guardar.FileName, FileMode.Create));

                documento.Open();

                //Ruta del logo
                string rutaLogo = Application.StartupPath + @"\Imagenes\logo.jpeg";
                //Verifica existencia del logo
                if (File.Exists(rutaLogo))
                {
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(rutaLogo); //Carga la imagen

                    logo.ScaleToFit(100f, 100f); //Ajusta el tamaño

                    logo.Alignment = Element.ALIGN_CENTER; //Centra la imagen
                     
                    documento.Add(logo); //Agrega el logo
                }

                //Título principal
                Paragraph titulo = new Paragraph("HOTEL FLORENCIA\nREPORTE DE RESERVACIONES\n\n",
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20));

                titulo.Alignment = Element.ALIGN_CENTER;

                documento.Add(titulo);

                //Fecha y hora actual
                Paragraph fecha = new Paragraph("Fecha: " + DateTime.Now.ToShortDateString() +
                "\nHora: " + DateTime.Now.ToShortTimeString() + "\n\n");

                fecha.Alignment = Element.ALIGN_RIGHT;

                documento.Add(fecha);

                //Crear la tabla PDF
                PdfPTable tabla = new PdfPTable(dgvReservaciones.Columns.Count);

                tabla.WidthPercentage = 100;

                //Agregar los encabezados
                foreach (DataGridViewColumn columna in dgvReservaciones.Columns)
                {
                    PdfPCell celda = new PdfPCell(new Phrase(columna.HeaderText));

                    celda.BackgroundColor = BaseColor.LIGHT_GRAY;

                    tabla.AddCell(celda);
                }

                //Agregar las filas
                foreach (DataGridViewRow fila in dgvReservaciones.Rows)
                {
                    foreach (DataGridViewCell celda in fila.Cells)
                    {
                        if (celda.Value != null)
                        {
                            tabla.AddCell(celda.Value.ToString());
                        }
                    }
                }

                documento.Add(tabla); //Agregar la tabla al PDF

                //Mensaje final
                Paragraph final = new Paragraph("\n\nGenerado automáticamente por el Sistema Hotel Florencia.");

                final.Alignment = Element.ALIGN_CENTER;

                documento.Add(final);

                documento.Close();

                MessageBox.Show("PDF exportado correctamente");
            }
        }
        //Metodo para cargar los estados de reserva
        private void CargarEstados()
        {
            DataTable tablaEstados = objetoCN.ListaEstadosReserva(); //Obtiene estados desde la BD

            DataRow fila = tablaEstados.NewRow(); //Crear una fila nueva

            fila["estado"] = "Todos"; //Agregar opcion Todos

            tablaEstados.Rows.InsertAt(fila, 0); //Insertar la opcion al inicio

            cmbEstadoReserva.DataSource = tablaEstados; //Asigna al ComboBox

            cmbEstadoReserva.DisplayMember = "estado";
            cmbEstadoReserva.ValueMember = "estado";
        }
        //Evento para filtrar por estado seleccionado
        private void cmbEstadoReserva_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Verifica selección valida
            if (cmbEstadoReserva.SelectedValue != null)
            {
                dgvReservaciones.DataSource = objetoCN.FiltrarEstadoReserva(cmbEstadoReserva.Text);
            }
        }
    }
}
