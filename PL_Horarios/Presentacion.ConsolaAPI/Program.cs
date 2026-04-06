using Entidades;
using Entidades.Logs;
using Negocios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Presentacion.ConsolaAPI
{
    public class Program
    {
        private static Servicio_API ser_api = new Servicio_API();
        private static List<Personal> persona = new List<Personal>();
        private static N_Conexion n_conexion = new N_Conexion();
        private static List<E_SendMessages> sendMessages = new List<E_SendMessages>();
        private static EnviarCorreos correo = new EnviarCorreos();

        private static string mes = ""; // DateTime.Now.Month.ToString();
        private static string mes2 = ""; // DateTime.Now.Month.ToString();
        private static int mesInt = DateTime.Now.Month;
        private static string año = DateTime.Now.Year.ToString();
        public static int countRecords = 0;

        private static string port = "8080"; // PRD -> 8080; Test -> 8090
        private static sendAPI api = new sendAPI(port);
        private static string employe = "employee_assistance";

        private static DataTable consulta;
        private static List<string> mesito;
        private static List<string> mesito2;

        private static string MensajeCorreo;
        private static string MensajeErroresCorreo;
        private static Timer timer;
        private static string Asunto = "PLANILLA ASISTENCIA SALAR | ";
        static async Task Main(string[] args)
        {
            //mesInt -1, es restar un mes y probar. Ya que en el mes en curso no hay datos todavia.
            //mesInt = mesInt - 1;
            Console.ForegroundColor = ConsoleColor.Green;
            n_conexion.ConexionProduccion("PL_HorariosSAP"); // PRD -> PL_HorariosSAP; Test -> PL_HorariosQA

            if (Convert.ToInt32(mesInt) <= 9)
                mes = "0" + mesInt;
            else
                mes = "" + mesInt;

            Console.WriteLine("Descargando datos de SALAR...");
            persona = await ser_api.Lista(año, mes);
            //si _mensaje = "[]", no hubo ningun problema al consultar la API y traer datos 
            if (ser_api._mensaje == "[]")
            {
                //validacion si objeto persona contiene datos al consultar la API 
                if (persona.Count > 0)
                {
                    try
                    {
                        Personal oPer = new Personal();
                        string Rpta = "";

                        mesito = ser_api.months.Values.ToList();
                        mesito2 = ser_api.months.Keys.ToList();
                        //bucle que consulta si mesito[i] = al mes actual
                        for (int i = 0; i < mesito.Count; i++)
                        {
                            if (mesito[i] == mes)
                            {
                                mes2 = mesito2[i];
                                break;
                            }
                        }

                        string sqlBuscarTop1 = "select top 1 * from colaboradores where periodo = '" + año + "-" + mes + "-01' and Comentario = 'REGISTRO ASISTENCIA PERIODO " + mes2 + " DEL " + año + "' and Estado <> 'E'";
                        consulta = N_Colaborador.BuscarTop1_Colaborador(sqlBuscarTop1);
                        Console.WriteLine();
                        Console.WriteLine("Registrando colaboradores...");
                        // si existe el mes actual en la base de datos, devuelve 1 sino devuelve 0
                        if (consulta.Rows.Count == 0)
                        {
                            foreach (var item in persona)
                            {
                                oPer.Periodo = item.Periodo;
                                oPer.Colaborador = item.Colaborador;
                                oPer.CodigoColaborador = item.CodigoColaborador;
                                oPer.Sexo = item.Sexo;
                                oPer.CodigoRegional = item.CodigoRegional;
                                oPer.Comentario = "REGISTRO ASISTENCIA PERIODO " + mes2 + " DEL " + año;
                                oPer.Estado = "P";
                                oPer.Mensaje = "inserted by xavi";
                                oPer.HorasFeriado = item.HorasFeriado;
                                oPer.HorasRecargoNocturno = item.HorasRecargoNocturno;
                                oPer.Faltas = item.Faltas;
                                oPer.Multas = item.Multas;
                                oPer.HorasExtrasMujeres = item.HorasExtrasMujeres;
                                oPer.HorasExtras = item.HorasExtras;
                                oPer.MinutosAtraso = item.MinutosAtraso;
                                oPer.MinutosAbandono = item.MinutosAbandono;
                                oPer.MinutosAtrasoAbandonoEquivalenciaFaltas = item.MinutosAtrasoAbandonoEquivalenciaFaltas;
                                oPer.AplicaDescuentoAtrasos = item.AplicaDescuentoAtrasos;
                                oPer.TiempoProgramado = item.TiempoProgramado;
                                oPer.TiempoTrabajadoEfectivo = item.TiempoTrabajadoEfectivo;
                                oPer.TiempoDiasTrabajado = 0;
                                Rpta = N_Colaborador.Guardar_Colaborador(oPer);
                                if (Rpta == "OK")
                                {
                                    countRecords++;
                                    Console.WriteLine("Colaborador: " + countRecords + " guardado correctamente...");
                                    Logger.Logs("history", "registro " + countRecords + " exitoso.");
                                }
                                else
                                {
                                    Console.WriteLine("Error al guardar los datos... " + Rpta);
                                    sendMessages.Add(new E_SendMessages("Error: ", Rpta));
                                    break;
                                }
                            }
                            if (Rpta == "OK")
                            {
                                MensajeCorreo = "Registro exitoso.";
                                countRecords = 0;
                                api.sendRequest(employe); //enviando DATA al SAP
                                Console.WriteLine("Los datos han sido guardados correctamente.");
                                Logger.Logs("history", "registro exitoso.");
                                correo.EnviarCorreo(Asunto + " Periodo << " + mes2 + " DEL " + año, sendMessages);

                            }
                            else correo.EnviarCorreo(Asunto + "ERROR AL REGISTRAR DATA", sendMessages);
                        }
                        else
                        {
                            MensajeCorreo = Asunto + "Existen datos del periodo <<" + mes2 + " DEL " + año + ">> en la base de datos...";
                            sendMessages.Add(new E_SendMessages("Error: ", MensajeCorreo));
                            correo.EnviarCorreo(Asunto + "EXISTEN DATOS EN EL PERIODO ACTUAL", sendMessages);
                            Console.WriteLine("Existen datos del periodo <<" + mes2 + " DEL " + año + ">> en la base de datos...");
                            Logger.Logs("history", "Existen datos del periodo <<" + mes2 + " DEL " + año + ">> en la base de datos...");
                        }

                    }
                    catch (Exception ex)
                    {
                        MensajeCorreo = "Exception: " + ex.Message;
                        sendMessages.Add(new E_SendMessages("Error: ", MensajeCorreo));
                        correo.EnviarCorreo(Asunto + "ERROR AL CONSULTAR DATA", sendMessages);
                        Logger.Logs("Exception: ", ex.Message);
                        Console.WriteLine(ex.Message);
                    }
                }
                else
                {
                    MensajeCorreo = "Alerta: " + ser_api._mensaje;
                    sendMessages.Add(new E_SendMessages("Error: ", MensajeCorreo));
                    correo.EnviarCorreo(Asunto + "Alerta", sendMessages);
                    Console.WriteLine("Alerta: " + ser_api._mensaje);
                    Logger.Logs("history", ser_api._mensaje);
                }
            }
            else
            {
                MensajeCorreo = ser_api._mensaje + mes + " DEL " + año;
                sendMessages.Add(new E_SendMessages("Error: ", MensajeCorreo));
                correo.EnviarCorreo(Asunto + "Alerta", sendMessages);
                Console.WriteLine(ser_api._mensaje + mes + " DEL " + año);
                Logger.Logs("history", ser_api._mensaje + mes + " DEL " + año);
            }

            CerrarConsola();
        }

        private static void CerrarConsola()
        {
            int tiempoTotal = 0; // tiempo en segundos
            int tiempoTranscurrido = 30;

            Console.WriteLine("La consola se cerrará automaticamente en 30 segundos...");
            while (tiempoTotal <= tiempoTranscurrido)
            {
                Console.WriteLine($"Tiempo transcurrido: {tiempoTranscurrido} segundos");
                Thread.Sleep(1000); //pausa de 1 segundo
                tiempoTranscurrido--;
            }

            Console.WriteLine("¡Tiempo cumplido! La tarea está completa.");
            Environment.Exit(0);
        }
    }
}
