using HOTEL.CapaDatos.ReportesDAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HOTEL.CapaNegocio.ReportesCN
{
    public class ReporteUsuariosCN
    {
        //Objeto de acceso a datos para realizar las consultas de los usuarios
        ReporteUsuariosDAO objetoDAO = new ReporteUsuariosDAO();

        //Metodo que obtiene y muestra la lista de los usuarios
        public DataTable MostrarUsuarios()
        {
            //Retorna la informacion obtenida desde la capa de datos
            return objetoDAO.ListaUsuarios();
        }

        //Metodo que permite buscar los usuarios por nombre, apellido o correo
        public DataTable BuscarUsuarios(string buscar)
        {
            //Retorna los resultados de la busqueda
            return objetoDAO.BuscarUsuarios(buscar);
        }

        //Metodo que filtra los usuarios con forme estado 
        public DataTable FiltrarEstado(string estado)
        {
            //Retorna la informacion filtrada
            return objetoDAO.FiltrarEstado(estado);
        }

        //Metodo para obtener la lista de roles
        public DataTable ListaRoles()
        {
            //Retorna todos los roles
            return objetoDAO.ListaRoles();
        }
        //Metodo para filtrar usuarios segun el rol seleccionado
        public DataTable FiltrarRol(string rol)
        {
            //Retorna la informacion filtrada
            return objetoDAO.FiltrarRol(rol);
        }
    }
}
