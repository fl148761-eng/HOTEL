using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaDatos
{
    public class PaisCiudadDAO
    {
        //Método para guardar un nuevo pais
        public int GuardarPais(string nombrePais)
        {
            int resultado = 0;//Variable donde se almacenara el resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos
            //Consulta para insertar un pais
            string query = "INSERT INTO Paises(nombre) VALUES(@nombre)";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL para ejecutar la consulta
            //Parametro para guardar el nombre
            cmd.Parameters.AddWithValue("@nombre", nombrePais);

            conex.Open(); //Abre la conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta

            conex.Close(); //Cierra la conexion

            return resultado; //Retorna el resultado
        }

        public int ModificarPais(int idPais, string nombrePais)
        {
            int resultado = 0; //Variable donde se almacenara el resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos
            //Consulta para actualizar un pais
            string query = "UPDATE Paises SET nombre=@nombre WHERE id_pais=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL para ejecutar la consulta
            //Parametros de la consulta
            cmd.Parameters.AddWithValue("@nombre", nombrePais);

            cmd.Parameters.AddWithValue("@id", idPais);

            conex.Open();//Abre la conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta

            conex.Close(); //Cierra la conexion

            return resultado; //Retorna el resultado
        }
        //Metodo para eliminar un pais
        public int EliminarPais(int idPais)
        {
            int resultado = 0; //Variable donde se almacenara el resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos
            //Consulta para eliminar un pais
            string query = "DELETE FROM Paises WHERE id_pais=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL para ejecutar la consulta
            //Parametro de la consulta
            cmd.Parameters.AddWithValue("@id", idPais);

            conex.Open();//Abre la conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta

            conex.Close(); //Cierra la conexion

            return resultado;//Retorna el resultado
        }

        //Metodo para mostrar la lista de paises
        public DataTable ListaPaises()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos
            //Tabla temporal donde se guardaran los datos
            string consulta = "SELECT * FROM Paises";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);  //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los datos

            return tabla;
        }
        //Metodo para cargar los paises en un ComboBox
        public DataTable ComboPaises()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos

            string consulta = "SELECT * FROM Paises"; //Consulta para obtener paises

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los datos

            return tabla; //Retorna la informacion
        }

        
        //Metodo para guardar una ciudad
        public int GuardarCiudad(string nombreCiudad, int idPais)
        {
            int resultado = 0; //Variable donde se almacenara el resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos
            //Consulta para insertar una ciudad
            string query = @"INSERT INTO Ciudades (nombre, id_pais) VALUES(@nombre, @idPais)";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL para ejecutar la consulta
            //Parametros de la consulta
            cmd.Parameters.AddWithValue("@nombre", nombreCiudad);

            cmd.Parameters.AddWithValue("@idPais", idPais);

            conex.Open(); //Abre la conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta

            conex.Close(); //Cierra la conexion

            return resultado; //Retorna el resultado
        }
        //Metodo para modificar una ciudad
        public int ModificarCiudad(int idCiudad, string nombreCiudad, int idPais)
        {
            int resultado = 0; //Variable donde se almacenara el resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos
            //Consulta para actualizar una ciudad
            string query = @"UPDATE Ciudades SET nombre=@nombre, id_pais=@idPais WHERE id_ciudad=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL para ejecutar la consulta
            //Parametros de la consulta
            cmd.Parameters.AddWithValue("@nombre", nombreCiudad);

            cmd.Parameters.AddWithValue("@idPais", idPais);

            cmd.Parameters.AddWithValue("@id", idCiudad);

            conex.Open(); //Abre la conexion

            resultado = cmd.ExecuteNonQuery();  //Ejecuta la consulta

            conex.Close(); //Cierra la conexion

            return resultado;//Retorna el resultado
        }
        //Metodo para eliminar una ciudad
        public int EliminarCiudad(int idCiudad)
        {
            int resultado = 0;//Variable donde se almacenara el resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion con la base de datos

            //Consulta para eliminar una ciudad
            string query = "DELETE FROM Ciudades WHERE id_ciudad=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL para ejecutar la consulta
            //Parametro de la consulta
            cmd.Parameters.AddWithValue("@id", idCiudad);

            conex.Open(); //Abre la conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta la consulta

            conex.Close(); //Cierra la conexion

            return resultado; //Retorna el resultado
        }
        //Metodo para mostrar la lista de ciudades junto con su pais
        public DataTable ListaCiudades()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos


            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos

            //Consulta para mostrar ciudades y paises
            string consulta = @"SELECT c.id_ciudad, c.nombre AS Ciudad, p.nombre AS Pais
                FROM Ciudades c INNER JOIN Paises p ON c.id_pais = p.id_pais";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los datos

            return tabla; //Retorna la información
        }



    }
}
