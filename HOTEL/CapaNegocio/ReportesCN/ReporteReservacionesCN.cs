using HOTEL.CapaDatos.ReportesDAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaNegocio.ReportesCN
{
    public class ReporteReservacionesCN
    {
        //Objeto de acceso a datos que permite realizar consultas relacionadas con las reservaciones
        ReporteReservacionesDAO objetoDAO = new ReporteReservacionesDAO();

        //Metodo que obtiene y muestra la lista de las reservaciones
        public DataTable MostrarReservaciones()
        {
            //Retorna la informacion obtenida desde la capa de datos
            return objetoDAO.ListaReservaciones();
        }

        //Metodo que permite buscar las reservaciones
        public DataTable BuscarReservaciones(string buscar)
        {
            //Retorna los resultados de la busqueda
            return objetoDAO.BuscarReservaciones(buscar);
        }
        //Metodo para obtener la lista de estados de reservacion
        public DataTable ListaEstadosReserva()
        {
            //Retorna los estados disponibles
            return objetoDAO.ListaEstadosReserva();
        }
        //Metodo para filtrar reservaciones segun el estado seleccionado
        public DataTable FiltrarEstadoReserva(string estado)
        {
            //Retorna la informacion filtrada
            return objetoDAO.FiltrarEstadoReserva(estado);
        }
    }
}
