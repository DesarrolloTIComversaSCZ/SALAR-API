using System;
using System.Data.Odbc;
using System.Data.SqlClient;

namespace Datos
{
    public class Conexion
    {
        //public static string Conexion = "Data Source=192.168.250.13;Initial Catalog=PL_HorariosSAP;User ID=sistemas";
        private static string Base;
        private string Servidor;
        private string Usuario;
        private string Clave;
        private bool Seguridad;
        private static Conexion Con = null;
        public OdbcConnection SDB;

        public Conexion()
        {
            //this.Base = "PL_HorariosSAP";
            this.Servidor = "192.168.250.13";
            this.Usuario = "sistemas";
            this.Clave = "soporte..";
            this.Seguridad = false;
        }
        public void ConexionProduccion(string DB)
        {
            Base = DB;
        }
        public SqlConnection CrearConexion()
        {
            SqlConnection Cadena = new SqlConnection();
            try
            {
                Cadena.ConnectionString = "Server=" + this.Servidor + "; Database=" + Base + ";";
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
