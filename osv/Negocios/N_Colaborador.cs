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
    public class N_Colaborador
    {
        public static string Guardar_Colaborador(Personal oPer)
        {
            D_Colaborador Datos = new D_Colaborador();
            return Datos.Guardar_Colaborador(oPer);
        }

        public static DataTable BuscarTop1_Colaborador(string cTexto)
        {
            D_Colaborador Datos = new D_Colaborador();
            return Datos.BuscarTop1_Colaborador(cTexto);
        }
    }
}
