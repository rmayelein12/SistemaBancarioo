namespace Presentacion.Tarjetas
{
    partial class FrmPagarCargoTarjeta
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.GroupBox groupBusqueda;
        private System.Windows.Forms.GroupBox groupInfoTarjeta;
        private System.Windows.Forms.GroupBox groupCargos;
        private System.Windows.Forms.GroupBox groupPago;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTarjetaID;
        private System.Windows.Forms.Button btnBuscarTarjeta;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblNumeroTarjeta;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblLimiteCredito;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblLimiteDisponible;
        private System.Windows.Forms.DataGridView dgvCargosPendientes;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTotalPendiente;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbCuentaPago;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbEmpleado;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpFechaPago;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtMontoAPagar;
        private System.Windows.Forms.Button btnPagarCargo;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.groupPago = new System.Windows.Forms.GroupBox();
            this.txtMontoAPagar = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.dtpFechaPago = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbEmpleado = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbCuentaPago = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupCargos = new System.Windows.Forms.GroupBox();
            this.lblTotalPendiente = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvCargosPendientes = new System.Windows.Forms.DataGridView();
            this.groupInfoTarjeta = new System.Windows.Forms.GroupBox();
            this.lblLimiteDisponible = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblLimiteCredito = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblNumeroTarjeta = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBusqueda = new System.Windows.Forms.GroupBox();
            this.btnBuscarTarjeta = new System.Windows.Forms.Button();
            this.txtTarjetaID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnPagarCargo = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelContenido.SuspendLayout();
            this.groupPago.SuspendLayout();
            this.groupCargos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCargosPendientes)).BeginInit();
            this.groupInfoTarjeta.SuspendLayout();
            this.groupBusqueda.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1100, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(209, 21);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "💳 Pagar Cargo de Tarjeta";
            // 
            // panelContenido
            // 
            this.panelContenido.AutoScroll = true;
            this.panelContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panelContenido.Controls.Add(this.groupPago);
            this.panelContenido.Controls.Add(this.groupCargos);
            this.panelContenido.Controls.Add(this.groupInfoTarjeta);
            this.panelContenido.Controls.Add(this.groupBusqueda);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(0, 50);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Padding = new System.Windows.Forms.Padding(20);
            this.panelContenido.Size = new System.Drawing.Size(1100, 582);
            this.panelContenido.TabIndex = 1;
            // 
            // groupPago
            // 
            this.groupPago.BackColor = System.Drawing.Color.White;
            this.groupPago.Controls.Add(this.txtMontoAPagar);
            this.groupPago.Controls.Add(this.label10);
            this.groupPago.Controls.Add(this.dtpFechaPago);
            this.groupPago.Controls.Add(this.label9);
            this.groupPago.Controls.Add(this.cmbSucursal);
            this.groupPago.Controls.Add(this.label8);
            this.groupPago.Controls.Add(this.cmbEmpleado);
            this.groupPago.Controls.Add(this.label7);
            this.groupPago.Controls.Add(this.cmbCuentaPago);
            this.groupPago.Controls.Add(this.label6);
            this.groupPago.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.groupPago.Location = new System.Drawing.Point(23, 437);
            this.groupPago.Name = "groupPago";
            this.groupPago.Padding = new System.Windows.Forms.Padding(15);
            this.groupPago.Size = new System.Drawing.Size(1054, 138);
            this.groupPago.TabIndex = 3;
            this.groupPago.TabStop = false;
            this.groupPago.Text = "💰 Datos del Pago";
            // 
            // txtMontoAPagar
            // 
            this.txtMontoAPagar.Enabled = false;
            this.txtMontoAPagar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMontoAPagar.Location = new System.Drawing.Point(743, 98);
            this.txtMontoAPagar.Name = "txtMontoAPagar";
            this.txtMontoAPagar.Size = new System.Drawing.Size(290, 25);
            this.txtMontoAPagar.TabIndex = 9;
            this.txtMontoAPagar.Text = "0.00";
            this.txtMontoAPagar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label10.Location = new System.Drawing.Point(743, 78);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(102, 15);
            this.label10.TabIndex = 8;
            this.label10.Text = "Monto a Pagar ($)";
            // 
            // dtpFechaPago
            // 
            this.dtpFechaPago.Enabled = false;
            this.dtpFechaPago.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaPago.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaPago.Location = new System.Drawing.Point(380, 98);
            this.dtpFechaPago.Name = "dtpFechaPago";
            this.dtpFechaPago.Size = new System.Drawing.Size(340, 25);
            this.dtpFechaPago.TabIndex = 7;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label9.Location = new System.Drawing.Point(380, 78);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 15);
            this.label9.TabIndex = 6;
            this.label9.Text = "Fecha de Pago";
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSucursal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(18, 98);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(340, 25);
            this.cmbSucursal.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label8.Location = new System.Drawing.Point(18, 78);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 15);
            this.label8.TabIndex = 4;
            this.label8.Text = "Sucursal *";
            // 
            // cmbEmpleado
            // 
            this.cmbEmpleado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmpleado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbEmpleado.FormattingEnabled = true;
            this.cmbEmpleado.Location = new System.Drawing.Point(380, 42);
            this.cmbEmpleado.Name = "cmbEmpleado";
            this.cmbEmpleado.Size = new System.Drawing.Size(653, 25);
            this.cmbEmpleado.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label7.Location = new System.Drawing.Point(380, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 15);
            this.label7.TabIndex = 2;
            this.label7.Text = "Empleado *";
            // 
            // cmbCuentaPago
            // 
            this.cmbCuentaPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCuentaPago.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCuentaPago.FormattingEnabled = true;
            this.cmbCuentaPago.Location = new System.Drawing.Point(18, 42);
            this.cmbCuentaPago.Name = "cmbCuentaPago";
            this.cmbCuentaPago.Size = new System.Drawing.Size(340, 25);
            this.cmbCuentaPago.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label6.Location = new System.Drawing.Point(18, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 15);
            this.label6.TabIndex = 0;
            this.label6.Text = "Cuenta de Pago *";
            // 
            // groupCargos
            // 
            this.groupCargos.BackColor = System.Drawing.Color.White;
            this.groupCargos.Controls.Add(this.lblTotalPendiente);
            this.groupCargos.Controls.Add(this.label5);
            this.groupCargos.Controls.Add(this.dgvCargosPendientes);
            this.groupCargos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupCargos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.groupCargos.Location = new System.Drawing.Point(23, 180);
            this.groupCargos.Name = "groupCargos";
            this.groupCargos.Padding = new System.Windows.Forms.Padding(15);
            this.groupCargos.Size = new System.Drawing.Size(1054, 251);
            this.groupCargos.TabIndex = 2;
            this.groupCargos.TabStop = false;
            this.groupCargos.Text = "📋 Cargos Pendientes";
            // 
            // lblTotalPendiente
            // 
            this.lblTotalPendiente.AutoSize = true;
            this.lblTotalPendiente.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalPendiente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.lblTotalPendiente.Location = new System.Drawing.Point(906, 220);
            this.lblTotalPendiente.Name = "lblTotalPendiente";
            this.lblTotalPendiente.Size = new System.Drawing.Size(61, 25);
            this.lblTotalPendiente.TabIndex = 2;
            this.lblTotalPendiente.Text = "$0.00";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label5.Location = new System.Drawing.Point(906, 200);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 15);
            this.label5.TabIndex = 1;
            this.label5.Text = "Total Pendiente:";
            // 
            // dgvCargosPendientes
            // 
            this.dgvCargosPendientes.AllowUserToAddRows = false;
            this.dgvCargosPendientes.AllowUserToDeleteRows = false;
            this.dgvCargosPendientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCargosPendientes.BackgroundColor = System.Drawing.Color.White;
            this.dgvCargosPendientes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCargosPendientes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCargosPendientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvCargosPendientes.ColumnHeadersHeight = 35;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCargosPendientes.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvCargosPendientes.EnableHeadersVisualStyles = false;
            this.dgvCargosPendientes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvCargosPendientes.Location = new System.Drawing.Point(18, 32);
            this.dgvCargosPendientes.MultiSelect = false;
            this.dgvCargosPendientes.Name = "dgvCargosPendientes";
            this.dgvCargosPendientes.ReadOnly = true;
            this.dgvCargosPendientes.RowHeadersVisible = false;
            this.dgvCargosPendientes.RowTemplate.Height = 35;
            this.dgvCargosPendientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCargosPendientes.Size = new System.Drawing.Size(1018, 165);
            this.dgvCargosPendientes.TabIndex = 0;
            this.dgvCargosPendientes.SelectionChanged += new System.EventHandler(this.dgvCargosPendientes_SelectionChanged);
            // 
            // groupInfoTarjeta
            // 
            this.groupInfoTarjeta.BackColor = System.Drawing.Color.White;
            this.groupInfoTarjeta.Controls.Add(this.lblLimiteDisponible);
            this.groupInfoTarjeta.Controls.Add(this.label4);
            this.groupInfoTarjeta.Controls.Add(this.lblLimiteCredito);
            this.groupInfoTarjeta.Controls.Add(this.label3);
            this.groupInfoTarjeta.Controls.Add(this.lblNumeroTarjeta);
            this.groupInfoTarjeta.Controls.Add(this.label2);
            this.groupInfoTarjeta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupInfoTarjeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.groupInfoTarjeta.Location = new System.Drawing.Point(23, 97);
            this.groupInfoTarjeta.Name = "groupInfoTarjeta";
            this.groupInfoTarjeta.Padding = new System.Windows.Forms.Padding(15);
            this.groupInfoTarjeta.Size = new System.Drawing.Size(1054, 77);
            this.groupInfoTarjeta.TabIndex = 1;
            this.groupInfoTarjeta.TabStop = false;
            this.groupInfoTarjeta.Text = "💳 Información de la Tarjeta";
            // 
            // lblLimiteDisponible
            // 
            this.lblLimiteDisponible.AutoSize = true;
            this.lblLimiteDisponible.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLimiteDisponible.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblLimiteDisponible.Location = new System.Drawing.Point(743, 42);
            this.lblLimiteDisponible.Name = "lblLimiteDisponible";
            this.lblLimiteDisponible.Size = new System.Drawing.Size(18, 21);
            this.lblLimiteDisponible.TabIndex = 5;
            this.lblLimiteDisponible.Text = "–";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label4.Location = new System.Drawing.Point(743, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 15);
            this.label4.TabIndex = 4;
            this.label4.Text = "Límite Disponible:";
            // 
            // lblLimiteCredito
            // 
            this.lblLimiteCredito.AutoSize = true;
            this.lblLimiteCredito.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLimiteCredito.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.lblLimiteCredito.Location = new System.Drawing.Point(380, 42);
            this.lblLimiteCredito.Name = "lblLimiteCredito";
            this.lblLimiteCredito.Size = new System.Drawing.Size(18, 21);
            this.lblLimiteCredito.TabIndex = 3;
            this.lblLimiteCredito.Text = "–";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label3.Location = new System.Drawing.Point(380, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Límite de Crédito:";
            // 
            // lblNumeroTarjeta
            // 
            this.lblNumeroTarjeta.AutoSize = true;
            this.lblNumeroTarjeta.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblNumeroTarjeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblNumeroTarjeta.Location = new System.Drawing.Point(18, 42);
            this.lblNumeroTarjeta.Name = "lblNumeroTarjeta";
            this.lblNumeroTarjeta.Size = new System.Drawing.Size(18, 19);
            this.lblNumeroTarjeta.TabIndex = 1;
            this.lblNumeroTarjeta.Text = "–";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label2.Location = new System.Drawing.Point(18, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "Número de Tarjeta:";
            // 
            // groupBusqueda
            // 
            this.groupBusqueda.BackColor = System.Drawing.Color.White;
            this.groupBusqueda.Controls.Add(this.btnBuscarTarjeta);
            this.groupBusqueda.Controls.Add(this.txtTarjetaID);
            this.groupBusqueda.Controls.Add(this.label1);
            this.groupBusqueda.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBusqueda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.groupBusqueda.Location = new System.Drawing.Point(23, 6);
            this.groupBusqueda.Name = "groupBusqueda";
            this.groupBusqueda.Padding = new System.Windows.Forms.Padding(15);
            this.groupBusqueda.Size = new System.Drawing.Size(1054, 85);
            this.groupBusqueda.TabIndex = 0;
            this.groupBusqueda.TabStop = false;
            this.groupBusqueda.Text = "🔍 Buscar Tarjeta";
            // 
            // btnBuscarTarjeta
            // 
            this.btnBuscarTarjeta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnBuscarTarjeta.FlatAppearance.BorderSize = 0;
            this.btnBuscarTarjeta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarTarjeta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscarTarjeta.ForeColor = System.Drawing.Color.White;
            this.btnBuscarTarjeta.Location = new System.Drawing.Point(330, 41);
            this.btnBuscarTarjeta.Name = "btnBuscarTarjeta";
            this.btnBuscarTarjeta.Size = new System.Drawing.Size(120, 28);
            this.btnBuscarTarjeta.TabIndex = 2;
            this.btnBuscarTarjeta.Text = "🔍 Buscar";
            this.btnBuscarTarjeta.UseVisualStyleBackColor = false;
            this.btnBuscarTarjeta.Click += new System.EventHandler(this.btnBuscarTarjeta_Click);
            // 
            // txtTarjetaID
            // 
            this.txtTarjetaID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTarjetaID.Location = new System.Drawing.Point(18, 42);
            this.txtTarjetaID.Name = "txtTarjetaID";
            this.txtTarjetaID.Size = new System.Drawing.Size(290, 25);
            this.txtTarjetaID.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label1.Location = new System.Drawing.Point(18, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID de la Tarjeta *";
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.White;
            this.panelBotones.Controls.Add(this.btnCancelar);
            this.panelBotones.Controls.Add(this.btnPagarCargo);
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Location = new System.Drawing.Point(0, 632);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.panelBotones.Size = new System.Drawing.Size(1100, 60);
            this.panelBotones.TabIndex = 2;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnCancelar.FlatAppearance.BorderSize = 2;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCancelar.Location = new System.Drawing.Point(932, 15);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(145, 35);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnPagarCargo
            // 
            this.btnPagarCargo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnPagarCargo.Enabled = false;
            this.btnPagarCargo.FlatAppearance.BorderSize = 0;
            this.btnPagarCargo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPagarCargo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPagarCargo.ForeColor = System.Drawing.Color.White;
            this.btnPagarCargo.Location = new System.Drawing.Point(766, 15);
            this.btnPagarCargo.Name = "btnPagarCargo";
            this.btnPagarCargo.Size = new System.Drawing.Size(145, 35);
            this.btnPagarCargo.TabIndex = 0;
            this.btnPagarCargo.Text = "💰 Realizar Pago";
            this.btnPagarCargo.UseVisualStyleBackColor = false;
            this.btnPagarCargo.Click += new System.EventHandler(this.btnPagarCargo_Click);
            // 
            // FrmPagarCargoTarjeta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 692);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelBotones);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPagarCargoTarjeta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pagar Cargo de Tarjeta";
            this.Load += new System.EventHandler(this.FrmPagarCargoTarjeta_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContenido.ResumeLayout(false);
            this.groupPago.ResumeLayout(false);
            this.groupPago.PerformLayout();
            this.groupCargos.ResumeLayout(false);
            this.groupCargos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCargosPendientes)).EndInit();
            this.groupInfoTarjeta.ResumeLayout(false);
            this.groupInfoTarjeta.PerformLayout();
            this.groupBusqueda.ResumeLayout(false);
            this.groupBusqueda.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}