using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using Entidad;
using static System.Collections.Specialized.BitVector32;

namespace Prueba1.Controllers
{
    public class HomeController : Controller
    {
        Uri baseAddress = new Uri("https://lostajibos.salar11.net/api/Autenticacion/Autenticar");
        HttpClient client;
        Uri baseAddress1 = new Uri("https://lostajibos.salar11.net/api/ConsultasParametrizadas/EjecutarConsultaParametrizada");
        HttpClient client1;
        private List<ConsultaParametros> _Detalle;
        public List<Personal> pers;
        public HomeController()
        {
            client = new HttpClient();
            client1 = new HttpClient();
            client.BaseAddress = baseAddress;
            client1.BaseAddress = baseAddress1;
        }
        public ActionResult Index()
        {
           
           
            return View();
        }

        [HttpGet]
        public ActionResult MostrarTabla()
        {
            Credenciales Credenciales = new Credenciales();

            Credenciales.IdEmpresa = 123;
            Credenciales.Cuenta = "api_sap";
            Credenciales.Contrasena = "V5@RMNSW";
            string data = JsonConvert.SerializeObject(Credenciales);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage resp = client.PostAsync(client.BaseAddress, content).Result;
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


            client1.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue
                ("Bearer", CredencialToken.Token);
            string data1 = JsonConvert.SerializeObject(_Jsons);
            StringContent content1 = new StringContent(data1, Encoding.UTF8, "application/json");
            HttpResponseMessage resp1 = client1.PostAsync(client1.BaseAddress, content1).Result;
            var results1 = resp1.Content.ReadAsStringAsync().Result;

            var ObjApi = JObject.Parse(results1);
            string apiStr = ObjApi["Resultado"].ToString();
            var resObj = JsonConvert.DeserializeObject<Resultado>(apiStr);
            pers = resObj.Resultado0;

            return Json(new { data = pers }, JsonRequestBehavior.AllowGet);
           
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}