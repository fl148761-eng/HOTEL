using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Data;


namespace HOTEL.CapaDatos
{
    public class ApiDAO
    {
        //Método para enviar un correo de confirmación cuando una reservacion es registrada
        public void EnviarConfirmacion(string destino, string cliente, string hotel, DateTime ingreso, DateTime salida)
        {
            try
            {
                MailMessage correo = new MailMessage(); //Objeto para crear el correo

                correo.From = new MailAddress("florenciainternationalhotel@gmail.com"); //Correo del remitente

                correo.To.Add(destino); //Correo del destinatario

                correo.Subject = "Confirmación de Reservación"; //El asunto del correo

                //El Contenido del correo
                correo.Body = "Hola " + cliente +
                "\n\nSu reservación fue realizada correctamente." +
                "\n\nHotel: " + hotel +
                "\nFecha ingreso: " + ingreso.ToShortDateString() +
                "\nFecha salida: " + salida.ToShortDateString() +
                "\n\nGracias por preferir Hotel Florencia.";

                correo.IsBodyHtml = false; //El correo sera enviado como texto normal y no con etiquetas html

                SmtpClient smtp = new SmtpClient(); //Objeto SMTP para enviar correos

                smtp.Host = "smtp.gmail.com"; //Servidor SMTP de Gmail

                smtp.UseDefaultCredentials = false; //Desactiva las credenciales por defecto
                //Credenciales del correo emisor
                smtp.Credentials = new NetworkCredential("florenciainternationalhotel@gmail.com", "sgtd clgi azbj lowx");

                smtp.Port = 587; //Puerto utilizado por Gmail

                smtp.EnableSsl = true; //Habilita seguridad SSL
                //Metodo de envio por red
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                //Credenciales nuevamente para autenticacion
                
                smtp.Credentials = new NetworkCredential("florenciainternationalhotel@gmail.com", "sgtd clgi azbj lowx");

                smtp.EnableSsl = true;//Mantiene activa la seguridad SSL

                smtp.Send(correo); //Envia el correo
            }
            catch (Exception ex)
            {
                throw ex; //Muestra el error en caso de falla
            }


        }

        //Metodo para enviar recordatorios automaticos a las reservaciones del dia siguiente
        public void EnviarRecordatorios()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos
            //Consulta para obtener reservaciones que ingresan mañana
            string consulta = @"SELECT c.nombre,
                                c.correo,
                                h.nombre AS Hotel,
                                r.fecha_ingreso
                                FROM Reservaciones r
                                INNER JOIN Clientes c
                                ON r.id_cliente = c.id_cliente
                                INNER JOIN Hoteles h
                                ON r.id_hotel = h.id_hotel
                                WHERE CAST(r.fecha_ingreso AS DATE) =
                                CAST(GETDATE()+1 AS DATE)";

            SqlCommand cmd = new SqlCommand(consulta, conex); //Comando SQL para ejecutar la consulta

            conex.Open(); //Abre la conexion

            SqlDataReader leer = cmd.ExecuteReader(); //Lector para recorrer los datos obtenidos
            //Recorre cada reservacion encontrada
            while (leer.Read())
            {
                string cliente = leer["nombre"].ToString(); //Obtiene el nombre del cliente

                string correoCliente = leer["correo"].ToString(); //Obtiene el correo del cliente

                string hotel = leer["Hotel"].ToString(); //Obtiene el nombre del hotel

                string fecha = Convert.ToDateTime(leer["fecha_ingreso"]).ToShortDateString();  //Obtiene la fecha de ingreso

                MailMessage correo = new MailMessage(); //Objeto para crear el correo

                correo.From = new MailAddress("florenciainternationalhotel@gmail.com"); //Correo del remitente

                correo.To.Add(correoCliente); //Correo del destinatario

                correo.Subject = "Recordatorio de Reservación"; //El asunto del correo


                //Contenido del correo
                correo.Body = "Hola " + cliente +
                "\n\nLe recordamos que su reservación es mañana." +
                "\n\nHotel: " + hotel +
                "\nFecha ingreso: " + fecha +
                "\n\nLo esperamos en Hotel Florencia.";

                correo.IsBodyHtml = false; //El correo sera enviado como texto normal

                SmtpClient smtp = new SmtpClient();  //Objeto SMTP para enviar el correo

                smtp.Host = "smtp.gmail.com"; //Servidor SMTP de Gmail

                smtp.Port = 587; //Puerto utilizado por Gmail

                smtp.Credentials = new NetworkCredential("florenciainternationalhotel@gmail.com", "sgtd clgi azbj lowx"); //Credenciales del correo emisor

                smtp.EnableSsl = true; //Habilita seguridad SSL

                smtp.Send(correo);//Envía el correo
            }

            conex.Close(); //Cierra la conexion
        }

        //Metodo para mostrar las reservaciones en el ComboBox del formulario API
        public DataTable ListaReservaciones()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion con la base de datos

            DataTable tabla = new DataTable();//Tabla temporal donde se guardaran los datos
            //Consulta para obtener reservaciones
            string consulta = @"SELECT r.id_reserva,
                        c.nombre + ' - ' +
                        CONVERT(VARCHAR,
                        r.fecha_ingreso,103)
                        AS Reservacion,
                        c.nombre AS Cliente,
                        c.correo,
                        h.nombre AS Hotel,
                        r.fecha_ingreso,
                        r.fecha_salida
                        FROM Reservaciones r
                        INNER JOIN Clientes c
                        ON r.id_cliente = c.id_cliente
                        INNER JOIN Hoteles h
                        ON r.id_hotel = h.id_hotel";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);  //Adaptador para ejecutar la consulta

            da.Fill(tabla); //Llena la tabla con los datos obtenidos

            return tabla;//Retorna la información
        }
    }
}

