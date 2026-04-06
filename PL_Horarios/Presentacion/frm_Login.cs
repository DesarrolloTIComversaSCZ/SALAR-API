
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class frm_Login : Form
    {
        public frm_Login()
        {
            InitializeComponent();
            iconEyeClose.Visible = true;
            iconEyeOpen.Visible = false;
            Txt_password_us.UseSystemPasswordChar = true;
        }

        public int idRol { set; get; }

        private void Login_us(string cLogin, string cPassword)
        {
            try
            {
                //DataTable data_login = new DataTable();
                //data_login = N_Usuarios.Login_us(cLogin, cPassword);
                //if (data_login.Rows.Count > 0)
                //{
                //    string aNombres = "Bienvenido, ";
                //    string aArea = "Área: ";
                //    string cNombres = "";
                //    string cArea = "";
                //    string bRol = "";

                //    cNombres = Convert.ToString(data_login.Rows[0][3]);
                //    cArea = Convert.ToString(data_login.Rows[0][4]);
                //    bRol = Convert.ToString(data_login.Rows[0][5]);

                //    Main oMain = new Main();
                //    oMain.Lbl_nombres_us.Text = aNombres + cNombres;
                //    oMain.Lbl_cargo.Text = aArea + cArea;

                //    if (bRol == "Administrador") //Administrador
                //    {
                //        AutenticacionDeUsuarios.Instance.idRolConseguir(1);
                //        oMain.iconProcesos.Visible = true;
                //        oMain.iconReportes.Visible = true;
                //        oMain.iconInventario.Visible = false;
                //        oMain.panelProcesos.Height -= oMain.iconInventario.Height;
                //        oMain.iconDatosMaestros.Visible = true;
                //        oMain.iconSistemas.Visible = true;
                //    }
                //    else if (bRol == "Supervisor")// Usuario supervisor
                //    {
                //        AutenticacionDeUsuarios.Instance.idRolConseguir(2);
                //        oMain.iconProcesos.Visible = true;
                //        oMain.iconInventario.Visible = false;
                //        oMain.panelProcesos.Height -= oMain.iconInventario.Height;
                //        oMain.iconReportes.Visible = false;
                //        oMain.iconDatosMaestros.Visible = true;
                //        oMain.iconSistemas.Visible = true;

                //    }
                //    else if (bRol == "Colaborador")// Usuario colaborador
                //    {
                //        AutenticacionDeUsuarios.Instance.idRolConseguir(3);
                //        oMain.iconProcesos.Visible = true;
                //        oMain.iconReportes.Visible = false;
                //        oMain.iconDatosMaestros.Visible = true;
                //        oMain.iconSistemas.Visible = false;
                //    }
                //    else //Invitado
                //    {
                //        AutenticacionDeUsuarios.Instance.idRolConseguir(4);
                //        oMain.iconProcesos.Visible = true;
                //        oMain.iconReportes.Visible = false;
                //        oMain.iconDatosMaestros.Visible = true;
                //        oMain.iconSistemas.Visible = false;
                //    }

                //    oMain.Show();
                //    oMain.FormClosed += Logout;
                //    this.Hide();
                //}
                //else
                //{
                //    MessageBox.Show("Acceso incorrecto", "Aviso del Sistema");
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.StackTrace);
            }
        }

        private void Logout(object sender, FormClosedEventArgs e)
        {
            Txt_login_us.Text = "";
            Txt_password_us.Text = "";
            this.Show();
            Txt_login_us.Focus();
        }
        private void Txt_login_us_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.Login_us(Txt_login_us.Text, Txt_password_us.Text);
            }
        }

        private void Txt_password_us_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.Login_us(Txt_login_us.Text, Txt_password_us.Text);
            }
        }
        private void lblIniarSesion_Click(object sender, EventArgs e)
        {
            //this.Login_us(Txt_login_us.Text, Txt_password_us.Text);
            Main oMain = new Main();
            oMain.Show();
            oMain.FormClosed += Logout;
            this.Hide();
        }

        private void ipbSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Tblp_body_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {
            if (e.Column == 0 && e.Row == 0)
            {
                // Calculate the right side of the cell
                int right = e.CellBounds.Right;

                // Create a rectangle for the right side
                Rectangle rightRect = new Rectangle(right - 1, e.CellBounds.Y, 1, e.CellBounds.Height);

                // Paint the right side of the cell with a blue color
                using (SolidBrush brush = new SolidBrush(Color.Coral))
                {
                    e.Graphics.FillRectangle(brush, rightRect);
                }
            }
        }

        Point point;
        private void Pnl_header_MouseDown(object sender, MouseEventArgs e)
        {
            point = e.Location;
            base.OnMouseDown(e);
        }
        private void Pnl_header_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - point.X;
                this.Top += e.Y - point.Y;
            }
        }

        private void pbLogin_Click(object sender, EventArgs e)
        {
            this.Login_us(Txt_login_us.Text, Txt_password_us.Text);
        }

        private void iconEyeClose_Click(object sender, EventArgs e)
        {
            iconEyeOpen.Visible = true;
            iconEyeClose.Visible = false;
            Txt_password_us.UseSystemPasswordChar = false;
        }

        private void iconEyeOpen_Click(object sender, EventArgs e)
        {
            iconEyeOpen.Visible = false;
            iconEyeClose.Visible = true;
            Txt_password_us.UseSystemPasswordChar = true;
        }




    }
}
