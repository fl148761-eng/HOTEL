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
    public partial class FrmReporteUsuarios : Form
    {
        //Objeto de la capa negocio encargado de realizar operaciones de usuarios
        ReporteUsuariosCN objetoCN = new ReporteUsuariosCN();
        public FrmReporteUsuarios()
        {
            InitializeComponent();
        }


        //Metodo para mostrar todos los usuarios registrados
        private void MostrarUsuarios()
        {
            //Carga los datos en el DataGridView
            dgvUsuarios.DataSource = objetoCN.MostrarUsuarios();
        }

        private void FrmReporteUsuarios_Load(object sender, EventArgs e)
        {
            MostrarUsuarios();  //Muestrar los usuarios
            CargarRoles(); //Carga la lista de roles

            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Inactivo");
            cmbEstado.SelectedIndex = 0;
        }

        //Boton para volver a mostrar todos los usuarios
        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            MostrarUsuarios();
        }
        //Boton para buscar los usuarios
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvUsuarios.DataSource = objetoCN.BuscarUsuarios(txtBuscar.Text.Trim());
        }


        //Evento para exportar el reporte a PDF
        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog guardar = new SaveFileDialog(); //Ventana para guardar PDF
            //Nombre automatico del archivo
            guardar.FileName = "ReporteUsuarios_" + DateTime.Now.ToString("dd-MM-yyyy_HH-mm") +".pdf";

            guardar.Filter = "PDF (*.pdf)|*.pdf";//Filtro PDF
            //Verifica si el usuario selecciono una ubicacion
            if (guardar.ShowDialog() == DialogResult.OK)
            {
                //Crear documento
                Document documento = new Document(PageSize.A4.Rotate(), 10, 10, 20, 20); //Crear documento PDF

                PdfWriter.GetInstance(documento, new FileStream(guardar.FileName, FileMode.Create)); //Crear archivo PDF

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
                Paragraph titulo = new Paragraph("HOTEL FLORENCIA\nREPORTE DE USUARIOS\n\n",
                FontFactory.GetFont( FontFactory.HELVETICA_BOLD, 20));

                titulo.Alignment = Element.ALIGN_CENTER;
                documento.Add(titulo);

                //Fecha y hora actual
                Paragraph fecha = new Paragraph("Fecha: " + DateTime.Now.ToShortDateString() +
                "\nHora: " + DateTime.Now.ToShortTimeString() + "\n\n");

                fecha.Alignment = Element.ALIGN_RIGHT;
                documento.Add(fecha);

                //Crear la tabla PDF
                PdfPTable tabla = new PdfPTable(dgvUsuarios.Columns.Count);

                tabla.WidthPercentage = 100;

                //Agregar los encabezados
                foreach (DataGridViewColumn columna in dgvUsuarios.Columns)
                {
                    PdfPCell celda = new PdfPCell(new Phrase(columna.HeaderText));

                    celda.BackgroundColor = BaseColor.LIGHT_GRAY;

                    tabla.AddCell(celda);
                }

                //Agregar las filas
                foreach (DataGridViewRow fila in dgvUsuarios.Rows)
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
        //Metodo para ¿Filtrar usuarios segun estado
        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvUsuarios.DataSource = objetoCN.FiltrarEstado(cmbEstado.Text);
        }
        //Metodo para cargar roles
        private void CargarRoles()
        {
            DataTable tablaRoles = objetoCN.ListaRoles(); //Obtener roles de la BD

            DataRow fila = tablaRoles.NewRow(); //Crear una fila nueva

            fila["nombre"] = "Todos"; //Agregar la opcion Todos

            tablaRoles.Rows.InsertAt(fila, 0);
            //Cargar el ComboBox
            cmbRol.DataSource = tablaRoles;

            cmbRol.DisplayMember = "nombre";
            cmbRol.ValueMember = "nombre";
        }
        //Metodo para Filtrar usuarios segun rol
        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRol.SelectedValue != null)
            {
                dgvUsuarios.DataSource = objetoCN.FiltrarRol(cmbRol.Text);
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
