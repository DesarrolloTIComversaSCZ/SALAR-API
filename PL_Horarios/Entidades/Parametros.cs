using System.Collections.Generic;

namespace Entidades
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
