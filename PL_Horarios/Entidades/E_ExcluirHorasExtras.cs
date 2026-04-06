using Newtonsoft.Json;
using System;

namespace Entidades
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
