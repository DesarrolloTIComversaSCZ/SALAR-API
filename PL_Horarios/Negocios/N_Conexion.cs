

using Datos;

namespace Negocios
{
    public class N_Conexion
    {
        public void ConexionProduccion(string DB)
        {
            Conexion conex = new Conexion();
            conex.ConexionProduccion(DB);
        }
    }
}
