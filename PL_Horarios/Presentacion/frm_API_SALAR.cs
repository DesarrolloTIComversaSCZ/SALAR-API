using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Negocios;
namespace Presentacion
{
    public partial class frm_API_SALAR : Form
    {
        private DataSet dtsTablas = new DataSet();

        private Servicio_API ser_api;
        private List<Personal> persona;
        private List<Personal> persona_filtro;

        private string path = @"C:\SALAR";

        private string month; // = DateTime.Now.Month.ToString();
        private string year; //= DateTime.Now.Year.ToString();
        private int mth = 0;

        private DataTable consulta;
        List<string> mesito;

        public frm_API_SALAR()
        {
            InitializeComponent();

            ser_api = new Servicio_API();
            iconPictureSearchClose.Visible = false;
            LoadMes();
            LoadAnhio();

        }
        private void LoadMes()
        {
            Dictionary<string, string> meses = ser_api.LoadMonth();

            foreach (var key in meses.Keys)
            {
                comboMes.Items.Add(key);
            }
        }
        private void LoadAnhio()
        {
            Dictionary<string, string> anhio = ser_api.LoadYears();

            foreach (var key in anhio.Keys)
            {
                comboGestion.Items.Add(key);
            }
        }

        private void Formato_GridView()
        {
            dgvDatos.Columns[0].HeaderText = "COLABORADOR";
            dgvDatos.Columns[0].Width = 320;

            dgvDatos.Columns[1].HeaderText = "COD. COLABORADOR";
            dgvDatos.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[1].Width = 200;

            dgvDatos.Columns[2].HeaderText = "SEXO";
            dgvDatos.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[2].Width = 150;

            dgvDatos.Columns[3].HeaderText = "REGION";
            dgvDatos.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[3].Width = 150;

            dgvDatos.Columns[4].HeaderText = "PERIODO";
            dgvDatos.Columns[4].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[4].Width = 150;

            dgvDatos.Columns[5].HeaderText = "HORAS FERIADO";
            dgvDatos.Columns[5].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[5].Width = 150;

            dgvDatos.Columns[6].HeaderText = "HORAS RECARGO NOCTURNO";
            dgvDatos.Columns[6].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[6].Width = 250;

            dgvDatos.Columns[7].HeaderText = "FALTAS";
            dgvDatos.Columns[7].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[7].Width = 150;

            dgvDatos.Columns[8].HeaderText = "MULTAS";
            dgvDatos.Columns[8].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[8].Width = 150;

            dgvDatos.Columns[9].HeaderText = "HORAS EXTRAS MUJER";
            dgvDatos.Columns[9].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[9].Width = 200;

            dgvDatos.Columns[10].HeaderText = "HORAS EXTRAS";
            dgvDatos.Columns[10].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[10].Width = 150;

            dgvDatos.Columns[11].HeaderText = "MINUTOS ATRASOS";
            dgvDatos.Columns[11].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[11].Width = 250;

            dgvDatos.Columns[12].HeaderText = "MINUTOS ABANDONOS";
            dgvDatos.Columns[12].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[12].Width = 250;

            dgvDatos.Columns[13].HeaderText = "MINUTOS ATRASO EQUIVALENTE FALTAS";
            dgvDatos.Columns[13].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[13].Width = 350;

            dgvDatos.Columns[14].HeaderText = "APLICA DESCUENTOS?";
            dgvDatos.Columns[14].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[14].Width = 220;

            dgvDatos.Columns[15].HeaderText = "TIEMPO PROGRAMADO";
            dgvDatos.Columns[15].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[15].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[15].Width = 200;

            dgvDatos.Columns[16].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[16].HeaderText = "TIEMPO TRABAJADO";
            dgvDatos.Columns[16].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDatos.Columns[16].Width = 200;

            dgvDatos.Columns[17].Visible = false;
            dgvDatos.Columns[18].Visible = false;
            dgvDatos.Columns[19].Visible = false;
            dgvDatos.Columns[20].Visible = false;
            dgvDatos.Columns[21].Visible = false;
            dgvDatos.Columns[22].Visible = false;
        }

        private void iconRegistrarData_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count > 0)
            {
                DialogResult Opcion;
                Opcion = MessageBox.Show("Los datos insertados no podran ser modificados.\n¿Desea continuar?", "Aviso del Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (Opcion == DialogResult.Yes)
                {
                    dgvDatos.DataSource = persona;

                    if (bgw_SaveRecords.IsBusy != true)
                    {
                        centrarPanelAwait();
                        lblTexto.Text = "Registrando data, espere por favor...";
                        panelAwait.Visible = true;
                        bgw_SaveRecords.RunWorkerAsync();
                    }
                }
            }
            else
                MessageBox.Show("No existen valores para ser insertados...", "Aviso del Sistema...", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            //ExportToTxt();
        }
        private void bgw_SaveRecords_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                Personal oPer = new Personal();
                string Rpta = "";

                mesito = ser_api.months.Keys.ToList();

                string sqlBuscarTop1 = "select top 1 * from colaboradores where periodo = '" + year + "-" + month + "-01' and Comentario = 'REGISTRO ASISTENCIA PERIODO " + mesito[mth - 1] + " DEL " + year + "' and Estado <> 'E'";
                consulta = N_Colaborador.BuscarTop1_Colaborador(sqlBuscarTop1);

                if (consulta.Rows.Count == 0)
                {
                    foreach (DataGridViewRow item in dgvDatos.Rows)
                    {
                        //int i = item.Index;
                        oPer.Periodo = Convert.ToDateTime(item.Cells["Periodo"].Value);
                        oPer.Colaborador = Convert.ToString(item.Cells["Colaborador"].Value);
                        oPer.CodigoColaborador = Convert.ToString(item.Cells["CodigoColaborador"].Value);
                        oPer.Sexo = Convert.ToString(item.Cells["Sexo"].Value);
                        oPer.CodigoRegional = Convert.ToString(item.Cells["CodigoRegional"].Value);
                        oPer.Comentario = "REGISTRO ASISTENCIA PERIODO " + mesito[mth - 1] + " DEL " + year;
                        oPer.Estado = "P";
                        oPer.Mensaje = "inserted by xavi";
                        oPer.HorasFeriado = Convert.ToDouble(item.Cells["HorasFeriado"].Value);
                        oPer.HorasRecargoNocturno = Convert.ToDouble(item.Cells["HorasRecargoNocturno"].Value);
                        oPer.Faltas = Convert.ToDouble(item.Cells["Faltas"].Value);
                        oPer.Multas = Convert.ToDouble(item.Cells["Multas"].Value);
                        oPer.HorasExtrasMujeres = Convert.ToDouble(item.Cells["HorasExtrasMujeres"].Value);
                        oPer.HorasExtras = Convert.ToDouble(item.Cells["HorasExtras"].Value);
                        oPer.MinutosAtraso = Convert.ToDouble(item.Cells["MinutosAtraso"].Value);
                        oPer.MinutosAbandono = Convert.ToDouble(item.Cells["MinutosAbandono"].Value);
                        oPer.MinutosAtrasoAbandonoEquivalenciaFaltas = Convert.ToDouble(item.Cells["MinutosAtrasoAbandonoEquivalenciaFaltas"].Value);
                        oPer.AplicaDescuentoAtrasos = Convert.ToString(item.Cells["AplicaDescuentoAtrasos"].Value);
                        oPer.TiempoProgramado = Convert.ToDouble(item.Cells["TiempoProgramado"].Value);
                        oPer.TiempoTrabajadoEfectivo = Convert.ToDouble(item.Cells["TiempoTrabajadoEfectivo"].Value);
                        oPer.TiempoDiasTrabajado = 0;
                        Rpta = N_Colaborador.Guardar_Colaborador(oPer);
                        Rpta = "OK";
                        if (Rpta != "OK")
                        {
                            MessageBox.Show("Error: " + Rpta + "\n" +
                                "Colaborador: " + oPer.Colaborador + "\n" +
                                "Codigo Colaborador: " + oPer.CodigoColaborador + "\n" +
                                "Sexo: " + oPer.Sexo + "\n" +
                                "Codigo Regional: " + oPer.CodigoRegional + "\n" +
                                "Periodo: " + oPer.Periodo + "\n" +
                                "Horas Feriado: " + oPer.HorasFeriado + "\n" +
                                "Horas Recargo Nocturno: " + oPer.HorasRecargoNocturno + "\n" +
                                "Faltas: " + oPer.Faltas + "\n" +
                                "Multas: " + oPer.Multas + "\n" +
                                "Horas Extras Mujer: " + oPer.HorasExtrasMujeres + "\n" +
                                "Horas Extras: " + oPer.HorasExtras + "\n" +
                                "Minutos Atrasos: " + oPer.MinutosAtraso + "\n" +
                                "Minutos Abandono: " + oPer.MinutosAbandono + "\n" +
                                "Minutos Atrasos Abandono Equi. Faltas: " + oPer.MinutosAtrasoAbandonoEquivalenciaFaltas + "\n" +
                                "Aplica Decuento Atrasos: " + oPer.AplicaDescuentoAtrasos + "\n" +
                                "Tiempo Programado: " + oPer.TiempoProgramado + "\n" +
                                "Tiempo Trabajado Efectivo: " + oPer.TiempoTrabajadoEfectivo, "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        }
                    }
                    if (Rpta == "OK")
                    {
                        MessageBox.Show("Los datos han sido guardados correctamente.", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ExportToTxt();
                    }
                }
                else
                {
                    mesito = ser_api.months.Keys.ToList();
                    MessageBox.Show("Existen datos del periodo <<" + mesito[mth - 1] + " DEL " + year + ">> en la base de datos...", "DATOS DUPLICADOS...!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bgw_SaveRecords_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
        }

        private void bgw_SaveRecords_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            panelAwait.Visible = false;
        }

        private void ExportToTxt()
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string filePath = path + "\\" + month + "-" + year + "_asistencia.txt";
            Personal oPer = new Personal();
            dgvDatos.DataSource = persona; //Despues de resetear el gridview, volvemos a cargar con el objeto persona para que tenga data y entre al bucle.
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    sw.WriteLine("Code\tName\tU_cod\tU_gestion\tU_h_extras\tU_h_fer\tU_h_noc\tU_faltas\tU_multas\tU_tdt\tU_h_ext_m\tU_ret");
                    sw.WriteLine("Code\tName\tU_cod\tU_gestion\tU_h_extras\tU_h_fer\tU_h_noc\tU_faltas\tU_multas\tU_tdt\tU_h_ext_m\tU_ret");
                    foreach (DataGridViewRow row in dgvDatos.Rows)
                    {
                        oPer.CodigoColaborador = Convert.ToString(row.Cells["CodigoColaborador"].Value);
                        oPer.HorasExtras = Convert.ToDouble(row.Cells["HorasExtras"].Value);
                        oPer.HorasFeriado = Convert.ToDouble(row.Cells["HorasFeriado"].Value);
                        oPer.HorasRecargoNocturno = Convert.ToDouble(row.Cells["HorasRecargoNocturno"].Value);
                        oPer.Faltas = Convert.ToDouble(row.Cells["Faltas"].Value);
                        oPer.Multas = Convert.ToDouble(row.Cells["Multas"].Value);
                        oPer.MinutosAtrasoAbandonoEquivalenciaFaltas = Convert.ToDouble(row.Cells["MinutosAtrasoAbandonoEquivalenciaFaltas"].Value);
                        oPer.TiempoDiasTrabajado = 0;
                        oPer.HorasExtrasMujeres = Convert.ToDouble(row.Cells["HorasExtrasMujeres"].Value);

                        for (int i = 0; i < row.Cells.Count; i++)
                        {
                            switch (i)
                            {
                                case 0:
                                    sw.Write(year + month + oPer.CodigoColaborador);
                                    break;
                                case 1:
                                    sw.Write(year + month + oPer.CodigoColaborador);
                                    break;
                                case 2:
                                    sw.Write(oPer.CodigoColaborador);
                                    break;
                                case 3:
                                    sw.Write(year + month);
                                    break;
                                case 4:
                                    sw.Write(oPer.HorasExtras);
                                    break;
                                case 5:
                                    sw.Write(oPer.HorasFeriado);
                                    break;
                                case 6:
                                    sw.Write(oPer.HorasRecargoNocturno);
                                    break;
                                case 7:
                                    sw.Write(oPer.Faltas);
                                    break;
                                case 8:
                                    sw.Write(oPer.Multas);
                                    break;
                                case 9:
                                    sw.Write(oPer.TiempoDiasTrabajado);
                                    break;
                                case 10:
                                    sw.Write(oPer.HorasExtrasMujeres);
                                    break;
                                case 11:
                                    sw.Write(oPer.MinutosAtrasoAbandonoEquivalenciaFaltas);
                                    break;
                            }
                            //sw.Write(row.Cells[i].Value);
                            if (i < row.Cells.Count - 1)
                            {
                                sw.Write("\t"); // Usa una pestaña como separador entre columnas
                            }
                        }
                        sw.WriteLine(); // Nueva línea después de cada fila
                    }

                }
                //funciona
                MessageBox.Show("Datos exportados exitosamente en C:\\SALAR\\" + month + "-" + year + "_asistencia.txt", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                persona.Clear();
                dgvDatos.Invoke((MethodInvoker)delegate { dgvDatos.DataSource = null; });
                Txt_buscar.Invoke((MethodInvoker)delegate { Txt_buscar.Text = ""; PlaceHold.Leave("Busque por código colaborador...", Txt_buscar); });
                comboGestion.Invoke((MethodInvoker)delegate { comboGestion.Text = string.Empty; });
                comboMes.Invoke((MethodInvoker)delegate { comboMes.Text = string.Empty; });
                panelAwait.Invoke((MethodInvoker)delegate { panelAwait.Visible = false; });
                iconPictureSearchClose.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void iconImportDataFromSALAR_Click(object sender, EventArgs e)
        {
            bool status = true;
            if ((comboMes.SelectedItem == null) || (comboGestion.SelectedItem == null))
            {
                status = false;
                MessageBox.Show("Los campos <<Gestión y Mes>> no debe estar vacios...", "Aviso del Sistema...", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (status)
            {
                mth = comboMes.SelectedIndex + 1;
                if (mth <= 9)
                    month = "0" + mth; //si month es < 9, aumentamos "0" para que sea 08 y no 8
                else
                    month = "" + mth; //si month es > 9, suponemos que el mes entrante es 10
                year = comboGestion.SelectedItem.ToString();
                //DownloadApiSALAR(year, month);
                dgvDatos.DataSource = null; // reseteamos el gridview para que no muestre los datos anteriores, si los hubiera.

                if (bgw_Api.IsBusy != true)
                {
                    centrarPanelAwait();
                    lblTexto.Text = "Descargando data, espere por favor...";
                    panelAwait.Visible = true;
                    bgw_Api.RunWorkerAsync();
                }
            }
        }

        private async void bgw_Api_DoWork(object sender, DoWorkEventArgs e)
        {
            //DownloadApiSALAR(year, month);
            persona = await ser_api.Lista(year, month);
            //MessageBox.Show("Test: " + persona.ToString());
            if (ser_api._mensaje == "[]")
            {
                if (persona.Count > 0)
                {
                    dgvDatos.Invoke((MethodInvoker)delegate
                    {
                        panelAwait.Visible = false;
                        dgvDatos.DataSource = persona;
                        Formato_GridView();
                        iconExportExcel.Enabled = true;
                        iconExportTxt.Enabled = true;
                    });
                }
                else
                {
                    panelAwait.Visible = false;
                    MessageBox.Show("Alerta: " + ser_api._mensaje, "Aviso del Sistema...", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                panelAwait.Invoke((MethodInvoker)delegate
                {
                    iconExportExcel.Enabled = false;
                    iconExportTxt.Enabled = false;
                    panelAwait.Visible = false;
                });
                mesito = ser_api.months.Keys.ToList();
                MessageBox.Show(ser_api._mensaje + mesito[mth - 1] + " DEL " + year, "Aviso del Sistema...", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void bgw_Api_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
        }
        private void bgw_Api_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            //panelAwait.Visible = true;
        }

        private void iconExclucionHorasExtrasMujer_Click(object sender, EventArgs e)
        {
            frm_ExcluirHorasExtras horasMujer = new frm_ExcluirHorasExtras();
            horasMujer.Show();
        }
        private void iconNoMarcan_Click(object sender, EventArgs e)
        {
            frm_NoMarcan noMarcan = new frm_NoMarcan();
            noMarcan.Show();
        }

        public void ExportToExcel(DataGridView tabla)
        {
            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();
            excel.Application.Workbooks.Add(true);
            int IndiceColumna = 0;
            foreach (DataGridViewColumn col in tabla.Columns)
            {
                if (col.Visible == true)
                {
                    IndiceColumna++;
                    excel.Cells[1, IndiceColumna] = col.Name;
                }
            }

            int IndeceFila = 0;
            foreach (DataGridViewRow row in tabla.Rows)
            {
                IndeceFila++;
                IndiceColumna = 0;
                foreach (DataGridViewColumn col in tabla.Columns)
                {
                    if (col.Visible == true)
                    {
                        IndiceColumna++;
                        excel.Cells[IndeceFila + 1, IndiceColumna] = row.Cells[col.Name].Value;
                    }
                }
            }
            excel.Visible = true;
        }
        private void centrarPanelAwait()
        {
            int x = (dgvDatos.Width - panelAwait.Width) / 2 - 23;
            int y = (dgvDatos.Height - panelAwait.Height) / 2 - 10;
            panelAwait.BringToFront();
            panelAwait.Location = new Point(x, y);
        }

        private void iconExportExcel_Click(object sender, EventArgs e)
        {
            if (bgw_ExportExcel.IsBusy != true)
            {
                centrarPanelAwait();
                panelAwait.Visible = true;
                bgw_ExportExcel.RunWorkerAsync();
            }
        }

        private void bgw_ExportExcel_DoWork(object sender, DoWorkEventArgs e)
        {
            ExportToExcel(dgvDatos);
        }

        private void bgw_ExportExcel_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
        }

        private void bgw_ExportExcel_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            panelAwait.Visible = false;
        }
        private void BusquedaEnGridView(string filtro)
        {
            try
            {
                filtro = Txt_buscar.Text;
                persona_filtro = persona;
                var datosFiltrados = persona_filtro.Where(item => item.CodigoColaborador.Contains(filtro)).ToList();
                dgvDatos.DataSource = datosFiltrados;
                dgvDatos.DataBindings.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Alerta: No hay datos para mostrar --> " + ex.Message, "Aviso del Sistema...", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Txt_buscar_KeyUp(object sender, KeyEventArgs e)
        {
            iconPictureSearchClose.Visible = true;
            if (e.KeyCode == Keys.Enter)
            {
                BusquedaEnGridView(Txt_buscar.Text.Trim());
            }
        }

        private void Txt_buscar_Leave(object sender, EventArgs e)
        {
            PlaceHold.Leave("Busque por código colaborador...", Txt_buscar);
        }
        private void Txt_buscar_Enter(object sender, EventArgs e)
        {
            PlaceHold.Enter("Busque por código colaborador...", Txt_buscar);
        }
        private void iconPictureSearchClose_Click(object sender, EventArgs e)
        {
            iconPictureSearchClose.Visible = false;
            Txt_buscar.Text = "Busque por código colaborador...";
            PlaceHold.Enter("Busque por código colaborador...", Txt_buscar);
        }

        private void iconExportTxt_Click(object sender, EventArgs e)
        {
            ExportToTxt();
        }

        private void frm_API_SALAR_Load(object sender, EventArgs e)
        {
            string version = " ver. " + Application.ProductVersion;
            this.Text += version;

            if (dgvDatos.Columns.Count == 0)
            {
                iconExportExcel.Enabled = false;
                iconExportTxt.Enabled = false;
            }

            iconExportTxt.ForeColor = Color.White;
        }

        private void iconSearch_Click(object sender, EventArgs e)
        {

        }

        private void ipbSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}


//using System;
//using System.Windows.Forms;
//using System.Collections.Generic;

//namespace ComboBoxDictionaryExample
//{
//    public partial class Form1 : Form
//    {
//        // Crea un diccionario con ejemplos de claves y valores
//        Dictionary<string, string> dictionary = new Dictionary<string, string>()
//        {
//            { "clave1", "Valor 1" },
//            { "clave2", "Valor 2" },
//            { "clave3", "Valor 3" }
//        };

//        public Form1()
//        {
//            InitializeComponent();

//            // Carga las claves del diccionario en el ComboBox
//            foreach (string key in dictionary.Keys)
//            {
//                comboBox1.Items.Add(key);
//            }

//            // Asigna un evento para manejar la selección del ComboBox
//            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
//        }

//        // Evento que se activa cuando se selecciona un elemento en el ComboBox
//        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            string selectedKey = comboBox1.SelectedItem.ToString();
//            string selectedValue = dictionary[selectedKey];
//            MessageBox.Show($"Clave: {selectedKey}, Valor: {selectedValue}");
//        }
//    }
//}


// ********** BOTON CARGAR EXCEL A GRIDVIEW 

//private void btnBuscar_Click(object sender, EventArgs e)
//{
//    //configuracion de ventana para seleccionar un archivo
//    OpenFileDialog oOpenFileDialog = new OpenFileDialog();
//    oOpenFileDialog.Filter = "Excel Worbook|*.xlsx";

//    if (oOpenFileDialog.ShowDialog() == DialogResult.OK)
//    {
//        cboHojas.Items.Clear();
//        dgvDatos.DataSource = null;

//        txtRuta.Text = oOpenFileDialog.FileName;

//        //FileStream nos permite leer, escribir, abrir y cerrar archivos en un sistema de archivos, como matrices de bytes
//        FileStream fsSource = new FileStream(oOpenFileDialog.FileName, FileMode.Open, FileAccess.Read);


//        //ExcelReaderFactory.CreateBinaryReader = formato XLS
//        //ExcelReaderFactory.CreateOpenXmlReader = formato XLSX
//        //ExcelReaderFactory.CreateReader = XLS o XLSX
//        IExcelDataReader reader = ExcelReaderFactory.CreateReader(fsSource);

//        //convierte todas las hojas a un DataSet
//        dtsTablas = reader.AsDataSet(new ExcelDataSetConfiguration()
//        {
//            ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
//            {
//                UseHeaderRow = true
//            }
//        });

//        //obtenemos las tablas y añadimos sus nombres en el desplegable de hojas
//        foreach (DataTable tabla in dtsTablas.Tables)
//        {
//            cboHojas.Items.Add(tabla.TableName);
//        }
//        cboHojas.SelectedIndex = 0;

//        reader.Close();

//    }
//}

// **** BOTON MOSTRAR HOJAS DE CALCULO EN EXCEL

//private void btnMostrar_Click(object sender, EventArgs e)
//{
//    dgvDatos.DataSource = dtsTablas.Tables[cboHojas.SelectedIndex];
//}

// **** BOTON REGISTRAR DATA BULKCOPY

//private void btnRegistrarData_Click(object sender, EventArgs e)
//{
//    DataTable data = (DataTable)(dgvDatos.DataSource);

//    bool resultado = new LoadData().LoadDataTable(data);

//    if (resultado)
//    {
//        MessageBox.Show("Se registro la data");
//    }
//    else
//    {
//        MessageBox.Show("Hubo un problema al registrar");
//    }
//}

//private void LoadExcel()
//{
//    //Lee el archivo de cobranzas
//    string path = "";
//    try
//    {
//        OpenFileDialog browser = new OpenFileDialog();
//        browser.InitialDirectory = @"C:\SALAR\";
//        browser.Title = "Seleccione el archivo con fecha correspondiente (resultddmmyyyy)";
//        if (browser.ShowDialog() == DialogResult.OK)
//        {
//            path = browser.FileName;
//            string validadorNombre = path.Substring(path.Length - 20, 7) + path.Substring(path.Length - 13);

//            if ((path != "") & (validadorNombre == "result.xlsx"))
//            {
//                worker.RunWorkerAsync(path + "|" + "result");
//                await.ShowDialog();
//            }
//            else
//                throw new Exception("Seleccione una ruta de archivo correcta");
//        }
//        browser.Dispose();

//        //Obtenemos la fecha para buscar el archivo correpondiente
//        //string fecha = DateTime.Now.ToString("MM-dd-yyyy");
//        //string dia = fecha.Substring(3, 2); int dia2 = Int32.Parse(dia); dia2 -= 1;
//        //string dia3 = dia2.ToString().PadLeft(2, '0');
//        //string mes = fecha.Substring(0, 2);
//        //string ano = fecha.Substring(6, 4);             
//        //string FechaCreacion = ano + "-" + mes + "-"+dia3;
//        //string path = @"\\OPERAV5\d$\MICROS\opera\export\OPERA\tajibh\ct"+dia3+mes+ano+".txt";
//    }
//    catch (Exception ex)
//    {
//        MessageBox.Show(ex.Message, "Cobranzas", MessageBoxButtons.OK, MessageBoxIcon.Error);
//    }
//}

//private async Task<List<Personal>> Lista()
//{
//    ser_api = new Servicio_API();
//    if (ser_api.Autenticar())
//    {
//        using (HttpClientHandler clientHandler = new HttpClientHandler())
//        {
//            clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
//            using (HttpClient cliente = new HttpClient(clientHandler))
//            {
//                cliente.BaseAddress = new Uri(ser_api._baseurl);
//                cliente.DefaultRequestHeaders.Accept.Clear();
//                cliente.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
//                cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue($"Bearer", ser_api._token);

//                if (Convert.ToInt32(month) <= 9)
//                    month = "0" + mth;

//                ConsultaParametros Cre1 = new ConsultaParametros()
//                {
//                    nombre = "Periodo",
//                    valor = year + month + "01",
//                    //valor = año + mes + "01",
//                    tipo = 0
//                };
//                ConsultaParametros Cre2 = new ConsultaParametros()
//                {
//                    nombre = "IdEmpresa",
//                    valor = "123",
//                    tipo = 11
//                };

//                _Detalle = new List<ConsultaParametros> { Cre1, Cre2 };
//                Parametros _Jsons = new Parametros()
//                {
//                    CodigoConsulta = "RESULTADOS_ASISTENCIA",
//                    modo = "JSON",
//                    parametros = _Detalle
//                };

//                string Cadena_Json = JsonConvert.SerializeObject(_Jsons, Formatting.Indented);
//                var HttpContent = new StringContent(Cadena_Json, Encoding.UTF8, "application/json");
//                string Formato_ = "https://lostajibos.salar11.net/api/ConsultasParametrizadas/EjecutarConsultaParametrizada";
//                try
//                {

//                    var message = await cliente.PostAsync(Formato_, HttpContent);
//                    string result = await message.Content.ReadAsStringAsync();

//                    if (message.StatusCode != System.Net.HttpStatusCode.OK)
//                    {
//                        if (message.StatusCode != System.Net.HttpStatusCode.NotFound & message.StatusCode != System.Net.HttpStatusCode.RequestTimeout & message.StatusCode != System.Net.HttpStatusCode.ServiceUnavailable)
//                            MessageBox.Show("Error devuelto al solicitar token JSON: " + ser_api._mensaje + result, "Aviso del Sistema...", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                        else
//                            MessageBox.Show("URL incorrecta: " + ser_api._mensaje + result, "Aviso del Sistema...", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }
//                    else
//                    {
//                        var ObjApi = JObject.Parse(result);
//                        string apiStr = ObjApi["Resultado"].ToString();

//                        var resObj = JsonConvert.DeserializeObject<Resultado>(apiStr);
//                        pers = resObj.Resultado0;
//                        if (pers.Count > 0)
//                        {
//                            foreach (var obj in pers)
//                            {
//                                //si el colaborador el Mujer se le paga horas extras
//                                if (obj.Sexo.Equals("F"))
//                                {
//                                    if (obj.HorasExtrasMujeres == 0)
//                                    {
//                                        //si el colaborado es true, no tiene horas extras mujer
//                                        if (ser_api.Excluidos(obj.CodigoColaborador))
//                                            obj.HorasExtrasMujeres = 0; // tiene que ser 0, para el ejemplo 62
//                                        else
//                                            obj.HorasExtrasMujeres = 26;
//                                    }
//                                }

//                                //Los Jefes no aplica descuento
//                                if (obj.AplicaDescuentoAtrasos.Equals("N"))
//                                    obj.Faltas = 0; //tiene que ser 0, para el ejemplo 20

//                                //si el cobarorador es true, no descuenta falta porque no tienen marcaciones
//                                if (ser_api.Incluidos(obj.CodigoColaborador))
//                                    obj.Faltas = 0; // tiene que ser 0, para el ejemplo 10

//                                horasRecargoNocturn = Convert.ToInt32(obj.HorasRecargoNocturno);
//                                obj.HorasRecargoNocturno = horasRecargoNocturn;

//                                minutosAtrasosAbandono = Convert.ToInt32(obj.MinutosAtrasoAbandono);
//                                obj.MinutosAtrasoAbandono = minutosAtrasosAbandono;

//                                tiempoProgramado = Convert.ToInt32(obj.TiempoProgramado);
//                                obj.TiempoProgramado = tiempoProgramado;

//                                tiempoTrabajadoEfectivo = Convert.ToInt32(obj.TiempoTrabajadoEfectivo);
//                                obj.TiempoTrabajadoEfectivo = tiempoTrabajadoEfectivo;

//                                horasFeriado = Convert.ToInt32(obj.HorasFeriado);
//                                obj.HorasFeriado = horasFeriado;

//                            }
//                        }
//                        else
//                            MessageBox.Show("Sin datos para mostrar en la Gestion: " + comboMes.Text + " " + comboGestion.Text, "Aviso del Sistema...", MessageBoxButtons.OK, MessageBoxIcon.Warning);

//                        dgvDatos.DataSource = pers;
//                        Formato_GridView();
//                    }
//                }
//                catch (Exception e)
//                {
//                    MessageBox.Show("Error: " + e.Message, "Aviso del Sistema...", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//            }
//        }
//    }
//    else
//        MessageBox.Show("Error: " + ser_api._mensaje.ToString(), "Aviso del Sistema...", MessageBoxButtons.OK, MessageBoxIcon.Information);

//    return pers;
//}