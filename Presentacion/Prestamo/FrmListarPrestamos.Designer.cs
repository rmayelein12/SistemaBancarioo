namespace Presentacion.Prestamos
{
    partial class FrmListarPrestamos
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelEstadisticas = new System.Windows.Forms.Panel();
            this.cardStat1 = new System.Windows.Forms.Panel();
            this.lblTotalPrestamos = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cardStat2 = new System.Windows.Forms.Panel();
            this.lblPendientes = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cardStat3 = new System.Windows.Forms.Panel();
            this.lblAprobados = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cardStat4 = new System.Windows.Forms.Panel();
            this.lblMontoTotal = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.btnLimpiarFiltros = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.dtpFiltroFechaHasta = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpFiltroFechaDesde = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbFiltroEstado = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbFiltroTipoPrestamo = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtFiltroClienteID = new System.Windows.Forms.TextBox();
            this.panelAcciones = new System.Windows.Forms.Panel();
            this.btnNuevoPrestamo = new System.Windows.Forms.Button();
            this.btnAprobarPrestamo = new System.Windows.Forms.Button();
            this.btnRechazarPrestamo = new System.Windows.Forms.Button();
            this.btnPagarCuota = new System.Windows.Forms.Button();
            this.btnVerDetalles = new System.Windows.Forms.Button();
            this.btnGenerarCuotas = new System.Windows.Forms.Button();
            this.btnGestionarTipos = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dgvPrestamos = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelEstadisticas.SuspendLayout();
            this.cardStat1.SuspendLayout();
            this.cardStat2.SuspendLayout();
            this.cardStat3.SuspendLayout();
            this.cardStat4.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelAcciones.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.panelHeader.Size = new System.Drawing.Size(1100, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(231, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📋 Gestión de Préstamos";
            // 
            // panelEstadisticas
            // 
            this.panelEstadisticas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panelEstadisticas.Controls.Add(this.cardStat1);
            this.panelEstadisticas.Controls.Add(this.cardStat2);
            this.panelEstadisticas.Controls.Add(this.cardStat3);
            this.panelEstadisticas.Controls.Add(this.cardStat4);
            this.panelEstadisticas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEstadisticas.Location = new System.Drawing.Point(0, 50);
            this.panelEstadisticas.Name = "panelEstadisticas";
            this.panelEstadisticas.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.panelEstadisticas.Size = new System.Drawing.Size(1100, 80);
            this.panelEstadisticas.TabIndex = 1;
            // 
            // cardStat1
            // 
            this.cardStat1.BackColor = System.Drawing.Color.White;
            this.cardStat1.Controls.Add(this.lblTotalPrestamos);
            this.cardStat1.Controls.Add(this.label1);
            this.cardStat1.Location = new System.Drawing.Point(18, 6);
            this.cardStat1.Name = "cardStat1";
            this.cardStat1.Size = new System.Drawing.Size(250, 67);
            this.cardStat1.TabIndex = 0;
            this.cardStat1.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblTotalPrestamos
            // 
            this.lblTotalPrestamos.AutoSize = true;
            this.lblTotalPrestamos.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrestamos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalPrestamos.Location = new System.Drawing.Point(12, 8);
            this.lblTotalPrestamos.Name = "lblTotalPrestamos";
            this.lblTotalPrestamos.Size = new System.Drawing.Size(28, 32);
            this.lblTotalPrestamos.TabIndex = 0;
            this.lblTotalPrestamos.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label1.Location = new System.Drawing.Point(12, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "TOTAL PRÉSTAMOS";
            // 
            // cardStat2
            // 
            this.cardStat2.BackColor = System.Drawing.Color.White;
            this.cardStat2.Controls.Add(this.lblPendientes);
            this.cardStat2.Controls.Add(this.label3);
            this.cardStat2.Location = new System.Drawing.Point(288, 6);
            this.cardStat2.Name = "cardStat2";
            this.cardStat2.Size = new System.Drawing.Size(250, 67);
            this.cardStat2.TabIndex = 1;
            this.cardStat2.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStatWarning_Paint);
            // 
            // lblPendientes
            // 
            this.lblPendientes.AutoSize = true;
            this.lblPendientes.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPendientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPendientes.Location = new System.Drawing.Point(12, 8);
            this.lblPendientes.Name = "lblPendientes";
            this.lblPendientes.Size = new System.Drawing.Size(28, 32);
            this.lblPendientes.TabIndex = 0;
            this.lblPendientes.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label3.Location = new System.Drawing.Point(12, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "PENDIENTES";
            // 
            // cardStat3
            // 
            this.cardStat3.BackColor = System.Drawing.Color.White;
            this.cardStat3.Controls.Add(this.lblAprobados);
            this.cardStat3.Controls.Add(this.label5);
            this.cardStat3.Location = new System.Drawing.Point(558, 6);
            this.cardStat3.Name = "cardStat3";
            this.cardStat3.Size = new System.Drawing.Size(250, 67);
            this.cardStat3.TabIndex = 2;
            this.cardStat3.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStatSuccess_Paint);
            // 
            // lblAprobados
            // 
            this.lblAprobados.AutoSize = true;
            this.lblAprobados.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAprobados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAprobados.Location = new System.Drawing.Point(12, 8);
            this.lblAprobados.Name = "lblAprobados";
            this.lblAprobados.Size = new System.Drawing.Size(28, 32);
            this.lblAprobados.TabIndex = 0;
            this.lblAprobados.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label5.Location = new System.Drawing.Point(12, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "APROBADOS";
            // 
            // cardStat4
            // 
            this.cardStat4.BackColor = System.Drawing.Color.White;
            this.cardStat4.Controls.Add(this.lblMontoTotal);
            this.cardStat4.Controls.Add(this.label7);
            this.cardStat4.Location = new System.Drawing.Point(828, 6);
            this.cardStat4.Name = "cardStat4";
            this.cardStat4.Size = new System.Drawing.Size(250, 67);
            this.cardStat4.TabIndex = 3;
            this.cardStat4.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStatInfo_Paint);
            // 
            // lblMontoTotal
            // 
            this.lblMontoTotal.AutoSize = true;
            this.lblMontoTotal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMontoTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblMontoTotal.Location = new System.Drawing.Point(12, 10);
            this.lblMontoTotal.Name = "lblMontoTotal";
            this.lblMontoTotal.Size = new System.Drawing.Size(71, 30);
            this.lblMontoTotal.TabIndex = 0;
            this.lblMontoTotal.Text = "$0.00";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label7.Location = new System.Drawing.Point(12, 38);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(79, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "MONTO TOTAL";
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.White;
            this.panelFiltros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFiltros.Controls.Add(this.btnLimpiarFiltros);
            this.panelFiltros.Controls.Add(this.btnBuscar);
            this.panelFiltros.Controls.Add(this.label9);
            this.panelFiltros.Controls.Add(this.dtpFiltroFechaHasta);
            this.panelFiltros.Controls.Add(this.label8);
            this.panelFiltros.Controls.Add(this.dtpFiltroFechaDesde);
            this.panelFiltros.Controls.Add(this.label6);
            this.panelFiltros.Controls.Add(this.cmbFiltroEstado);
            this.panelFiltros.Controls.Add(this.label4);
            this.panelFiltros.Controls.Add(this.cmbFiltroTipoPrestamo);
            this.panelFiltros.Controls.Add(this.label2);
            this.panelFiltros.Controls.Add(this.txtFiltroClienteID);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 130);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelFiltros.Size = new System.Drawing.Size(1100, 80);
            this.panelFiltros.TabIndex = 2;
            // 
            // btnLimpiarFiltros
            // 
            this.btnLimpiarFiltros.BackColor = System.Drawing.Color.White;
            this.btnLimpiarFiltros.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiarFiltros.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnLimpiarFiltros.FlatAppearance.BorderSize = 2;
            this.btnLimpiarFiltros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiarFiltros.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLimpiarFiltros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnLimpiarFiltros.Location = new System.Drawing.Point(998, 25);
            this.btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            this.btnLimpiarFiltros.Size = new System.Drawing.Size(85, 28);
            this.btnLimpiarFiltros.TabIndex = 11;
            this.btnLimpiarFiltros.Text = "🔄 Limpiar";
            this.btnLimpiarFiltros.UseVisualStyleBackColor = false;
            this.btnLimpiarFiltros.Click += new System.EventHandler(this.btnLimpiarFiltros_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(903, 25);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(85, 28);
            this.btnBuscar.TabIndex = 10;
            this.btnBuscar.Text = "🔍 Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label9.Location = new System.Drawing.Point(738, 11);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(69, 13);
            this.label9.TabIndex = 8;
            this.label9.Text = "Fecha Hasta";
            // 
            // dtpFiltroFechaHasta
            // 
            this.dtpFiltroFechaHasta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFiltroFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltroFechaHasta.Location = new System.Drawing.Point(738, 27);
            this.dtpFiltroFechaHasta.Name = "dtpFiltroFechaHasta";
            this.dtpFiltroFechaHasta.ShowCheckBox = true;
            this.dtpFiltroFechaHasta.Size = new System.Drawing.Size(150, 23);
            this.dtpFiltroFechaHasta.TabIndex = 9;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label8.Location = new System.Drawing.Point(573, 11);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 13);
            this.label8.TabIndex = 6;
            this.label8.Text = "Fecha Desde";
            // 
            // dtpFiltroFechaDesde
            // 
            this.dtpFiltroFechaDesde.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFiltroFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltroFechaDesde.Location = new System.Drawing.Point(573, 27);
            this.dtpFiltroFechaDesde.Name = "dtpFiltroFechaDesde";
            this.dtpFiltroFechaDesde.ShowCheckBox = true;
            this.dtpFiltroFechaDesde.Size = new System.Drawing.Size(150, 23);
            this.dtpFiltroFechaDesde.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label6.Location = new System.Drawing.Point(408, 11);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "Estado";
            // 
            // cmbFiltroEstado
            // 
            this.cmbFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFiltroEstado.FormattingEnabled = true;
            this.cmbFiltroEstado.Location = new System.Drawing.Point(408, 27);
            this.cmbFiltroEstado.Name = "cmbFiltroEstado";
            this.cmbFiltroEstado.Size = new System.Drawing.Size(150, 23);
            this.cmbFiltroEstado.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label4.Location = new System.Drawing.Point(213, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Tipo Préstamo";
            // 
            // cmbFiltroTipoPrestamo
            // 
            this.cmbFiltroTipoPrestamo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroTipoPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFiltroTipoPrestamo.FormattingEnabled = true;
            this.cmbFiltroTipoPrestamo.Location = new System.Drawing.Point(213, 27);
            this.cmbFiltroTipoPrestamo.Name = "cmbFiltroTipoPrestamo";
            this.cmbFiltroTipoPrestamo.Size = new System.Drawing.Size(180, 23);
            this.cmbFiltroTipoPrestamo.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label2.Location = new System.Drawing.Point(18, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "ID Cliente";
            // 
            // txtFiltroClienteID
            // 
            this.txtFiltroClienteID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFiltroClienteID.Location = new System.Drawing.Point(18, 27);
            this.txtFiltroClienteID.Name = "txtFiltroClienteID";
            this.txtFiltroClienteID.Size = new System.Drawing.Size(180, 23);
            this.txtFiltroClienteID.TabIndex = 1;
            // 
            // panelAcciones
            // 
            this.panelAcciones.BackColor = System.Drawing.Color.White;
            this.panelAcciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelAcciones.Controls.Add(this.btnNuevoPrestamo);
            this.panelAcciones.Controls.Add(this.btnAprobarPrestamo);
            this.panelAcciones.Controls.Add(this.btnRechazarPrestamo);
            this.panelAcciones.Controls.Add(this.btnPagarCuota);
            this.panelAcciones.Controls.Add(this.btnVerDetalles);
            this.panelAcciones.Controls.Add(this.btnGenerarCuotas);
            this.panelAcciones.Controls.Add(this.btnGestionarTipos);
            this.panelAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAcciones.Location = new System.Drawing.Point(0, 210);
            this.panelAcciones.Name = "panelAcciones";
            this.panelAcciones.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelAcciones.Size = new System.Drawing.Size(1100, 45);
            this.panelAcciones.TabIndex = 3;
            // 
            // btnNuevoPrestamo
            // 
            this.btnNuevoPrestamo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnNuevoPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevoPrestamo.FlatAppearance.BorderSize = 0;
            this.btnNuevoPrestamo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNuevoPrestamo.ForeColor = System.Drawing.Color.White;
            this.btnNuevoPrestamo.Location = new System.Drawing.Point(18, 8);
            this.btnNuevoPrestamo.Name = "btnNuevoPrestamo";
            this.btnNuevoPrestamo.Size = new System.Drawing.Size(115, 28);
            this.btnNuevoPrestamo.TabIndex = 0;
            this.btnNuevoPrestamo.Text = "➕ Nuevo";
            this.btnNuevoPrestamo.UseVisualStyleBackColor = false;
            this.btnNuevoPrestamo.Click += new System.EventHandler(this.btnNuevoPrestamo_Click);
            // 
            // btnAprobarPrestamo
            // 
            this.btnAprobarPrestamo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.btnAprobarPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAprobarPrestamo.Enabled = false;
            this.btnAprobarPrestamo.FlatAppearance.BorderSize = 0;
            this.btnAprobarPrestamo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAprobarPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAprobarPrestamo.ForeColor = System.Drawing.Color.White;
            this.btnAprobarPrestamo.Location = new System.Drawing.Point(143, 8);
            this.btnAprobarPrestamo.Name = "btnAprobarPrestamo";
            this.btnAprobarPrestamo.Size = new System.Drawing.Size(95, 28);
            this.btnAprobarPrestamo.TabIndex = 1;
            this.btnAprobarPrestamo.Text = "✅ Aprobar";
            this.btnAprobarPrestamo.UseVisualStyleBackColor = false;
            this.btnAprobarPrestamo.Click += new System.EventHandler(this.btnAprobarPrestamo_Click);
            // 
            // btnRechazarPrestamo
            // 
            this.btnRechazarPrestamo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnRechazarPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRechazarPrestamo.Enabled = false;
            this.btnRechazarPrestamo.FlatAppearance.BorderSize = 0;
            this.btnRechazarPrestamo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRechazarPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRechazarPrestamo.ForeColor = System.Drawing.Color.White;
            this.btnRechazarPrestamo.Location = new System.Drawing.Point(248, 8);
            this.btnRechazarPrestamo.Name = "btnRechazarPrestamo";
            this.btnRechazarPrestamo.Size = new System.Drawing.Size(95, 28);
            this.btnRechazarPrestamo.TabIndex = 2;
            this.btnRechazarPrestamo.Text = "❌ Rechazar";
            this.btnRechazarPrestamo.UseVisualStyleBackColor = false;
            this.btnRechazarPrestamo.Click += new System.EventHandler(this.btnRechazarPrestamo_Click);
            // 
            // btnPagarCuota
            // 
            this.btnPagarCuota.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnPagarCuota.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPagarCuota.Enabled = false;
            this.btnPagarCuota.FlatAppearance.BorderSize = 0;
            this.btnPagarCuota.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPagarCuota.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPagarCuota.ForeColor = System.Drawing.Color.White;
            this.btnPagarCuota.Location = new System.Drawing.Point(353, 8);
            this.btnPagarCuota.Name = "btnPagarCuota";
            this.btnPagarCuota.Size = new System.Drawing.Size(105, 28);
            this.btnPagarCuota.TabIndex = 3;
            this.btnPagarCuota.Text = "💰 Pagar Cuota";
            this.btnPagarCuota.UseVisualStyleBackColor = false;
            this.btnPagarCuota.Click += new System.EventHandler(this.btnPagarCuota_Click);
            // 
            // btnVerDetalles
            // 
            this.btnVerDetalles.BackColor = System.Drawing.Color.White;
            this.btnVerDetalles.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerDetalles.Enabled = false;
            this.btnVerDetalles.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnVerDetalles.FlatAppearance.BorderSize = 2;
            this.btnVerDetalles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerDetalles.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVerDetalles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnVerDetalles.Location = new System.Drawing.Point(468, 8);
            this.btnVerDetalles.Name = "btnVerDetalles";
            this.btnVerDetalles.Size = new System.Drawing.Size(105, 28);
            this.btnVerDetalles.TabIndex = 4;
            this.btnVerDetalles.Text = "👁️ Ver Detalles";
            this.btnVerDetalles.UseVisualStyleBackColor = false;
            this.btnVerDetalles.Click += new System.EventHandler(this.btnVerDetalles_Click);
            // 
            // btnGenerarCuotas
            // 
            this.btnGenerarCuotas.BackColor = System.Drawing.Color.White;
            this.btnGenerarCuotas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerarCuotas.Enabled = false;
            this.btnGenerarCuotas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnGenerarCuotas.FlatAppearance.BorderSize = 2;
            this.btnGenerarCuotas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerarCuotas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGenerarCuotas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnGenerarCuotas.Location = new System.Drawing.Point(583, 8);
            this.btnGenerarCuotas.Name = "btnGenerarCuotas";
            this.btnGenerarCuotas.Size = new System.Drawing.Size(125, 28);
            this.btnGenerarCuotas.TabIndex = 5;
            this.btnGenerarCuotas.Text = "📊 Generar Cuotas";
            this.btnGenerarCuotas.UseVisualStyleBackColor = false;
            this.btnGenerarCuotas.Click += new System.EventHandler(this.btnGenerarCuotas_Click);
            // 
            // btnGestionarTipos
            // 
            this.btnGestionarTipos.BackColor = System.Drawing.Color.White;
            this.btnGestionarTipos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGestionarTipos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnGestionarTipos.FlatAppearance.BorderSize = 2;
            this.btnGestionarTipos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGestionarTipos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGestionarTipos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnGestionarTipos.Location = new System.Drawing.Point(718, 8);
            this.btnGestionarTipos.Name = "btnGestionarTipos";
            this.btnGestionarTipos.Size = new System.Drawing.Size(155, 28);
            this.btnGestionarTipos.TabIndex = 6;
            this.btnGestionarTipos.Text = "⚙️ Gestionar Tipos";
            this.btnGestionarTipos.UseVisualStyleBackColor = false;
            this.btnGestionarTipos.Click += new System.EventHandler(this.btnGestionarTipos_Click);
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.dgvPrestamos);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 255);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelGrid.Size = new System.Drawing.Size(1100, 345);
            this.panelGrid.TabIndex = 4;
            // 
            // dgvPrestamos
            // 
            this.dgvPrestamos.AllowUserToAddRows = false;
            this.dgvPrestamos.AllowUserToDeleteRows = false;
            this.dgvPrestamos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrestamos.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrestamos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPrestamos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPrestamos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPrestamos.ColumnHeadersHeight = 38;
            this.dgvPrestamos.EnableHeadersVisualStyles = false;
            this.dgvPrestamos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvPrestamos.Location = new System.Drawing.Point(15, 8);
            this.dgvPrestamos.MultiSelect = false;
            this.dgvPrestamos.Name = "dgvPrestamos";
            this.dgvPrestamos.ReadOnly = true;
            this.dgvPrestamos.RowHeadersVisible = false;
            this.dgvPrestamos.RowTemplate.Height = 38;
            this.dgvPrestamos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestamos.Size = new System.Drawing.Size(1070, 329);
            this.dgvPrestamos.TabIndex = 0;
            this.dgvPrestamos.SelectionChanged += new System.EventHandler(this.dgvPrestamos_SelectionChanged);
            // 
            // FrmListarPrestamos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelAcciones);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelEstadisticas);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(1116, 639);
            this.Name = "FrmListarPrestamos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Préstamos";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmListarPrestamos_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelEstadisticas.ResumeLayout(false);
            this.cardStat1.ResumeLayout(false);
            this.cardStat1.PerformLayout();
            this.cardStat2.ResumeLayout(false);
            this.cardStat2.PerformLayout();
            this.cardStat3.ResumeLayout(false);
            this.cardStat3.PerformLayout();
            this.cardStat4.ResumeLayout(false);
            this.cardStat4.PerformLayout();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelAcciones.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelEstadisticas;
        private System.Windows.Forms.Panel cardStat1;
        private System.Windows.Forms.Label lblTotalPrestamos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel cardStat2;
        private System.Windows.Forms.Label lblPendientes;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel cardStat3;
        private System.Windows.Forms.Label lblAprobados;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel cardStat4;
        private System.Windows.Forms.Label lblMontoTotal;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtFiltroClienteID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbFiltroTipoPrestamo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbFiltroEstado;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpFiltroFechaDesde;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpFiltroFechaHasta;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiarFiltros;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Button btnNuevoPrestamo;
        private System.Windows.Forms.Button btnAprobarPrestamo;
        private System.Windows.Forms.Button btnRechazarPrestamo;
        private System.Windows.Forms.Button btnPagarCuota;
        private System.Windows.Forms.Button btnVerDetalles;
        private System.Windows.Forms.Button btnGenerarCuotas;
        private System.Windows.Forms.Button btnGestionarTipos;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dgvPrestamos;

        // Métodos Paint para bordes de cards
        private void CardStat_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var panel = sender as System.Windows.Forms.Panel;
            using (var pen = new System.Drawing.Pen(Presentacion.Utilidades.BankTheme.Primary, 4))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, panel.Height);
            }
        }

        private void CardStatWarning_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var panel = sender as System.Windows.Forms.Panel;
            using (var pen = new System.Drawing.Pen(Presentacion.Utilidades.BankTheme.Warning, 4))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, panel.Height);
            }
        }

        private void CardStatSuccess_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var panel = sender as System.Windows.Forms.Panel;
            using (var pen = new System.Drawing.Pen(Presentacion.Utilidades.BankTheme.Success, 4))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, panel.Height);
            }
        }

        private void CardStatInfo_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var panel = sender as System.Windows.Forms.Panel;
            using (var pen = new System.Drawing.Pen(Presentacion.Utilidades.BankTheme.Info, 4))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, panel.Height);
            }
        }
    }
}