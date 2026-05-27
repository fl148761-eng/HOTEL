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
    public partial class FrmPaisCiudad : Form
    {
        //Objeto de capa negocio para manejar las operaciones de países y ciudades
        PaisCiudadCN objetoCN = new PaisCiudadCN();

        //Variables para guardar el ID seleccionado del país y ciudad
        int idPaisSeleccionado = 0;
        int idCiudadSeleccionada = 0;

        public FrmPaisCiudad()
        {
            InitializeComponent();
        }

        private void FrmPaisCiudad_Load(object sender, EventArgs e)
        {
            MostrarPaises(); //Muestra los paises
            CargarPaises(); //Carga los paises al comoBox
            MostrarCiudades(); //Muestra las ciudades
        }
        //Muestrar países registrados
        private void MostrarPaises()
        {
            dgvPaises.DataSource = objetoCN.MostrarPaises();
        }
        //BOTÓN PARA GUARDAR PAÍS
        private void btnGuardarPais_Click(object sender, EventArgs e)
        {
            int resultado = objetoCN.GuardarPais(txtPais.Text); //Guarda país en la base de datos

            if (resultado > 0)
            {
                MessageBox.Show("País guardado");

                //Actualiza  la información
                MostrarPaises();

                CargarPaises();

                txtPais.Clear();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }
        //Seleccionar país desde el DataGridView
        private void dgvPaises_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvPaises.Rows[e.RowIndex]; 

                idPaisSeleccionado = Convert.ToInt32(fila.Cells["id_pais"].Value); //Guarda el ID seleccionado

                txtPais.Text = fila.Cells["nombre"].Value.ToString(); //Carga el nombre en el TextBox
            }
        }
        //BOTÓN PARA MODIFICAR PAÍS
        private void btnModificarPais_Click(object sender, EventArgs e)
        {
            int resultado = objetoCN.ModificarPais(idPaisSeleccionado,txtPais.Text);

            if (resultado > 0)
            {
                MessageBox.Show("País modificado");

                MostrarPaises();

                CargarPaises();

                txtPais.Clear();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }
        //BOTÓN PARA ELIMINAR PAÍS
        private void btnEliminarPais_Click(object sender, EventArgs e)
        {
            int resultado = objetoCN.EliminarPais(idPaisSeleccionado);

            if (resultado > 0)
            {
                MessageBox.Show("País eliminado");

                MostrarPaises();

                CargarPaises();

                txtPais.Clear();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        //Carga el ComboBox de países
        private void CargarPaises()
        {
            cbPais.DataSource = objetoCN.ComboPaises();

            cbPais.DisplayMember = "nombre";

            cbPais.ValueMember = "id_pais";
        }
        //Muestrar las ciudades
        private void MostrarCiudades()
        {
            dgvCiudades.DataSource = objetoCN.MostrarCiudades();
        }
        //BOTÓN PARA GUARDAR CIUDAD
        private void btnGuardarCiudad_Click(object sender, EventArgs e)
        {
            int resultado = objetoCN.GuardarCiudad(txtCiudad.Text, Convert.ToInt32(cbPais.SelectedValue));

            if (resultado > 0)
            {
                MessageBox.Show("Ciudad guardada");

                MostrarCiudades();

                txtCiudad.Clear();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }
        //Metodo para seleccionar ciudad del DataGridView
        private void dgvCiudades_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvCiudades.Rows[e.RowIndex];

                idCiudadSeleccionada = Convert.ToInt32(fila.Cells["id_ciudad"].Value); //Guardar el ID ciudad

                txtCiudad.Text = fila.Cells["Ciudad"].Value.ToString();//Mostrar el nombre de la ciudad
            }
        }
        //BOTÓN PARA MODIFICAR CIUDAD
        private void btnModificarCiudad_Click(object sender, EventArgs e)
        {
            int resultado = objetoCN.ModificarCiudad(idCiudadSeleccionada, txtCiudad.Text, Convert.ToInt32(cbPais.SelectedValue));

            if (resultado > 0)
            {
                MessageBox.Show("Ciudad modificada");

                MostrarCiudades();
            }
        }
        //BOTÓN PARA ELIMINAR CIUDAD
        private void btnEliminarCiudad_Click(object sender, EventArgs e)
        {
            int resultado = objetoCN.EliminarCiudad(idCiudadSeleccionada);

            if (resultado > 0)
            {
                MessageBox.Show("Ciudad eliminada");

                MostrarCiudades();
            }
        }
    }
}
