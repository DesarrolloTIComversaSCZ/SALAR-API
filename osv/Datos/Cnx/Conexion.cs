using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Cnx
{
    public class Conexion
    {

        //public static string Conexion = "Data Source=192.168.250.13;Initial Catalog=PL_HorariosSAP;User ID=sistemas";
        private string Base;
        private string Servidor;
        private string Usuario;
        private string Clave;
        private bool Seguridad;
        private static Conexion Con = null;

        private Conexion()
        {
            this.Base = "PL_HorariosQA";
            //this.Base = "PL_HorariosSAP";
            //this.Servidor = "192.168.250.13";
            this.Servidor = "26.177.239.200";
            this.Usuario = "sistemas";
            this.Clave = "soporte";
            this.Seguridad = false;
        }

        public SqlConnection CrearConexion()
        {
            SqlConnection Cadena = new SqlConnection();
            try
            {
                Cadena.ConnectionString = "Server=" + this.Servidor + "; Database=" + this.Base + ";";
                if (Seguridad)
                    Cadena.ConnectionString = Cadena.ConnectionString + "Integrated Security = SSPI";
                else
                    Cadena.ConnectionString = Cadena.ConnectionString + "User Id=" + this.Usuario + "; Password=" + this.Clave;
            }
            catch (Exception ex)
            {
                Cadena = null;
                throw ex;
            }
            return Cadena;
        }

        public static Conexion getInstancia()
        {
            if (Con == null)
            {
                Con = new Conexion();
            }
            return Con;
        }
    }
}
