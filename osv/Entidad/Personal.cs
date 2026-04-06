using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class Personal
    {

        [JsonProperty("Colaborador")]
        public string Colaborador { get; set; }

        [JsonProperty("CodigoColaborador")]
        public string CodigoColaborador { get; set; }

        [JsonProperty("Sexo")]
        public string Sexo { get; set; }

        [JsonProperty("CodigoRegional")]
        public string CodigoRegional { get; set; }

        [JsonProperty("Periodo")]
        public DateTime Periodo { get; set; }

        [JsonProperty("HorasFeriado")]
        public double HorasFeriado { get; set; }

        [JsonProperty("HorasRecargoNocturno")]
        public double HorasRecargoNocturno { get; set; }

        [JsonProperty("Faltas")]
        public double Faltas { get; set; }

        [JsonProperty("Multas")]
        public double Multas { get; set; }

        [JsonProperty("HorasExtrasMujeres")]
        public double HorasExtrasMujeres { get; set; }

        [JsonProperty("HorasExtras")]
        public double HorasExtras { get; set; }

        [JsonProperty("MinutosAtraso")]
        public double MinutosAtraso { get; set; }

        [JsonProperty("MinutosAbandono")]
        public double MinutosAbandono { get; set; }

        [JsonProperty("MinutosAtrasoAbandonoEquivalenciaFaltas")]
        public double MinutosAtrasoAbandonoEquivalenciaFaltas { get; set; }

        [JsonProperty("AplicaDescuentoAtrasos")]
        public string AplicaDescuentoAtrasos { get; set; }

        [JsonProperty("TiempoProgramado")]
        public double TiempoProgramado { get; set; }

        [JsonProperty("TiempoTrabajadoEfectivo")]
        public double TiempoTrabajadoEfectivo { get; set; }



        [JsonProperty("Comentario")]
        public string Comentario { get; set; }

        [JsonProperty("FechaEscritura")]
        public DateTime FechaEscritura { get; set; }

        [JsonProperty("Estado")]
        public string Estado { get; set; }

        [JsonProperty("Mensaje")]
        public string Mensaje { get; set; }

        [JsonProperty("TiempoDiasTrabajado")]
        public double TiempoDiasTrabajado { get; set; }

        [JsonProperty("CodigoUsuario")]
        public double CodigoUsuario { get; set; }


    }
}
