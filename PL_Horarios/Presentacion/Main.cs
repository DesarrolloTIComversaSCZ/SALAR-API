using FontAwesome.Sharp;
using Presentacion.ThemaColores;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
//using static DevExpress.Data.Mask.Internal.RegExMaskMath.DraftFiniteAutomaton<T>;

namespace Presentacion
{
    public partial class Main : Form
    {
        private IconButton currentBtn;
        private Panel leftBorderBtnPnl;
        private Form openChildForm;
        public DataTable data_Permisos = new DataTable();
        public string codigoUser;

        public void Permisos(DataTable permisos, string idUser)
        {
            data_Permisos = permisos;
            codigoUser = idUser;
        }
        public Main()
        {
            InitializeComponent();
            leftBorderBtnPnl = new Panel();

            //ActivateButton(iconDash, RGBColor.color);
            //OpenForm(new frmDash());
            //MessageBox.Show("asd " + modulos.ToList());
            //MostrarBotonoes();
        }
        private void ActivatePanel(object senderBtn, Panel senderPanel)
        {
            if (senderBtn != null)
            {
                IconButton newBtn = (IconButton)senderBtn;
                senderPanel.Controls.Add(leftBorderBtnPnl);
                leftBorderBtnPnl.Size = new Size(8, newBtn.Height);
                senderPanel.BackColor = ThemeColors.colorSextario;
                leftBorderBtnPnl.BackColor = ThemeColors.colorSalarTituloPrincipal2; //  colorQuinario
                leftBorderBtnPnl.Location = new Point(newBtn.Location.X, newBtn.Location.Y);
                leftBorderBtnPnl.Visible = true;
                leftBorderBtnPnl.BringToFront();
            }
        }
        private void ActivateButton(object senderBtn)
        {
            if (senderBtn != null)
            {
                //button
                DisableButton();
                currentBtn = (IconButton)senderBtn;
                leftBorderBtnPnl.Size = new Size(8, currentBtn.Height);
                currentBtn.BackColor = ThemeColors.colorSalarTituloPrincipal2;
                currentBtn.ForeColor = ThemeColors.colorTerciario;
                currentBtn.IconColor = ThemeColors.colorTerciario;
                if (panelPrincipalIzq.Width > 60)
                {
                    currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                    currentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                    currentBtn.ImageAlign = ContentAlignment.MiddleRight;
                }
                labelTitleMenu.Text = currentBtn.Text;
                // left border button                
                //leftBorderBtnPnl.BackColor = ThemeColors.colorSecundario;
                //leftBorderBtnPnl.Location = new Point(currentBtn.Location.X, currentBtn.Location.Y);
                //leftBorderBtnPnl.Visible = true;
                //leftBorderBtnPnl.BringToFront();
            }
        }
        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = ThemeColors.colorTerciario;
                currentBtn.ForeColor = ThemeColors.colorSalarTituloPrincipal2;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.IconColor = ThemeColors.colorSalarTituloPrincipal2;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }
        private void OpenForm(Form currentChildForm)
        {
            openChildForm = Application.OpenForms[currentChildForm.Name];

            if (openChildForm == null)
            {
                currentChildForm.TopLevel = false;
                currentChildForm.FormBorderStyle = FormBorderStyle.None;
                currentChildForm.Dock = DockStyle.Fill;
                panelBody.Controls.Add(currentChildForm);
                panelBody.Tag = currentChildForm;
                currentChildForm.BringToFront();
                currentChildForm.Show();
            }
            else
            {
                foreach (Form item in panelBody.Controls)
                {
                    if (item.Name == currentChildForm.Name)
                    {
                        item.BringToFront();
                        break;
                    }
                }
            }
            //labelTitleMenu.Text = currentChildForm.Text;
        }
        private void iconDash_Click(object sender, EventArgs e)
        {
            if ((panelProcesos.Visible == true) || (panelReportes.Visible = true) || (panelDatosMaestros.Visible = true) || (panelSistemas.Visible = true))
            {
                panelProcesos.Visible = false;
                panelReportes.Visible = false;
                panelDatosMaestros.Visible = false;
                panelSistemas.Visible = false;
            }
            else
            {
                panelProcesos.Visible = false;
                panelReportes.Visible = false;
                panelDatosMaestros.Visible = false;
                panelSistemas.Visible = false;
            }
            labelTitleMenu.Text = iconDash.Text;
            //OpenForm(new frmDash());
            ActivateButton(sender);
        }

        // PANEL PROCESOS
        private void iconProcesos_Click(object sender, EventArgs e)
        {
            if (this.panelProcesos.Visible == false)
            {
                panelProcesos.Visible = true;
                //panelProcesos.BackColor = ThemeColors.colorSecundario;
                ActivateButton(sender);
            }
            else
            {
                labelTitleMenu.Text = iconProcesos.Text;
                this.panelProcesos.Visible = false;
            }
            this.panelReportes.Visible = false;
            this.panelDatosMaestros.Visible = false;
            this.panelSistemas.Visible = false;
        }
        private void iconInventario_Click(object sender, EventArgs e)
        {
            //labelTitleMenu.Text = "";
            //labelTitleMenu.Text = iconProcesos.Text;
            //labelTitleMenu.Text += " > " + iconInventario.Text;
            ////OpenForm(new frmProductos());
            //ActivatePanel(sender, panelProcesos);
        }
        private void iconObjDevueltos_Click(object sender, EventArgs e)
        {
            //labelTitleMenu.Text = "";
            //labelTitleMenu.Text = iconProcesos.Text;
            //labelTitleMenu.Text += " > " + iconObjDevueltos.Text;
            //OpenForm(new frmObjetosDevuelto(data_Permisos));
            //ActivatePanel(sender, panelProcesos);
        }
        private void iconDescargarDatosSalar_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = iconProcesos.Text;
            labelTitleMenu.Text += " > " + iconDescargarDatosSalar.Text;
            OpenForm(new frm_API_SALAR());
            ActivatePanel(sender, panelProcesos);
        }
        private void iconReceipObjetos_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = iconProcesos.Text;
            labelTitleMenu.Text += " > " + iconReceipObjetos.Text;
            //OpenForm(new frmObjetoResguardo(data_Permisos, codigoUser));
            ActivatePanel(sender, panelProcesos);
        }

        //PANEL CONSOLIDADOS
        private void iconReportes_Click(object sender, EventArgs e)
        {
            if (this.panelReportes.Visible == false)
            {
                this.panelReportes.Visible = true;
                ActivateButton(sender);
            }
            else
            {
                labelTitleMenu.Text = iconReportes.Text;
                this.panelReportes.Visible = false;
            }
            this.panelProcesos.Visible = false;
            this.panelDatosMaestros.Visible = false;
            this.panelSistemas.Visible = false;
        }
        private void iconExclucionHorasExtraMujer_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = iconReportes.Text;
            labelTitleMenu.Text += " > " + iconExclucionHorasExtraMujer.Text;
            //nombre proceso sale vacio porque no se esta llamando al form, en la llamada al form esta la instancia al label
            OpenForm(new frm_ExcluirHorasExtras());
            ActivatePanel(sender, panelReportes);
        }
        private void iconPersonas_No_marcan_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = panelReportes.Text;
            labelTitleMenu.Text += " > " + iconPersonas_No_marcan.Text;
            OpenForm(new frm_NoMarcan());
            ActivatePanel(sender, panelReportes);
        }
        private void iconReporte3_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = panelReportes.Text;
            labelTitleMenu.Text += " > " + iconResguardadosEntregados.Text;
            //penForm(new frmObjetoResguardo_Entregados(data_Permisos, codigoUser));
            ActivatePanel(sender, panelReportes);

        }
        private void iconReporte4_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = panelReportes.Text;
            labelTitleMenu.Text += " > " + iconReporte4.Text;

            ActivatePanel(sender, panelReportes);
        }

        private void iconReporte5_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = panelReportes.Text;
            labelTitleMenu.Text += " > " + iconReporte5.Text;

            ActivatePanel(sender, panelReportes);
        }


        //PANEL DATOS MAESTROS
        private void iconDatosMaestros_Click(object sender, EventArgs e)
        {
            if (this.panelDatosMaestros.Visible == false)
            {
                this.panelDatosMaestros.Visible = true;
                ActivateButton(sender);
            }
            else
            {
                labelTitleMenu.Text = iconDatosMaestros.Text;
                this.panelDatosMaestros.Visible = false;
            }
            this.panelProcesos.Visible = false;
            this.panelReportes.Visible = false;
            this.panelSistemas.Visible = false;
        }
        private void iconPersonal_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = iconDatosMaestros.Text;
            labelTitleMenu.Text += " > " + iconPersonal.Text;
            //OpenForm(new frmPersonal(codigoUser, data_Permisos));
            ActivatePanel(sender, panelDatosMaestros);
        }
        private void iconDepositos_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = iconDatosMaestros.Text;
            labelTitleMenu.Text += " > " + iconDepositos.Text;
            //OpenForm(new frmDeposito (data_Permisos, codigoUser));
            ActivatePanel(sender, panelDatosMaestros);
        }
        private void iconHuespedes_Click(object sender, EventArgs e)
        {
            //labelTitleMenu.Text = "";
            //labelTitleMenu.Text = iconDatosMaestros.Text;
            //labelTitleMenu.Text += " > " + iconHuespedes.Text;
            //OpenForm(new frmHuesped("", data_Permisos));
            //ActivatePanel(sender, panelDatosMaestros);
        }
        private void iconObjetos_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = iconDatosMaestros.Text;
            labelTitleMenu.Text += " > " + iconObjetos.Text;
            //OpenForm(new frmObjeto(codigoUser, data_Permisos));
            ActivatePanel(sender, panelDatosMaestros);
        }
        private void iconHabitacion_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = iconDatosMaestros.Text;
            labelTitleMenu.Text += " > " + iconHabitacion.Text;
            //OpenForm(new frmHabitacion(codigoUser, data_Permisos));
            ActivatePanel(sender, panelDatosMaestros);
        }

        //PANEL USUARIOS
        private void iconSistemas_Click(object sender, EventArgs e)
        {
            if (this.panelSistemas.Visible == false)
            {
                this.panelSistemas.Visible = true;
                ActivateButton(sender);
            }
            else
            {
                labelTitleMenu.Text = iconSistemas.Text;
                this.panelSistemas.Visible = false;
            }
            this.panelProcesos.Visible = false;
            this.panelReportes.Visible = false;
            this.panelDatosMaestros.Visible = false;
        }
        private void iconUsuarios_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = iconSistemas.Text;
            labelTitleMenu.Text += " > " + iconUsuarios.Text;
            //ActivateButton(sender, RGBColor.color);
            //OpenForm(new frmUsuarios(data_Permisos,codigoUser));
            ActivatePanel(sender, panelSistemas);
        }
        private void iconUsuariosEliminados_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = panelSistemas.Text;
            labelTitleMenu.Text += " > " + iconUsuariosEliminados.Text;
            //OpenForm(new frmReporteUsuarioDeAlta(Lbl_nombres_us.Text.Trim()));
            ActivatePanel(sender, panelReportes);
        }
        private void iconBitacora_Click(object sender, EventArgs e)
        {
            labelTitleMenu.Text = "";
            labelTitleMenu.Text = iconSistemas.Text;
            labelTitleMenu.Text += " > " + iconBitacora.Text;
            //OpenForm(new FrmBitacoraLogs());
            ActivatePanel(sender, panelReportes);
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            Gbx_fechayhora.Text = DateTime.Now.ToLongDateString();
            Lbl_hora.Text = DateTime.Now.ToLongTimeString();
        }

        private void iconSalir_Click(object sender, EventArgs e)
        {
            this.Close();
            //AutenticacionDeUsuarios.Instance.Logout();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            //string DataBase = frmLogin.BaseDeDatos;
            //string version = " ver. " + Application.ProductVersion;
            //this.Text += version + " - " + DataBase;

            this.panelProcesos.Visible = false;
            this.panelReportes.Visible = false;
            this.panelDatosMaestros.Visible = false;
            this.panelSistemas.Visible = false;
            //int idRol = AutenticacionDeUsuarios.Instance.idRolActual;
            //if (idRol == 1)
            //{
            //    Gbx_sesion.Text = Gbx_sesion.Text + "Administrador ";
            //}
            //else if (idRol == 2)
            //{
            //    Gbx_sesion.Text = Gbx_sesion.Text + "Supervisor ";
            //}
            //else if (idRol == 3)
            //{
            //    Gbx_sesion.Text = Gbx_sesion.Text + "Colaborador ";
            //}
            //else
            //{
            //    Gbx_sesion.Text = Gbx_sesion.Text + "Invitado ";
            //}

        }

        private void OcultarButton_Click(object sender, EventArgs e)
        {
            TimerMain.Enabled = true;
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            //TimerMain.Enabled = true;
        }
        //----------------------------Variables Animaciones
        private bool isToggled = false;
        private int targetX;
        //========================================================

        private void TimerMain_Tick(object sender, EventArgs e)
        {
            if (isToggled)
            {
                OcultarButton.Visible = false;

                pictureBox1.Size = new Size(pictureBox1.Width + 4, pictureBox1.Height);
                panelPrincipalIzq.Size = new Size(panelPrincipalIzq.Width + 4, panelPrincipalIzq.Height);
                targetX = targetX + 1;
                if (targetX == 36) //antes 47 para cerrar toda la ventana
                {
                    TimerMain.Enabled = false;
                    isToggled = false;
                    targetX = 0;
                    OcultarButton.IconChar = IconChar.CircleChevronLeft;
                }
            }
            else
            {
                pictureBox1.Size = new Size(pictureBox1.Width - 4, pictureBox1.Height);
                panelPrincipalIzq.Size = new Size(panelPrincipalIzq.Width - 4, panelPrincipalIzq.Height);
                targetX = targetX + 1;
                if (targetX == 36) //antes 47 para cerrar toda la ventana
                {
                    TimerMain.Enabled = false;
                    isToggled = true;
                    targetX = 0;
                    OcultarButton.Visible = true;
                    OcultarButton.BringToFront();
                    OcultarButton.IconChar = IconChar.CircleChevronRight;
                }

                //isToggled = true;
            }
        }

        private void Main_SizeChanged(object sender, EventArgs e)
        {
            //MessageBox.Show("se cambio tamaño (*)", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
