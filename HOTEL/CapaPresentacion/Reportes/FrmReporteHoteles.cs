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
    public partial class FrmReporteHoteles : Form
    {
        //Objeto de la capa de negocio que permite realizar consultas relacionadas con hoteles
        ReporteHotelesCN objetoCN = new ReporteHotelesCN();
        public FrmReporteHoteles()
        {
            InitializeComponent();
        }
        //Metodo para mostrar todos los hoteles
        private void MostrarHoteles()
        {
            //Carga la información en el DataGridView
            dgvHoteles.DataSource = objetoCN.MostrarHoteles();
        }

        private void FrmReporteHoteles_Load(object sender, EventArgs e)
        {
            MostrarHoteles(); //Muestra los hoteles
            CargarPaises(); //Carga los paises en el ComboBox
            CargarCiudades(); //Carga las ciudades en el ComboBox
        }

        //Evento para buscar hoteles segun el texto ingresado
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvHoteles.DataSource = objetoCN.BuscarHoteles(txtBuscar.Text.Trim());
        }

        //Evento para mostrar nuevamente todos los hoteles
        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            MostrarHoteles();
        }
        //Evento para exportar el reporte a PDF
        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog guardar = new SaveFileDialog(); //Ventana para guardar el archivo
            //Nombre automatico del PDF
            guardar.FileName = "ReporteHoteles_" + DateTime.Now.ToString("dd-MM-yyyy_HH-mm") + ".pdf";
             
            guardar.Filter = "PDF (*.pdf)|*.pdf"; //Filtro para guardar PDF
            //Verifica si el usuario selecciono una ubicacion
            if (guardar.ShowDialog() == DialogResult.OK)
            {
                //Crea el documento PDF
                Document documento = new Document(PageSize.A4.Rotate(),10, 10, 20, 20);
                //Genera el archivo PDF
                PdfWriter.GetInstance(documento, new FileStream(guardar.FileName, FileMode.Create));

                documento.Open();

                //Ruta del logo del hotel
                string rutaLogo = Application.StartupPath + @"\Imagenes\logo.jpeg";
                //Verifica si existe la imagen
                if (File.Exists(rutaLogo))
                {
                    //Carga la imagen
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(rutaLogo);

                    logo.ScaleToFit(100f, 100f); //Ajusta el tamaño

                    logo.Alignment = Element.ALIGN_CENTER; //Centra la imagen

                    documento.Add(logo); //Agrega el logo al PDF
                }

                //Titulo principal del reporte
                Paragraph titulo = new Paragraph("HOTEL FLORENCIA\nREPORTE DE HOTELES\n\n",
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20));

                titulo.Alignment = Element.ALIGN_CENTER; //Título principal del reporte

                documento.Add(titulo);

                //Fecha y hora actual
                Paragraph fecha = new Paragraph("Fecha: " + DateTime.Now.ToShortDateString() + "\nHora: " + DateTime.Now.ToShortTimeString() + "\n\n");

                fecha.Alignment = Element.ALIGN_RIGHT; //Alinea el texto hacia la derecha

                documento.Add(fecha);

                //Crea la tabla del PDF
                PdfPTable tabla = new PdfPTable(dgvHoteles.Columns.Count);

                tabla.WidthPercentage = 100;

                //Recorre las columnas para crear encabezados
                foreach (DataGridViewColumn columna in dgvHoteles.Columns)
                {
                    PdfPCell celda = new PdfPCell(new Phrase(columna.HeaderText));

                    celda.BackgroundColor = BaseColor.LIGHT_GRAY;

                    tabla.AddCell(celda);
                }

                //Recorre las filas del DataGridView
                foreach (DataGridViewRow fila in dgvHoteles.Rows)
                {
                    foreach (DataGridViewCell celda in fila.Cells)
                    {
                        //Verifica si existe informacion
                        if (celda.Value != null)
                        {
                            tabla.AddCell(celda.Value.ToString());
                        }
                    }
                }

                documento.Add(tabla); //Agrega la tabla al documento

                //Mensaje final del reporte
                Paragraph final = new Paragraph("\n\nGenerado automáticamente por el Sistema Hotel Florencia.");

                final.Alignment = Element.ALIGN_CENTER; //Centra el mensaje final

                documento.Add(final); 

                documento.Close(); //Cierra el documento PDF

                MessageBox.Show("PDF exportado correctamente");  //Mensaje de confirmacion
            }


        }
        //Metodo para cargar la lista de paises

        private void CargarPaises()
        {
            DataTable tabla = objetoCN.ListaPaises(); //Obtiene los paises

            DataRow fila = tabla.NewRow(); //Crea una nueva fila

            fila["nombre"] = "Todos"; //Agrega la opcion Todos

            tabla.Rows.InsertAt(fila, 0);

            //Carga los datos /en el ComboBox
            cmbPais.DataSource = tabla;
            cmbPais.DisplayMember = "nombre";
            cmbPais.ValueMember = "nombre";
        }
        //Metodo para cargar la lista de ciudades
        private void CargarCiudades()
        {
            DataTable tabla = objetoCN.ListaCiudades(); //Obtiene las ciudades

            DataRow fila = tabla.NewRow(); //Crea una nueva fila

            fila["nombre"] = "Todos"; //Agrega la opcion Todos

            tabla.Rows.InsertAt(fila, 0);

            //Carga los datos en el ComboBox
            cmbCiudad.DataSource = tabla;

            cmbCiudad.DisplayMember = "nombre";
            cmbCiudad.ValueMember = "nombre";
        }
        //Evento para filtrar hoteles segun el pais seleccionado
        private void cmbPais_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Verifica que exista un valor seleccionado
            if (cmbPais.SelectedValue != null)
            {
                dgvHoteles.DataSource = objetoCN.FiltrarPais(cmbPais.Text);
            }
        }
        //Evento para filtrar hoteles segun la ciudad seleccionada
        private void cmbCiudad_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Verifica que exista un valor seleccionado
            if (cmbCiudad.SelectedValue != null)
            {
                dgvHoteles.DataSource = objetoCN.FiltrarCiudad(cmbCiudad.Text);
            }
        }
    }
}
