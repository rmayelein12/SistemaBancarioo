namespace Presentacion.Prestamos
{
    partial class FrmCrearPrestamo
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
            this.components = new System.ComponentModel.Container();
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnSolicitarPrestamo = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.gbxResumen = new System.Windows.Forms.GroupBox();
            this.lblTasaInteres = new System.Windows.Forms.Label();
            this.lblResumenTasa = new System.Windows.Forms.Label();
            this.lblPlazoTotal = new System.Windows.Forms.Label();
            this.lblResumenPlazo = new System.Windows.Forms.Label();
            this.lblCuotaMensual = new System.Windows.Forms.Label();
            this.lblResumenCuota = new System.Windows.Forms.Label();
            this.lblMontoTotal = new System.Windows.Forms.Label();
            this.lblResumenMonto = new System.Windows.Forms.Label();
            this.gbxCondiciones = new System.Windows.Forms.GroupBox();
            this.txtObservaciones = new System.Windows.Forms.RichTextBox();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.dtpFechaSolicitud = new System.Windows.Forms.DateTimePicker();
            this.lblFechaSolicitud = new System.Windows.Forms.Label();
            this.cmbEjecutivo = new System.Windows.Forms.ComboBox();
            this.lblEjecutivo = new System.Windows.Forms.Label();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.lblSucursal = new System.Windows.Forms.Label();
            this.gbxDatosCliente = new System.Windows.Forms.GroupBox();
            this.btnBuscarCliente = new System.Windows.Forms.Button();
            this.txtNombreCliente = new System.Windows.Forms.TextBox();
            this.lblNombreCliente = new System.Windows.Forms.Label();
            this.txtClienteID = new System.Windows.Forms.TextBox();
            this.lblClienteID = new System.Windows.Forms.Label();
            this.gbxDetallesPrestamo = new System.Windows.Forms.GroupBox();
            this.txtPlazoMeses = new System.Windows.Forms.TextBox();
            this.lblPlazo = new System.Windows.Forms.Label();
            this.txtMontoSolicitado = new System.Windows.Forms.TextBox();
            this.lblMonto = new System.Windows.Forms.Label();
            this.cmbTipoPrestamo = new System.Windows.Forms.ComboBox();
            this.lblTipoPrestamo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlPrincipal.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.gbxResumen.SuspendLayout();
            this.gbxCondiciones.SuspendLayout();
            this.gbxDatosCliente.SuspendLayout();
            this.gbxDetallesPrestamo.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.AutoScroll = true;
            this.pnlPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlPrincipal.Controls.Add(this.pnlBotones);
            this.pnlPrincipal.Controls.Add(this.gbxResumen);
            this.pnlPrincipal.Controls.Add(this.gbxCondiciones);
            this.pnlPrincipal.Controls.Add(this.gbxDatosCliente);
            this.pnlPrincipal.Controls.Add(this.gbxDetallesPrestamo);
            this.pnlPrincipal.Controls.Add(this.pnlEncabezado);
            this.pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPrincipal.Location = new System.Drawing.Point(0, 0);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(1000, 621);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // pnlBotones
            // 
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlBotones.Controls.Add(this.btnSolicitarPrestamo);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnCancelar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBotones.Location = new System.Drawing.Point(0, 80);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Padding = new System.Windows.Forms.Padding(15);
            this.pnlBotones.Size = new System.Drawing.Size(1000, 52);
            this.pnlBotones.TabIndex = 0;
            // 
            // btnSolicitarPrestamo
            // 
            this.btnSolicitarPrestamo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSolicitarPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSolicitarPrestamo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSolicitarPrestamo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSolicitarPrestamo.ForeColor = System.Drawing.Color.White;
            this.btnSolicitarPrestamo.Location = new System.Drawing.Point(15, 6);
            this.btnSolicitarPrestamo.Name = "btnSolicitarPrestamo";
            this.btnSolicitarPrestamo.Size = new System.Drawing.Size(180, 40);
            this.btnSolicitarPrestamo.TabIndex = 0;
            this.btnSolicitarPrestamo.Text = "✓ Solicitar Préstamo";
            this.btnSolicitarPrestamo.UseVisualStyleBackColor = false;
            this.btnSolicitarPrestamo.Click += new System.EventHandler(this.btnSolicitarPrestamo_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(155)))), ((int)(((byte)(155)))));
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(205, 6);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(140, 40);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "🔄 Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(365, 6);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(140, 40);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Text = "✕ Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // gbxResumen
            // 
            this.gbxResumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(250)))), ((int)(((byte)(255)))));
            this.gbxResumen.Controls.Add(this.lblTasaInteres);
            this.gbxResumen.Controls.Add(this.lblResumenTasa);
            this.gbxResumen.Controls.Add(this.lblPlazoTotal);
            this.gbxResumen.Controls.Add(this.lblResumenPlazo);
            this.gbxResumen.Controls.Add(this.lblCuotaMensual);
            this.gbxResumen.Controls.Add(this.lblResumenCuota);
            this.gbxResumen.Controls.Add(this.lblMontoTotal);
            this.gbxResumen.Controls.Add(this.lblResumenMonto);
            this.gbxResumen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxResumen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.gbxResumen.Location = new System.Drawing.Point(18, 499);
            this.gbxResumen.Name = "gbxResumen";
            this.gbxResumen.Padding = new System.Windows.Forms.Padding(10);
            this.gbxResumen.Size = new System.Drawing.Size(960, 110);
            this.gbxResumen.TabIndex = 4;
            this.gbxResumen.TabStop = false;
            this.gbxResumen.Text = "Resumen del Préstamo";
            // 
            // lblTasaInteres
            // 
            this.lblTasaInteres.AutoSize = true;
            this.lblTasaInteres.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasaInteres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTasaInteres.Location = new System.Drawing.Point(140, 63);
            this.lblTasaInteres.Name = "lblTasaInteres";
            this.lblTasaInteres.Size = new System.Drawing.Size(55, 21);
            this.lblTasaInteres.TabIndex = 7;
            this.lblTasaInteres.Text = "0.00%";
            // 
            // lblResumenTasa
            // 
            this.lblResumenTasa.AutoSize = true;
            this.lblResumenTasa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenTasa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblResumenTasa.Location = new System.Drawing.Point(15, 65);
            this.lblResumenTasa.Name = "lblResumenTasa";
            this.lblResumenTasa.Size = new System.Drawing.Size(87, 15);
            this.lblResumenTasa.TabIndex = 6;
            this.lblResumenTasa.Text = "Tasa de Interés:";
            // 
            // lblPlazoTotal
            // 
            this.lblPlazoTotal.AutoSize = true;
            this.lblPlazoTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlazoTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblPlazoTotal.Location = new System.Drawing.Point(730, 28);
            this.lblPlazoTotal.Name = "lblPlazoTotal";
            this.lblPlazoTotal.Size = new System.Drawing.Size(70, 21);
            this.lblPlazoTotal.TabIndex = 5;
            this.lblPlazoTotal.Text = "0 meses";
            // 
            // lblResumenPlazo
            // 
            this.lblResumenPlazo.AutoSize = true;
            this.lblResumenPlazo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenPlazo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblResumenPlazo.Location = new System.Drawing.Point(625, 30);
            this.lblResumenPlazo.Name = "lblResumenPlazo";
            this.lblResumenPlazo.Size = new System.Drawing.Size(67, 15);
            this.lblResumenPlazo.TabIndex = 4;
            this.lblResumenPlazo.Text = "Plazo Total:";
            // 
            // lblCuotaMensual
            // 
            this.lblCuotaMensual.AutoSize = true;
            this.lblCuotaMensual.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCuotaMensual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblCuotaMensual.Location = new System.Drawing.Point(440, 28);
            this.lblCuotaMensual.Name = "lblCuotaMensual";
            this.lblCuotaMensual.Size = new System.Drawing.Size(50, 21);
            this.lblCuotaMensual.TabIndex = 3;
            this.lblCuotaMensual.Text = "$0.00";
            // 
            // lblResumenCuota
            // 
            this.lblResumenCuota.AutoSize = true;
            this.lblResumenCuota.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenCuota.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblResumenCuota.Location = new System.Drawing.Point(320, 30);
            this.lblResumenCuota.Name = "lblResumenCuota";
            this.lblResumenCuota.Size = new System.Drawing.Size(90, 15);
            this.lblResumenCuota.TabIndex = 2;
            this.lblResumenCuota.Text = "Cuota Mensual:";
            // 
            // lblMontoTotal
            // 
            this.lblMontoTotal.AutoSize = true;
            this.lblMontoTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMontoTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblMontoTotal.Location = new System.Drawing.Point(140, 28);
            this.lblMontoTotal.Name = "lblMontoTotal";
            this.lblMontoTotal.Size = new System.Drawing.Size(50, 21);
            this.lblMontoTotal.TabIndex = 1;
            this.lblMontoTotal.Text = "$0.00";
            // 
            // lblResumenMonto
            // 
            this.lblResumenMonto.AutoSize = true;
            this.lblResumenMonto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenMonto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblResumenMonto.Location = new System.Drawing.Point(15, 30);
            this.lblResumenMonto.Name = "lblResumenMonto";
            this.lblResumenMonto.Size = new System.Drawing.Size(75, 15);
            this.lblResumenMonto.TabIndex = 0;
            this.lblResumenMonto.Text = "Monto Total:";
            // 
            // gbxCondiciones
            // 
            this.gbxCondiciones.BackColor = System.Drawing.Color.White;
            this.gbxCondiciones.Controls.Add(this.txtObservaciones);
            this.gbxCondiciones.Controls.Add(this.lblObservaciones);
            this.gbxCondiciones.Controls.Add(this.dtpFechaSolicitud);
            this.gbxCondiciones.Controls.Add(this.lblFechaSolicitud);
            this.gbxCondiciones.Controls.Add(this.cmbEjecutivo);
            this.gbxCondiciones.Controls.Add(this.lblEjecutivo);
            this.gbxCondiciones.Controls.Add(this.cmbSucursal);
            this.gbxCondiciones.Controls.Add(this.lblSucursal);
            this.gbxCondiciones.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxCondiciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.gbxCondiciones.Location = new System.Drawing.Point(15, 353);
            this.gbxCondiciones.Name = "gbxCondiciones";
            this.gbxCondiciones.Padding = new System.Windows.Forms.Padding(10);
            this.gbxCondiciones.Size = new System.Drawing.Size(960, 140);
            this.gbxCondiciones.TabIndex = 3;
            this.gbxCondiciones.TabStop = false;
            this.gbxCondiciones.Text = "Condiciones y Asignación";
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Location = new System.Drawing.Point(15, 98);
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(930, 30);
            this.txtObservaciones.TabIndex = 7;
            this.txtObservaciones.Text = "";
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObservaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblObservaciones.Location = new System.Drawing.Point(15, 80);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(87, 15);
            this.lblObservaciones.TabIndex = 6;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // dtpFechaSolicitud
            // 
            this.dtpFechaSolicitud.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaSolicitud.Location = new System.Drawing.Point(625, 48);
            this.dtpFechaSolicitud.Name = "dtpFechaSolicitud";
            this.dtpFechaSolicitud.Size = new System.Drawing.Size(180, 25);
            this.dtpFechaSolicitud.TabIndex = 5;
            // 
            // lblFechaSolicitud
            // 
            this.lblFechaSolicitud.AutoSize = true;
            this.lblFechaSolicitud.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaSolicitud.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblFechaSolicitud.Location = new System.Drawing.Point(625, 30);
            this.lblFechaSolicitud.Name = "lblFechaSolicitud";
            this.lblFechaSolicitud.Size = new System.Drawing.Size(106, 15);
            this.lblFechaSolicitud.TabIndex = 4;
            this.lblFechaSolicitud.Text = "Fecha de Solicitud:";
            // 
            // cmbEjecutivo
            // 
            this.cmbEjecutivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEjecutivo.FormattingEnabled = true;
            this.cmbEjecutivo.Location = new System.Drawing.Point(320, 48);
            this.cmbEjecutivo.Name = "cmbEjecutivo";
            this.cmbEjecutivo.Size = new System.Drawing.Size(280, 25);
            this.cmbEjecutivo.TabIndex = 3;
            // 
            // lblEjecutivo
            // 
            this.lblEjecutivo.AutoSize = true;
            this.lblEjecutivo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEjecutivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblEjecutivo.Location = new System.Drawing.Point(320, 30);
            this.lblEjecutivo.Name = "lblEjecutivo";
            this.lblEjecutivo.Size = new System.Drawing.Size(111, 15);
            this.lblEjecutivo.TabIndex = 2;
            this.lblEjecutivo.Text = "Ejecutivo Asignado:";
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(15, 48);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(280, 25);
            this.cmbSucursal.TabIndex = 1;
            // 
            // lblSucursal
            // 
            this.lblSucursal.AutoSize = true;
            this.lblSucursal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSucursal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblSucursal.Location = new System.Drawing.Point(15, 30);
            this.lblSucursal.Name = "lblSucursal";
            this.lblSucursal.Size = new System.Drawing.Size(54, 15);
            this.lblSucursal.TabIndex = 0;
            this.lblSucursal.Text = "Sucursal:";
            // 
            // gbxDatosCliente
            // 
            this.gbxDatosCliente.BackColor = System.Drawing.Color.White;
            this.gbxDatosCliente.Controls.Add(this.btnBuscarCliente);
            this.gbxDatosCliente.Controls.Add(this.txtNombreCliente);
            this.gbxDatosCliente.Controls.Add(this.lblNombreCliente);
            this.gbxDatosCliente.Controls.Add(this.txtClienteID);
            this.gbxDatosCliente.Controls.Add(this.lblClienteID);
            this.gbxDatosCliente.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxDatosCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.gbxDatosCliente.Location = new System.Drawing.Point(18, 141);
            this.gbxDatosCliente.Name = "gbxDatosCliente";
            this.gbxDatosCliente.Padding = new System.Windows.Forms.Padding(10);
            this.gbxDatosCliente.Size = new System.Drawing.Size(960, 100);
            this.gbxDatosCliente.TabIndex = 1;
            this.gbxDatosCliente.TabStop = false;
            this.gbxDatosCliente.Text = "Datos del Cliente";
            // 
            // btnBuscarCliente
            // 
            this.btnBuscarCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.btnBuscarCliente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarCliente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarCliente.ForeColor = System.Drawing.Color.White;
            this.btnBuscarCliente.Location = new System.Drawing.Point(628, 48);
            this.btnBuscarCliente.Name = "btnBuscarCliente";
            this.btnBuscarCliente.Size = new System.Drawing.Size(140, 32);
            this.btnBuscarCliente.TabIndex = 4;
            this.btnBuscarCliente.Text = "🔍 Buscar Cliente";
            this.btnBuscarCliente.UseVisualStyleBackColor = false;
            this.btnBuscarCliente.Click += new System.EventHandler(this.btnBuscarCliente_Click);
            // 
            // txtNombreCliente
            // 
            this.txtNombreCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtNombreCliente.Location = new System.Drawing.Point(133, 52);
            this.txtNombreCliente.Name = "txtNombreCliente";
            this.txtNombreCliente.ReadOnly = true;
            this.txtNombreCliente.Size = new System.Drawing.Size(480, 25);
            this.txtNombreCliente.TabIndex = 3;
            // 
            // lblNombreCliente
            // 
            this.lblNombreCliente.AutoSize = true;
            this.lblNombreCliente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblNombreCliente.Location = new System.Drawing.Point(130, 30);
            this.lblNombreCliente.Name = "lblNombreCliente";
            this.lblNombreCliente.Size = new System.Drawing.Size(54, 15);
            this.lblNombreCliente.TabIndex = 2;
            this.lblNombreCliente.Text = "Nombre:";
            // 
            // txtClienteID
            // 
            this.txtClienteID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtClienteID.Location = new System.Drawing.Point(15, 48);
            this.txtClienteID.Name = "txtClienteID";
            this.txtClienteID.ReadOnly = true;
            this.txtClienteID.Size = new System.Drawing.Size(100, 25);
            this.txtClienteID.TabIndex = 1;
            // 
            // lblClienteID
            // 
            this.lblClienteID.AutoSize = true;
            this.lblClienteID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClienteID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblClienteID.Location = new System.Drawing.Point(15, 30);
            this.lblClienteID.Name = "lblClienteID";
            this.lblClienteID.Size = new System.Drawing.Size(61, 15);
            this.lblClienteID.TabIndex = 0;
            this.lblClienteID.Text = "ID Cliente:";
            // 
            // gbxDetallesPrestamo
            // 
            this.gbxDetallesPrestamo.BackColor = System.Drawing.Color.White;
            this.gbxDetallesPrestamo.Controls.Add(this.txtPlazoMeses);
            this.gbxDetallesPrestamo.Controls.Add(this.lblPlazo);
            this.gbxDetallesPrestamo.Controls.Add(this.txtMontoSolicitado);
            this.gbxDetallesPrestamo.Controls.Add(this.lblMonto);
            this.gbxDetallesPrestamo.Controls.Add(this.cmbTipoPrestamo);
            this.gbxDetallesPrestamo.Controls.Add(this.lblTipoPrestamo);
            this.gbxDetallesPrestamo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxDetallesPrestamo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.gbxDetallesPrestamo.Location = new System.Drawing.Point(15, 247);
            this.gbxDetallesPrestamo.Name = "gbxDetallesPrestamo";
            this.gbxDetallesPrestamo.Padding = new System.Windows.Forms.Padding(10);
            this.gbxDetallesPrestamo.Size = new System.Drawing.Size(960, 100);
            this.gbxDetallesPrestamo.TabIndex = 2;
            this.gbxDetallesPrestamo.TabStop = false;
            this.gbxDetallesPrestamo.Text = "Detalles del Préstamo";
            // 
            // txtPlazoMeses
            // 
            this.txtPlazoMeses.Location = new System.Drawing.Point(495, 48);
            this.txtPlazoMeses.Name = "txtPlazoMeses";
            this.txtPlazoMeses.Size = new System.Drawing.Size(100, 25);
            this.txtPlazoMeses.TabIndex = 5;
            this.txtPlazoMeses.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPlazoMeses_KeyPress);
            // 
            // lblPlazo
            // 
            this.lblPlazo.AutoSize = true;
            this.lblPlazo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlazo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblPlazo.Location = new System.Drawing.Point(495, 30);
            this.lblPlazo.Name = "lblPlazo";
            this.lblPlazo.Size = new System.Drawing.Size(82, 15);
            this.lblPlazo.TabIndex = 4;
            this.lblPlazo.Text = "Plazo (Meses):";
            // 
            // txtMontoSolicitado
            // 
            this.txtMontoSolicitado.Location = new System.Drawing.Point(320, 48);
            this.txtMontoSolicitado.Name = "txtMontoSolicitado";
            this.txtMontoSolicitado.Size = new System.Drawing.Size(150, 25);
            this.txtMontoSolicitado.TabIndex = 3;
            this.txtMontoSolicitado.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMontoSolicitado_KeyPress);
            // 
            // lblMonto
            // 
            this.lblMonto.AutoSize = true;
            this.lblMonto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblMonto.Location = new System.Drawing.Point(320, 30);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(101, 15);
            this.lblMonto.TabIndex = 2;
            this.lblMonto.Text = "Monto Solicitado:";
            // 
            // cmbTipoPrestamo
            // 
            this.cmbTipoPrestamo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoPrestamo.FormattingEnabled = true;
            this.cmbTipoPrestamo.Location = new System.Drawing.Point(15, 48);
            this.cmbTipoPrestamo.Name = "cmbTipoPrestamo";
            this.cmbTipoPrestamo.Size = new System.Drawing.Size(280, 25);
            this.cmbTipoPrestamo.TabIndex = 1;
            // 
            // lblTipoPrestamo
            // 
            this.lblTipoPrestamo.AutoSize = true;
            this.lblTipoPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoPrestamo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblTipoPrestamo.Location = new System.Drawing.Point(15, 30);
            this.lblTipoPrestamo.Name = "lblTipoPrestamo";
            this.lblTipoPrestamo.Size = new System.Drawing.Size(103, 15);
            this.lblTipoPrestamo.TabIndex = 0;
            this.lblTipoPrestamo.Text = "Tipo de Préstamo:";
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(1000, 80);
            this.pnlEncabezado.TabIndex = 5;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(309, 32);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "SOLICITUD DE PRÉSTAMO";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 45);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(318, 19);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Complete el formulario con los datos del préstamo";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmCrearPrestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1000, 621);
            this.Controls.Add(this.pnlPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.Name = "FrmCrearPrestamo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Crear Nuevo Préstamo";
            this.Load += new System.EventHandler(this.FrmCrearPrestamo_Load);
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlBotones.ResumeLayout(false);
            this.gbxResumen.ResumeLayout(false);
            this.gbxResumen.PerformLayout();
            this.gbxCondiciones.ResumeLayout(false);
            this.gbxCondiciones.PerformLayout();
            this.gbxDatosCliente.ResumeLayout(false);
            this.gbxDatosCliente.PerformLayout();
            this.gbxDetallesPrestamo.ResumeLayout(false);
            this.gbxDetallesPrestamo.PerformLayout();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TextBox txtClienteID;
        private System.Windows.Forms.TextBox txtNombreCliente;
        private System.Windows.Forms.Button btnBuscarCliente;
        private System.Windows.Forms.ComboBox cmbTipoPrestamo;
        private System.Windows.Forms.TextBox txtMontoSolicitado;
        private System.Windows.Forms.TextBox txtPlazoMeses;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.ComboBox cmbEjecutivo;
        private System.Windows.Forms.DateTimePicker dtpFechaSolicitud;
        private System.Windows.Forms.RichTextBox txtObservaciones;
        private System.Windows.Forms.Label lblMontoTotal;
        private System.Windows.Forms.Label lblCuotaMensual;
        private System.Windows.Forms.Label lblPlazoTotal;
        private System.Windows.Forms.Label lblTasaInteres;
        private System.Windows.Forms.Button btnSolicitarPrestamo;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.GroupBox gbxResumen;
        private System.Windows.Forms.Label lblResumenTasa;
        private System.Windows.Forms.Label lblResumenPlazo;
        private System.Windows.Forms.Label lblResumenCuota;
        private System.Windows.Forms.Label lblResumenMonto;
        private System.Windows.Forms.GroupBox gbxCondiciones;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.Label lblFechaSolicitud;
        private System.Windows.Forms.Label lblEjecutivo;
        private System.Windows.Forms.Label lblSucursal;
        private System.Windows.Forms.GroupBox gbxDatosCliente;
        private System.Windows.Forms.Label lblNombreCliente;
        private System.Windows.Forms.Label lblClienteID;
        private System.Windows.Forms.GroupBox gbxDetallesPrestamo;
        private System.Windows.Forms.Label lblPlazo;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.Label lblTipoPrestamo;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
    }
}