namespace Presentacion
{
    partial class frm_API_SALAR
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_API_SALAR));
            this.label2 = new System.Windows.Forms.Label();
            this.panelAwait = new System.Windows.Forms.Panel();
            this.lblTexto = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.bgw_ExportExcel = new System.ComponentModel.BackgroundWorker();
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.comboGestion = new System.Windows.Forms.ComboBox();
            this.comboMes = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.bgw_SaveRecords = new System.ComponentModel.BackgroundWorker();
            this.panel19 = new System.Windows.Forms.Panel();
            this.iconFilterSearch = new FontAwesome.Sharp.IconPictureBox();
            this.iconPictureSearchClose = new FontAwesome.Sharp.IconPictureBox();
            this.Txt_buscar = new System.Windows.Forms.TextBox();
            this.iconSearch = new FontAwesome.Sharp.IconPictureBox();
            this.panelCircleLetf = new System.Windows.Forms.Panel();
            this.panelCircleRight = new System.Windows.Forms.Panel();
            this.iconImportDataFromSALAR = new FontAwesome.Sharp.IconButton();
            this.iconRegistrarData = new FontAwesome.Sharp.IconButton();
            this.label3 = new System.Windows.Forms.Label();
            this.bgw_Api = new System.ComponentModel.BackgroundWorker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.iconExportExcel = new FontAwesome.Sharp.IconButton();
            this.iconExportTxt = new FontAwesome.Sharp.IconButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsNuevo = new System.Windows.Forms.ToolStripButton();
            this.tsActualizar = new System.Windows.Forms.ToolStripButton();
            this.tsEliminar = new System.Windows.Forms.ToolStripButton();
            this.pnl_titulo_form = new System.Windows.Forms.Panel();
            this.ipbSalir = new FontAwesome.Sharp.IconPictureBox();
            this.label16 = new System.Windows.Forms.Label();
            this.panelAwait.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            this.panel19.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconFilterSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureSearchClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconSearch)).BeginInit();
            this.panel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.pnl_titulo_form.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ipbSalir)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 7;
            this.label2.Text = "Gestion:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelAwait
            // 
            this.panelAwait.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelAwait.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelAwait.Controls.Add(this.lblTexto);
            this.panelAwait.Controls.Add(this.progressBar1);
            this.panelAwait.Location = new System.Drawing.Point(260, 248);
            this.panelAwait.Name = "panelAwait";
            this.panelAwait.Size = new System.Drawing.Size(338, 82);
            this.panelAwait.TabIndex = 20;
            this.panelAwait.Visible = false;
            // 
            // lblTexto
            // 
            this.lblTexto.AutoSize = true;
            this.lblTexto.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTexto.Location = new System.Drawing.Point(14, 18);
            this.lblTexto.Name = "lblTexto";
            this.lblTexto.Size = new System.Drawing.Size(204, 15);
            this.lblTexto.TabIndex = 3;
            this.lblTexto.Text = "Procesando data, espere por favor...";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(17, 43);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(306, 23);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar1.TabIndex = 2;
            // 
            // bgw_ExportExcel
            // 
            this.bgw_ExportExcel.WorkerReportsProgress = true;
            this.bgw_ExportExcel.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgw_ExportExcel_DoWork);
            this.bgw_ExportExcel.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgw_ExportExcel_ProgressChanged);
            this.bgw_ExportExcel.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgw_ExportExcel_RunWorkerCompleted);
            // 
            // dgvDatos
            // 
            this.dgvDatos.AllowUserToAddRows = false;
            this.dgvDatos.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvDatos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDatos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDatos.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dgvDatos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(65)))), ((int)(((byte)(95)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(65)))), ((int)(((byte)(95)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDatos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvDatos.ColumnHeadersHeight = 35;
            this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDatos.EnableHeadersVisualStyles = false;
            this.dgvDatos.Location = new System.Drawing.Point(9, 155);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.ReadOnly = true;
            this.dgvDatos.RowHeadersVisible = false;
            this.dgvDatos.RowHeadersWidth = 51;
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvDatos.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvDatos.RowTemplate.Height = 32;
            this.dgvDatos.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.Size = new System.Drawing.Size(836, 349);
            this.dgvDatos.TabIndex = 21;
            // 
            // comboGestion
            // 
            this.comboGestion.BackColor = System.Drawing.Color.White;
            this.comboGestion.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.comboGestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboGestion.IntegralHeight = false;
            this.comboGestion.ItemHeight = 13;
            this.comboGestion.Location = new System.Drawing.Point(63, 9);
            this.comboGestion.Margin = new System.Windows.Forms.Padding(2);
            this.comboGestion.Name = "comboGestion";
            this.comboGestion.Size = new System.Drawing.Size(105, 21);
            this.comboGestion.TabIndex = 22;
            // 
            // comboMes
            // 
            this.comboMes.BackColor = System.Drawing.Color.White;
            this.comboMes.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.comboMes.FormattingEnabled = true;
            this.comboMes.IntegralHeight = false;
            this.comboMes.Location = new System.Drawing.Point(241, 9);
            this.comboMes.Margin = new System.Windows.Forms.Padding(2);
            this.comboMes.Name = "comboMes";
            this.comboMes.Size = new System.Drawing.Size(105, 21);
            this.comboMes.TabIndex = 23;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(202, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 15);
            this.label1.TabIndex = 24;
            this.label1.Text = "Mes:";
            // 
            // bgw_SaveRecords
            // 
            this.bgw_SaveRecords.WorkerReportsProgress = true;
            this.bgw_SaveRecords.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgw_SaveRecords_DoWork);
            this.bgw_SaveRecords.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgw_SaveRecords_ProgressChanged);
            this.bgw_SaveRecords.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgw_SaveRecords_RunWorkerCompleted);
            // 
            // panel19
            // 
            this.panel19.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel19.Controls.Add(this.iconFilterSearch);
            this.panel19.Controls.Add(this.iconPictureSearchClose);
            this.panel19.Controls.Add(this.Txt_buscar);
            this.panel19.Controls.Add(this.iconSearch);
            this.panel19.Location = new System.Drawing.Point(20, 3);
            this.panel19.Name = "panel19";
            this.panel19.Size = new System.Drawing.Size(416, 40);
            this.panel19.TabIndex = 57;
            // 
            // iconFilterSearch
            // 
            this.iconFilterSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.iconFilterSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.iconFilterSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconFilterSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconFilterSearch.IconChar = FontAwesome.Sharp.IconChar.Filter;
            this.iconFilterSearch.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconFilterSearch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconFilterSearch.IconSize = 30;
            this.iconFilterSearch.Location = new System.Drawing.Point(389, 5);
            this.iconFilterSearch.Margin = new System.Windows.Forms.Padding(4);
            this.iconFilterSearch.Name = "iconFilterSearch";
            this.iconFilterSearch.Size = new System.Drawing.Size(36, 30);
            this.iconFilterSearch.TabIndex = 58;
            this.iconFilterSearch.TabStop = false;
            // 
            // iconPictureSearchClose
            // 
            this.iconPictureSearchClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.iconPictureSearchClose.BackColor = System.Drawing.Color.Transparent;
            this.iconPictureSearchClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconPictureSearchClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconPictureSearchClose.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.iconPictureSearchClose.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconPictureSearchClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureSearchClose.IconSize = 27;
            this.iconPictureSearchClose.Location = new System.Drawing.Point(356, 6);
            this.iconPictureSearchClose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.iconPictureSearchClose.Name = "iconPictureSearchClose";
            this.iconPictureSearchClose.Size = new System.Drawing.Size(28, 27);
            this.iconPictureSearchClose.TabIndex = 48;
            this.iconPictureSearchClose.TabStop = false;
            this.iconPictureSearchClose.Click += new System.EventHandler(this.iconPictureSearchClose_Click);
            // 
            // Txt_buscar
            // 
            this.Txt_buscar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.Txt_buscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Txt_buscar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Txt_buscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_buscar.ForeColor = System.Drawing.Color.Gray;
            this.Txt_buscar.Location = new System.Drawing.Point(42, 10);
            this.Txt_buscar.Margin = new System.Windows.Forms.Padding(4);
            this.Txt_buscar.Name = "Txt_buscar";
            this.Txt_buscar.Size = new System.Drawing.Size(244, 19);
            this.Txt_buscar.TabIndex = 46;
            this.Txt_buscar.Text = "Busque por código colaborador...";
            this.Txt_buscar.Enter += new System.EventHandler(this.Txt_buscar_Enter);
            this.Txt_buscar.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Txt_buscar_KeyUp);
            this.Txt_buscar.Leave += new System.EventHandler(this.Txt_buscar_Leave);
            // 
            // iconSearch
            // 
            this.iconSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.iconSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconSearch.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.iconSearch.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconSearch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconSearch.IconSize = 30;
            this.iconSearch.Location = new System.Drawing.Point(1, 5);
            this.iconSearch.Margin = new System.Windows.Forms.Padding(4);
            this.iconSearch.Name = "iconSearch";
            this.iconSearch.Size = new System.Drawing.Size(36, 30);
            this.iconSearch.TabIndex = 47;
            this.iconSearch.TabStop = false;
            this.iconSearch.Click += new System.EventHandler(this.iconSearch_Click);
            // 
            // panelCircleLetf
            // 
            this.panelCircleLetf.BackColor = System.Drawing.Color.Transparent;
            this.panelCircleLetf.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelCircleLetf.BackgroundImage")));
            this.panelCircleLetf.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelCircleLetf.Location = new System.Drawing.Point(7, 3);
            this.panelCircleLetf.Name = "panelCircleLetf";
            this.panelCircleLetf.Size = new System.Drawing.Size(20, 40);
            this.panelCircleLetf.TabIndex = 55;
            // 
            // panelCircleRight
            // 
            this.panelCircleRight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCircleRight.BackColor = System.Drawing.Color.Transparent;
            this.panelCircleRight.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelCircleRight.BackgroundImage")));
            this.panelCircleRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelCircleRight.Location = new System.Drawing.Point(436, 3);
            this.panelCircleRight.Name = "panelCircleRight";
            this.panelCircleRight.Size = new System.Drawing.Size(19, 40);
            this.panelCircleRight.TabIndex = 56;
            // 
            // iconImportDataFromSALAR
            // 
            this.iconImportDataFromSALAR.AutoSize = true;
            this.iconImportDataFromSALAR.BackColor = System.Drawing.Color.White;
            this.iconImportDataFromSALAR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconImportDataFromSALAR.FlatAppearance.BorderSize = 0;
            this.iconImportDataFromSALAR.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.iconImportDataFromSALAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconImportDataFromSALAR.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconImportDataFromSALAR.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.iconImportDataFromSALAR.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconImportDataFromSALAR.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconImportDataFromSALAR.IconSize = 32;
            this.iconImportDataFromSALAR.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconImportDataFromSALAR.Location = new System.Drawing.Point(9, 114);
            this.iconImportDataFromSALAR.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.iconImportDataFromSALAR.Name = "iconImportDataFromSALAR";
            this.iconImportDataFromSALAR.Size = new System.Drawing.Size(204, 38);
            this.iconImportDataFromSALAR.TabIndex = 59;
            this.iconImportDataFromSALAR.Text = "Descargar Datos Salar";
            this.iconImportDataFromSALAR.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.iconImportDataFromSALAR.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconImportDataFromSALAR.UseVisualStyleBackColor = false;
            this.iconImportDataFromSALAR.Click += new System.EventHandler(this.iconImportDataFromSALAR_Click);
            // 
            // iconRegistrarData
            // 
            this.iconRegistrarData.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.iconRegistrarData.BackColor = System.Drawing.Color.White;
            this.iconRegistrarData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconRegistrarData.Enabled = false;
            this.iconRegistrarData.FlatAppearance.BorderSize = 0;
            this.iconRegistrarData.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.iconRegistrarData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconRegistrarData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconRegistrarData.IconChar = FontAwesome.Sharp.IconChar.SdCard;
            this.iconRegistrarData.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconRegistrarData.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconRegistrarData.IconSize = 32;
            this.iconRegistrarData.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconRegistrarData.Location = new System.Drawing.Point(686, 509);
            this.iconRegistrarData.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.iconRegistrarData.Name = "iconRegistrarData";
            this.iconRegistrarData.Size = new System.Drawing.Size(159, 38);
            this.iconRegistrarData.TabIndex = 60;
            this.iconRegistrarData.Text = "Registrar Data";
            this.iconRegistrarData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.iconRegistrarData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconRegistrarData.UseVisualStyleBackColor = false;
            this.iconRegistrarData.Click += new System.EventHandler(this.iconRegistrarData_Click);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(195, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(11, 16);
            this.label3.TabIndex = 64;
            this.label3.Text = "              ";
            // 
            // bgw_Api
            // 
            this.bgw_Api.WorkerReportsProgress = true;
            this.bgw_Api.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgw_Api_DoWork);
            this.bgw_Api.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgw_Api_ProgressChanged);
            this.bgw_Api.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgw_Api_RunWorkerCompleted);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.comboGestion);
            this.panel1.Controls.Add(this.comboMes);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(355, 37);
            this.panel1.TabIndex = 66;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.flowLayoutPanel1.Controls.Add(this.panel1);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(9, 64);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(366, 45);
            this.flowLayoutPanel1.TabIndex = 67;
            // 
            // iconExportExcel
            // 
            this.iconExportExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.iconExportExcel.AutoSize = true;
            this.iconExportExcel.BackColor = System.Drawing.Color.White;
            this.iconExportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconExportExcel.FlatAppearance.BorderSize = 0;
            this.iconExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.iconExportExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconExportExcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconExportExcel.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            this.iconExportExcel.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconExportExcel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconExportExcel.IconSize = 32;
            this.iconExportExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconExportExcel.Location = new System.Drawing.Point(174, 509);
            this.iconExportExcel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.iconExportExcel.Name = "iconExportExcel";
            this.iconExportExcel.Size = new System.Drawing.Size(159, 38);
            this.iconExportExcel.TabIndex = 58;
            this.iconExportExcel.Text = "Exportar a Excel";
            this.iconExportExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.iconExportExcel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconExportExcel.UseVisualStyleBackColor = false;
            this.iconExportExcel.Click += new System.EventHandler(this.iconExportExcel_Click);
            // 
            // iconExportTxt
            // 
            this.iconExportTxt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.iconExportTxt.AutoSize = true;
            this.iconExportTxt.BackColor = System.Drawing.Color.White;
            this.iconExportTxt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconExportTxt.FlatAppearance.BorderSize = 0;
            this.iconExportTxt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.iconExportTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconExportTxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconExportTxt.IconChar = FontAwesome.Sharp.IconChar.ArrowAltCircleDown;
            this.iconExportTxt.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(35)))), ((int)(((byte)(74)))));
            this.iconExportTxt.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconExportTxt.IconSize = 32;
            this.iconExportTxt.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconExportTxt.Location = new System.Drawing.Point(9, 509);
            this.iconExportTxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.iconExportTxt.Name = "iconExportTxt";
            this.iconExportTxt.Size = new System.Drawing.Size(159, 38);
            this.iconExportTxt.TabIndex = 64;
            this.iconExportTxt.Text = "Exportar a .Txt";
            this.iconExportTxt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.iconExportTxt.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconExportTxt.UseVisualStyleBackColor = false;
            this.iconExportTxt.Click += new System.EventHandler(this.iconExportTxt_Click);
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.Controls.Add(this.panel19);
            this.panel3.Controls.Add(this.panelCircleLetf);
            this.panel3.Controls.Add(this.panelCircleRight);
            this.panel3.Location = new System.Drawing.Point(382, 64);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(463, 45);
            this.panel3.TabIndex = 69;
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsNuevo,
            this.tsActualizar,
            this.tsEliminar});
            this.toolStrip1.Location = new System.Drawing.Point(0, 36);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(854, 27);
            this.toolStrip1.TabIndex = 71;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsNuevo
            // 
            this.tsNuevo.Image = ((System.Drawing.Image)(resources.GetObject("tsNuevo.Image")));
            this.tsNuevo.Name = "tsNuevo";
            this.tsNuevo.Size = new System.Drawing.Size(66, 24);
            this.tsNuevo.Text = "Nuevo";
            // 
            // tsActualizar
            // 
            this.tsActualizar.Image = ((System.Drawing.Image)(resources.GetObject("tsActualizar.Image")));
            this.tsActualizar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsActualizar.Name = "tsActualizar";
            this.tsActualizar.Size = new System.Drawing.Size(83, 24);
            this.tsActualizar.Text = "Actualizar";
            // 
            // tsEliminar
            // 
            this.tsEliminar.Image = ((System.Drawing.Image)(resources.GetObject("tsEliminar.Image")));
            this.tsEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsEliminar.Name = "tsEliminar";
            this.tsEliminar.Size = new System.Drawing.Size(74, 24);
            this.tsEliminar.Text = "Eliminar";
            // 
            // pnl_titulo_form
            // 
            this.pnl_titulo_form.BackColor = System.Drawing.Color.Maroon;
            this.pnl_titulo_form.Controls.Add(this.ipbSalir);
            this.pnl_titulo_form.Controls.Add(this.label16);
            this.pnl_titulo_form.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_titulo_form.Location = new System.Drawing.Point(0, 0);
            this.pnl_titulo_form.Name = "pnl_titulo_form";
            this.pnl_titulo_form.Size = new System.Drawing.Size(854, 36);
            this.pnl_titulo_form.TabIndex = 70;
            // 
            // ipbSalir
            // 
            this.ipbSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ipbSalir.BackColor = System.Drawing.Color.Transparent;
            this.ipbSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ipbSalir.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.ipbSalir.IconColor = System.Drawing.Color.White;
            this.ipbSalir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ipbSalir.IconSize = 24;
            this.ipbSalir.Location = new System.Drawing.Point(821, 4);
            this.ipbSalir.Margin = new System.Windows.Forms.Padding(2);
            this.ipbSalir.Name = "ipbSalir";
            this.ipbSalir.Size = new System.Drawing.Size(24, 26);
            this.ipbSalir.TabIndex = 38;
            this.ipbSalir.TabStop = false;
            this.ipbSalir.Click += new System.EventHandler(this.ipbSalir_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(6, 9);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(353, 18);
            this.label16.TabIndex = 0;
            this.label16.Text = "ASISTENCIA DE LOS COLABORADORES";
            // 
            // frm_API_SALAR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(854, 558);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.pnl_titulo_form);
            this.Controls.Add(this.iconExportTxt);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.iconExportExcel);
            this.Controls.Add(this.iconRegistrarData);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.iconImportDataFromSALAR);
            this.Controls.Add(this.panelAwait);
            this.Controls.Add(this.dgvDatos);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frm_API_SALAR";
            this.Text = "REPORTE ASISTENCIA DE LOS COLABORADORES  ";
            this.Load += new System.EventHandler(this.frm_API_SALAR_Load);
            this.panelAwait.ResumeLayout(false);
            this.panelAwait.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.panel19.ResumeLayout(false);
            this.panel19.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconFilterSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureSearchClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconSearch)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.pnl_titulo_form.ResumeLayout(false);
            this.pnl_titulo_form.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ipbSalir)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelAwait;
        private System.Windows.Forms.Label lblTexto;
        public System.Windows.Forms.ProgressBar progressBar1;
        private System.ComponentModel.BackgroundWorker bgw_ExportExcel;
        private System.Windows.Forms.DataGridView dgvDatos;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker bgw_SaveRecords;
        private System.Windows.Forms.Panel panel19;
        private FontAwesome.Sharp.IconPictureBox iconFilterSearch;
        private FontAwesome.Sharp.IconPictureBox iconPictureSearchClose;
        private System.Windows.Forms.TextBox Txt_buscar;
        private FontAwesome.Sharp.IconPictureBox iconSearch;
        private System.Windows.Forms.Panel panelCircleLetf;
        private System.Windows.Forms.Panel panelCircleRight;
        private FontAwesome.Sharp.IconButton iconImportDataFromSALAR;
        private FontAwesome.Sharp.IconButton iconRegistrarData;
        private System.Windows.Forms.Label label3;
        private System.ComponentModel.BackgroundWorker bgw_Api;
        public System.Windows.Forms.ComboBox comboGestion;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ComboBox comboMes;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private FontAwesome.Sharp.IconButton iconExportExcel;
        private FontAwesome.Sharp.IconButton iconExportTxt;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsNuevo;
        private System.Windows.Forms.ToolStripButton tsActualizar;
        private System.Windows.Forms.ToolStripButton tsEliminar;
        private System.Windows.Forms.Panel pnl_titulo_form;
        private FontAwesome.Sharp.IconPictureBox ipbSalir;
        private System.Windows.Forms.Label label16;
    }
}

