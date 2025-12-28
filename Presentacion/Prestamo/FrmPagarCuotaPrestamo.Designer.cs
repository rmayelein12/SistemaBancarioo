namespace Presentacion.Prestamos
{
    partial class FrmPagarCuotaPrestamo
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

        private void InitializeComponent()
        {
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnPagarCuota = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.gbxPago = new System.Windows.Forms.GroupBox();
            this.dtpFechaPago = new System.Windows.Forms.DateTimePicker();
            this.lblFechaPago = new System.Windows.Forms.Label();
            this.txtMontoAPagar = new System.Windows.Forms.TextBox();
            this.lblMontoAPagarLabel = new System.Windows.Forms.Label();
            this.gbxTransaccion = new System.Windows.Forms.GroupBox();
            this.cmbEmpleado = new System.Windows.Forms.ComboBox();
            this.lblEmpleado = new System.Windows.Forms.Label();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.lblSucursal = new System.Windows.Forms.Label();
            this.gbxCuenta = new System.Windows.Forms.GroupBox();
            this.cmbCuentaOrigen = new System.Windows.Forms.ComboBox();
            this.lblCuentaOrigenLabel = new System.Windows.Forms.Label();
            this.gbxDatosPrestamo = new System.Windows.Forms.GroupBox();
            this.lblMontoPrestamo = new System.Windows.Forms.Label();
            this.lblMontoInfo = new System.Windows.Forms.Label();
            this.lblCliente = new System.Windows.Forms.Label();
            this.lblClienteLabel = new System.Windows.Forms.Label();
            this.gbxBuscarPrestamo = new System.Windows.Forms.GroupBox();
            this.btnBuscarPrestamo = new System.Windows.Forms.Button();
            this.txtPrestamoID = new System.Windows.Forms.TextBox();
            this.lblPrestamoID = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pnlPrincipal.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.gbxPago.SuspendLayout();
            this.gbxTransaccion.SuspendLayout();
            this.gbxCuenta.SuspendLayout();
            this.gbxDatosPrestamo.SuspendLayout();
            this.gbxBuscarPrestamo.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.AutoScroll = true;
            this.pnlPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlPrincipal.Controls.Add(this.pnlBotones);
            this.pnlPrincipal.Controls.Add(this.gbxPago);
            this.pnlPrincipal.Controls.Add(this.gbxTransaccion);
            this.pnlPrincipal.Controls.Add(this.gbxCuenta);
            this.pnlPrincipal.Controls.Add(this.gbxDatosPrestamo);
            this.pnlPrincipal.Controls.Add(this.gbxBuscarPrestamo);
            this.pnlPrincipal.Controls.Add(this.pnlEncabezado);
            this.pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPrincipal.Location = new System.Drawing.Point(0, 0);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(671, 650);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // pnlBotones
            // 
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlBotones.Controls.Add(this.btnPagarCuota);
            this.pnlBotones.Controls.Add(this.btnCancelar);
            this.pnlBotones.Location = new System.Drawing.Point(12, 570);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Padding = new System.Windows.Forms.Padding(15);
            this.pnlBotones.Size = new System.Drawing.Size(651, 70);
            this.pnlBotones.TabIndex = 6;
            // 
            // btnPagarCuota
            // 
            this.btnPagarCuota.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnPagarCuota.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPagarCuota.Enabled = false;
            this.btnPagarCuota.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPagarCuota.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPagarCuota.ForeColor = System.Drawing.Color.White;
            this.btnPagarCuota.Location = new System.Drawing.Point(15, 15);
            this.btnPagarCuota.Name = "btnPagarCuota";
            this.btnPagarCuota.Size = new System.Drawing.Size(180, 40);
            this.btnPagarCuota.TabIndex = 0;
            this.btnPagarCuota.Text = "✓ Pagar Cuota";
            this.btnPagarCuota.UseVisualStyleBackColor = false;
            this.btnPagarCuota.Click += new System.EventHandler(this.btnPagarCuota_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(210, 15);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(140, 40);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "✕ Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // gbxPago
            // 
            this.gbxPago.BackColor = System.Drawing.Color.White;
            this.gbxPago.Controls.Add(this.dtpFechaPago);
            this.gbxPago.Controls.Add(this.lblFechaPago);
            this.gbxPago.Controls.Add(this.txtMontoAPagar);
            this.gbxPago.Controls.Add(this.lblMontoAPagarLabel);
            this.gbxPago.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbxPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.gbxPago.Location = new System.Drawing.Point(12, 475);
            this.gbxPago.Name = "gbxPago";
            this.gbxPago.Padding = new System.Windows.Forms.Padding(10);
            this.gbxPago.Size = new System.Drawing.Size(651, 90);
            this.gbxPago.TabIndex = 5;
            this.gbxPago.TabStop = false;
            this.gbxPago.Text = "Detalles del Pago";
            // 
            // dtpFechaPago
            // 
            this.dtpFechaPago.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaPago.Location = new System.Drawing.Point(200, 48);
            this.dtpFechaPago.Name = "dtpFechaPago";
            this.dtpFechaPago.Size = new System.Drawing.Size(150, 25);
            this.dtpFechaPago.TabIndex = 3;
            // 
            // lblFechaPago
            // 
            this.lblFechaPago.AutoSize = true;
            this.lblFechaPago.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblFechaPago.Location = new System.Drawing.Point(200, 30);
            this.lblFechaPago.Name = "lblFechaPago";
            this.lblFechaPago.Size = new System.Drawing.Size(87, 15);
            this.lblFechaPago.TabIndex = 2;
            this.lblFechaPago.Text = "Fecha de Pago:";
            // 
            // txtMontoAPagar
            // 
            this.txtMontoAPagar.Enabled = false;
            this.txtMontoAPagar.Location = new System.Drawing.Point(15, 48);
            this.txtMontoAPagar.Name = "txtMontoAPagar";
            this.txtMontoAPagar.Size = new System.Drawing.Size(150, 25);
            this.txtMontoAPagar.TabIndex = 1;
            // 
            // lblMontoAPagarLabel
            // 
            this.lblMontoAPagarLabel.AutoSize = true;
            this.lblMontoAPagarLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMontoAPagarLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblMontoAPagarLabel.Location = new System.Drawing.Point(15, 30);
            this.lblMontoAPagarLabel.Name = "lblMontoAPagarLabel";
            this.lblMontoAPagarLabel.Size = new System.Drawing.Size(88, 15);
            this.lblMontoAPagarLabel.TabIndex = 0;
            this.lblMontoAPagarLabel.Text = "Monto a Pagar:";
            // 
            // gbxTransaccion
            // 
            this.gbxTransaccion.BackColor = System.Drawing.Color.White;
            this.gbxTransaccion.Controls.Add(this.cmbEmpleado);
            this.gbxTransaccion.Controls.Add(this.lblEmpleado);
            this.gbxTransaccion.Controls.Add(this.cmbSucursal);
            this.gbxTransaccion.Controls.Add(this.lblSucursal);
            this.gbxTransaccion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbxTransaccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.gbxTransaccion.Location = new System.Drawing.Point(12, 380);
            this.gbxTransaccion.Name = "gbxTransaccion";
            this.gbxTransaccion.Padding = new System.Windows.Forms.Padding(10);
            this.gbxTransaccion.Size = new System.Drawing.Size(651, 90);
            this.gbxTransaccion.TabIndex = 4;
            this.gbxTransaccion.TabStop = false;
            this.gbxTransaccion.Text = "Datos de Transacción";
            // 
            // cmbEmpleado
            // 
            this.cmbEmpleado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmpleado.FormattingEnabled = true;
            this.cmbEmpleado.Location = new System.Drawing.Point(15, 48);
            this.cmbEmpleado.Name = "cmbEmpleado";
            this.cmbEmpleado.Size = new System.Drawing.Size(300, 25);
            this.cmbEmpleado.TabIndex = 1;
            // 
            // lblEmpleado
            // 
            this.lblEmpleado.AutoSize = true;
            this.lblEmpleado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmpleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblEmpleado.Location = new System.Drawing.Point(15, 30);
            this.lblEmpleado.Name = "lblEmpleado";
            this.lblEmpleado.Size = new System.Drawing.Size(63, 15);
            this.lblEmpleado.TabIndex = 0;
            this.lblEmpleado.Text = "Empleado:";
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(335, 48);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(300, 25);
            this.cmbSucursal.TabIndex = 3;
            // 
            // lblSucursal
            // 
            this.lblSucursal.AutoSize = true;
            this.lblSucursal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSucursal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblSucursal.Location = new System.Drawing.Point(335, 30);
            this.lblSucursal.Name = "lblSucursal";
            this.lblSucursal.Size = new System.Drawing.Size(54, 15);
            this.lblSucursal.TabIndex = 2;
            this.lblSucursal.Text = "Sucursal:";
            // 
            // gbxCuenta
            // 
            this.gbxCuenta.BackColor = System.Drawing.Color.White;
            this.gbxCuenta.Controls.Add(this.cmbCuentaOrigen);
            this.gbxCuenta.Controls.Add(this.lblCuentaOrigenLabel);
            this.gbxCuenta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbxCuenta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.gbxCuenta.Location = new System.Drawing.Point(12, 290);
            this.gbxCuenta.Name = "gbxCuenta";
            this.gbxCuenta.Padding = new System.Windows.Forms.Padding(10);
            this.gbxCuenta.Size = new System.Drawing.Size(651, 85);
            this.gbxCuenta.TabIndex = 3;
            this.gbxCuenta.TabStop = false;
            this.gbxCuenta.Text = "Cuenta de Origen";
            this.gbxCuenta.Enter += new System.EventHandler(this.gbxCuenta_Enter);
            // 
            // cmbCuentaOrigen
            // 
            this.cmbCuentaOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCuentaOrigen.FormattingEnabled = true;
            this.cmbCuentaOrigen.Location = new System.Drawing.Point(15, 48);
            this.cmbCuentaOrigen.Name = "cmbCuentaOrigen";
            this.cmbCuentaOrigen.Size = new System.Drawing.Size(380, 25);
            this.cmbCuentaOrigen.TabIndex = 1;
            // 
            // lblCuentaOrigenLabel
            // 
            this.lblCuentaOrigenLabel.AutoSize = true;
            this.lblCuentaOrigenLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCuentaOrigenLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblCuentaOrigenLabel.Location = new System.Drawing.Point(15, 30);
            this.lblCuentaOrigenLabel.Name = "lblCuentaOrigenLabel";
            this.lblCuentaOrigenLabel.Size = new System.Drawing.Size(111, 15);
            this.lblCuentaOrigenLabel.TabIndex = 0;
            this.lblCuentaOrigenLabel.Text = "Seleccionar Cuenta:";
            // 
            // gbxDatosPrestamo
            // 
            this.gbxDatosPrestamo.BackColor = System.Drawing.Color.White;
            this.gbxDatosPrestamo.Controls.Add(this.lblMontoPrestamo);
            this.gbxDatosPrestamo.Controls.Add(this.lblMontoInfo);
            this.gbxDatosPrestamo.Controls.Add(this.lblCliente);
            this.gbxDatosPrestamo.Controls.Add(this.lblClienteLabel);
            this.gbxDatosPrestamo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbxDatosPrestamo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.gbxDatosPrestamo.Location = new System.Drawing.Point(12, 170);
            this.gbxDatosPrestamo.Name = "gbxDatosPrestamo";
            this.gbxDatosPrestamo.Padding = new System.Windows.Forms.Padding(10);
            this.gbxDatosPrestamo.Size = new System.Drawing.Size(651, 115);
            this.gbxDatosPrestamo.TabIndex = 2;
            this.gbxDatosPrestamo.TabStop = false;
            this.gbxDatosPrestamo.Text = "Datos del Préstamo";
            this.gbxDatosPrestamo.Enter += new System.EventHandler(this.gbxDatosPrestamo_Enter);
            // 
            // lblMontoPrestamo
            // 
            this.lblMontoPrestamo.AutoSize = true;
            this.lblMontoPrestamo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMontoPrestamo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.lblMontoPrestamo.Location = new System.Drawing.Point(15, 75);
            this.lblMontoPrestamo.Name = "lblMontoPrestamo";
            this.lblMontoPrestamo.Size = new System.Drawing.Size(49, 20);
            this.lblMontoPrestamo.TabIndex = 3;
            this.lblMontoPrestamo.Text = "$0.00";
            // 
            // lblMontoInfo
            // 
            this.lblMontoInfo.AutoSize = true;
            this.lblMontoInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMontoInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblMontoInfo.Location = new System.Drawing.Point(15, 60);
            this.lblMontoInfo.Name = "lblMontoInfo";
            this.lblMontoInfo.Size = new System.Drawing.Size(75, 15);
            this.lblMontoInfo.TabIndex = 2;
            this.lblMontoInfo.Text = "Monto Total:";
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblCliente.Location = new System.Drawing.Point(75, 30);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(120, 19);
            this.lblCliente.TabIndex = 1;
            this.lblCliente.Text = "No seleccionado";
            // 
            // lblClienteLabel
            // 
            this.lblClienteLabel.AutoSize = true;
            this.lblClienteLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblClienteLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblClienteLabel.Location = new System.Drawing.Point(15, 30);
            this.lblClienteLabel.Name = "lblClienteLabel";
            this.lblClienteLabel.Size = new System.Drawing.Size(47, 15);
            this.lblClienteLabel.TabIndex = 0;
            this.lblClienteLabel.Text = "Cliente:";
            // 
            // gbxBuscarPrestamo
            // 
            this.gbxBuscarPrestamo.BackColor = System.Drawing.Color.White;
            this.gbxBuscarPrestamo.Controls.Add(this.btnBuscarPrestamo);
            this.gbxBuscarPrestamo.Controls.Add(this.txtPrestamoID);
            this.gbxBuscarPrestamo.Controls.Add(this.lblPrestamoID);
            this.gbxBuscarPrestamo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbxBuscarPrestamo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.gbxBuscarPrestamo.Location = new System.Drawing.Point(12, 90);
            this.gbxBuscarPrestamo.Name = "gbxBuscarPrestamo";
            this.gbxBuscarPrestamo.Padding = new System.Windows.Forms.Padding(10);
            this.gbxBuscarPrestamo.Size = new System.Drawing.Size(651, 75);
            this.gbxBuscarPrestamo.TabIndex = 1;
            this.gbxBuscarPrestamo.TabStop = false;
            this.gbxBuscarPrestamo.Text = "Buscar Préstamo";
            // 
            // btnBuscarPrestamo
            // 
            this.btnBuscarPrestamo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.btnBuscarPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarPrestamo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscarPrestamo.ForeColor = System.Drawing.Color.White;
            this.btnBuscarPrestamo.Location = new System.Drawing.Point(180, 32);
            this.btnBuscarPrestamo.Name = "btnBuscarPrestamo";
            this.btnBuscarPrestamo.Size = new System.Drawing.Size(120, 30);
            this.btnBuscarPrestamo.TabIndex = 2;
            this.btnBuscarPrestamo.Text = "🔍 Buscar";
            this.btnBuscarPrestamo.UseVisualStyleBackColor = false;
            this.btnBuscarPrestamo.Click += new System.EventHandler(this.btnBuscarPrestamo_Click);
            // 
            // txtPrestamoID
            // 
            this.txtPrestamoID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrestamoID.Location = new System.Drawing.Point(15, 35);
            this.txtPrestamoID.Name = "txtPrestamoID";
            this.txtPrestamoID.Size = new System.Drawing.Size(150, 25);
            this.txtPrestamoID.TabIndex = 1;
            // 
            // lblPrestamoID
            // 
            this.lblPrestamoID.AutoSize = true;
            this.lblPrestamoID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrestamoID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblPrestamoID.Location = new System.Drawing.Point(15, 17);
            this.lblPrestamoID.Name = "lblPrestamoID";
            this.lblPrestamoID.Size = new System.Drawing.Size(90, 15);
            this.lblPrestamoID.TabIndex = 0;
            this.lblPrestamoID.Text = "ID de Préstamo:";
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(671, 80);
            this.pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(352, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "PAGAR CUOTA DE PRÉSTAMO";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(200)))), ((int)(((byte)(240)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 45);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(272, 19);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Registre el pago de una cuota de préstamo";
            // 
            // FrmPagarCuotaPrestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(671, 650);
            this.Controls.Add(this.pnlPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmPagarCuotaPrestamo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pagar Cuota de Préstamo";
            this.Load += new System.EventHandler(this.FrmPagarCuotaPrestamo_Load);
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlBotones.ResumeLayout(false);
            this.gbxPago.ResumeLayout(false);
            this.gbxPago.PerformLayout();
            this.gbxTransaccion.ResumeLayout(false);
            this.gbxTransaccion.PerformLayout();
            this.gbxCuenta.ResumeLayout(false);
            this.gbxCuenta.PerformLayout();
            this.gbxDatosPrestamo.ResumeLayout(false);
            this.gbxDatosPrestamo.PerformLayout();
            this.gbxBuscarPrestamo.ResumeLayout(false);
            this.gbxBuscarPrestamo.PerformLayout();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.GroupBox gbxBuscarPrestamo;
        private System.Windows.Forms.GroupBox gbxDatosPrestamo;
        private System.Windows.Forms.GroupBox gbxCuenta;
        private System.Windows.Forms.GroupBox gbxTransaccion;
        private System.Windows.Forms.GroupBox gbxPago;
        private System.Windows.Forms.TextBox txtPrestamoID;
        private System.Windows.Forms.TextBox txtMontoAPagar;
        private System.Windows.Forms.ComboBox cmbCuentaOrigen;
        private System.Windows.Forms.ComboBox cmbEmpleado;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.DateTimePicker dtpFechaPago;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblPrestamoID;
        private System.Windows.Forms.Label lblClienteLabel;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.Label lblMontoInfo;
        private System.Windows.Forms.Label lblMontoPrestamo;
        private System.Windows.Forms.Label lblCuentaOrigenLabel;
        private System.Windows.Forms.Label lblEmpleado;
        private System.Windows.Forms.Label lblSucursal;
        private System.Windows.Forms.Label lblMontoAPagarLabel;
        private System.Windows.Forms.Label lblFechaPago;
        private System.Windows.Forms.Button btnBuscarPrestamo;
        private System.Windows.Forms.Button btnPagarCuota;
        private System.Windows.Forms.Button btnCancelar;
    }
}