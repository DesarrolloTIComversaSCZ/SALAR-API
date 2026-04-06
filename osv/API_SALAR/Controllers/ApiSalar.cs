using Entidad;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace API_SALAR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiSalar : ControllerBase
    {
        Uri baseAddressCredenciales = new Uri("https://lostajibos.salar11.net/api/Autenticacion/Autenticar");
        Uri baseAddressDatos = new Uri("https://lostajibos.salar11.net/api/ConsultasParametrizadas/EjecutarConsultaParametrizada");
        HttpClient clientCredenciales;
        HttpClient clientDatos;
        private List<ConsultaParametros> _Detalle;
        public List<Personal> pers;
        public ApiSalar()
        {
            clientCredenciales = new HttpClient();
            clientDatos = new HttpClient();
            clientCredenciales.BaseAddress = baseAddressCredenciales;
            clientDatos.BaseAddress = baseAddressDatos;
        }

        [HttpGet("Tabla")]
        public JsonResult TablaDatosSalar()
        {
            Credenciales Credenciales = new Credenciales();

            Credenciales.IdEmpresa = 123;
            Credenciales.Cuenta = "api_sap";
            Credenciales.Contrasena = "V5@RMNSW";
            string data = JsonConvert.SerializeObject(Credenciales);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage resp = clientCredenciales.PostAsync(clientCredenciales.BaseAddress, content).Result;
            string results = resp.Content.ReadAsStringAsync().Result;
            CredencialToken CredencialToken = JsonConvert.DeserializeObject<CredencialToken>(results);


            ConsultaParametros Cre1 = new ConsultaParametros()
            {
                nombre = "Periodo",
                valor = "2023" + "08" + "01",
                //valor = año + mes + "01",
                tipo = 0
            };
            ConsultaParametros Cre2 = new ConsultaParametros()
            {
                nombre = "IdEmpresa",
                valor = "123",
                tipo = 11
            };

            _Detalle = new List<ConsultaParametros> { Cre1, Cre2 };
            Parametros _Jsons = new Parametros()
            {
                CodigoConsulta = "RESULTADOS_ASISTENCIA",
                modo = "JSON",
                parametros = _Detalle
            };


            clientDatos.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue
                ("Bearer", CredencialToken.Token);
            string data1 = JsonConvert.SerializeObject(_Jsons);
            StringContent content1 = new StringContent(data1, Encoding.UTF8, "application/json");
            HttpResponseMessage resp1 = clientDatos.PostAsync(clientDatos.BaseAddress, content1).Result;
            var results1 = resp1.Content.ReadAsStringAsync().Result;

            var ObjApi = JObject.Parse(results1);
            string apiStr = ObjApi["Resultado"].ToString();
            var resObj = JsonConvert.DeserializeObject<Resultado>(apiStr);
            pers = resObj.Resultado0;

            return new JsonResult(pers);

        }
    }
}
