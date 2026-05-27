using HOTEL.CapaDatos.ReportesDAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaNegocio.ReportesCN
{
    public class ReporteDisponibilidadCN
    {
        //Objeto que permite acceder a los metodos de la capa de datos
        ReporteDisponibilidadDAO objetoDAO = new ReporteDisponibilidadDAO();

        //Metodo para mostrar todas las habitaciones disponibles
        public DataTable MostrarDisponibles()
        {
            return objetoDAO.MostrarDisponibles(); //Retorna la informacion obtenida desde la capa de datos
        }

        //Metodo para buscar habitaciones disponibles por numero, tipo o hotel
        public DataTable BuscarDisponibilidad(string buscar)
        {
            //Retorna los resultados de la busqueda
            return objetoDAO.BuscarDisponibilidad(buscar);
        }

        //Metodo para filtrar habitaciones disponibles por hotel y fecha
        public DataTable FiltrarDisponibilidad(string hotel, DateTime fecha)
        {
            //Retorna la informacion filtrada
            return objetoDAO.FiltrarDisponibilidad(hotel, fecha);
        }

        //Metodo para obtener la lista de hoteles disponibles
        public DataTable ListaHoteles()
        {
            return objetoDAO.ListaHoteles(); //Retorna la lista de hoteles
        }
    }
}
