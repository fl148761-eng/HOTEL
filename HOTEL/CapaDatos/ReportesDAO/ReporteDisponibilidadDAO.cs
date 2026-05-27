using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaDatos.ReportesDAO
{
    public class ReporteDisponibilidadDAO
    {
        //Metodo que ayuda a mostrar todas las habitaciones que se encuentran disponiblesq
        public DataTable MostrarDisponibles()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion a la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos
            //Consulta para obtener las habitaciones disponibles junto con el nombre del hotel
            string consulta = @"SELECT hb.id_habitacion,
                                hb.numero,
                                h.nombre AS Hotel,
                                hb.tipo,
                                hb.precio,
                                hb.estado
                                FROM Habitaciones hb
                                INNER JOIN Hoteles h
                                ON hb.id_hotel = h.id_hotel
                                WHERE hb.estado = 'Disponible'";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta y llenar la tabla

            da.Fill(tabla); //Llena el DataTable con los datos obtenidos

            return tabla; //Retorna la tabla con la informacion
        }

        //Metodo para buscar habitaciones disponibles por numero, tipo o nombre del hotel
        public DataTable BuscarDisponibilidad(string buscar)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion a la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos

            //Consulta que ayuda a buscar las habitaciones disponibles

            string consulta = @"SELECT hb.id_habitacion,
                                hb.numero,
                                h.nombre AS Hotel,
                                hb.tipo,
                                hb.precio,
                                hb.estado
                                FROM Habitaciones hb
                                INNER JOIN Hoteles h
                                ON hb.id_hotel = h.id_hotel
                                WHERE hb.estado = 'Disponible'
                                AND (hb.numero LIKE @buscar
                                OR hb.tipo LIKE @buscar
                                OR h.nombre LIKE @buscar)";

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta

            cmd.Parameters.AddWithValue("@buscar", "%" + buscar + "%"); //Parametro que realiza la busqueda

            SqlDataAdapter da = new SqlDataAdapter(cmd); //Adaptador para llenar la tabla

            da.Fill(tabla); //Llena la tabla con los resultados encontrados

            return tabla;//Retorna los datos encontrados
        }

        //Metodo para filtrar habitaciones disponibles segun el hotel seleccionado
        public DataTable FiltrarDisponibilidad(string hotel, DateTime fecha)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos

            DataTable tabla = new DataTable();//Tabla temporal donde se guardaran los datos

            //Consulta base para mostrar habitaciones disponibles
            string consulta = @"SELECT hb.id_habitacion,
                                hb.numero,
                                h.nombre AS Hotel,
                                hb.tipo,
                                hb.precio,
                                hb.estado
                                FROM Habitaciones hb
                                INNER JOIN Hoteles h
                                ON hb.id_hotel = h.id_hotel
                                WHERE hb.estado = 'Disponible'";


            //Si el usuario selecciona un hotel especifico se agrega el filtro a la consulta
            if (hotel != "Todos")
            {
                consulta += " AND h.nombre = @hotel";
            }

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta

            //Parametro que permite filtrar por hotel
            if (hotel != "Todos")
            {
                cmd.Parameters.AddWithValue("@hotel", hotel);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd); //Adaptador para llenar la tabla
            da.Fill(tabla);//Llena la tabla con los datos filtrados

            return tabla;//Retorna la informacion obtenida
        }

        //Metodo para cargar la lista de hoteles
        public DataTable ListaHoteles()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable();  //Tabla temporal donde se guardaran los hoteles

            string consulta = @"SELECT id_hotel, nombre FROM Hoteles"; //Consulta para obtener todos los hoteles

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los hoteles

            return tabla; //Retorna la lista de hoteles
        }
    }
}
