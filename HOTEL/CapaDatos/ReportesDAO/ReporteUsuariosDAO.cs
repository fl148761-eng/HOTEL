using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HOTEL.CapaDatos.ReportesDAO
{
    public class ReporteUsuariosDAO
    {
        //Método para mostrar todos los usuarios junto con su rol y estado
        public DataTable ListaUsuarios()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexión con la base de datos

            DataTable tabla = new DataTable(); //Tabla temporal donde se guardaran los datos
            //Consulta para obtener la informacion de los usuarios
            string consulta = @"SELECT u.id_usuario, u.nombre, u.apellido, u.correo, r.nombre AS Rol,
                                CASE  WHEN u.estado = 1
                                    THEN 'Activo'
                                    ELSE 'Inactivo'
                                END AS Estado
                                FROM Usuarios u INNER JOIN Roles r ON u.id_rol = r.id_rol";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);//Adaptador para ejecutar la consulta

            da.Fill(tabla);//Llena la tabla con los datos obtenidos

            return tabla;//Retorna la información
        }

        //Metodo para buscar usuarios por nombre, apellido o correo
        public DataTable BuscarUsuarios(string buscar)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexión con la base de datos

            DataTable tabla = new DataTable();//Tabla temporal donde se guardaran los datos
            //Consulta para buscar usuarios
            string consulta = @"SELECT  u.id_usuario, u.nombre, u.apellido, u.correo, r.nombre AS Rol,
                                CASE  WHEN u.estado = 1
                                    THEN 'Activo'
                                    ELSE 'Inactivo'
                                END AS Estado FROM Usuarios u
                                INNER JOIN Roles r ON u.id_rol = r.id_rol
                                WHERE u.nombre LIKE @buscar OR u.apellido LIKE @buscar OR u.correo LIKE @buscar";

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta

            cmd.Parameters.AddWithValue("@buscar", "%" + buscar + "%"); //Parametro para realizar la busqueda

            SqlDataAdapter da = new SqlDataAdapter(cmd); //Adaptador para llenar la tabla

            da.Fill(tabla);//Llena la tabla con los datos obtenidos

            return tabla;//Retorna la información
        }

        //Metodo para filtrar usuarios según el estado seleccionado
        public DataTable FiltrarEstado(string estado)
        { 
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexión con la base de datos

            DataTable tabla = new DataTable();//Tabla temporal donde se guardaran los datos
            //Consulta base para mostrar usuarios
            string consulta = @"SELECT  u.id_usuario, u.nombre, u.apellido, u.correo, r.nombre AS Rol,
                                CASE  WHEN u.estado = 1
                                    THEN 'Activo'
                                    ELSE 'Inactivo'
                                END AS Estado  FROM Usuarios u INNER JOIN Roles r ON u.id_rol = r.id_rol";
            //Si el usuario selecciona un estado especifico se agrega el filtro
            if (estado != "Todos")
            {
                consulta += " WHERE u.estado = @estado";
            }

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta
            //Parametro para filtrar por estado
            if (estado != "Todos")
            {
                int valorEstado = estado == "Activo" ? 1 : 0;

                cmd.Parameters.AddWithValue("@estado", valorEstado);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);//Adaptador para llenar la tabla

            da.Fill(tabla); //Llena la tabla con los datos filtrados

            return tabla;//Retorna la información
        }
        //Método para cargar la lista de roles
        public DataTable ListaRoles()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexión con la base de datos

            DataTable tabla = new DataTable();//Tabla temporal donde se guardaran los datos

            string consulta = "SELECT * FROM Roles"; //Consulta para obtener todos los roles

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex); //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los roles

            return tabla;//Retorna la información
        }
        //Metodo para filtrar usuarios segun el rol seleccionado
        public DataTable FiltrarRol(string rol)
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexión con la base de datos

            DataTable tabla = new DataTable();//Tabla temporal donde se guardaran los datos
            //Consulta base para mostrar usuarios
            string consulta = @"SELECT u.id_usuario, u.nombre, u.apellido, u.correo,  r.nombre AS Rol,
                                CASE  WHEN u.estado = 1
                                THEN 'Activo'
                                ELSE 'Inactivo'
                                END AS Estado FROM Usuarios u INNER JOIN Roles r ON u.id_rol = r.id_rol";
            //Si el usuario selecciona un rol especifico se agrega el filtro
            if (rol != "Todos")
            {
                consulta += " WHERE r.nombre = @rol";
            }

            SqlCommand cmd = new SqlCommand(consulta, conex); // Comando SQL para ejecutar la consulta
            //Parametro para filtrar por rol
            if (rol != "Todos")
            {
                cmd.Parameters.AddWithValue("@rol", rol);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);  //Adaptador para llenar la tabla

            da.Fill(tabla); //Llena la tabla con la información filtrada

            return tabla;//Retorna la información
        }

    }

}
