using HOTEL.CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaNegocio
{
    public class DashboardCN
    {
        //Objeto de acceso a datos que permite obtener la informacion del dashboard
        DashboardDAO objetoDAO = new DashboardDAO();

        //Metodo para obtener el total de reservaciones
        public int TotalReservaciones()
        {
            //Retorna la cantidad total de reservaciones registradas
            return objetoDAO.TotalReservaciones();
        }

        //Metodo para obtener el total de ingresos
        public decimal TotalIngresos()
        {
            //Retorna la suma total de ingresos generados
            return objetoDAO.TotalIngresos();
        }

        //Metodo para obtener el hotel mas utilizado
        public string HotelMasUtilizado()
        {
            //Metodo para obtener el hotel mas utilizado
            return objetoDAO.HotelMasUtilizado();
        }

        //Metodo para obtener la ciudad con mayor ocupacion
        public string CiudadMayorOcupacion()
        {
            //Retorna la ciudad con mas reservaciones registradas
            return objetoDAO.CiudadMayorOcupacion();
        }

        //Metodo para obtener el total de hoteles
        public int TotalHoteles()
        {
            //Retorna la cantidad total de hoteles registrados
            return objetoDAO.TotalHoteles();
        }

        //Metodo para obtener el total de clientes
        public int TotalClientes()
        {
            //Retorna la cantidad total de clientes registrados
            return objetoDAO.TotalClientes();
        }

        //Metodo para obtener la cantidad de habitaciones disponibles
        public int HabitacionesDisponibles()
        {
            //Retorna el total de habitaciones con estado disponible
            return objetoDAO.HabitacionesDisponibles();
        }

        //Metodo para obtener la cantidad de habitaciones ocupadas
        public int HabitacionesOcupadas()
        {
            //Retorna el total de habitaciones con estado ocupada
            return objetoDAO.HabitacionesOcupadas();
        }

        //Metodo para obtener las reservaciones por hotel
        public DataTable ReservacionesPorHotel()
        {
            //Retorna la informacion agrupada de reservaciones por hotel
            return objetoDAO.ReservacionesPorHotel();
        }
    }
}
