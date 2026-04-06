using Entidades;
using Entidades.Logs;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Presentacion
{
    public class EnviarCorreos
    {
        private string servidorSmtp;
        private int puerto;
        private string remitente;
        private string De;
        private List<string> Para = new List<string>();
        private List<string> ConCopia = new List<string>();
        private string contraseña;
        private MailMessage mensaje;
        private SmtpClient cliente;

        private List<E_SendMessages> sendmessages;

        public EnviarCorreos()
        {
            this.servidorSmtp = "mail.lostajibos.net";
            this.De = "it@lostajibos.net";
            this.Para.Add("jflores@lostajiboshotel.com");
            this.ConCopia.Add("willams_21@hotmail.com");
            //this.ConCopia.Add("willamsflores21@gmail.com");
            this.puerto = 587;
            this.remitente = "it@lostajibos.net";
            this.contraseña = "P5ve97dWPb";
        }

        public void EnviarCorreo(string Asunto, List<E_SendMessages> send)
        {
            try
            {
                sendmessages = send;
                mensaje = new MailMessage();
                mensaje.To.Add(Para[0].ToString());
                mensaje.Subject = Asunto;
                mensaje.SubjectEncoding = Encoding.UTF8;
                //mensaje.Bcc.Add(ConCopia[0].ToString());
                //mensaje.Bcc.Add(ConCopia[1].ToString());

                string contenido = "";
                foreach (var message in sendmessages)
                {
                    contenido += message.Contenido + message.Error + "\n";
                }
                mensaje.Body = contenido
                    + Environment.NewLine
                    + Environment.NewLine
                    + "Este es un mensaje generado automáticamente";

                //Attachment attached = new Attachment(AppDomain.CurrentDomain.BaseDirectory + "logs/Error.txt");
                //mensaje.Attachments.Add(attached);

                mensaje.BodyEncoding = Encoding.UTF8;
                mensaje.From = new MailAddress(De);
                cliente = new SmtpClient();
                cliente.Credentials = new NetworkCredential(remitente, contraseña);
                cliente.EnableSsl = true;
                //cliente.Timeout = 10000;
                cliente.Host = servidorSmtp;
                cliente.Port = puerto;

                cliente.Send(mensaje);

                Console.WriteLine("Correo enviado correctamente...\n");
                Logger.Logs(Logger.exito, "Correo enviado correctamente...");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error al enviar el correo: ", e.Message);
                Logger.Logs("Error", "Error al enviar el correo: " + e.Message);
            }
        }
    }
}
