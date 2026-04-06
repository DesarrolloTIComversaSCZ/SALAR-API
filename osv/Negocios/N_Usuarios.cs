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
    public class N_Usuarios
    {
        public static DataTable Listado_us(string cTexto)
        {
            D_Usuarios Datos = new D_Usuarios();
            return Datos.Listado_us(cTexto);
        }

        public static DataTable Listado_comboArea(string cTexto)
        {
            D_Usuarios Datos = new D_Usuarios();
            return Datos.Listado_comboArea(cTexto);
        }

        public static DataTable Listado_comboRol(string cTexto)
        {
            D_Usuarios Datos = new D_Usuarios();
            return Datos.Listado_comboRol(cTexto);
        }

        public static string Guardar_us(int nOpcion, E_Usuarios oUs)
        {
            D_Usuarios Datos = new D_Usuarios();
            return Datos.Guardar_us(nOpcion, oUs);
        }

        public static string Eliminar_us(int Codigo_us, E_Usuarios oUs)
        {
            D_Usuarios Datos = new D_Usuarios();
            return Datos.Eliminar_us(Codigo_us, oUs);
        }

        public static DataTable Login_us(string cUser, string cPass)
        {
            D_Usuarios Datos = new D_Usuarios();
            return Datos.Login_us(cUser, cPass);
        }
        public static DataTable Listado_Us_Alta(string cTexto)
        {
            D_Usuarios Datos = new D_Usuarios();
            return Datos.Listado_Us_Alta(cTexto);
        }
    }
}
