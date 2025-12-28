namespace Presentacion.Transacciones
{
    partial class FrmRealizarTransaccion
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.picIconoTransaccion = new System.Windows.Forms.PictureBox();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.grpDetallesComunes = new System.Windows.Forms.GroupBox();
            this.picIconoDescripcion = new System.Windows.Forms.PictureBox();
            this.picIconoMonto = new System.Windows.Forms.PictureBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtMonto = new System.Windows.Forms.TextBox();
            this.lblMonto = new System.Windows.Forms.Label();
            this.pnlSeparator3 = new System.Windows.Forms.Panel();
            this.grpTipoTransaccion = new System.Windows.Forms.GroupBox();
            this.picIconoTipo = new System.Windows.Forms.PictureBox();
            this.cmbTipoTransaccion = new System.Windows.Forms.ComboBox();
            this.lblTipoTransaccion = new System.Windows.Forms.Label();
            this.pnlSeparator2 = new System.Windows.Forms.Panel();
            this.grpInfoRegistro = new System.Windows.Forms.GroupBox();
            this.picIconoSucursal = new System.Windows.Forms.PictureBox();
            this.picIconoEmpleado = new System.Windows.Forms.PictureBox();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.lblSucursal = new System.Windows.Forms.Label();
            this.cmbEmpleado = new System.Windows.Forms.ComboBox();
            this.lblEmpleado = new System.Windows.Forms.Label();
            this.pnlSeparator1 = new System.Windows.Forms.Panel();
            this.grpDatosCuenta = new System.Windows.Forms.GroupBox();
            this.picIconoSaldo = new System.Windows.Forms.PictureBox();
            this.picIconoCuenta = new System.Windows.Forms.PictureBox();
            this.lblValorSaldo = new System.Windows.Forms.Label();
            this.lblSaldoActual = new System.Windows.Forms.Label();
            this.cmbCuentaOrigen = new System.Windows.Forms.ComboBox();
            this.lblCuenta = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.picIconoCerrar = new System.Windows.Forms.PictureBox();
            this.picIconoLimpiar = new System.Windows.Forms.PictureBox();
            this.picIconoProcesar = new System.Windows.Forms.PictureBox();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnProcesarTransaccion = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.picIconoInfo = new System.Windows.Forms.PictureBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoTransaccion)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.grpDetallesComunes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoDescripcion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoMonto)).BeginInit();
            this.grpTipoTransaccion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoTipo)).BeginInit();
            this.grpInfoRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoSucursal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoEmpleado)).BeginInit();
            this.grpDatosCuenta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoSaldo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoCuenta)).BeginInit();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoCerrar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoLimpiar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoProcesar)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.picIconoTransaccion);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(25, 18, 25, 18);
            this.pnlHeader.Size = new System.Drawing.Size(600, 90);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(75, 50);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(248, 17);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Seleccione el tipo y complete los detalles";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(73, 18);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(246, 32);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Realizar Transacción";
            // 
            // picIconoTransaccion
            // 
            this.picIconoTransaccion.BackColor = System.Drawing.Color.Transparent;
            this.picIconoTransaccion.Location = new System.Drawing.Point(25, 22);
            this.picIconoTransaccion.Name = "picIconoTransaccion";
            this.picIconoTransaccion.Size = new System.Drawing.Size(45, 45);
            this.picIconoTransaccion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoTransaccion.TabIndex = 0;
            this.picIconoTransaccion.TabStop = false;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.pnlMain.Controls.Add(this.grpDetallesComunes);
            this.pnlMain.Controls.Add(this.pnlSeparator3);
            this.pnlMain.Controls.Add(this.grpTipoTransaccion);
            this.pnlMain.Controls.Add(this.pnlSeparator2);
            this.pnlMain.Controls.Add(this.grpInfoRegistro);
            this.pnlMain.Controls.Add(this.pnlSeparator1);
            this.pnlMain.Controls.Add(this.grpDatosCuenta);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 90);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(25, 20, 25, 20);
            this.pnlMain.Size = new System.Drawing.Size(600, 461);
            this.pnlMain.TabIndex = 1;
            // 
            // grpDetallesComunes
            // 
            this.grpDetallesComunes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDetallesComunes.BackColor = System.Drawing.Color.White;
            this.grpDetallesComunes.Controls.Add(this.picIconoDescripcion);
            this.grpDetallesComunes.Controls.Add(this.picIconoMonto);
            this.grpDetallesComunes.Controls.Add(this.txtDescripcion);
            this.grpDetallesComunes.Controls.Add(this.lblDescripcion);
            this.grpDetallesComunes.Controls.Add(this.txtMonto);
            this.grpDetallesComunes.Controls.Add(this.lblMonto);
            this.grpDetallesComunes.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDetallesComunes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpDetallesComunes.Location = new System.Drawing.Point(25, 290);
            this.grpDetallesComunes.Name = "grpDetallesComunes";
            this.grpDetallesComunes.Padding = new System.Windows.Forms.Padding(20, 15, 20, 20);
            this.grpDetallesComunes.Size = new System.Drawing.Size(550, 160);
            this.grpDetallesComunes.TabIndex = 6;
            this.grpDetallesComunes.TabStop = false;
            this.grpDetallesComunes.Text = "   Detalles de la Transacción";
            // 
            // picIconoDescripcion
            // 
            this.picIconoDescripcion.Location = new System.Drawing.Point(20, 80);
            this.picIconoDescripcion.Name = "picIconoDescripcion";
            this.picIconoDescripcion.Size = new System.Drawing.Size(22, 22);
            this.picIconoDescripcion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoDescripcion.TabIndex = 5;
            this.picIconoDescripcion.TabStop = false;
            // 
            // picIconoMonto
            // 
            this.picIconoMonto.Location = new System.Drawing.Point(20, 40);
            this.picIconoMonto.Name = "picIconoMonto";
            this.picIconoMonto.Size = new System.Drawing.Size(22, 22);
            this.picIconoMonto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoMonto.TabIndex = 4;
            this.picIconoMonto.TabStop = false;
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcion.Location = new System.Drawing.Point(180, 80);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(350, 60);
            this.txtDescripcion.TabIndex = 3;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblDescripcion.Location = new System.Drawing.Point(48, 83);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(122, 19);
            this.lblDescripcion.TabIndex = 2;
            this.lblDescripcion.Text = "Descripción (Opc.):";
            // 
            // txtMonto
            // 
            this.txtMonto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMonto.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMonto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.txtMonto.Location = new System.Drawing.Point(180, 38);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new System.Drawing.Size(200, 27);
            this.txtMonto.TabIndex = 1;
            this.txtMonto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMonto.TextChanged += new System.EventHandler(this.txtMonto_TextChanged);
            this.txtMonto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMonto_KeyPress);
            // 
            // lblMonto
            // 
            this.lblMonto.AutoSize = true;
            this.lblMonto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblMonto.Location = new System.Drawing.Point(48, 42);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(54, 19);
            this.lblMonto.TabIndex = 0;
            this.lblMonto.Text = "Monto:";
            // 
            // pnlSeparator3
            // 
            this.pnlSeparator3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(221)))), ((int)(((byte)(225)))));
            this.pnlSeparator3.Location = new System.Drawing.Point(25, 280);
            this.pnlSeparator3.Name = "pnlSeparator3";
            this.pnlSeparator3.Size = new System.Drawing.Size(550, 1);
            this.pnlSeparator3.TabIndex = 5;
            // 
            // grpTipoTransaccion
            // 
            this.grpTipoTransaccion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTipoTransaccion.BackColor = System.Drawing.Color.White;
            this.grpTipoTransaccion.Controls.Add(this.picIconoTipo);
            this.grpTipoTransaccion.Controls.Add(this.cmbTipoTransaccion);
            this.grpTipoTransaccion.Controls.Add(this.lblTipoTransaccion);
            this.grpTipoTransaccion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTipoTransaccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpTipoTransaccion.Location = new System.Drawing.Point(25, 210);
            this.grpTipoTransaccion.Name = "grpTipoTransaccion";
            this.grpTipoTransaccion.Padding = new System.Windows.Forms.Padding(20, 15, 20, 20);
            this.grpTipoTransaccion.Size = new System.Drawing.Size(550, 65);
            this.grpTipoTransaccion.TabIndex = 4;
            this.grpTipoTransaccion.TabStop = false;
            this.grpTipoTransaccion.Text = "   Tipo de Transacción";
            // 
            // picIconoTipo
            // 
            this.picIconoTipo.Location = new System.Drawing.Point(20, 32);
            this.picIconoTipo.Name = "picIconoTipo";
            this.picIconoTipo.Size = new System.Drawing.Size(22, 22);
            this.picIconoTipo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoTipo.TabIndex = 2;
            this.picIconoTipo.TabStop = false;
            // 
            // cmbTipoTransaccion
            // 
            this.cmbTipoTransaccion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbTipoTransaccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoTransaccion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipoTransaccion.FormattingEnabled = true;
            this.cmbTipoTransaccion.Location = new System.Drawing.Point(181, 29);
            this.cmbTipoTransaccion.Name = "cmbTipoTransaccion";
            this.cmbTipoTransaccion.Size = new System.Drawing.Size(349, 25);
            this.cmbTipoTransaccion.TabIndex = 1;
            this.cmbTipoTransaccion.SelectedIndexChanged += new System.EventHandler(this.cmbTipoTransaccion_SelectedIndexChanged);
            // 
            // lblTipoTransaccion
            // 
            this.lblTipoTransaccion.AutoSize = true;
            this.lblTipoTransaccion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoTransaccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblTipoTransaccion.Location = new System.Drawing.Point(48, 32);
            this.lblTipoTransaccion.Name = "lblTipoTransaccion";
            this.lblTipoTransaccion.Size = new System.Drawing.Size(112, 19);
            this.lblTipoTransaccion.TabIndex = 0;
            this.lblTipoTransaccion.Text = "Tipo Transacción:";
            // 
            // pnlSeparator2
            // 
            this.pnlSeparator2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(221)))), ((int)(((byte)(225)))));
            this.pnlSeparator2.Location = new System.Drawing.Point(25, 200);
            this.pnlSeparator2.Name = "pnlSeparator2";
            this.pnlSeparator2.Size = new System.Drawing.Size(550, 1);
            this.pnlSeparator2.TabIndex = 3;
            // 
            // grpInfoRegistro
            // 
            this.grpInfoRegistro.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpInfoRegistro.BackColor = System.Drawing.Color.White;
            this.grpInfoRegistro.Controls.Add(this.picIconoSucursal);
            this.grpInfoRegistro.Controls.Add(this.picIconoEmpleado);
            this.grpInfoRegistro.Controls.Add(this.cmbSucursal);
            this.grpInfoRegistro.Controls.Add(this.lblSucursal);
            this.grpInfoRegistro.Controls.Add(this.cmbEmpleado);
            this.grpInfoRegistro.Controls.Add(this.lblEmpleado);
            this.grpInfoRegistro.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpInfoRegistro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpInfoRegistro.Location = new System.Drawing.Point(25, 120);
            this.grpInfoRegistro.Name = "grpInfoRegistro";
            this.grpInfoRegistro.Padding = new System.Windows.Forms.Padding(20, 15, 20, 20);
            this.grpInfoRegistro.Size = new System.Drawing.Size(550, 70);
            this.grpInfoRegistro.TabIndex = 2;
            this.grpInfoRegistro.TabStop = false;
            this.grpInfoRegistro.Text = "   Información de Registro";
            // 
            // picIconoSucursal
            // 
            this.picIconoSucursal.Location = new System.Drawing.Point(305, 32);
            this.picIconoSucursal.Name = "picIconoSucursal";
            this.picIconoSucursal.Size = new System.Drawing.Size(22, 22);
            this.picIconoSucursal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoSucursal.TabIndex = 5;
            this.picIconoSucursal.TabStop = false;
            // 
            // picIconoEmpleado
            // 
            this.picIconoEmpleado.Location = new System.Drawing.Point(20, 32);
            this.picIconoEmpleado.Name = "picIconoEmpleado";
            this.picIconoEmpleado.Size = new System.Drawing.Size(22, 22);
            this.picIconoEmpleado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoEmpleado.TabIndex = 4;
            this.picIconoEmpleado.TabStop = false;
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSucursal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(390, 29);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(140, 25);
            this.cmbSucursal.TabIndex = 3;
            // 
            // lblSucursal
            // 
            this.lblSucursal.AutoSize = true;
            this.lblSucursal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSucursal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblSucursal.Location = new System.Drawing.Point(333, 32);
            this.lblSucursal.Name = "lblSucursal";
            this.lblSucursal.Size = new System.Drawing.Size(63, 19);
            this.lblSucursal.TabIndex = 2;
            this.lblSucursal.Text = "Sucursal:";
            // 
            // cmbEmpleado
            // 
            this.cmbEmpleado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmpleado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEmpleado.FormattingEnabled = true;
            this.cmbEmpleado.Location = new System.Drawing.Point(120, 29);
            this.cmbEmpleado.Name = "cmbEmpleado";
            this.cmbEmpleado.Size = new System.Drawing.Size(170, 25);
            this.cmbEmpleado.TabIndex = 1;

            // 
            // lblEmpleado
            // 
            this.lblEmpleado.AutoSize = true;
            this.lblEmpleado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblEmpleado.Location = new System.Drawing.Point(48, 32);
            this.lblEmpleado.Name = "lblEmpleado";
            this.lblEmpleado.Size = new System.Drawing.Size(73, 19);
            this.lblEmpleado.TabIndex = 0;
            this.lblEmpleado.Text = "Empleado:";
            // 
            // pnlSeparator1
            // 
            this.pnlSeparator1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(221)))), ((int)(((byte)(225)))));
            this.pnlSeparator1.Location = new System.Drawing.Point(25, 110);
            this.pnlSeparator1.Name = "pnlSeparator1";
            this.pnlSeparator1.Size = new System.Drawing.Size(550, 1);
            this.pnlSeparator1.TabIndex = 1;
            // 
            // grpDatosCuenta
            // 
            this.grpDatosCuenta.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDatosCuenta.BackColor = System.Drawing.Color.White;
            this.grpDatosCuenta.Controls.Add(this.picIconoSaldo);
            this.grpDatosCuenta.Controls.Add(this.picIconoCuenta);
            this.grpDatosCuenta.Controls.Add(this.lblValorSaldo);
            this.grpDatosCuenta.Controls.Add(this.lblSaldoActual);
            this.grpDatosCuenta.Controls.Add(this.cmbCuentaOrigen);
            this.grpDatosCuenta.Controls.Add(this.lblCuenta);
            this.grpDatosCuenta.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDatosCuenta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpDatosCuenta.Location = new System.Drawing.Point(25, 20);
            this.grpDatosCuenta.Name = "grpDatosCuenta";
            this.grpDatosCuenta.Padding = new System.Windows.Forms.Padding(20, 15, 20, 20);
            this.grpDatosCuenta.Size = new System.Drawing.Size(550, 80);
            this.grpDatosCuenta.TabIndex = 0;
            this.grpDatosCuenta.TabStop = false;
            this.grpDatosCuenta.Text = "   Datos de la Cuenta";
            // 
            // picIconoSaldo
            // 
            this.picIconoSaldo.Location = new System.Drawing.Point(305, 32);
            this.picIconoSaldo.Name = "picIconoSaldo";
            this.picIconoSaldo.Size = new System.Drawing.Size(22, 22);
            this.picIconoSaldo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoSaldo.TabIndex = 5;
            this.picIconoSaldo.TabStop = false;
            // 
            // picIconoCuenta
            // 
            this.picIconoCuenta.Location = new System.Drawing.Point(20, 32);
            this.picIconoCuenta.Name = "picIconoCuenta";
            this.picIconoCuenta.Size = new System.Drawing.Size(22, 22);
            this.picIconoCuenta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoCuenta.TabIndex = 4;
            this.picIconoCuenta.TabStop = false;
            // 
            // lblValorSaldo
            // 
            this.lblValorSaldo.AutoSize = true;
            this.lblValorSaldo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorSaldo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblValorSaldo.Location = new System.Drawing.Point(420, 32);
            this.lblValorSaldo.Name = "lblValorSaldo";
            this.lblValorSaldo.Size = new System.Drawing.Size(53, 20);
            this.lblValorSaldo.TabIndex = 3;
            this.lblValorSaldo.Text = "$ 0.00";
            // 
            // lblSaldoActual
            // 
            this.lblSaldoActual.AutoSize = true;
            this.lblSaldoActual.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoActual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblSaldoActual.Location = new System.Drawing.Point(333, 34);
            this.lblSaldoActual.Name = "lblSaldoActual";
            this.lblSaldoActual.Size = new System.Drawing.Size(87, 19);
            this.lblSaldoActual.TabIndex = 2;
            this.lblSaldoActual.Text = "Saldo Actual:";
            // 
            // cmbCuentaOrigen
            // 
            this.cmbCuentaOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCuentaOrigen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCuentaOrigen.FormattingEnabled = true;
            this.cmbCuentaOrigen.Location = new System.Drawing.Point(165, 29);
            this.cmbCuentaOrigen.Name = "cmbCuentaOrigen";
            this.cmbCuentaOrigen.Size = new System.Drawing.Size(130, 25);
            this.cmbCuentaOrigen.TabIndex = 1;
            this.cmbCuentaOrigen.SelectedIndexChanged += new System.EventHandler(this.cmbCuentaOrigen_SelectedIndexChanged);
            // 
            // lblCuenta
            // 
            this.lblCuenta.AutoSize = true;
            this.lblCuenta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCuenta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblCuenta.Location = new System.Drawing.Point(48, 32);
            this.lblCuenta.Name = "lblCuenta";
            this.lblCuenta.Size = new System.Drawing.Size(58, 19);
            this.lblCuenta.TabIndex = 0;
            this.lblCuenta.Text = "Cuenta:";
            // 
            // pnlButtons
            // 
            this.pnlButtons.BackColor = System.Drawing.Color.White;
            this.pnlButtons.Controls.Add(this.picIconoCerrar);
            this.pnlButtons.Controls.Add(this.picIconoLimpiar);
            this.pnlButtons.Controls.Add(this.picIconoProcesar);
            this.pnlButtons.Controls.Add(this.btnCerrar);
            this.pnlButtons.Controls.Add(this.btnLimpiar);
            this.pnlButtons.Controls.Add(this.btnProcesarTransaccion);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 551);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(25, 15, 25, 15);
            this.pnlButtons.Size = new System.Drawing.Size(600, 49);
            this.pnlButtons.TabIndex = 2;
            // 
            // picIconoCerrar
            // 
            this.picIconoCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.picIconoCerrar.Location = new System.Drawing.Point(464, 13);
            this.picIconoCerrar.Name = "picIconoCerrar";
            this.picIconoCerrar.Size = new System.Drawing.Size(18, 18);
            this.picIconoCerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoCerrar.TabIndex = 5;
            this.picIconoCerrar.TabStop = false;
            // 
            // picIconoLimpiar
            // 
            this.picIconoLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.picIconoLimpiar.Location = new System.Drawing.Point(305, 13);
            this.picIconoLimpiar.Name = "picIconoLimpiar";
            this.picIconoLimpiar.Size = new System.Drawing.Size(18, 18);
            this.picIconoLimpiar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoLimpiar.TabIndex = 4;
            this.picIconoLimpiar.TabStop = false;
            // 
            // picIconoProcesar
            // 
            this.picIconoProcesar.Location = new System.Drawing.Point(45, 16);
            this.picIconoProcesar.Name = "picIconoProcesar";
            this.picIconoProcesar.Size = new System.Drawing.Size(18, 18);
            this.picIconoProcesar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoProcesar.TabIndex = 3;
            this.picIconoProcesar.TabStop = false;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(450, 3);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Padding = new System.Windows.Forms.Padding(25, 0, 15, 0);
            this.btnCerrar.Size = new System.Drawing.Size(130, 40);
            this.btnCerrar.TabIndex = 5;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(294, 3);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Padding = new System.Windows.Forms.Padding(25, 0, 15, 0);
            this.btnLimpiar.Size = new System.Drawing.Size(130, 40);
            this.btnLimpiar.TabIndex = 4;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnProcesarTransaccion
            // 
            this.btnProcesarTransaccion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnProcesarTransaccion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProcesarTransaccion.FlatAppearance.BorderSize = 0;
            this.btnProcesarTransaccion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProcesarTransaccion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcesarTransaccion.ForeColor = System.Drawing.Color.White;
            this.btnProcesarTransaccion.Location = new System.Drawing.Point(28, 3);
            this.btnProcesarTransaccion.Name = "btnProcesarTransaccion";
            this.btnProcesarTransaccion.Padding = new System.Windows.Forms.Padding(25, 0, 15, 0);
            this.btnProcesarTransaccion.Size = new System.Drawing.Size(180, 40);
            this.btnProcesarTransaccion.TabIndex = 3;
            this.btnProcesarTransaccion.Text = "Procesar";
            this.btnProcesarTransaccion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProcesarTransaccion.UseVisualStyleBackColor = false;
            this.btnProcesarTransaccion.Click += new System.EventHandler(this.btnProcesarTransaccion_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlFooter.Controls.Add(this.picIconoInfo);
            this.pnlFooter.Controls.Add(this.lblInfo);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 600);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(25, 10, 25, 10);
            this.pnlFooter.Size = new System.Drawing.Size(600, 35);
            this.pnlFooter.TabIndex = 3;
            // 
            // picIconoInfo
            // 
            this.picIconoInfo.Location = new System.Drawing.Point(25, 12);
            this.picIconoInfo.Name = "picIconoInfo";
            this.picIconoInfo.Size = new System.Drawing.Size(14, 14);
            this.picIconoInfo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconoInfo.TabIndex = 1;
            this.picIconoInfo.TabStop = false;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblInfo.Location = new System.Drawing.Point(43, 13);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(312, 15);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Complete todos los campos requeridos antes de procesar.";
            // 
            // FrmRealizarTransaccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 635);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmRealizarTransaccion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Bancario - Realizar Transacción";
            this.Load += new System.EventHandler(this.FrmRealizarTransaccion_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoTransaccion)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.grpDetallesComunes.ResumeLayout(false);
            this.grpDetallesComunes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoDescripcion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoMonto)).EndInit();
            this.grpTipoTransaccion.ResumeLayout(false);
            this.grpTipoTransaccion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoTipo)).EndInit();
            this.grpInfoRegistro.ResumeLayout(false);
            this.grpInfoRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoSucursal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoEmpleado)).EndInit();
            this.grpDatosCuenta.ResumeLayout(false);
            this.grpDatosCuenta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoSaldo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoCuenta)).EndInit();
            this.pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picIconoCerrar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoLimpiar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoProcesar)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoInfo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.PictureBox picIconoTransaccion;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.GroupBox grpDetallesComunes;
        private System.Windows.Forms.PictureBox picIconoDescripcion;
        private System.Windows.Forms.PictureBox picIconoMonto;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtMonto;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.Panel pnlSeparator3;
        private System.Windows.Forms.GroupBox grpTipoTransaccion;
        private System.Windows.Forms.PictureBox picIconoTipo;
        private System.Windows.Forms.ComboBox cmbTipoTransaccion;
        private System.Windows.Forms.Label lblTipoTransaccion;
        private System.Windows.Forms.Panel pnlSeparator2;
        private System.Windows.Forms.GroupBox grpInfoRegistro;
        private System.Windows.Forms.PictureBox picIconoSucursal;
        private System.Windows.Forms.PictureBox picIconoEmpleado;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.Label lblSucursal;
        private System.Windows.Forms.ComboBox cmbEmpleado;
        private System.Windows.Forms.Label lblEmpleado;
        private System.Windows.Forms.Panel pnlSeparator1;
        private System.Windows.Forms.GroupBox grpDatosCuenta;
        private System.Windows.Forms.PictureBox picIconoSaldo;
        private System.Windows.Forms.PictureBox picIconoCuenta;
        private System.Windows.Forms.Label lblValorSaldo;
        private System.Windows.Forms.Label lblSaldoActual;
        private System.Windows.Forms.ComboBox cmbCuentaOrigen;
        private System.Windows.Forms.Label lblCuenta;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.PictureBox picIconoCerrar;
        private System.Windows.Forms.PictureBox picIconoLimpiar;
        private System.Windows.Forms.PictureBox picIconoProcesar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnProcesarTransaccion;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.PictureBox picIconoInfo;
        private System.Windows.Forms.Label lblInfo;
    }
}