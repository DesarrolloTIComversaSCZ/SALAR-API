using Entidades.Logs;
using System;
using System.Net.Http;

namespace Presentacion
{
    public class sendAPI
    {
        private int _idempresa;
        private string _cuenta;
        private string _contrasena;
        public string _baseurl;
        public string _token;
        public string _mensaje;

        public sendAPI(string port)
        {
            _baseurl = "http://20.85.79.27:" + port + "/api/run/";
            _token = "Bearer $2y$10$bhS83eaFhTF1MUucGKRDU.H3LpRRHDnP.GXaBKYPm2K2NMtX7GFRu";
            //_mensaje = mensaje;
        }

        public async void sendRequest(string sendRequest)
        {
            try
            {
                var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Get, _baseurl + sendRequest);
                request.Headers.Add("Authorization", _token);
                var response = await client.SendAsync(request);
                Console.WriteLine("Send Request " + sendRequest + " to SAP: " + response.StatusCode + "\n");

                response.EnsureSuccessStatusCode();
                Logger.Logs(Logger.exito, "Send Request " + sendRequest + " to SAP: " + response.StatusCode);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar Request: {ex.Message}" + sendRequest);
                Logger.Logs(Logger.error, $"Error al enviar: {ex.Message}" + sendRequest);
            }
        }
    }
}
