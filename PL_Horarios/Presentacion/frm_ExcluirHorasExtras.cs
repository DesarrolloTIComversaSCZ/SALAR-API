using Entidades;
using Negocios;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class frm_ExcluirHorasExtras : Form
    {
        public frm_ExcluirHorasExtras()
        {
            InitializeComponent();
        }

        private int Codigo_ma = 0;
        private int Estadoguarda = 0; //Sin ninguna acción
        private int statusFilter = 0;

        public int Codigo_ma_listadoMarcas { get; set; }
        public string Txt_descripcion_ma_listadoMarcas { get; set; }

        private void Formato_ma()
        {
            Dgv_principal.Columns[0].Width = 150;
            Dgv_principal.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Dgv_principal.Columns[0].HeaderText = "CODIGO";
            Dgv_principal.Columns[1].Width = 150;
            Dgv_principal.Columns[1].HeaderText = "FECHA EXCLU.";
            Dgv_principal.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Dgv_principal.Columns[2].HeaderText = "COD. COLABORADOR";
            Dgv_principal.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Dgv_principal.Columns[3].HeaderText = "NOMB. COLABORADOR";
        }

        private void Listado_HoraExtraMujer(string cTexto)
        {
            try
            {
                Dgv_principal.DataSource = N_HorasExtrasMujer.Listado_HorasExtrasMujer(cTexto);
                this.Formato_ma();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.StackTrace);
            }
        }

        private void Estado_Botonesprincipales(bool lEstado)
        {
            this.tsNuevo.Enabled = lEstado;
            this.tsActualizar.Enabled = lEstado;
            this.tsEliminar.Enabled = lEstado;
        }

        private void Estado_Botonesprocesos(bool lEstado)
        {
            this.Btn_cancelar.Visible = lEstado;
            this.Btn_guardar.Visible = lEstado;
            this.Btn_retornar.Visible = !lEstado;
        }

        private void Selecciona_item()
        {
            if (string.IsNullOrEmpty(Convert.ToString(Dgv_principal.CurrentRow.Cells["Id"].Value)))
            {
                MessageBox.Show("No se tiene información para Visualizar", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                this.Codigo_ma = Convert.ToInt32(Dgv_principal.CurrentRow.Cells["Id"].Value);
                txt_nombre.Text = Convert.ToString(Dgv_principal.CurrentRow.Cells["nombreColaborador"].Value);
                txt_codigo.Text = Convert.ToString(Dgv_principal.CurrentRow.Cells["codigoColaborador"].Value);
            }
        }

        private void ExcluirHorasExtrasMujer_Load(object sender, EventArgs e)
        {
            Listado_HoraExtraMujer("%");
        }

        private void ipbSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsNuevo_Click(object sender, EventArgs e)
        {
            Estadoguarda = 1; //Nuevo Registro
            this.Estado_Botonesprincipales(false);
            this.Estado_Botonesprocesos(true);
            txt_nombre.Text = "";
            txt_nombre.ReadOnly = false;
            txt_codigo.Text = "";
            txt_codigo.ReadOnly = false;
            Tbc_principal.SelectedIndex = 1;
            txt_nombre.Focus();
        }

        private void tsActualizar_Click(object sender, EventArgs e)
        {
            Estadoguarda = 2; //Actualizar registro
            this.Estado_Botonesprincipales(false);
            this.Estado_Botonesprocesos(true);
            this.Selecciona_item();
            Tbc_principal.SelectedIndex = 1;
            txt_nombre.ReadOnly = false;
            txt_codigo.ReadOnly = false;
            txt_nombre.Focus();
        }

        private void tsEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Convert.ToString(Dgv_principal.CurrentRow.Cells["Id"].Value)))
            {
                MessageBox.Show("No se tiene información para Visualizar", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult Opcion;
                Opcion = MessageBox.Show("¿Estás seguro de eliminar el registro seleccionado?", "Aviso del Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (Opcion == DialogResult.Yes)
                {
                    string Rpta = "";
                    this.Codigo_ma = Convert.ToInt32(Dgv_principal.CurrentRow.Cells["Id"].Value);
                    Rpta = N_HorasExtrasMujer.Eliminar(this.Codigo_ma);
                    if (Rpta.Equals("OK"))
                    {
                        this.Listado_HoraExtraMujer("%");
                        this.Codigo_ma = 0;
                        MessageBox.Show("Registro Eliminado", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
        }

        private void Btn_cancelar_Click(object sender, EventArgs e)
        {

        }

        private void Btn_guardar_Click(object sender, EventArgs e)
        {

        }

        private void Btn_retornar_Click(object sender, EventArgs e)
        {

        }

        private void Btn_cancelar_Click_1(object sender, EventArgs e)
        {
            Estadoguarda = 0; //sin ninguna accion
            this.Estado_Botonesprincipales(true);
            this.Estado_Botonesprocesos(false);
            txt_nombre.Text = "";
            txt_nombre.ReadOnly = false;
            txt_codigo.Text = "";
            txt_codigo.ReadOnly = false;
            Tbc_principal.SelectedIndex = 0;
            txt_nombre.Focus();
        }

        private void Btn_guardar_Click_1(object sender, EventArgs e)
        {
            if (txt_nombre.Text == String.Empty)
            {
                MessageBox.Show("Falta ingresa datos requeridos (*)", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else //Se procedería a registrar la información
            {
                E_ExcluirHorasExtras oAr = new E_ExcluirHorasExtras();
                string Rpta = "";
                oAr.Codigo = this.Codigo_ma;
                oAr.Colaborador = txt_nombre.Text.Trim();
                oAr.CodigoColaborador = txt_codigo.Text.Trim();
                oAr.Fecha = Convert.ToDateTime(dtFecha.Text);
                oAr.Fecha = Convert.ToDateTime(dtFecha.Value);
                Rpta = N_HorasExtrasMujer.Guardar(Estadoguarda, oAr);
                if (Rpta == "OK")
                {
                    this.Listado_HoraExtraMujer("%");
                    MessageBox.Show("Los datos han sido guardados correctamente", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Estadoguarda = 0; //Sin nunguna acción
                    this.Estado_Botonesprincipales(true);
                    this.Estado_Botonesprocesos(false);
                    txt_nombre.Text = "";
                    txt_nombre.ReadOnly = false;
                    txt_codigo.Text = "";
                    txt_codigo.ReadOnly = false;
                    Tbc_principal.SelectedIndex = 0;
                    this.Codigo_ma = 0;

                }
                else
                {
                    MessageBox.Show(Rpta, "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Btn_retornar_Click_1(object sender, EventArgs e)
        {
            Estadoguarda = 0; //sin ninguna accion
            this.Estado_Botonesprocesos(false);
            Tbc_principal.SelectedIndex = 0;
            Codigo_ma = 0;
        }

        private void Dgv_principal_DoubleClick(object sender, EventArgs e)
        {
            if (Dgv_principal.SelectedRows.Count > 0)
            {
                DataGridViewRow row = Dgv_principal.SelectedRows[0];
                Codigo_ma = (int)row.Cells["Id"].Value;
                txt_nombre.Text = row.Cells["nombreColaborador"].Value.ToString();
                txt_codigo.Text = row.Cells["codigoColaborador"].Value.ToString();
                Tbc_principal.SelectedIndex = 1;
                this.Estado_Botonesprocesos(false);
            }
        }


        Point point;
        private void pnl_titulo_form_MouseDown(object sender, MouseEventArgs e)
        {
            point = e.Location;
            base.OnMouseDown(e);
        }

        private void pnl_titulo_form_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - point.X;
                this.Top += e.Y - point.Y;
            }
        }

        private void Btn_buscar_Click(object sender, EventArgs e)
        {
            this.Listado_HoraExtraMujer(Txt_buscar.Text.Trim());
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
