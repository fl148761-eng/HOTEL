using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaDatos
{
    public class HotelDAO
    {
        //Metodo para guardar un nuevo hotel
        public int GuardarHotel(string nombre, int idCiudad, string direccion, string telefono, string correo, int categoria)
        {
            int resultado = 0;//Variable donde se almacenara el resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos
            //Consulta para insertar un hotel
            string query = @" INSERT INTO Hoteles (nombre, id_ciudad, direccion, telefono, correo, categoria)
            VALUES (@nombre, @idCiudad, @direccion, @telefono, @correo, @categoria)";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL para ejecutar la consulta
            //Parametros de la consulta
            cmd.Parameters.AddWithValue("@nombre", nombre);

            cmd.Parameters.AddWithValue("@idCiudad", idCiudad);

            cmd.Parameters.AddWithValue("@direccion", direccion);

            cmd.Parameters.AddWithValue("@telefono", telefono);

            cmd.Parameters.AddWithValue("@correo", correo);

            cmd.Parameters.AddWithValue("@categoria", categoria);

            conex.Open(); //Abre la conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta

            conex.Close(); //Cierra la conexion

            return resultado; //Retorna el resultado
        }


        //Metodo para modificar la informacion de un hotel existente
        public int ModificarHotel(int idHotel, string nombre, int idCiudad, string direccion, string telefono, string correo, int categoria)
        {
            int resultado = 0; //Variable donde se almacenara el resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos
            //Consulta para actualizar el hotel
            string query = @"UPDATE Hoteles SET nombre=@nombre, id_ciudad=@idCiudad, direccion=@direccion, telefono=@telefono, correo=@correo, categoria=@categoria WHERE id_hotel=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL para ejecutar la consulta
            //Parametros de la consulta
            cmd.Parameters.AddWithValue("@nombre", nombre);

            cmd.Parameters.AddWithValue("@idCiudad", idCiudad);

            cmd.Parameters.AddWithValue("@direccion", direccion);

            cmd.Parameters.AddWithValue("@telefono", telefono);

            cmd.Parameters.AddWithValue("@correo", correo);

            cmd.Parameters.AddWithValue("@categoria", categoria);

            cmd.Parameters.AddWithValue("@id", idHotel);

            conex.Open(); //Abre la conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta

            conex.Close(); //Cierra la conexion

            return resultado; //Retorna el resultado
        }
        //Metodo para eliminar un hotel

        public int EliminarHotel(int idHotel)
        {
            int resultado = 0; //Variable donde se almacenara el resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos
            //Consulta para eliminar un hotel
            string query = "DELETE FROM Hoteles WHERE id_hotel=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL para ejecutar la consulta
            //Parametro de la consulta
            cmd.Parameters.AddWithValue("@id", idHotel);

            conex.Open(); //Abre la conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta

            conex.Close();//Cierra la conexion

            return resultado; //Retorna el resultado
        }

        //Metodo para mostrar la lista de hoteles
        public DataTable ListaHoteles()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos

            //Consulta para mostrar hoteles, pais y ciudad
            string consulta = @"SELECT h.id_hotel, h.nombre AS Hotel, p.nombre AS Pais, c.nombre AS Ciudad,
            h.categoria, h.direccion, h.telefono, h.correo
            FROM Hoteles h INNER JOIN Ciudades c ON h.id_ciudad = c.id_ciudad
            INNER JOIN Paises p ON c.id_pais = p.id_pais";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);//Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los datos

            return tabla;//Retorna la informacion
        }

        //Metodo para cargar las ciudades en el ComboBox
        public DataTable ComboCiudades()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran las ciudades

            string consulta = "SELECT * FROM Ciudades"; //Consulta para obtener ciudades

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con las ciudades

            return tabla;  //Retorna la informacion
        }

        //Metodo para cargar los paises en un ComboBox
        public DataTable ComboPaises()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los paises
            //Consulta para obtener paises
            string consulta = "SELECT * FROM Paises"; 

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla);  //Llena la tabla con los paises

            return tabla;  //Retorna la informacion
        }

        //Metodo para buscar hoteles por nombre, pais o ciudad

        public DataTable BuscarHoteles(string nombre, string pais, string ciudad)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos

            //Consulta para buscar hoteles
            string consulta = @"SELECT h.id_hotel, h.nombre AS Hotel, p.nombre AS Pais, c.nombre AS Ciudad,
                h.categoria, h.direccion, h.telefono, h.correo FROM Hoteles h
                INNER JOIN Ciudades c ON h.id_ciudad = c.id_ciudad INNER JOIN Paises p ON c.id_pais = p.id_pais
                WHERE h.nombre LIKE @nombre AND p.nombre LIKE @pais AND c.nombre LIKE @ciudad";

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta
            //Parametros de la consulta
            cmd.Parameters.AddWithValue("@nombre", "%" + nombre + "%");

            cmd.Parameters.AddWithValue("@pais", "%" + pais + "%");

            cmd.Parameters.AddWithValue("@ciudad", "%" + ciudad + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd); //Adaptador para llenar la tabla

            da.Fill(tabla); //Llena la tabla con los resultados

            return tabla; //Retorna la informacion encontrada
        }
    }
}
