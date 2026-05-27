using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaDatos
{
    public class DashboardDAO
    {
        //Metodo para obtener el total de reservaciones registradas
        public int TotalReservaciones()
        {
            int total = 0; //Variable donde se almacenara el total

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            string consulta = "SELECT COUNT(*) FROM Reservaciones";//Consulta para contar reservaciones

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta

            conex.Open(); //Abre la conexion

            total = Convert.ToInt32(cmd.ExecuteScalar());  //Obtiene el resultado de la consulta

            conex.Close(); //Cierra la conexión

            return total;//Retorna el total de reservaciones
        }

        //Metodo para calcular el total de ingresos obtenidos por reservaciones
        public decimal TotalIngresos()
        {
            decimal total = 0;

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos

            string consulta = "SELECT ISNULL(SUM(costo_total),0) FROM Reservaciones"; //Consulta para sumar el costo total

            SqlCommand cmd = new SqlCommand(consulta, conex);//Comando SQL para ejecutar la consulta

            conex.Open(); //Abre la conexion

            total = Convert.ToDecimal(cmd.ExecuteScalar());  //Obtiene el resultado de la consulta

            conex.Close();//Cierra la conexión

            return total;//Retorna el total de ingresos
        }

        //Metodo para obtener el hotel con mayor cantidad de reservaciones
        public string HotelMasUtilizado()
        {
            string hotel = "Sin datos"; //Variable donde se almacenara el nombre

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos
            //Consulta para obtener el hotel más utilizado
            string consulta = @"SELECT TOP 1 h.nombre
                                FROM Reservaciones r
                                INNER JOIN Hoteles h
                                ON r.id_hotel = h.id_hotel
                                GROUP BY h.nombre
                                ORDER BY COUNT(*) DESC";

            SqlCommand cmd = new SqlCommand(consulta, conex);//Comando SQL para ejecutar la consulta

            conex.Open();//Abre la conexion

            object resultado = cmd.ExecuteScalar();  //Obtiene el resultado de la consulta
            //Verifica si existe información
            if (resultado != null)
            {
                hotel = resultado.ToString();
            }

            conex.Close();//Cierra la conexión

            return hotel; //Retorna el nombre del hotel
        }

        //Metodo para obtener la ciudad con mayor ocupacion de reservaciones
        public string CiudadMayorOcupacion()
        {
            string ciudad = "Sin datos"; //Variable donde se almacenara la ciudad

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            //Consulta para obtener la ciudad con mayor ocupación
            string consulta = @"SELECT TOP 1 c.nombre
                                FROM Reservaciones r
                                INNER JOIN Hoteles h
                                ON r.id_hotel = h.id_hotel
                                INNER JOIN Ciudades c
                                ON h.id_ciudad = c.id_ciudad
                                GROUP BY c.nombre
                                ORDER BY COUNT(*) DESC";

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta

            conex.Open();//Abre la conexion

            object resultado = cmd.ExecuteScalar();  //Obtiene el resultado de la consulta
            //Verifica si existe informacion
            if (resultado != null)
            {
                ciudad = resultado.ToString();
            }

            conex.Close();//Cierra la conexión

            return ciudad;//Retorna el nombre de la ciudad
        }

        //Metodo para obtener el total de hoteles
        public int TotalHoteles()
        {
            int total = 0; //Variable donde se almacenara el total

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            string consulta = "SELECT COUNT(*) FROM Hoteles"; //Consulta para contar hoteles

            SqlCommand cmd = new SqlCommand(consulta, conex);//Comando SQL para ejecutar la consulta

            conex.Open();//Abre la conexion

            total = Convert.ToInt32(cmd.ExecuteScalar()); //Obtiene el total de hoteles

            conex.Close(); //Cierra la conexión

            return total;//Retorna el total
        }

        //Metodo para obtener el total de clientes
        public int TotalClientes()
        {
            int total = 0; //Variable donde se almacenara el total

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos

            string consulta = "SELECT COUNT(*) FROM Clientes"; //Consulta para contar clientes

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta

            conex.Open();//Abre la conexion

            total = Convert.ToInt32(cmd.ExecuteScalar()); //Obtiene el total de clientes

            conex.Close();//Cierra la conexión

            return total; //Retorna el total
        }

        //Metodo para obtener el total de habitaciones disponibles
        public int HabitacionesDisponibles()
        {
            int total = 0; //Variable donde se almacenara el total

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos
            //Consulta para contar habitaciones disponibles
            string consulta = @"SELECT COUNT(*) FROM Habitaciones WHERE estado = 'Disponible'";

            SqlCommand cmd = new SqlCommand(consulta, conex);//Comando SQL para ejecutar la consulta

            conex.Open();//Abre la conexion

            total = Convert.ToInt32(cmd.ExecuteScalar()); //Obtiene el total de habitaciones

            conex.Close();//Cierra la conexión

            return total;//Retorna el total
        }

        //Metodo para obtener el total de habitaciones ocupadas
        public int HabitacionesOcupadas()
        {
            int total = 0; //Variable donde se almacenara el total

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos
            //Consulta para contar habitaciones ocupadas
            string consulta = @"SELECT COUNT(*) FROM Habitaciones WHERE estado = 'Ocupada'";

            SqlCommand cmd = new SqlCommand(consulta, conex);//Comando SQL para ejecutar la consulta

            conex.Open();//Abre la conexion

            total = Convert.ToInt32(cmd.ExecuteScalar()); //Obtiene el total de habitaciones

            conex.Close();//Cierra la conexión

            return total; //Obtiene el total de habitaciones
        }

        //Metodo para mostrar la cantidad de reservaciones por hotel
        public DataTable ReservacionesPorHotel()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos

            //Tabla temporal donde se guardaran los datos
            string consulta = @"SELECT h.nombre, COUNT(*) AS Total FROM Reservaciones r
                                INNER JOIN Hoteles h  ON r.id_hotel = h.id_hotel GROUP BY h.nombre";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los datos obtenidos


            return tabla; //Retorna la información
        }
    }
}
