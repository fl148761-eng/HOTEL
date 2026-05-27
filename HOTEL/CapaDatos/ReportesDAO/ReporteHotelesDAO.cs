using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaDatos.ReportesDAO
{
    public class ReporteHotelesDAO
    {
        //Metodo q muestra todos los hoteles junto con su pais, ciudad y cantidad de habitaciones
        public DataTable ListaHoteles()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos

            //Consulta para obtener la informacion de los hoteles
            string consulta = @"SELECT h.id_hotel, h.nombre AS Hotel, p.nombre AS Pais,
                            c.nombre AS Ciudad, h.categoria, h.direccion, h.telefono, h.correo,
                            COUNT(hb.id_habitacion) AS CantidadHabitaciones
                            FROM Hoteles h
                            INNER JOIN Ciudades c ON h.id_ciudad = c.id_ciudad INNER JOIN Paises p ON c.id_pais = p.id_pais
                            LEFT JOIN Habitaciones hb ON h.id_hotel = hb.id_hotel
                            GROUP BY h.id_hotel, h.nombre, p.nombre, c.nombre, h.categoria, h.direccion, h.telefono, h.correo";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los datos obtenidos

            return tabla;//Retorna la información
        }

        //Método para buscar hoteles por nombre, pais o ciudad
        public DataTable BuscarHoteles(string buscar)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se almacenaran los datos
            //Consulta para buscar hoteles
            string consulta = @"SELECT h.id_hotel, h.nombre AS Hotel, p.nombre AS Pais, c.nombre AS Ciudad,
                            h.categoria, h.direccion, h.telefono, h.correo,
                            COUNT(hb.id_habitacion)  AS CantidadHabitaciones FROM Hoteles h
                            INNER JOIN Ciudades c ON h.id_ciudad = c.id_ciudad
                            INNER JOIN Paises p ON c.id_pais = p.id_pais
                            LEFT JOIN Habitaciones hb  ON h.id_hotel = hb.id_hotel
                            WHERE h.nombre LIKE @buscar OR p.nombre LIKE @buscar OR c.nombre LIKE @buscar
                            GROUP BY h.id_hotel, h.nombre, p.nombre, c.nombre, h.categoria, h.direccion, h.telefono, h.correo";

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta

            cmd.Parameters.AddWithValue("@buscar", "%" + buscar + "%"); //Parametro para realizar la busqueda

            SqlDataAdapter da = new SqlDataAdapter(cmd); //Adaptador para llenar la tabla

            da.Fill(tabla);//La tabla se llena con los resultados

            return tabla;//Retorna la informacion encontrada
        }
        //Metodo para filtrar hoteles por pais
        public DataTable FiltrarHoteles(string filtro)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos
            //Consulta base para mostrar hoteles

            string consulta = @"SELECT h.id_hotel, h.nombre AS Hotel, p.nombre AS Pais,
                        c.nombre AS Ciudad, h.categoria, h.direccion,
                        h.telefono, h.correo FROM Hoteles h INNER JOIN Ciudades c
                        ON h.id_ciudad = c.id_ciudad INNER JOIN Paises p
                        ON c.id_pais = p.id_pais";
            //Si el usuario selecciona un pais especifico se agrega el filtro a la consulta
            if (filtro != "Todos")
            {
                consulta += " WHERE p.nombre = @filtro";
            }

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta
            //Parametro para filtrar por pais
            if (filtro != "Todos")
            {
                cmd.Parameters.AddWithValue("@filtro", filtro);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd); //Adaptador para llenar la tabla

            da.Fill(tabla);//Llena la tabla con la informacion filtrada

            return tabla;//Retorna los datos obtenidos
        }
        //Método para cargar la lista de paises
        public DataTable ListaPaises()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los paises

            string consulta = "SELECT * FROM Paises"; //Consulta para obtener todos los paises

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los paises

            return tabla;//Retorna la información
        }
        //Metodo para cargar la lista de ciudades
        public DataTable ListaCiudades()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran todas las ciudades

            string consulta = "SELECT * FROM Ciudades"; //Tabla temporal donde se guardaran las ciudades

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con las ciudades

            return tabla;//Retorna la información
        }

        //Metodo para filtrar hoteles por pais
        public DataTable FiltrarPais(string pais)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion();  //Conexion con la base de datos 

            DataTable tabla = new DataTable();//Tabla temporal donde se almacenaran los datos
            //Consulta para mostrar hoteles y habitaciones
            string consulta = @"SELECT h.id_hotel, h.nombre AS Hotel,
                        p.nombre AS Pais, c.nombre AS Ciudad,
                        h.categoria, h.direccion,
                        h.telefono, h.correo,
                        COUNT(hb.id_habitacion) AS CantidadHabitaciones
                        FROM Hoteles h
                        INNER JOIN Ciudades c
                        ON h.id_ciudad = c.id_ciudad
                        INNER JOIN Paises p
                        ON c.id_pais = p.id_pais
                        LEFT JOIN Habitaciones hb
                        ON h.id_hotel = hb.id_hotel";
            //Si se selecciona un pais especifico se agrega el filtro
            if (pais != "Todos")
            {
                consulta += " WHERE p.nombre = @pais";
            }
            //Agrupación de los resultados
            consulta += @" GROUP BY h.id_hotel, h.nombre, p.nombre, c.nombre, h.categoria, h.direccion, h.telefono, h.correo";

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta
            //Parametro para filtrar por pais
            if (pais != "Todos")
            {
                cmd.Parameters.AddWithValue("@pais", pais);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd); //Adaptador para llenar la tabla

            da.Fill(tabla); //Llena la tabla con los datos filtrados
            return tabla;//Retorna la información
        }
        //Metodo para filtrar hoteles por ciudad
        public DataTable FiltrarCiudad(string ciudad)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se almacenaran los datos
            //Consulta para mostrar hoteles y habitaciones
            string consulta = @"SELECT h.id_hotel, h.nombre AS Hotel,
                        p.nombre AS Pais, c.nombre AS Ciudad,
                        h.categoria, h.direccion,
                        h.telefono, h.correo,
                        COUNT(hb.id_habitacion) AS CantidadHabitaciones
                        FROM Hoteles h
                        INNER JOIN Ciudades c
                        ON h.id_ciudad = c.id_ciudad
                        INNER JOIN Paises p
                        ON c.id_pais = p.id_pais
                        LEFT JOIN Habitaciones hb
                        ON h.id_hotel = hb.id_hotel";
            //Si se selecciona una ciudad especifica se agrega el filtro
            if (ciudad != "Todos")
            {
                consulta += " WHERE c.nombre = @ciudad";
            }
            //Agrupación de resultados
            consulta += @" GROUP BY h.id_hotel, h.nombre, p.nombre, c.nombre, h.categoria, h.direccion, h.telefono, h.correo";

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta
            
            //Parametro para filtrar por ciudad
            if (ciudad != "Todos")
            {
                cmd.Parameters.AddWithValue("@ciudad", ciudad);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd); //Adaptador para llenar la tabla

            da.Fill(tabla); //Llena la tabla con la información filtrada
            return tabla; //Retorna los datos obtenidos
        }
    }
}
