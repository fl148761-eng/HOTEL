using HOTEL.CapaDatos.ReportesDAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaNegocio.ReportesCN
{
    public class ReporteHotelesCN
    {
        //Objeto de acceso a datos para realizar las consultas de los hoteles
        ReporteHotelesDAO objetoDAO = new ReporteHotelesDAO();

        //Metodo que obtiene y muestra la lista de los hoteles
        public DataTable MostrarHoteles() 
        {
            //Retorna la informacion obtenida desde la capa de datos
            return objetoDAO.ListaHoteles();
        }

        //Metodo que permite buscra los hoteles por nombre, pais o ciudad
        public DataTable BuscarHoteles(string buscar)
        {
            //Retorna los resultados de la busqueda
            return objetoDAO.BuscarHoteles(buscar);
        }

        //Metodo para filtrar hoteles segun el pais seleccionado
        public DataTable FiltrarHoteles(string filtro)
        {
            //Retorna la informacion filtrada
            return objetoDAO.FiltrarHoteles(filtro);
        }


        //Metodo para obtener la lista de los paises
        public DataTable ListaPaises()
        {
            //Retorna todos los paises

            return objetoDAO.ListaPaises();
        }

        //Metodo para obtener la lista de ciudades
        public DataTable ListaCiudades()
        {
            //Retorna todas las ciudades
            return objetoDAO.ListaCiudades();
        }

        //Metodo para filtrar hoteles segun el pais seleccionado
        public DataTable FiltrarPais(string pais)
        {
            //Retorna la informacion filtrada
            return objetoDAO.FiltrarPais(pais);
        }
        //Metodo para filtrar hoteles segun la ciudad seleccionada
        public DataTable FiltrarCiudad(string ciudad)
        {
            //Retorna la informacion filtrada
            return objetoDAO.FiltrarCiudad(ciudad);
        }
    }
}
