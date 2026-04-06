using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.Update
{
    public partial class frmUpdate : Form
    {
        string temp = ""; // carpeta de descarga

        public frmUpdate()
        {
            InitializeComponent();
            // solo se abrirá si hay una nueva versión
            lbversion.Text = Actualizaciones.getVersion();
            rtbcambios.Text = Actualizaciones.getCambios();
        }

        private void btnactualizar_Click(object sender, EventArgs e)
        {
            btnactualizar.Text = "Actualizando...";
            btnactualizar.Enabled = false;

            ProcessStartInfo psi = new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "updates.exe", lbversion.Text + @" http://localhost/msgapp/msgapp-v" + lbversion.Text + ".zip");
            psi.UseShellExecute = true;
            var d = Process.Start(psi);

            Process.GetCurrentProcess().Kill();
            Environment.Exit(0);
        }

        private void eliminarCarpeta(string ruta)
        {
            foreach (string f in Directory.GetFiles(ruta)) File.Delete(f);
            foreach (string d in Directory.GetDirectories(ruta)) eliminarCarpeta(d);

            Directory.Delete(ruta);
        }
    }
}
