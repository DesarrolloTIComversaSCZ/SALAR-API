using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Negocios;
using Entidades;

namespace Presentacion
{
    public class Servicio_API
    {
        private int _idempresa;
        private string _cuenta;
        private string _contrasena;
        public string _baseurl;
        public string _token;
        public string _mensaje;

        public Dictionary<string, string> months;
        public Dictionary<string, string> years;

        private List<ConsultaParametros> _Detalle;
        public List<Personal> pers;

        private int horasFeriado = 0;
        private int horasRecargoNocturno = 0;
        private int minutosAtrasos = 0;
        private int minutosAbandono = 0;
        private int tiempoProgramado = 0;
        private int tiempoTrabajadoEfectivo = 0;

        public Servicio_API()
        {
            _idempresa = 124;
            _cuenta = "api_sap";
            _contrasena = "V5@RMNSW";
            _baseurl = "https://grupodoriamedina.salar11.net/";

            LoadMonth();
            LoadYears();
        }
        public Dictionary<string, string> LoadMonth()
        {
            return months = new Dictionary<string, string>()
            {
                { "ENERO", "01"},
                { "FEBRERO", "02"},
                { "MARZO", "03"},
                { "ABRIL", "04"},
                { "MAYO", "05"},
                { "JUNIO", "06"},
                { "JULIO", "07"},
                { "AGOSTO", "08"},
                { "SEPTIEMBRE", "09"},
                { "OCTUBRE", "10"},
                { "NOVIEMBRE", "11"},
                { "DICIEMBRE", "12"},
            };
        }

        public Dictionary<string, string> LoadYears()
        {
            return years = new Dictionary<string, string>()
            {
                { "2023", "01"},
                { "2024", "02"},
                { "2025", "03"},
                { "2026", "04"},
                { "2027", "05"},
                { "2028", "06"},
                { "2029", "07"},
                { "2030", "08"},
            };
        }
        private bool Autenticar()
        {
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseurl + "api/Autenticacion/Autenticar");
            var credenciales = new Credenciales() { IdEmpresa = _idempresa, Cuenta = _cuenta, Contrasena = _contrasena };
            var content = new StringContent(JsonConvert.SerializeObject(credenciales), Encoding.UTF8, "application/json");
            try
            {
                Task<HttpResponseMessage> message = cliente.PostAsync(cliente.BaseAddress, content);
                string result = message.Result.Content.ReadAsStringAsync().Result;
                var Obj1_ = JObject.Parse(result);

                if (message.Result.StatusCode != HttpStatusCode.OK)
                {
                    if (message.Result.StatusCode != HttpStatusCode.NotFound & message.Result.StatusCode != HttpStatusCode.RequestTimeout & message.Result.StatusCode != HttpStatusCode.ServiceUnavailable)
                        _mensaje = "Error devuelto al solicitar token JSON: " + result;
                    else
                        _mensaje = "URL incorrecta: " + result;
                    return false;
                }

                _token = Obj1_["Token"].ToString();
                _mensaje = Obj1_["Mensajes"].ToString();
            }
            catch (Exception ex)
            {
                _mensaje = "URL incorrecta: " + ex.ToString();
                return false;
            }
            return true;
        }

        private bool Excluidos(string code)
        {
            DataTable dt = N_HorasExtrasMujer.Listado_HorasExtrasMujer("%");
            foreach (DataRow dr in dt.Rows)
            {
                string codigoColaborador = dr["codigoColaborador"].ToString();
                if (code == codigoColaborador)
                    return true;
            }
            return false;
        }

        private bool NoMarcan(string code)
        {
            DataTable dt1 = N_NoMarcan.Listado_NoMarcan("%");
            foreach (DataRow dr in dt1.Rows)
            {
                string codigoColaborador = dr["codigoColaborador"].ToString();
                if (code == codigoColaborador)
                    return true;
            }
            return false;
        }

        public async Task<List<Personal>> Lista(string year, string month)
        {
            if (Autenticar())
            {
                using (HttpClientHandler clientHandler = new HttpClientHandler())
                {
                    clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                    using (HttpClient cliente = new HttpClient(clientHandler))
                    {
                        cliente.BaseAddress = new Uri(_baseurl);
                        cliente.DefaultRequestHeaders.Accept.Clear();
                        cliente.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue($"Bearer", _token);

                        //if (Convert.ToInt32(month) <= 9)
                        //    month = "0" + mth;

                        ConsultaParametros Cre1 = new ConsultaParametros()
                        {
                            nombre = "Periodo",
                            valor = year + month + "01",
                            //valor = año + mes + "01",
                            tipo = 0
                        };
                        ConsultaParametros Cre2 = new ConsultaParametros()
                        {
                            nombre = "IdEmpresa",
                            valor = "124",
                            tipo = 11
                        };

                        _Detalle = new List<ConsultaParametros> { Cre1, Cre2 };
                        Parametros _Jsons = new Parametros()
                        {
                            CodigoConsulta = "RESULTADOS_ASISTENCIA",
                            modo = "JSON",
                            parametros = _Detalle
                        };

                        string Cadena_Json = JsonConvert.SerializeObject(_Jsons, Formatting.Indented);
                        var HttpContent = new StringContent(Cadena_Json, Encoding.UTF8, "application/json");
                        string Formato_ = "https://grupodoriamedina.salar11.net/api/ConsultasParametrizadas/EjecutarConsultaParametrizada";
                        try
                        {
                            var message = await cliente.PostAsync(Formato_, HttpContent);
                            string result = await message.Content.ReadAsStringAsync();

                            if (message.StatusCode != HttpStatusCode.OK)
                            {
                                if (message.StatusCode != HttpStatusCode.NotFound & message.StatusCode != HttpStatusCode.RequestTimeout & message.StatusCode != HttpStatusCode.ServiceUnavailable)
                                    _mensaje = "Error devuelto al solicitar token JSON: " + result;
                                else
                                    _mensaje = "URL incorrecta: " + result;
                            }
                            else
                            {
                                var ObjApi = JObject.Parse(result);
                                string apiStr = ObjApi["Resultado"].ToString();
                                var resObj = JsonConvert.DeserializeObject<Resultado>(apiStr);                                
                                pers = resObj.Resultado0;
                                
                                if (pers.Count > 0)
                                {
                                    foreach (var obj in pers)
                                    {
                                        //si el cobarorador es true, no descuenta falta ni multas porque no tienen marcaciones
                                        if (NoMarcan(obj.CodigoColaborador))
                                        {
                                            obj.Faltas = 0;
                                            obj.Multas = 0;
                                        }

                                        //si el colaborador es Mujer se le paga horas extras
                                        if (obj.Sexo.Equals("F"))
                                        {
                                            //si horas extras mujer es igual a 0, se paga 26 horas extras
                                            if (obj.HorasExtrasMujeres == 0)
                                            {
                                                //si el colaborado es true, no tiene horas extras mujer
                                                if (Excluidos(obj.CodigoColaborador))
                                                    obj.HorasExtrasMujeres = 0;
                                                else
                                                    obj.HorasExtrasMujeres = 26;
                                            }
                                        }

                                        //Los Jefes no aplica descuento, en este caso faltas.
                                        if (obj.AplicaDescuentoAtrasos.Equals("N"))
                                        {
                                            obj.Faltas = 0;
                                            obj.MinutosAtrasoAbandonoEquivalenciaFaltas = 0;
                                        }

                                        //si es menor a 200 atrasos no tiene descuento, 
                                        if (obj.MinutosAtraso < 200)
                                            obj.MinutosAtrasoAbandonoEquivalenciaFaltas = 0;

                                        //convierte todo a entero
                                        horasFeriado = Convert.ToInt32(obj.HorasFeriado);
                                        obj.HorasFeriado = horasFeriado;

                                        horasRecargoNocturno = Convert.ToInt32(obj.HorasRecargoNocturno);
                                        obj.HorasRecargoNocturno = horasRecargoNocturno;

                                        minutosAtrasos = Convert.ToInt32(obj.MinutosAtraso);
                                        obj.MinutosAtraso = minutosAtrasos;

                                        minutosAbandono = Convert.ToInt32(obj.MinutosAbandono);
                                        obj.MinutosAbandono = minutosAbandono;

                                        tiempoProgramado = Convert.ToInt32(obj.TiempoProgramado);
                                        obj.TiempoProgramado = tiempoProgramado;

                                        tiempoTrabajadoEfectivo = Convert.ToInt32(obj.TiempoTrabajadoEfectivo);
                                        obj.TiempoTrabajadoEfectivo = tiempoTrabajadoEfectivo;

                                    }
                                }
                                else
                                    _mensaje = "Sin datos para mostrar en el Periodo: ";

                                Console.WriteLine("Total descargados: " + pers.Count.ToString() + " colaboradores...");
                            }
                        }
                        catch (Exception e)
                        {
                            _mensaje = "Error: " + e.Message;
                        }
                    }
                }
            }
            else
                _mensaje = "Error: " + _mensaje.ToString();

            return pers;
        }

    }
}
