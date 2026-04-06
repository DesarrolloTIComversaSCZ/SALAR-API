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
    public class N_HorasExtrasMujer
    {
        public static DataTable Listado_HorasExtrasMujer(string cTexto)
        {
            D_HorasExtrasMujer Datos = new D_HorasExtrasMujer();
            return Datos.Listado_HorasExtrasMujer(cTexto);
        }

        public static string Guardar(int nOpcion, E_ExcluirHorasExtras oUs)
        {
            D_HorasExtrasMujer Datos = new D_HorasExtrasMujer();
            return Datos.Guardar(nOpcion, oUs);
        }

        public static string Eliminar(int Codigo_us)
        {
            D_HorasExtrasMujer Datos = new D_HorasExtrasMujer();
            return Datos.Eliminar(Codigo_us);
        }
    }
}
