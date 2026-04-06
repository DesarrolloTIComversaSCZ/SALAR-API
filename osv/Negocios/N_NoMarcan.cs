using Datos.Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocios
{
    public class N_NoMarcan
    {
        public static DataTable Listado_NoMarcan(string cTexto)
        {
            D_NoMarcan Datos = new D_NoMarcan();
            return Datos.Listado_NoMarcan(cTexto);
        }

        public static string Guardar_nM(int nOpcion, E_NoMarcan oUs)
        {
            D_NoMarcan Datos = new D_NoMarcan();
            return Datos.Guardar_nM(nOpcion, oUs);
        }

        public static string Eliminar_nM(int Codigo_us)
        {
            D_NoMarcan Datos = new D_NoMarcan();
            return Datos.Eliminar_nM(Codigo_us);
        }

    }
}
