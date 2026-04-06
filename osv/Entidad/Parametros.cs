using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
   
    public class Parametros
    {
        public string CodigoConsulta { get; set; }
        public string modo { get; set; }

        public List<ConsultaParametros> parametros;

        //"nombre": "Periodo",
        //"valor": "20230701",
        //"tipo": 0
    }

}
