using HOTEL.CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaNegocio
{
    public class PaisCiudadCN
    {
        //Objeto de acceso a datos que permite realizar operaciones relacionadas con paises y ciudades
        PaisCiudadDAO objetoDAO = new PaisCiudadDAO();

        //Metodo para guardar un nuevo pais
        public int GuardarPais(string nombrePais)
        {
            //Retorna el resultado de la operacion
            return objetoDAO.GuardarPais(nombrePais);
        }

        //Metodo para modificar la informacion de un pais

        public int ModificarPais(int idPais, string nombrePais)
        {
            //Retorna el resultado de la modificacion
            return objetoDAO.ModificarPais(idPais, nombrePais);
        }
        //Metodo para eliminar un país
        public int EliminarPais(int idPais)
        {
            //Retorna el resultado de la eliminacion
            return objetoDAO.EliminarPais(idPais);
        }
        //Metodo para mostrar todos los paises
        public DataTable MostrarPaises()
        {
            //Retorna la lista de paises registrados
            return objetoDAO.ListaPaises();
        }

        //Metodo para obtener la lista de paises para un ComboBox
        public DataTable ComboPaises()
        {
            //Retorna los paises para el ComboBox
            return objetoDAO.ComboPaises();
        }

        //Metodo para mostrar todas las ciudades
        public DataTable MostrarCiudades()
        {
            //Retorna la lista de ciudades registradas
            return objetoDAO.ListaCiudades();
        }
        //Metodo para guardar una nueva ciudad
        public int GuardarCiudad(string nombreCiudad, int idPais)
        {
            //Retorna el resultado de la operacion
            return objetoDAO.GuardarCiudad(nombreCiudad, idPais);
        }
        //Metodo para modificar la informacion de una ciudad
        public int ModificarCiudad(int idCiudad,string nombreCiudad,int idPais)
        {
            //Retorna el resultado de la modificacion
            return objetoDAO.ModificarCiudad(idCiudad, nombreCiudad, idPais);
        }
        //Metodo para eliminar una ciudad
        public int EliminarCiudad(int idCiudad)
        {
            //Retorna el resultado de la eliminación
            return objetoDAO.EliminarCiudad(idCiudad);
        }
    }

}
