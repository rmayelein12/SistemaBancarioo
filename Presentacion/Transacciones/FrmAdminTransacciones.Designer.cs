namespace Tu.Namespace.Formularios
{
    partial class FrmAdminTransacciones
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelEstadisticas = new System.Windows.Forms.Panel();
            this.cardStat1 = new System.Windows.Forms.Panel();
            this.lblStatValue1 = new System.Windows.Forms.Label();
            this.lblStatLabel1 = new System.Windows.Forms.Label();
            this.picStatIcon1 = new System.Windows.Forms.PictureBox();
            this.cardStat2 = new System.Windows.Forms.Panel();
            this.lblStatValue2 = new System.Windows.Forms.Label();
            this.lblStatLabel2 = new System.Windows.Forms.Label();
            this.picStatIcon2 = new System.Windows.Forms.PictureBox();
            this.cardStat3 = new System.Windows.Forms.Panel();
            this.lblStatValue3 = new System.Windows.Forms.Label();
            this.lblStatLabel3 = new System.Windows.Forms.Label();
            this.picStatIcon3 = new System.Windows.Forms.PictureBox();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.chkFiltroFecha = new System.Windows.Forms.CheckBox();
            this.lblFechaFin = new System.Windows.Forms.Label();
            this.lblFechaInicio = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblNumeroCuenta = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblTipoTransaccion = new System.Windows.Forms.Label();
            this.dtpFechaFin = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.nudCantidadRegistros = new System.Windows.Forms.NumericUpDown();
            this.cmbNumeroCuenta = new System.Windows.Forms.ComboBox();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.cmbTipoTransaccionFiltro = new System.Windows.Forms.ComboBox();
            this.lblFiltros = new System.Windows.Forms.Label();
            this.panelAcciones = new System.Windows.Forms.Panel();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnGestionTipos = new System.Windows.Forms.Button();
            this.btnRealizarTransaccion = new System.Windows.Forms.Button();
            this.btnLimpiarFiltro = new System.Windows.Forms.Button();
            this.btnConsultarHistorial = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dgvTransacciones = new System.Windows.Forms.DataGridView();
            this.lblTotalRegistros = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelEstadisticas.SuspendLayout();
            this.cardStat1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStatIcon1)).BeginInit();
            this.cardStat2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStatIcon2)).BeginInit();
            this.cardStat3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStatIcon3)).BeginInit();
            this.panelFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadRegistros)).BeginInit();
            this.panelAcciones.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransacciones)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.panelHeader.Controls.Add(this.btnCerrar);
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.panelHeader.Size = new System.Drawing.Size(1100, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(51)))));
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(1009, 13);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 26);
            this.btnCerrar.TabIndex = 1;
            this.btnCerrar.Text = "✖️ Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(287, 21);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "💼 Administración de Transacciones";
            // 
            // panelEstadisticas
            // 
            this.panelEstadisticas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.panelEstadisticas.Controls.Add(this.cardStat1);
            this.panelEstadisticas.Controls.Add(this.cardStat2);
            this.panelEstadisticas.Controls.Add(this.cardStat3);
            this.panelEstadisticas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEstadisticas.Location = new System.Drawing.Point(0, 50);
            this.panelEstadisticas.Name = "panelEstadisticas";
            this.panelEstadisticas.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.panelEstadisticas.Size = new System.Drawing.Size(1100, 74);
            this.panelEstadisticas.TabIndex = 1;
            // 
            // cardStat1
            // 
            this.cardStat1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.cardStat1.Controls.Add(this.lblStatValue1);
            this.cardStat1.Controls.Add(this.lblStatLabel1);
            this.cardStat1.Controls.Add(this.picStatIcon1);
            this.cardStat1.Location = new System.Drawing.Point(14, 7);
            this.cardStat1.Name = "cardStat1";
            this.cardStat1.Size = new System.Drawing.Size(340, 60);
            this.cardStat1.TabIndex = 0;
            // 
            // lblStatValue1
            // 
            this.lblStatValue1.AutoSize = true;
            this.lblStatValue1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatValue1.ForeColor = System.Drawing.Color.White;
            this.lblStatValue1.Location = new System.Drawing.Point(60, 6);
            this.lblStatValue1.Name = "lblStatValue1";
            this.lblStatValue1.Size = new System.Drawing.Size(28, 32);
            this.lblStatValue1.TabIndex = 2;
            this.lblStatValue1.Text = "0";
            // 
            // lblStatLabel1
            // 
            this.lblStatLabel1.AutoSize = true;
            this.lblStatLabel1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lblStatLabel1.Location = new System.Drawing.Point(60, 36);
            this.lblStatLabel1.Name = "lblStatLabel1";
            this.lblStatLabel1.Size = new System.Drawing.Size(96, 13);
            this.lblStatLabel1.TabIndex = 1;
            this.lblStatLabel1.Text = "TOTAL REGISTROS";
            // 
            // picStatIcon1
            // 
            this.picStatIcon1.Location = new System.Drawing.Point(8, 6);
            this.picStatIcon1.Name = "picStatIcon1";
            this.picStatIcon1.Size = new System.Drawing.Size(48, 48);
            this.picStatIcon1.TabIndex = 0;
            this.picStatIcon1.TabStop = false;
            // 
            // cardStat2
            // 
            this.cardStat2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.cardStat2.Controls.Add(this.lblStatValue2);
            this.cardStat2.Controls.Add(this.lblStatLabel2);
            this.cardStat2.Controls.Add(this.picStatIcon2);
            this.cardStat2.Location = new System.Drawing.Point(374, 7);
            this.cardStat2.Name = "cardStat2";
            this.cardStat2.Size = new System.Drawing.Size(340, 60);
            this.cardStat2.TabIndex = 1;
            // 
            // lblStatValue2
            // 
            this.lblStatValue2.AutoSize = true;
            this.lblStatValue2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatValue2.ForeColor = System.Drawing.Color.White;
            this.lblStatValue2.Location = new System.Drawing.Point(60, 6);
            this.lblStatValue2.Name = "lblStatValue2";
            this.lblStatValue2.Size = new System.Drawing.Size(77, 32);
            this.lblStatValue2.TabIndex = 2;
            this.lblStatValue2.Text = "$0.00";
            // 
            // lblStatLabel2
            // 
            this.lblStatLabel2.AutoSize = true;
            this.lblStatLabel2.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lblStatLabel2.Location = new System.Drawing.Point(60, 36);
            this.lblStatLabel2.Name = "lblStatLabel2";
            this.lblStatLabel2.Size = new System.Drawing.Size(79, 13);
            this.lblStatLabel2.TabIndex = 1;
            this.lblStatLabel2.Text = "MONTO TOTAL";
            // 
            // picStatIcon2
            // 
            this.picStatIcon2.Location = new System.Drawing.Point(8, 6);
            this.picStatIcon2.Name = "picStatIcon2";
            this.picStatIcon2.Size = new System.Drawing.Size(48, 48);
            this.picStatIcon2.TabIndex = 0;
            this.picStatIcon2.TabStop = false;
            // 
            // cardStat3
            // 
            this.cardStat3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.cardStat3.Controls.Add(this.lblStatValue3);
            this.cardStat3.Controls.Add(this.lblStatLabel3);
            this.cardStat3.Controls.Add(this.picStatIcon3);
            this.cardStat3.Location = new System.Drawing.Point(734, 7);
            this.cardStat3.Name = "cardStat3";
            this.cardStat3.Size = new System.Drawing.Size(340, 60);
            this.cardStat3.TabIndex = 2;
            // 
            // lblStatValue3
            // 
            this.lblStatValue3.AutoSize = true;
            this.lblStatValue3.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatValue3.ForeColor = System.Drawing.Color.White;
            this.lblStatValue3.Location = new System.Drawing.Point(60, 6);
            this.lblStatValue3.Name = "lblStatValue3";
            this.lblStatValue3.Size = new System.Drawing.Size(28, 32);
            this.lblStatValue3.TabIndex = 2;
            this.lblStatValue3.Text = "0";
            // 
            // lblStatLabel3
            // 
            this.lblStatLabel3.AutoSize = true;
            this.lblStatLabel3.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lblStatLabel3.Location = new System.Drawing.Point(60, 36);
            this.lblStatLabel3.Name = "lblStatLabel3";
            this.lblStatLabel3.Size = new System.Drawing.Size(118, 13);
            this.lblStatLabel3.TabIndex = 1;
            this.lblStatLabel3.Text = "TRANSACCIONES HOY";
            // 
            // picStatIcon3
            // 
            this.picStatIcon3.Location = new System.Drawing.Point(8, 6);
            this.picStatIcon3.Name = "picStatIcon3";
            this.picStatIcon3.Size = new System.Drawing.Size(48, 48);
            this.picStatIcon3.TabIndex = 0;
            this.picStatIcon3.TabStop = false;
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.White;
            this.panelFiltros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFiltros.Controls.Add(this.chkFiltroFecha);
            this.panelFiltros.Controls.Add(this.lblFechaFin);
            this.panelFiltros.Controls.Add(this.lblFechaInicio);
            this.panelFiltros.Controls.Add(this.lblCantidad);
            this.panelFiltros.Controls.Add(this.lblNumeroCuenta);
            this.panelFiltros.Controls.Add(this.lblEstado);
            this.panelFiltros.Controls.Add(this.lblTipoTransaccion);
            this.panelFiltros.Controls.Add(this.dtpFechaFin);
            this.panelFiltros.Controls.Add(this.dtpFechaInicio);
            this.panelFiltros.Controls.Add(this.nudCantidadRegistros);
            this.panelFiltros.Controls.Add(this.cmbNumeroCuenta);
            this.panelFiltros.Controls.Add(this.cmbEstado);
            this.panelFiltros.Controls.Add(this.cmbTipoTransaccionFiltro);
            this.panelFiltros.Controls.Add(this.lblFiltros);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 124);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelFiltros.Size = new System.Drawing.Size(1100, 110);
            this.panelFiltros.TabIndex = 2;
            // 
            // chkFiltroFecha
            // 
            this.chkFiltroFecha.AutoSize = true;
            this.chkFiltroFecha.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.chkFiltroFecha.Location = new System.Drawing.Point(340, 82);
            this.chkFiltroFecha.Name = "chkFiltroFecha";
            this.chkFiltroFecha.Size = new System.Drawing.Size(116, 19);
            this.chkFiltroFecha.TabIndex = 7;
            this.chkFiltroFecha.Text = "Filtrar por Fecha";
            this.chkFiltroFecha.UseVisualStyleBackColor = true;
            this.chkFiltroFecha.CheckedChanged += new System.EventHandler(this.chkFiltroFecha_CheckedChanged_1);
            // 
            // lblFechaFin
            // 
            this.lblFechaFin.AutoSize = true;
            this.lblFechaFin.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblFechaFin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblFechaFin.Location = new System.Drawing.Point(178, 65);
            this.lblFechaFin.Name = "lblFechaFin";
            this.lblFechaFin.Size = new System.Drawing.Size(48, 12);
            this.lblFechaFin.TabIndex = 13;
            this.lblFechaFin.Text = "Fecha Fin";
            // 
            // lblFechaInicio
            // 
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblFechaInicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblFechaInicio.Location = new System.Drawing.Point(18, 65);
            this.lblFechaInicio.Name = "lblFechaInicio";
            this.lblFechaInicio.Size = new System.Drawing.Size(60, 12);
            this.lblFechaInicio.TabIndex = 12;
            this.lblFechaInicio.Text = "Fecha Inicio";
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblCantidad.Location = new System.Drawing.Point(558, 28);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(106, 12);
            this.lblCantidad.TabIndex = 11;
            this.lblCantidad.Text = "Cantidad de Registros";
            // 
            // lblNumeroCuenta
            // 
            this.lblNumeroCuenta.AutoSize = true;
            this.lblNumeroCuenta.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblNumeroCuenta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblNumeroCuenta.Location = new System.Drawing.Point(368, 28);
            this.lblNumeroCuenta.Name = "lblNumeroCuenta";
            this.lblNumeroCuenta.Size = new System.Drawing.Size(92, 12);
            this.lblNumeroCuenta.TabIndex = 10;
            this.lblNumeroCuenta.Text = "Número de Cuenta";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblEstado.Location = new System.Drawing.Point(208, 28);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(35, 12);
            this.lblEstado.TabIndex = 9;
            this.lblEstado.Text = "Estado";
            // 
            // lblTipoTransaccion
            // 
            this.lblTipoTransaccion.AutoSize = true;
            this.lblTipoTransaccion.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTipoTransaccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblTipoTransaccion.Location = new System.Drawing.Point(18, 28);
            this.lblTipoTransaccion.Name = "lblTipoTransaccion";
            this.lblTipoTransaccion.Size = new System.Drawing.Size(97, 12);
            this.lblTipoTransaccion.TabIndex = 8;
            this.lblTipoTransaccion.Text = "Tipo de Transacción";
            // 
            // dtpFechaFin
            // 
            this.dtpFechaFin.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dtpFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaFin.Location = new System.Drawing.Point(178, 80);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.Size = new System.Drawing.Size(150, 23);
            this.dtpFechaFin.TabIndex = 6;
            this.dtpFechaFin.ValueChanged += new System.EventHandler(this.dtpFechaFin_ValueChanged_1);
            // 
            // dtpFechaInicio
            // 
            this.dtpFechaInicio.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dtpFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaInicio.Location = new System.Drawing.Point(18, 80);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.Size = new System.Drawing.Size(150, 23);
            this.dtpFechaInicio.TabIndex = 5;
            this.dtpFechaInicio.ValueChanged += new System.EventHandler(this.dtpFechaInicio_ValueChanged_1);
            // 
            // nudCantidadRegistros
            // 
            this.nudCantidadRegistros.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.nudCantidadRegistros.Location = new System.Drawing.Point(558, 44);
            this.nudCantidadRegistros.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nudCantidadRegistros.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudCantidadRegistros.Name = "nudCantidadRegistros";
            this.nudCantidadRegistros.Size = new System.Drawing.Size(100, 23);
            this.nudCantidadRegistros.TabIndex = 4;
            this.nudCantidadRegistros.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // cmbNumeroCuenta
            // 
            this.cmbNumeroCuenta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNumeroCuenta.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbNumeroCuenta.FormattingEnabled = true;
            this.cmbNumeroCuenta.Location = new System.Drawing.Point(368, 44);
            this.cmbNumeroCuenta.Name = "cmbNumeroCuenta";
            this.cmbNumeroCuenta.Size = new System.Drawing.Size(180, 21);
            this.cmbNumeroCuenta.TabIndex = 3;
            this.cmbNumeroCuenta.SelectedIndexChanged += new System.EventHandler(this.cmbNumeroCuenta_SelectedIndexChanged);
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(208, 44);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(150, 21);
            this.cmbEstado.TabIndex = 2;
            this.cmbEstado.SelectedIndexChanged += new System.EventHandler(this.cmbEstado_SelectedIndexChanged);
            // 
            // cmbTipoTransaccionFiltro
            // 
            this.cmbTipoTransaccionFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoTransaccionFiltro.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbTipoTransaccionFiltro.FormattingEnabled = true;
            this.cmbTipoTransaccionFiltro.Location = new System.Drawing.Point(18, 44);
            this.cmbTipoTransaccionFiltro.Name = "cmbTipoTransaccionFiltro";
            this.cmbTipoTransaccionFiltro.Size = new System.Drawing.Size(180, 21);
            this.cmbTipoTransaccionFiltro.TabIndex = 1;
            this.cmbTipoTransaccionFiltro.SelectedIndexChanged += new System.EventHandler(this.cmbTipoTransaccionFiltro_SelectedIndexChanged);
            // 
            // lblFiltros
            // 
            this.lblFiltros.AutoSize = true;
            this.lblFiltros.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblFiltros.Location = new System.Drawing.Point(15, 8);
            this.lblFiltros.Name = "lblFiltros";
            this.lblFiltros.Size = new System.Drawing.Size(131, 15);
            this.lblFiltros.TabIndex = 0;
            this.lblFiltros.Text = "🔍 Filtros de Búsqueda";
            // 
            // panelAcciones
            // 
            this.panelAcciones.BackColor = System.Drawing.Color.White;
            this.panelAcciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelAcciones.Controls.Add(this.btnExportarExcel);
            this.panelAcciones.Controls.Add(this.button1);
            this.panelAcciones.Controls.Add(this.btnGestionTipos);
            this.panelAcciones.Controls.Add(this.btnRealizarTransaccion);
            this.panelAcciones.Controls.Add(this.btnLimpiarFiltro);
            this.panelAcciones.Controls.Add(this.btnConsultarHistorial);
            this.panelAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAcciones.Location = new System.Drawing.Point(0, 234);
            this.panelAcciones.Name = "panelAcciones";
            this.panelAcciones.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelAcciones.Size = new System.Drawing.Size(1100, 50);
            this.panelAcciones.TabIndex = 3;
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnExportarExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarExcel.FlatAppearance.BorderSize = 0;
            this.btnExportarExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarExcel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnExportarExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportarExcel.Location = new System.Drawing.Point(733, 11);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(125, 30);
            this.btnExportarExcel.TabIndex = 5;
            this.btnExportarExcel.Text = "📊 Exportar Excel";
            this.btnExportarExcel.UseVisualStyleBackColor = false;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(588, 11);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 30);
            this.button1.TabIndex = 4;
            this.button1.Text = "💳 Servicios de Pago";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnGestionTipos
            // 
            this.btnGestionTipos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnGestionTipos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGestionTipos.FlatAppearance.BorderSize = 0;
            this.btnGestionTipos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGestionTipos.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnGestionTipos.ForeColor = System.Drawing.Color.White;
            this.btnGestionTipos.Location = new System.Drawing.Point(453, 11);
            this.btnGestionTipos.Name = "btnGestionTipos";
            this.btnGestionTipos.Size = new System.Drawing.Size(125, 30);
            this.btnGestionTipos.TabIndex = 3;
            this.btnGestionTipos.Text = "⚙️ Gestión de Tipos";
            this.btnGestionTipos.UseVisualStyleBackColor = false;
            this.btnGestionTipos.Click += new System.EventHandler(this.btnGestionTipos_Click);
            // 
            // btnRealizarTransaccion
            // 
            this.btnRealizarTransaccion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnRealizarTransaccion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRealizarTransaccion.FlatAppearance.BorderSize = 0;
            this.btnRealizarTransaccion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRealizarTransaccion.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnRealizarTransaccion.ForeColor = System.Drawing.Color.White;
            this.btnRealizarTransaccion.Location = new System.Drawing.Point(298, 11);
            this.btnRealizarTransaccion.Name = "btnRealizarTransaccion";
            this.btnRealizarTransaccion.Size = new System.Drawing.Size(145, 30);
            this.btnRealizarTransaccion.TabIndex = 2;
            this.btnRealizarTransaccion.Text = "➕ Realizar Transacción";
            this.btnRealizarTransaccion.UseVisualStyleBackColor = false;
            this.btnRealizarTransaccion.Click += new System.EventHandler(this.btnRealizarTransaccion_Click);
            // 
            // btnLimpiarFiltro
            // 
            this.btnLimpiarFiltro.BackColor = System.Drawing.Color.White;
            this.btnLimpiarFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiarFiltro.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.btnLimpiarFiltro.FlatAppearance.BorderSize = 2;
            this.btnLimpiarFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiarFiltro.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnLimpiarFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.btnLimpiarFiltro.Location = new System.Drawing.Point(168, 11);
            this.btnLimpiarFiltro.Name = "btnLimpiarFiltro";
            this.btnLimpiarFiltro.Size = new System.Drawing.Size(120, 30);
            this.btnLimpiarFiltro.TabIndex = 1;
            this.btnLimpiarFiltro.Text = "🔄 Limpiar Filtros";
            this.btnLimpiarFiltro.UseVisualStyleBackColor = false;
            this.btnLimpiarFiltro.Click += new System.EventHandler(this.btnLimpiarFiltro_Click);
            // 
            // btnConsultarHistorial
            // 
            this.btnConsultarHistorial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.btnConsultarHistorial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultarHistorial.FlatAppearance.BorderSize = 0;
            this.btnConsultarHistorial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultarHistorial.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnConsultarHistorial.ForeColor = System.Drawing.Color.White;
            this.btnConsultarHistorial.Location = new System.Drawing.Point(18, 11);
            this.btnConsultarHistorial.Name = "btnConsultarHistorial";
            this.btnConsultarHistorial.Size = new System.Drawing.Size(140, 30);
            this.btnConsultarHistorial.TabIndex = 0;
            this.btnConsultarHistorial.Text = "🔍 Consultar Historial";
            this.btnConsultarHistorial.UseVisualStyleBackColor = false;
            this.btnConsultarHistorial.Click += new System.EventHandler(this.btnConsultarHistorial_Click);
            // 
            // panelGrid
            // 
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Controls.Add(this.dgvTransacciones);
            this.panelGrid.Controls.Add(this.lblTotalRegistros);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 284);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(15, 8, 15, 15);
            this.panelGrid.Size = new System.Drawing.Size(1100, 316);
            this.panelGrid.TabIndex = 4;
            // 
            // dgvTransacciones
            // 
            this.dgvTransacciones.AllowUserToAddRows = false;
            this.dgvTransacciones.AllowUserToDeleteRows = false;
            this.dgvTransacciones.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTransacciones.BackgroundColor = System.Drawing.Color.White;
            this.dgvTransacciones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTransacciones.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvTransacciones.ColumnHeadersHeight = 38;
            this.dgvTransacciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTransacciones.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvTransacciones.Location = new System.Drawing.Point(18, 35);
            this.dgvTransacciones.MultiSelect = false;
            this.dgvTransacciones.Name = "dgvTransacciones";
            this.dgvTransacciones.ReadOnly = true;
            this.dgvTransacciones.RowHeadersVisible = false;
            this.dgvTransacciones.RowTemplate.Height = 38;
            this.dgvTransacciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransacciones.Size = new System.Drawing.Size(1064, 268);
            this.dgvTransacciones.TabIndex = 1;
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalRegistros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTotalRegistros.Location = new System.Drawing.Point(18, 12);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(116, 15);
            this.lblTotalRegistros.TabIndex = 0;
            this.lblTotalRegistros.Text = "Total de registros: 0";
            // 
            // FrmAdminTransacciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelAcciones);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelEstadisticas);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(1116, 639);
            this.Name = "FrmAdminTransacciones";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administración de Transacciones";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmAdminTransacciones_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelEstadisticas.ResumeLayout(false);
            this.cardStat1.ResumeLayout(false);
            this.cardStat1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStatIcon1)).EndInit();
            this.cardStat2.ResumeLayout(false);
            this.cardStat2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStatIcon2)).EndInit();
            this.cardStat3.ResumeLayout(false);
            this.cardStat3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStatIcon3)).EndInit();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadRegistros)).EndInit();
            this.panelAcciones.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            this.panelGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransacciones)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelEstadisticas;
        private System.Windows.Forms.Panel cardStat1;
        private System.Windows.Forms.Label lblStatValue1;
        private System.Windows.Forms.Label lblStatLabel1;
        private System.Windows.Forms.PictureBox picStatIcon1;
        private System.Windows.Forms.Panel cardStat2;
        private System.Windows.Forms.Label lblStatValue2;
        private System.Windows.Forms.Label lblStatLabel2;
        private System.Windows.Forms.PictureBox picStatIcon2;
        private System.Windows.Forms.Panel cardStat3;
        private System.Windows.Forms.Label lblStatValue3;
        private System.Windows.Forms.Label lblStatLabel3;
        private System.Windows.Forms.PictureBox picStatIcon3;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.CheckBox chkFiltroFecha;
        private System.Windows.Forms.Label lblFechaFin;
        private System.Windows.Forms.Label lblFechaInicio;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblNumeroCuenta;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblTipoTransaccion;
        private System.Windows.Forms.DateTimePicker dtpFechaFin;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio;
        private System.Windows.Forms.NumericUpDown nudCantidadRegistros;
        private System.Windows.Forms.ComboBox cmbNumeroCuenta;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.ComboBox cmbTipoTransaccionFiltro;
        private System.Windows.Forms.Label lblFiltros;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Button btnExportarExcel;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnGestionTipos;
        private System.Windows.Forms.Button btnRealizarTransaccion;
        private System.Windows.Forms.Button btnLimpiarFiltro;
        private System.Windows.Forms.Button btnConsultarHistorial;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dgvTransacciones;
        private System.Windows.Forms.Label lblTotalRegistros;
    }
}