using Presentacion.Utilidades;

namespace Presentacion.cuenta
{
    partial class Frm_GestionCuentas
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
            this.cardStat4 = new System.Windows.Forms.Panel();
            this.lblStat4Valor = new System.Windows.Forms.Label();
            this.lblStat4Titulo = new System.Windows.Forms.Label();
            this.cardStat3 = new System.Windows.Forms.Panel();
            this.lblCuentasActivas = new System.Windows.Forms.Label();
            this.lblTituloActivas = new System.Windows.Forms.Label();
            this.cardStat2 = new System.Windows.Forms.Panel();
            this.lblSaldoTotal = new System.Windows.Forms.Label();
            this.lblTituloSaldo = new System.Windows.Forms.Label();
            this.cardStat1 = new System.Windows.Forms.Panel();
            this.lblTotalCuentas = new System.Windows.Forms.Label();
            this.lblTituloTotal = new System.Windows.Forms.Label();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbTipoCuenta = new System.Windows.Forms.ComboBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblIconoBuscar = new System.Windows.Forms.Label();
            this.panelAcciones = new System.Windows.Forms.Panel();
            this.btnGestionTipo = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnEliminarCuenta = new System.Windows.Forms.Button();
            this.btnEditarCuenta = new System.Windows.Forms.Button();
            this.btnNuevaCuenta = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dgvCuentas = new System.Windows.Forms.DataGridView();
            this.CuentaID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClienteID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TipoCuenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumeroCuenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Saldo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SaldoDisponible = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaApertura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Estado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UltimaTransaccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SucursalID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PIN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IntentosBloqueo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelHeader.SuspendLayout();
            this.panelEstadisticas.SuspendLayout();
            this.cardStat4.SuspendLayout();
            this.cardStat3.SuspendLayout();
            this.cardStat2.SuspendLayout();
            this.cardStat1.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelAcciones.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuentas)).BeginInit();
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
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(183, 21);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "💳 Gestión de Cuentas";
            // 
            // panelEstadisticas
            // 
            this.panelEstadisticas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panelEstadisticas.Controls.Add(this.cardStat4);
            this.panelEstadisticas.Controls.Add(this.cardStat3);
            this.panelEstadisticas.Controls.Add(this.cardStat2);
            this.panelEstadisticas.Controls.Add(this.cardStat1);
            this.panelEstadisticas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEstadisticas.Location = new System.Drawing.Point(0, 50);
            this.panelEstadisticas.Name = "panelEstadisticas";
            this.panelEstadisticas.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.panelEstadisticas.Size = new System.Drawing.Size(1100, 80);
            this.panelEstadisticas.TabIndex = 1;
            // 
            // cardStat4
            // 
            this.cardStat4.BackColor = System.Drawing.Color.White;
            this.cardStat4.Controls.Add(this.lblStat4Valor);
            this.cardStat4.Controls.Add(this.lblStat4Titulo);
            this.cardStat4.Location = new System.Drawing.Point(828, 13);
            this.cardStat4.Name = "cardStat4";
            this.cardStat4.Size = new System.Drawing.Size(250, 60);
            this.cardStat4.TabIndex = 3;
            this.cardStat4.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblStat4Valor
            // 
            this.lblStat4Valor.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblStat4Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblStat4Valor.Location = new System.Drawing.Point(45, 8);
            this.lblStat4Valor.Name = "lblStat4Valor";
            this.lblStat4Valor.Size = new System.Drawing.Size(195, 28);
            this.lblStat4Valor.TabIndex = 1;
            this.lblStat4Valor.Text = "12";
            // 
            // lblStat4Titulo
            // 
            this.lblStat4Titulo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStat4Titulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblStat4Titulo.Location = new System.Drawing.Point(45, 38);
            this.lblStat4Titulo.Name = "lblStat4Titulo";
            this.lblStat4Titulo.Size = new System.Drawing.Size(195, 18);
            this.lblStat4Titulo.TabIndex = 0;
            this.lblStat4Titulo.Text = "🆕 Nuevas Hoy";
            // 
            // cardStat3
            // 
            this.cardStat3.BackColor = System.Drawing.Color.White;
            this.cardStat3.Controls.Add(this.lblCuentasActivas);
            this.cardStat3.Controls.Add(this.lblTituloActivas);
            this.cardStat3.Location = new System.Drawing.Point(558, 13);
            this.cardStat3.Name = "cardStat3";
            this.cardStat3.Size = new System.Drawing.Size(250, 60);
            this.cardStat3.TabIndex = 2;
            this.cardStat3.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblCuentasActivas
            // 
            this.lblCuentasActivas.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCuentasActivas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblCuentasActivas.Location = new System.Drawing.Point(45, 6);
            this.lblCuentasActivas.Name = "lblCuentasActivas";
            this.lblCuentasActivas.Size = new System.Drawing.Size(195, 28);
            this.lblCuentasActivas.TabIndex = 1;
            this.lblCuentasActivas.Text = "0";
            // 
            // lblTituloActivas
            // 
            this.lblTituloActivas.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTituloActivas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblTituloActivas.Location = new System.Drawing.Point(45, 36);
            this.lblTituloActivas.Name = "lblTituloActivas";
            this.lblTituloActivas.Size = new System.Drawing.Size(195, 18);
            this.lblTituloActivas.TabIndex = 0;
            this.lblTituloActivas.Text = "✅ Cuentas Activas";
            // 
            // cardStat2
            // 
            this.cardStat2.BackColor = System.Drawing.Color.White;
            this.cardStat2.Controls.Add(this.lblSaldoTotal);
            this.cardStat2.Controls.Add(this.lblTituloSaldo);
            this.cardStat2.Location = new System.Drawing.Point(288, 13);
            this.cardStat2.Name = "cardStat2";
            this.cardStat2.Size = new System.Drawing.Size(250, 60);
            this.cardStat2.TabIndex = 1;
            this.cardStat2.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblSaldoTotal
            // 
            this.lblSaldoTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSaldoTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblSaldoTotal.Location = new System.Drawing.Point(45, 10);
            this.lblSaldoTotal.Name = "lblSaldoTotal";
            this.lblSaldoTotal.Size = new System.Drawing.Size(195, 24);
            this.lblSaldoTotal.TabIndex = 1;
            this.lblSaldoTotal.Text = "$0.00";
            // 
            // lblTituloSaldo
            // 
            this.lblTituloSaldo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTituloSaldo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblTituloSaldo.Location = new System.Drawing.Point(45, 36);
            this.lblTituloSaldo.Name = "lblTituloSaldo";
            this.lblTituloSaldo.Size = new System.Drawing.Size(195, 18);
            this.lblTituloSaldo.TabIndex = 0;
            this.lblTituloSaldo.Text = "💰 Saldo Total";
            // 
            // cardStat1
            // 
            this.cardStat1.BackColor = System.Drawing.Color.White;
            this.cardStat1.Controls.Add(this.lblTotalCuentas);
            this.cardStat1.Controls.Add(this.lblTituloTotal);
            this.cardStat1.Location = new System.Drawing.Point(18, 13);
            this.cardStat1.Name = "cardStat1";
            this.cardStat1.Size = new System.Drawing.Size(250, 60);
            this.cardStat1.TabIndex = 0;
            this.cardStat1.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblTotalCuentas
            // 
            this.lblTotalCuentas.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalCuentas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblTotalCuentas.Location = new System.Drawing.Point(45, 6);
            this.lblTotalCuentas.Name = "lblTotalCuentas";
            this.lblTotalCuentas.Size = new System.Drawing.Size(195, 28);
            this.lblTotalCuentas.TabIndex = 1;
            this.lblTotalCuentas.Text = "0";
            // 
            // lblTituloTotal
            // 
            this.lblTituloTotal.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTituloTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblTituloTotal.Location = new System.Drawing.Point(45, 36);
            this.lblTituloTotal.Name = "lblTituloTotal";
            this.lblTituloTotal.Size = new System.Drawing.Size(195, 18);
            this.lblTituloTotal.TabIndex = 0;
            this.lblTituloTotal.Text = "📊 Total Cuentas";
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.White;
            this.panelFiltros.Controls.Add(this.cmbEstado);
            this.panelFiltros.Controls.Add(this.lblEstado);
            this.panelFiltros.Controls.Add(this.cmbTipoCuenta);
            this.panelFiltros.Controls.Add(this.lblTipo);
            this.panelFiltros.Controls.Add(this.txtBuscar);
            this.panelFiltros.Controls.Add(this.lblIconoBuscar);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 130);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelFiltros.Size = new System.Drawing.Size(1100, 45);
            this.panelFiltros.TabIndex = 2;
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(577, 11);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(100, 23);
            this.cmbEstado.TabIndex = 5;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblEstado.Location = new System.Drawing.Point(528, 14);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(45, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "Estado:";
            // 
            // cmbTipoCuenta
            // 
            this.cmbTipoCuenta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoCuenta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbTipoCuenta.FormattingEnabled = true;
            this.cmbTipoCuenta.Location = new System.Drawing.Point(427, 11);
            this.cmbTipoCuenta.Name = "cmbTipoCuenta";
            this.cmbTipoCuenta.Size = new System.Drawing.Size(90, 23);
            this.cmbTipoCuenta.TabIndex = 3;
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblTipo.Location = new System.Drawing.Point(391, 14);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(33, 13);
            this.lblTipo.TabIndex = 2;
            this.lblTipo.Text = "Tipo:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBuscar.ForeColor = System.Drawing.Color.Gray;
            this.txtBuscar.Location = new System.Drawing.Point(55, 11);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(320, 23);
            this.txtBuscar.TabIndex = 1;
            this.txtBuscar.Text = "Ingrese número de cuenta...";
            // 
            // lblIconoBuscar
            // 
            this.lblIconoBuscar.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblIconoBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblIconoBuscar.Location = new System.Drawing.Point(18, 8);
            this.lblIconoBuscar.Name = "lblIconoBuscar";
            this.lblIconoBuscar.Size = new System.Drawing.Size(32, 28);
            this.lblIconoBuscar.TabIndex = 0;
            this.lblIconoBuscar.Text = "🔍";
            this.lblIconoBuscar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelAcciones
            // 
            this.panelAcciones.BackColor = System.Drawing.Color.White;
            this.panelAcciones.Controls.Add(this.btnGestionTipo);
            this.panelAcciones.Controls.Add(this.btnRefrescar);
            this.panelAcciones.Controls.Add(this.btnEliminarCuenta);
            this.panelAcciones.Controls.Add(this.btnEditarCuenta);
            this.panelAcciones.Controls.Add(this.btnNuevaCuenta);
            this.panelAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAcciones.Location = new System.Drawing.Point(0, 175);
            this.panelAcciones.Name = "panelAcciones";
            this.panelAcciones.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelAcciones.Size = new System.Drawing.Size(1100, 45);
            this.panelAcciones.TabIndex = 3;
            // 
            // btnGestionTipo
            // 
            this.btnGestionTipo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGestionTipo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(125)))), ((int)(((byte)(184)))));
            this.btnGestionTipo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGestionTipo.FlatAppearance.BorderSize = 0;
            this.btnGestionTipo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGestionTipo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnGestionTipo.ForeColor = System.Drawing.Color.White;
            this.btnGestionTipo.Location = new System.Drawing.Point(980, 8);
            this.btnGestionTipo.Name = "btnGestionTipo";
            this.btnGestionTipo.Size = new System.Drawing.Size(105, 30);
            this.btnGestionTipo.TabIndex = 4;
            this.btnGestionTipo.Text = "⚙️ Tipos Cuenta";
            this.btnGestionTipo.UseVisualStyleBackColor = false;
            this.btnGestionTipo.Click += new System.EventHandler(this.btnGestionTipo_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(318, 8);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(95, 30);
            this.btnRefrescar.TabIndex = 3;
            this.btnRefrescar.Text = "🔄 Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click_1);
            // 
            // btnEliminarCuenta
            // 
            this.btnEliminarCuenta.Enabled = false;
            this.btnEliminarCuenta.Location = new System.Drawing.Point(218, 8);
            this.btnEliminarCuenta.Name = "btnEliminarCuenta";
            this.btnEliminarCuenta.Size = new System.Drawing.Size(95, 30);
            this.btnEliminarCuenta.TabIndex = 2;
            this.btnEliminarCuenta.Text = "🗑️ Eliminar";
            this.btnEliminarCuenta.UseVisualStyleBackColor = true;
            // 
            // btnEditarCuenta
            // 
            this.btnEditarCuenta.Enabled = false;
            this.btnEditarCuenta.Location = new System.Drawing.Point(118, 8);
            this.btnEditarCuenta.Name = "btnEditarCuenta";
            this.btnEditarCuenta.Size = new System.Drawing.Size(95, 30);
            this.btnEditarCuenta.TabIndex = 1;
            this.btnEditarCuenta.Text = "✏️ Editar";
            this.btnEditarCuenta.UseVisualStyleBackColor = true;
            // 
            // btnNuevaCuenta
            // 
            this.btnNuevaCuenta.Location = new System.Drawing.Point(18, 8);
            this.btnNuevaCuenta.Name = "btnNuevaCuenta";
            this.btnNuevaCuenta.Size = new System.Drawing.Size(95, 30);
            this.btnNuevaCuenta.TabIndex = 0;
            this.btnNuevaCuenta.Text = "➕ Nueva";
            this.btnNuevaCuenta.UseVisualStyleBackColor = true;
            // 
            // panelGrid
            // 
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Controls.Add(this.dgvCuentas);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 220);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelGrid.Size = new System.Drawing.Size(1100, 380);
            this.panelGrid.TabIndex = 4;
            // 
            // dgvCuentas
            // 
            this.dgvCuentas.AllowUserToAddRows = false;
            this.dgvCuentas.AllowUserToDeleteRows = false;
            this.dgvCuentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCuentas.BackgroundColor = System.Drawing.Color.White;
            this.dgvCuentas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCuentas.ColumnHeadersHeight = 38;
            this.dgvCuentas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CuentaID,
            this.ClienteID,
            this.TipoCuenta,
            this.NumeroCuenta,
            this.Saldo,
            this.SaldoDisponible,
            this.FechaApertura,
            this.Estado,
            this.UltimaTransaccion,
            this.SucursalID,
            this.PIN,
            this.IntentosBloqueo});
            this.dgvCuentas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCuentas.Location = new System.Drawing.Point(15, 8);
            this.dgvCuentas.MultiSelect = false;
            this.dgvCuentas.Name = "dgvCuentas";
            this.dgvCuentas.ReadOnly = true;
            this.dgvCuentas.RowHeadersVisible = false;
            this.dgvCuentas.RowTemplate.Height = 38;
            this.dgvCuentas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCuentas.Size = new System.Drawing.Size(1070, 364);
            this.dgvCuentas.TabIndex = 0;
            // 
            // CuentaID
            // 
            this.CuentaID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.CuentaID.HeaderText = "ID";
            this.CuentaID.Name = "CuentaID";
            this.CuentaID.ReadOnly = true;
            this.CuentaID.Width = 50;
            // 
            // ClienteID
            // 
            this.ClienteID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ClienteID.HeaderText = "Cliente";
            this.ClienteID.Name = "ClienteID";
            this.ClienteID.ReadOnly = true;
            this.ClienteID.Width = 70;
            // 
            // TipoCuenta
            // 
            this.TipoCuenta.HeaderText = "Tipo";
            this.TipoCuenta.Name = "TipoCuenta";
            this.TipoCuenta.ReadOnly = true;
            // 
            // NumeroCuenta
            // 
            this.NumeroCuenta.HeaderText = "Número Cuenta";
            this.NumeroCuenta.Name = "NumeroCuenta";
            this.NumeroCuenta.ReadOnly = true;
            // 
            // Saldo
            // 
            this.Saldo.HeaderText = "Saldo";
            this.Saldo.Name = "Saldo";
            this.Saldo.ReadOnly = true;
            // 
            // SaldoDisponible
            // 
            this.SaldoDisponible.HeaderText = "Disponible";
            this.SaldoDisponible.Name = "SaldoDisponible";
            this.SaldoDisponible.ReadOnly = true;
            // 
            // FechaApertura
            // 
            this.FechaApertura.HeaderText = "F. Apertura";
            this.FechaApertura.Name = "FechaApertura";
            this.FechaApertura.ReadOnly = true;
            // 
            // Estado
            // 
            this.Estado.HeaderText = "Estado";
            this.Estado.Name = "Estado";
            this.Estado.ReadOnly = true;
            // 
            // UltimaTransaccion
            // 
            this.UltimaTransaccion.HeaderText = "Última Trans.";
            this.UltimaTransaccion.Name = "UltimaTransaccion";
            this.UltimaTransaccion.ReadOnly = true;
            // 
            // SucursalID
            // 
            this.SucursalID.HeaderText = "Sucursal";
            this.SucursalID.Name = "SucursalID";
            this.SucursalID.ReadOnly = true;
            // 
            // PIN
            // 
            this.PIN.HeaderText = "PIN";
            this.PIN.Name = "PIN";
            this.PIN.ReadOnly = true;
            // 
            // IntentosBloqueo
            // 
            this.IntentosBloqueo.HeaderText = "Intentos";
            this.IntentosBloqueo.Name = "IntentosBloqueo";
            this.IntentosBloqueo.ReadOnly = true;
            // 
            // Frm_GestionCuentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelAcciones);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelEstadisticas);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1116, 639);
            this.Name = "Frm_GestionCuentas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Bancario - Gestión de Cuentas";
            this.Load += new System.EventHandler(this.Frm_GestionCuentas_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelEstadisticas.ResumeLayout(false);
            this.cardStat4.ResumeLayout(false);
            this.cardStat3.ResumeLayout(false);
            this.cardStat2.ResumeLayout(false);
            this.cardStat1.ResumeLayout(false);
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelAcciones.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuentas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelEstadisticas;
        private System.Windows.Forms.Panel cardStat1;
        private System.Windows.Forms.Label lblTotalCuentas;
        private System.Windows.Forms.Label lblTituloTotal;
        private System.Windows.Forms.Panel cardStat4;
        private System.Windows.Forms.Label lblStat4Valor;
        private System.Windows.Forms.Label lblStat4Titulo;
        private System.Windows.Forms.Panel cardStat3;
        private System.Windows.Forms.Label lblCuentasActivas;
        private System.Windows.Forms.Label lblTituloActivas;
        private System.Windows.Forms.Panel cardStat2;
        private System.Windows.Forms.Label lblSaldoTotal;
        private System.Windows.Forms.Label lblTituloSaldo;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbTipoCuenta;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblIconoBuscar;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Button btnGestionTipo;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnEliminarCuenta;
        private System.Windows.Forms.Button btnEditarCuenta;
        private System.Windows.Forms.Button btnNuevaCuenta;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dgvCuentas;
        private System.Windows.Forms.DataGridViewTextBoxColumn CuentaID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClienteID;
        private System.Windows.Forms.DataGridViewTextBoxColumn TipoCuenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumeroCuenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn Saldo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SaldoDisponible;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaApertura;
        private System.Windows.Forms.DataGridViewTextBoxColumn Estado;
        private System.Windows.Forms.DataGridViewTextBoxColumn UltimaTransaccion;
        private System.Windows.Forms.DataGridViewTextBoxColumn SucursalID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PIN;
        private System.Windows.Forms.DataGridViewTextBoxColumn IntentosBloqueo;
    }
}