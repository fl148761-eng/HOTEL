using HOTEL.CapaDatos;
using HOTEL.CapaNegocio;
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
    public partial class FrmHotel : Form
    {
        //Objeto de capa negocio para realizar operaciones relacionadas con los hoteles
        HotelCN objetoCN = new HotelCN();

        int idHotelSeleccionado = 0; //Variable que almacena el hotel seleccionado en el DataGridView

        public FrmHotel()
        {
            InitializeComponent();
        }

        private void FrmHotel_Load(object sender, EventArgs e)
        {
            MostrarHoteles(); //Carga los hoteles existentes
            CargarCiudades(); //Carga las ciudades para registrar hotel
            CargarPaisesFiltro(); //Carga los países para filtros
            CargarCiudadesFiltro();//Carga las ciudades para filtros
        }
        //Método para mostrar hoteles
        private void MostrarHoteles()
        {
            dgvHoteles.DataSource = objetoCN.MostrarHoteles();
        }
        //Carga ciudades al ComboBox
        private void CargarCiudades()
        {
            cbCiudadHotel.DataSource = objetoCN.ComboCiudades();

            cbCiudadHotel.DisplayMember = "nombre";

            cbCiudadHotel.ValueMember = "id_ciudad";
        }

        //BOTÓN PARA GUARDAR HOTEL
        private void btnGuardarHotel_Click(object sender, EventArgs e)
        {
            //Guarda hotel en la BD
            int resultado =  objetoCN.GuardarHotel(txtNombreHotel.Text, Convert.ToInt32(cbCiudadHotel.SelectedValue),
            txtDireccion.Text, txtTelefono.Text, txtCorreo.Text, Convert.ToInt32(txtCategoria.Text));
            //Verifica si se guardó
            if (resultado > 0)
            {
                MessageBox.Show("Hotel guardado");

                MostrarHoteles();
            }
        }
        //Evento al seleccionar fila del DataGridView
        private void dgvHoteles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvHoteles.Rows[e.RowIndex]; //Obtiene la fila seleccionada

                idHotelSeleccionado = Convert.ToInt32(fila.Cells["id_hotel"].Value); //Guarda ID seleccionado
                //Carga los datos a las cajas de texto
                txtNombreHotel.Text = fila.Cells["Hotel"].Value.ToString();

                txtCategoria.Text = fila.Cells["categoria"].Value.ToString();

                txtDireccion.Text = fila.Cells["direccion"].Value.ToString();

                txtTelefono.Text = fila.Cells["telefono"].Value.ToString();

                txtCorreo.Text = fila.Cells["correo"].Value.ToString();
            }
        }
        //BOTÓN PARA MODIFICAR HOTEL
        private void btnModificarHotel_Click(object sender, EventArgs e)
        {
            //Verifica que exista hotel seleccionado
            if (idHotelSeleccionado > 0)
            {
                int resultado = objetoCN.ModificarHotel(idHotelSeleccionado,txtNombreHotel.Text, Convert.ToInt32(cbCiudadHotel.SelectedValue),
                txtDireccion.Text, txtTelefono.Text, txtCorreo.Text,Convert.ToInt32(txtCategoria.Text));

                if (resultado > 0)
                {
                    MessageBox.Show("Hotel modificado");

                    MostrarHoteles();
                }
                else
                {
                    MessageBox.Show("Error al modificar");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un hotel para modificar");
            }
        }
        //BOTÓN PARA ELIMINAR HOTEL
        private void btnEliminarHotel_Click(object sender, EventArgs e)
        {
            if (idHotelSeleccionado > 0)
            {
                int resultado = objetoCN.EliminarHotel(idHotelSeleccionado);

                if (resultado > 0)
                {
                    MessageBox.Show("Hotel eliminado");

                    MostrarHoteles();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un hotel");
            }
        }

        //Carga los países para filtros
        private void CargarPaisesFiltro()
        {
            cbFiltroPais.DataSource = objetoCN.ComboPaises();

            cbFiltroPais.DisplayMember = "nombre";

            cbFiltroPais.ValueMember = "nombre";
        }
        //Carga las ciudades para filtros
        private void CargarCiudadesFiltro()
        {
            cbFiltroCiudad.DataSource = objetoCN.ComboCiudades();

            cbFiltroCiudad.DisplayMember = "nombre";

            cbFiltroCiudad.ValueMember = "nombre";
        }
        //BOTÓN PARA BUSCAR HOTEL
        private void btnBuscarHotel_Click(object sender, EventArgs e)
        {
            dgvHoteles.DataSource = objetoCN.BuscarHoteles(txtBuscarHotel.Text, cbFiltroPais.Text, cbFiltroCiudad.Text);
        }
        //BOTÓN PARA MOSTRAR TODOS
        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            MostrarHoteles();
        }
    }
}
