using HOTEL.CapaDatos;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HOTEL.CapaNegocio
{
    public class HotelCN
    {
        //Objeto de acceso a datos que permite realizar operaciones relacionadas con los hoteles
        HotelDAO objetoDAO = new HotelDAO();
        //Metodo para guardar un nuevo hotel
        public int GuardarHotel(string nombre, int idCiudad, string direccion, string telefono, string correo,int categoria)
        {
            //Retorna el resultado de la operacion
            return objetoDAO.GuardarHotel(nombre, idCiudad, direccion, telefono, correo, categoria);
        }
        //Metodo para modificar la informacion de un hotel
        public int ModificarHotel(int idHotel,string nombre,int idCiudad,string direccion,string telefono,string correo,int categoria)
        {
            //Retorna el resultado de la modificacion
            return objetoDAO.ModificarHotel(idHotel, nombre, idCiudad, direccion, telefono, correo, categoria);
        }
        //Metodo para eliminar un hotel
        public int EliminarHotel(int idHotel)
        {
            //Retorna el resultado de la eliminación
            return objetoDAO.EliminarHotel(idHotel);
        }

        //Metodo para buscar hoteles por nombre, pais o ciudad
        public DataTable BuscarHoteles(string nombre, string pais, string ciudad)
        {
            //Retorna los resultados de la busqueda
            return objetoDAO.BuscarHoteles(nombre, pais, ciudad);
        }

        //Metodo para mostrar todos los hoteles
        public DataTable MostrarHoteles()
        {
            //Retorn la lista completa de hoteles
            return objetoDAO.ListaHoteles();
        }
        //Metodo para obtener la lista de ciudades
        public DataTable ComboCiudades()
        {
            //Retorna las ciudades para el ComboBox
            return objetoDAO.ComboCiudades();
        }

        //Metodo para obtener la lista de paises
        public DataTable ComboPaises()
        {
            //Retorna los paises para el ComboBox
            return objetoDAO.ComboPaises();
        }
    }
}
