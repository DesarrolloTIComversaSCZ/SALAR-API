namespace Presentacion.Update
{
    partial class frmUpdate
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnactualizar = new System.Windows.Forms.Button();
            this.rtbcambios = new System.Windows.Forms.RichTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbversion = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnl_titulo_form = new System.Windows.Forms.Panel();
            this.ipbSalir = new FontAwesome.Sharp.IconPictureBox();
            this.label16 = new System.Windows.Forms.Label();
            this.pnl_titulo_form.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ipbSalir)).BeginInit();
            this.SuspendLayout();
            // 
            // btnactualizar
            // 
            this.btnactualizar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnactualizar.Location = new System.Drawing.Point(381, 486);
            this.btnactualizar.Name = "btnactualizar";
            this.btnactualizar.Size = new System.Drawing.Size(231, 55);
            this.btnactualizar.TabIndex = 9;
            this.btnactualizar.Text = "ACTUALIZAR";
            this.btnactualizar.UseVisualStyleBackColor = true;
            this.btnactualizar.Click += new System.EventHandler(this.btnactualizar_Click);
            // 
            // rtbcambios
            // 
            this.rtbcambios.Location = new System.Drawing.Point(13, 186);
            this.rtbcambios.Name = "rtbcambios";
            this.rtbcambios.ReadOnly = true;
            this.rtbcambios.Size = new System.Drawing.Size(599, 294);
            this.rtbcambios.TabIndex = 8;
            this.rtbcambios.Text = "";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(12, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "Cambios:";
            // 
            // lbversion
            // 
            this.lbversion.AutoSize = true;
            this.lbversion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbversion.Location = new System.Drawing.Point(51, 110);
            this.lbversion.Name = "lbversion";
            this.lbversion.Size = new System.Drawing.Size(66, 20);
            this.lbversion.TabIndex = 6;
            this.lbversion.Text = "Versión";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.Location = new System.Drawing.Point(48, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(399, 39);
            this.label1.TabIndex = 5;
            this.label1.Text = "Nueva versión disponible";
            // 
            // pnl_titulo_form
            // 
            this.pnl_titulo_form.BackColor = System.Drawing.Color.Tomato;
            this.pnl_titulo_form.Controls.Add(this.ipbSalir);
            this.pnl_titulo_form.Controls.Add(this.label16);
            this.pnl_titulo_form.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_titulo_form.Location = new System.Drawing.Point(0, 0);
            this.pnl_titulo_form.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_titulo_form.Name = "pnl_titulo_form";
            this.pnl_titulo_form.Size = new System.Drawing.Size(642, 44);
            this.pnl_titulo_form.TabIndex = 39;
            // 
            // ipbSalir
            // 
            this.ipbSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ipbSalir.BackColor = System.Drawing.Color.Transparent;
            this.ipbSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ipbSalir.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.ipbSalir.IconColor = System.Drawing.Color.White;
            this.ipbSalir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ipbSalir.Location = new System.Drawing.Point(599, 5);
            this.ipbSalir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ipbSalir.Name = "ipbSalir";
            this.ipbSalir.Size = new System.Drawing.Size(32, 32);
            this.ipbSalir.TabIndex = 39;
            this.ipbSalir.TabStop = false;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(8, 11);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(352, 25);
            this.label16.TabIndex = 0;
            this.label16.Text = "ACTUALIZACION DISPONIBLE";
            // 
            // frmUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(642, 559);
            this.Controls.Add(this.pnl_titulo_form);
            this.Controls.Add(this.btnactualizar);
            this.Controls.Add(this.rtbcambios);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbversion);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmUpdate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmUpdate";
            this.pnl_titulo_form.ResumeLayout(false);
            this.pnl_titulo_form.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ipbSalir)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnactualizar;
        private System.Windows.Forms.RichTextBox rtbcambios;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbversion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnl_titulo_form;
        private FontAwesome.Sharp.IconPictureBox ipbSalir;
        private System.Windows.Forms.Label label16;
    }
}