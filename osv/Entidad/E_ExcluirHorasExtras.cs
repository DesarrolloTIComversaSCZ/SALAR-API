using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class E_ExcluirHorasExtras
    {
        [JsonProperty("Codigo")]
        public int Codigo { get; set; }

        [JsonProperty("Fecha")]
        public DateTime Fecha { get; set; }

        [JsonProperty("Colaborador")]
        public string Colaborador { get; set; }

        [JsonProperty("CodigoColaborador")]
        public string CodigoColaborador { get; set; }
    }
}
