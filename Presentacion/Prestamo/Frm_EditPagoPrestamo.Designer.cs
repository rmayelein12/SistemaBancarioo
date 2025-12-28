namespace Presentacion.Prestamos
{
    partial class Frm_EditPagoPrestamo
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.GroupBox groupDatosCuota;
        private System.Windows.Forms.GroupBox groupMontos;
        private System.Windows.Forms.GroupBox groupPago;
        private System.Windows.Forms.GroupBox groupEstadoMora;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPagoID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBoxPrestamo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNumeroCuota;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpFechaVencimiento;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMontoCapital;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMontoInteres;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMontoTotal;
        private System.Windows.Forms.CheckBox chkFechaPago;
        private System.Windows.Forms.DateTimePicker dtpFechaPago;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMontoPagado;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox comboBoxEstado;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtDiasVencimiento;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtMoraAcumulada;
        private System.Windows.Forms.Button btnCalcularMora;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.groupDatosCuota = new System.Windows.Forms.GroupBox();
            this.dtpFechaVencimiento = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNumeroCuota = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBoxPrestamo = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPagoID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupMontos = new System.Windows.Forms.GroupBox();
            this.txtMontoTotal = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMontoInteres = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMontoCapital = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupPago = new System.Windows.Forms.GroupBox();
            this.txtMontoPagado = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpFechaPago = new System.Windows.Forms.DateTimePicker();
            this.chkFechaPago = new System.Windows.Forms.CheckBox();
            this.groupEstadoMora = new System.Windows.Forms.GroupBox();
            this.btnCalcularMora = new System.Windows.Forms.Button();
            this.txtMoraAcumulada = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtDiasVencimiento = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.comboBoxEstado = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelContenido.SuspendLayout();
            this.groupDatosCuota.SuspendLayout();
            this.groupMontos.SuspendLayout();
            this.groupPago.SuspendLayout();
            this.groupEstadoMora.SuspendLayout();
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
            this.panelHeader.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.panelHeader.Size = new System.Drawing.Size(900, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(233, 21);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📝 Editar Pago de Préstamo";
            // 
            // panelContenido
            // 
            this.panelContenido.AutoScroll = true;
            this.panelContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panelContenido.Controls.Add(this.groupEstadoMora);
            this.panelContenido.Controls.Add(this.groupPago);
            this.panelContenido.Controls.Add(this.groupMontos);
            this.panelContenido.Controls.Add(this.groupDatosCuota);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(0, 50);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Padding = new System.Windows.Forms.Padding(20);
            this.panelContenido.Size = new System.Drawing.Size(900, 550);
            this.panelContenido.TabIndex = 1;
            // 
            // groupDatosCuota
            // 
            this.groupDatosCuota.BackColor = System.Drawing.Color.White;
            this.groupDatosCuota.Controls.Add(this.dtpFechaVencimiento);
            this.groupDatosCuota.Controls.Add(this.label4);
            this.groupDatosCuota.Controls.Add(this.txtNumeroCuota);
            this.groupDatosCuota.Controls.Add(this.label3);
            this.groupDatosCuota.Controls.Add(this.comboBoxPrestamo);
            this.groupDatosCuota.Controls.Add(this.label2);
            this.groupDatosCuota.Controls.Add(this.txtPagoID);
            this.groupDatosCuota.Controls.Add(this.label1);
            this.groupDatosCuota.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupDatosCuota.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.groupDatosCuota.Location = new System.Drawing.Point(23, 23);
            this.groupDatosCuota.Name = "groupDatosCuota";
            this.groupDatosCuota.Padding = new System.Windows.Forms.Padding(15);
            this.groupDatosCuota.Size = new System.Drawing.Size(854, 120);
            this.groupDatosCuota.TabIndex = 0;
            this.groupDatosCuota.TabStop = false;
            this.groupDatosCuota.Text = "📋 Datos de la Cuota";
            // 
            // dtpFechaVencimiento
            // 
            this.dtpFechaVencimiento.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaVencimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaVencimiento.Location = new System.Drawing.Point(594, 68);
            this.dtpFechaVencimiento.Name = "dtpFechaVencimiento";
            this.dtpFechaVencimiento.Size = new System.Drawing.Size(240, 23);
            this.dtpFechaVencimiento.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label4.Location = new System.Drawing.Point(594, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "Fecha de Vencimiento";
            // 
            // txtNumeroCuota
            // 
            this.txtNumeroCuota.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNumeroCuota.Location = new System.Drawing.Point(327, 68);
            this.txtNumeroCuota.Name = "txtNumeroCuota";
            this.txtNumeroCuota.Size = new System.Drawing.Size(240, 23);
            this.txtNumeroCuota.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label3.Location = new System.Drawing.Point(327, 48);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Número de Cuota *";
            // 
            // comboBoxPrestamo
            // 
            this.comboBoxPrestamo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxPrestamo.FormattingEnabled = true;
            this.comboBoxPrestamo.Location = new System.Drawing.Point(327, 68);
            this.comboBoxPrestamo.Name = "comboBoxPrestamo";
            this.comboBoxPrestamo.Size = new System.Drawing.Size(507, 23);
            this.comboBoxPrestamo.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label2.Location = new System.Drawing.Point(327, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Préstamo *";
            // 
            // txtPagoID
            // 
            this.txtPagoID.Enabled = false;
            this.txtPagoID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPagoID.Location = new System.Drawing.Point(18, 68);
            this.txtPagoID.Name = "txtPagoID";
            this.txtPagoID.ReadOnly = true;
            this.txtPagoID.Size = new System.Drawing.Size(240, 23);
            this.txtPagoID.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label1.Location = new System.Drawing.Point(18, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // groupMontos
            // 
            this.groupMontos.BackColor = System.Drawing.Color.White;
            this.groupMontos.Controls.Add(this.txtMontoTotal);
            this.groupMontos.Controls.Add(this.label7);
            this.groupMontos.Controls.Add(this.txtMontoInteres);
            this.groupMontos.Controls.Add(this.label6);
            this.groupMontos.Controls.Add(this.txtMontoCapital);
            this.groupMontos.Controls.Add(this.label5);
            this.groupMontos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupMontos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.groupMontos.Location = new System.Drawing.Point(23, 158);
            this.groupMontos.Name = "groupMontos";
            this.groupMontos.Padding = new System.Windows.Forms.Padding(15);
            this.groupMontos.Size = new System.Drawing.Size(854, 100);
            this.groupMontos.TabIndex = 1;
            this.groupMontos.TabStop = false;
            this.groupMontos.Text = "💰 Montos de la Cuota";
            // 
            // txtMontoTotal
            // 
            this.txtMontoTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.txtMontoTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtMontoTotal.Location = new System.Drawing.Point(594, 48);
            this.txtMontoTotal.Name = "txtMontoTotal";
            this.txtMontoTotal.ReadOnly = true;
            this.txtMontoTotal.Size = new System.Drawing.Size(240, 23);
            this.txtMontoTotal.TabIndex = 5;
            this.txtMontoTotal.Text = "0.00";
            this.txtMontoTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.label7.Location = new System.Drawing.Point(594, 28);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 15);
            this.label7.TabIndex = 4;
            this.label7.Text = "Monto Total";
            // 
            // txtMontoInteres
            // 
            this.txtMontoInteres.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMontoInteres.Location = new System.Drawing.Point(327, 48);
            this.txtMontoInteres.Name = "txtMontoInteres";
            this.txtMontoInteres.Size = new System.Drawing.Size(240, 23);
            this.txtMontoInteres.TabIndex = 3;
            this.txtMontoInteres.Text = "0.00";
            this.txtMontoInteres.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMontoInteres.TextChanged += new System.EventHandler(this.txtMontoInteres_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label6.Location = new System.Drawing.Point(327, 28);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 15);
            this.label6.TabIndex = 2;
            this.label6.Text = "Monto Interés ($)";
            // 
            // txtMontoCapital
            // 
            this.txtMontoCapital.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMontoCapital.Location = new System.Drawing.Point(18, 48);
            this.txtMontoCapital.Name = "txtMontoCapital";
            this.txtMontoCapital.Size = new System.Drawing.Size(240, 23);
            this.txtMontoCapital.TabIndex = 1;
            this.txtMontoCapital.Text = "0.00";
            this.txtMontoCapital.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMontoCapital.TextChanged += new System.EventHandler(this.txtMontoCapital_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label5.Location = new System.Drawing.Point(18, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "Monto Capital ($)";
            // 
            // groupPago
            // 
            this.groupPago.BackColor = System.Drawing.Color.White;
            this.groupPago.Controls.Add(this.txtMontoPagado);
            this.groupPago.Controls.Add(this.label8);
            this.groupPago.Controls.Add(this.dtpFechaPago);
            this.groupPago.Controls.Add(this.chkFechaPago);
            this.groupPago.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.groupPago.Location = new System.Drawing.Point(23, 273);
            this.groupPago.Name = "groupPago";
            this.groupPago.Padding = new System.Windows.Forms.Padding(15);
            this.groupPago.Size = new System.Drawing.Size(854, 100);
            this.groupPago.TabIndex = 2;
            this.groupPago.TabStop = false;
            this.groupPago.Text = "💳 Información de Pago";
            // 
            // txtMontoPagado
            // 
            this.txtMontoPagado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMontoPagado.Location = new System.Drawing.Point(18, 48);
            this.txtMontoPagado.Name = "txtMontoPagado";
            this.txtMontoPagado.Size = new System.Drawing.Size(240, 23);
            this.txtMontoPagado.TabIndex = 3;
            this.txtMontoPagado.Text = "0.00";
            this.txtMontoPagado.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label8.Location = new System.Drawing.Point(18, 28);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(104, 15);
            this.label8.TabIndex = 2;
            this.label8.Text = "Monto Pagado ($)";
            // 
            // dtpFechaPago
            // 
            this.dtpFechaPago.Enabled = false;
            this.dtpFechaPago.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaPago.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaPago.Location = new System.Drawing.Point(594, 48);
            this.dtpFechaPago.Name = "dtpFechaPago";
            this.dtpFechaPago.Size = new System.Drawing.Size(240, 23);
            this.dtpFechaPago.TabIndex = 1;
            // 
            // chkFechaPago
            // 
            this.chkFechaPago.AutoSize = true;
            this.chkFechaPago.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkFechaPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.chkFechaPago.Location = new System.Drawing.Point(594, 28);
            this.chkFechaPago.Name = "chkFechaPago";
            this.chkFechaPago.Size = new System.Drawing.Size(103, 19);
            this.chkFechaPago.TabIndex = 0;
            this.chkFechaPago.Text = "Fecha de Pago";
            this.chkFechaPago.UseVisualStyleBackColor = true;
            this.chkFechaPago.CheckedChanged += new System.EventHandler(this.chkFechaPago_CheckedChanged);
            // 
            // groupEstadoMora
            // 
            this.groupEstadoMora.BackColor = System.Drawing.Color.White;
            this.groupEstadoMora.Controls.Add(this.btnCalcularMora);
            this.groupEstadoMora.Controls.Add(this.txtMoraAcumulada);
            this.groupEstadoMora.Controls.Add(this.label11);
            this.groupEstadoMora.Controls.Add(this.txtDiasVencimiento);
            this.groupEstadoMora.Controls.Add(this.label10);
            this.groupEstadoMora.Controls.Add(this.comboBoxEstado);
            this.groupEstadoMora.Controls.Add(this.label9);
            this.groupEstadoMora.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupEstadoMora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.groupEstadoMora.Location = new System.Drawing.Point(23, 388);
            this.groupEstadoMora.Name = "groupEstadoMora";
            this.groupEstadoMora.Padding = new System.Windows.Forms.Padding(15);
            this.groupEstadoMora.Size = new System.Drawing.Size(854, 130);
            this.groupEstadoMora.TabIndex = 3;
            this.groupEstadoMora.TabStop = false;
            this.groupEstadoMora.Text = "⚠️ Estado y Mora";
            // 
            // btnCalcularMora
            // 
            this.btnCalcularMora.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnCalcularMora.FlatAppearance.BorderSize = 0;
            this.btnCalcularMora.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcularMora.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalcularMora.ForeColor = System.Drawing.Color.White;
            this.btnCalcularMora.Location = new System.Drawing.Point(594, 75);
            this.btnCalcularMora.Name = "btnCalcularMora";
            this.btnCalcularMora.Size = new System.Drawing.Size(240, 32);
            this.btnCalcularMora.TabIndex = 6;
            this.btnCalcularMora.Text = "🧮 Calcular Mora Automática";
            this.btnCalcularMora.UseVisualStyleBackColor = false;
            this.btnCalcularMora.Click += new System.EventHandler(this.btnCalcularMora_Click);
            // 
            // txtMoraAcumulada
            // 
            this.txtMoraAcumulada.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMoraAcumulada.Location = new System.Drawing.Point(327, 75);
            this.txtMoraAcumulada.Name = "txtMoraAcumulada";
            this.txtMoraAcumulada.Size = new System.Drawing.Size(240, 23);
            this.txtMoraAcumulada.TabIndex = 5;
            this.txtMoraAcumulada.Text = "0.00";
            this.txtMoraAcumulada.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label11.Location = new System.Drawing.Point(327, 55);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(125, 15);
            this.label11.TabIndex = 4;
            this.label11.Text = "Mora Acumulada ($)";
            // 
            // txtDiasVencimiento
            // 
            this.txtDiasVencimiento.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDiasVencimiento.Location = new System.Drawing.Point(18, 75);
            this.txtDiasVencimiento.Name = "txtDiasVencimiento";
            this.txtDiasVencimiento.Size = new System.Drawing.Size(240, 23);
            this.txtDiasVencimiento.TabIndex = 3;
            this.txtDiasVencimiento.Text = "0";
            this.txtDiasVencimiento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label10.Location = new System.Drawing.Point(18, 55);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(110, 15);
            this.label10.TabIndex = 2;
            this.label10.Text = "Días de Vencimiento";
            // 
            // comboBoxEstado
            // 
            this.comboBoxEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxEstado.FormattingEnabled = true;
            this.comboBoxEstado.Location = new System.Drawing.Point(18, 48);
            this.comboBoxEstado.Name = "comboBoxEstado";
            this.comboBoxEstado.Size = new System.Drawing.Size(240, 23);
            this.comboBoxEstado.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label9.Location = new System.Drawing.Point(18, 28);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 15);
            this.label9.TabIndex = 0;
            this.label9.Text = "Estado *";
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.White;
            this.panelBotones.Controls.Add(this.btnCancelar);
            this.panelBotones.Controls.Add(this.btnGuardar);
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Location = new System.Drawing.Point(0, 600);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.panelBotones.Size = new System.Drawing.Size(900, 60);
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
            this.btnCancelar.Location = new System.Drawing.Point(732, 15);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(145, 35);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(566, 15);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(145, 35);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // Frm_EditPagoPrestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 660);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelBotones);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frm_EditPagoPrestamo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Editar Pago de Préstamo";
            this.Load += new System.EventHandler(this.Frm_EditPagoPrestamo_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContenido.ResumeLayout(false);
            this.groupDatosCuota.ResumeLayout(false);
            this.groupDatosCuota.PerformLayout();
            this.groupMontos.ResumeLayout(false);
            this.groupMontos.PerformLayout();
            this.groupPago.ResumeLayout(false);
            this.groupPago.PerformLayout();
            this.groupEstadoMora.ResumeLayout(false);
            this.groupEstadoMora.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}