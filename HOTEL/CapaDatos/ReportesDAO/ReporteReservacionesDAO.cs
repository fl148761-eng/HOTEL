using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaDatos.ReportesDAO
{
    public class ReporteReservacionesDAO
    {
        //Metodo para mostrar todas las reservaciones junto con el cliente y hotel correspondiente
        public DataTable ListaReservaciones()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos
            //Consulta para obtener las reservaciones
            string consulta = @"SELECT
                                r.id_reserva,
                                c.nombre + ' ' +
                                c.apellido AS Cliente,
                                h.nombre AS Hotel,
                                r.fecha_ingreso,
                                r.fecha_salida,
                                r.costo_total,
                                r.estado
                                FROM Reservaciones r
                                INNER JOIN Clientes c
                                ON r.id_cliente = c.id_cliente
                                INNER JOIN Hoteles h
                                ON r.id_hotel = h.id_hotel";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);//Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los datos obtenidos
            return tabla;//Retorna la información
        }

        //Metodo para buscar reservaciones por nombre del cliente, apellido o hotel
        public DataTable BuscarReservaciones(string buscar)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable();//Tabla temporal donde se almacenaran los datos
            //Consulta para buscar reservaciones
            string consulta = @"SELECT r.id_reserva, c.nombre + ' ' + c.apellido AS Cliente,
                                h.nombre AS Hotel, r.fecha_ingreso, r.fecha_salida, r.costo_total, r.estado
                                FROM Reservaciones r INNER JOIN Clientes c ON r.id_cliente = c.id_cliente
                                INNER JOIN Hoteles h  ON r.id_hotel = h.id_hotel
                                WHERE c.nombre LIKE @buscar OR c.apellido LIKE @buscar OR h.nombre LIKE @buscar";

            SqlCommand cmd = new SqlCommand(consulta, conex);  //Comando SQL para ejecutar la consulta

            cmd.Parameters.AddWithValue("@buscar", "%" + buscar + "%"); //Parametro para realizar la busqueda

            SqlDataAdapter da = new SqlDataAdapter(cmd);//Adaptador para llenar la tabla
            da.Fill(tabla);//Llena la tabla con los resultados

            return tabla;//Retorna la informacion encontrada
        }
        //Metodo para cargar los estados de reservación
        public DataTable ListaEstadosReserva()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable();//Tabla temporal donde se guardaran los datos

            string consulta = @"SELECT DISTINCT estado FROM Reservaciones"; //Consulta para obtener los estados existentes

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla);//Llena la tabla con los estados

            return tabla;//Retorna la información
        }
        //Metodo para filtrar reservaciones según el estado seleccionado
        public DataTable FiltrarEstadoReserva(string estado)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexión con la base de datos
            DataTable tabla = new DataTable();//Tabla temporal donde se guardaran los datos
            //Consulta base que ayuda a mostrar reservaciones
            string consulta = @"SELECT r.id_reserva, c.nombre + ' ' + c.apellido AS Cliente, h.nombre AS Hotel,
                              r.fecha_ingreso, r.fecha_salida, r.costo_total, r.estado
                              FROM Reservaciones r INNER JOIN Clientes c ON r.id_cliente = c.id_cliente
                              INNER JOIN Hoteles h ON r.id_hotel = h.id_hotel";

            //Si el usuario selecciona un estado especifico se agrega el filtro
            if (estado != "Todos")
            {
                consulta += " WHERE r.estado = @estado";
            }
             
            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta

            if (estado != "Todos")
            {
                cmd.Parameters.AddWithValue("@estado", estado);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd); //Adaptador para llenar la tabla

            da.Fill(tabla);//Llena la tabla con los datos filtrados

            return tabla;//Retorna la informacion obtenida
        }
    }
}
