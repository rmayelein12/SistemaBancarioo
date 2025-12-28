using Presentacion.Utilidades;

namespace Presentacion.cuenta
{
    partial class Frm_TipoCuenta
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelEstadisticas = new System.Windows.Forms.Panel();
            this.cardStat3 = new System.Windows.Forms.Panel();
            this.lblStat3Valor = new System.Windows.Forms.Label();
            this.lblStat3Titulo = new System.Windows.Forms.Label();
            this.cardStat2 = new System.Windows.Forms.Panel();
            this.lblActivosTipos = new System.Windows.Forms.Label();
            this.lblTituloActivos = new System.Windows.Forms.Label();
            this.cardStat1 = new System.Windows.Forms.Panel();
            this.lblTotalTipos = new System.Windows.Forms.Label();
            this.lblTituloTotal = new System.Windows.Forms.Label();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblIconoBuscar = new System.Windows.Forms.Label();
            this.panelAcciones = new System.Windows.Forms.Panel();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnEliminarTipo = new System.Windows.Forms.Button();
            this.btnEditarTipo = new System.Windows.Forms.Button();
            this.btnNuevoTipo = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dgvTipoCuenta = new System.Windows.Forms.DataGridView();
            this.TipoCuentaID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MontoMinimoApertura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SaldoMinimo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ComisionMantenimiento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TasaInteres = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Estado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelHeader.SuspendLayout();
            this.panelEstadisticas.SuspendLayout();
            this.cardStat3.SuspendLayout();
            this.cardStat2.SuspendLayout();
            this.cardStat1.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelAcciones.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipoCuenta)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = BankTheme.Primary;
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
            this.lblTitulo.Size = new System.Drawing.Size(240, 21);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📋 Gestión de Tipos de Cuenta";
            // 
            // panelEstadisticas
            // 
            this.panelEstadisticas.BackColor = BankTheme.Gray50;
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
            // cardStat3
            // 
            this.cardStat3.BackColor = System.Drawing.Color.White;
            this.cardStat3.Controls.Add(this.lblStat3Valor);
            this.cardStat3.Controls.Add(this.lblStat3Titulo);
            this.cardStat3.Location = new System.Drawing.Point(558, 13);
            this.cardStat3.Name = "cardStat3";
            this.cardStat3.Size = new System.Drawing.Size(250, 60);
            this.cardStat3.TabIndex = 2;
            this.cardStat3.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblStat3Valor
            // 
            this.lblStat3Valor.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblStat3Valor.ForeColor = BankTheme.Primary;
            this.lblStat3Valor.Location = new System.Drawing.Point(45, 10);
            this.lblStat3Valor.Name = "lblStat3Valor";
            this.lblStat3Valor.Size = new System.Drawing.Size(195, 24);
            this.lblStat3Valor.TabIndex = 1;
            this.lblStat3Valor.Text = "Ahorro";
            // 
            // lblStat3Titulo
            // 
            this.lblStat3Titulo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStat3Titulo.ForeColor = BankTheme.Gray600;
            this.lblStat3Titulo.Location = new System.Drawing.Point(45, 36);
            this.lblStat3Titulo.Name = "lblStat3Titulo";
            this.lblStat3Titulo.Size = new System.Drawing.Size(195, 18);
            this.lblStat3Titulo.TabIndex = 0;
            this.lblStat3Titulo.Text = "⭐ Más Popular";
            // 
            // cardStat2
            // 
            this.cardStat2.BackColor = System.Drawing.Color.White;
            this.cardStat2.Controls.Add(this.lblActivosTipos);
            this.cardStat2.Controls.Add(this.lblTituloActivos);
            this.cardStat2.Location = new System.Drawing.Point(288, 13);
            this.cardStat2.Name = "cardStat2";
            this.cardStat2.Size = new System.Drawing.Size(250, 60);
            this.cardStat2.TabIndex = 1;
            this.cardStat2.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblActivosTipos
            // 
            this.lblActivosTipos.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblActivosTipos.ForeColor = BankTheme.Primary;
            this.lblActivosTipos.Location = new System.Drawing.Point(45, 6);
            this.lblActivosTipos.Name = "lblActivosTipos";
            this.lblActivosTipos.Size = new System.Drawing.Size(195, 28);
            this.lblActivosTipos.TabIndex = 1;
            this.lblActivosTipos.Text = "0";
            // 
            // lblTituloActivos
            // 
            this.lblTituloActivos.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTituloActivos.ForeColor = BankTheme.Gray600;
            this.lblTituloActivos.Location = new System.Drawing.Point(45, 36);
            this.lblTituloActivos.Name = "lblTituloActivos";
            this.lblTituloActivos.Size = new System.Drawing.Size(195, 18);
            this.lblTituloActivos.TabIndex = 0;
            this.lblTituloActivos.Text = "✅ Tipos Activos";
            // 
            // cardStat1
            // 
            this.cardStat1.BackColor = System.Drawing.Color.White;
            this.cardStat1.Controls.Add(this.lblTotalTipos);
            this.cardStat1.Controls.Add(this.lblTituloTotal);
            this.cardStat1.Location = new System.Drawing.Point(18, 13);
            this.cardStat1.Name = "cardStat1";
            this.cardStat1.Size = new System.Drawing.Size(250, 60);
            this.cardStat1.TabIndex = 0;
            this.cardStat1.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblTotalTipos
            // 
            this.lblTotalTipos.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalTipos.ForeColor = BankTheme.Primary;
            this.lblTotalTipos.Location = new System.Drawing.Point(45, 6);
            this.lblTotalTipos.Name = "lblTotalTipos";
            this.lblTotalTipos.Size = new System.Drawing.Size(195, 28);
            this.lblTotalTipos.TabIndex = 1;
            this.lblTotalTipos.Text = "0";
            // 
            // lblTituloTotal
            // 
            this.lblTituloTotal.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTituloTotal.ForeColor = BankTheme.Gray600;
            this.lblTituloTotal.Location = new System.Drawing.Point(45, 36);
            this.lblTituloTotal.Name = "lblTituloTotal";
            this.lblTituloTotal.Size = new System.Drawing.Size(195, 18);
            this.lblTituloTotal.TabIndex = 0;
            this.lblTituloTotal.Text = "📋 Total Tipos";
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.White;
            this.panelFiltros.Controls.Add(this.cmbEstado);
            this.panelFiltros.Controls.Add(this.lblEstado);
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
            this.cmbEstado.Items.AddRange(new object[] {
            "Todos",
            "Activo",
            "Inactivo"});
            this.cmbEstado.Location = new System.Drawing.Point(457, 11);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(100, 23);
            this.cmbEstado.TabIndex = 3;
            this.cmbEstado.SelectedIndexChanged += new System.EventHandler(this.CmbEstado_SelectedIndexChanged);
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = BankTheme.Gray700;
            this.lblEstado.Location = new System.Drawing.Point(408, 14);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(46, 13);
            this.lblEstado.TabIndex = 2;
            this.lblEstado.Text = "Estado:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBuscar.ForeColor = System.Drawing.Color.Gray;
            this.txtBuscar.Location = new System.Drawing.Point(55, 11);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(340, 23);
            this.txtBuscar.TabIndex = 1;
            this.txtBuscar.Text = "Nombre del tipo de cuenta...";
            this.txtBuscar.TextChanged += new System.EventHandler(this.TxtBuscar_TextChanged);
            this.txtBuscar.Enter += new System.EventHandler(this.TxtBuscar_Enter);
            this.txtBuscar.Leave += new System.EventHandler(this.TxtBuscar_Leave);
            // 
            // lblIconoBuscar
            // 
            this.lblIconoBuscar.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblIconoBuscar.ForeColor = BankTheme.Gray600;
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
            this.panelAcciones.Controls.Add(this.btnCerrar);
            this.panelAcciones.Controls.Add(this.btnRefrescar);
            this.panelAcciones.Controls.Add(this.btnEliminarTipo);
            this.panelAcciones.Controls.Add(this.btnEditarTipo);
            this.panelAcciones.Controls.Add(this.btnNuevoTipo);
            this.panelAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAcciones.Location = new System.Drawing.Point(0, 175);
            this.panelAcciones.Name = "panelAcciones";
            this.panelAcciones.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelAcciones.Size = new System.Drawing.Size(1100, 45);
            this.panelAcciones.TabIndex = 3;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.BackColor = BankTheme.Gray600;
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(1017, 8);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(68, 30);
            this.btnCerrar.TabIndex = 4;
            this.btnCerrar.Text = "❌ Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.BtnCerrar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(318, 8);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(95, 30);
            this.btnRefrescar.TabIndex = 3;
            this.btnRefrescar.Text = "🔄 Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.BtnRefrescar_Click);
            // 
            // btnEliminarTipo
            // 
            this.btnEliminarTipo.Enabled = false;
            this.btnEliminarTipo.Location = new System.Drawing.Point(218, 8);
            this.btnEliminarTipo.Name = "btnEliminarTipo";
            this.btnEliminarTipo.Size = new System.Drawing.Size(95, 30);
            this.btnEliminarTipo.TabIndex = 2;
            this.btnEliminarTipo.Text = "🗑️ Eliminar";
            this.btnEliminarTipo.UseVisualStyleBackColor = true;
            this.btnEliminarTipo.Click += new System.EventHandler(this.BtnEliminarTipo_Click);
            // 
            // btnEditarTipo
            // 
            this.btnEditarTipo.Enabled = false;
            this.btnEditarTipo.Location = new System.Drawing.Point(118, 8);
            this.btnEditarTipo.Name = "btnEditarTipo";
            this.btnEditarTipo.Size = new System.Drawing.Size(95, 30);
            this.btnEditarTipo.TabIndex = 1;
            this.btnEditarTipo.Text = "✏️ Editar";
            this.btnEditarTipo.UseVisualStyleBackColor = true;
            this.btnEditarTipo.Click += new System.EventHandler(this.BtnEditarTipo_Click);
            // 
            // btnNuevoTipo
            // 
            this.btnNuevoTipo.Location = new System.Drawing.Point(18, 8);
            this.btnNuevoTipo.Name = "btnNuevoTipo";
            this.btnNuevoTipo.Size = new System.Drawing.Size(95, 30);
            this.btnNuevoTipo.TabIndex = 0;
            this.btnNuevoTipo.Text = "➕ Nuevo";
            this.btnNuevoTipo.UseVisualStyleBackColor = true;
            this.btnNuevoTipo.Click += new System.EventHandler(this.BtnNuevoTipo_Click);
            // 
            // panelGrid
            // 
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Controls.Add(this.dgvTipoCuenta);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 220);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelGrid.Size = new System.Drawing.Size(1100, 380);
            this.panelGrid.TabIndex = 4;
            // 
            // dgvTipoCuenta
            // 
            this.dgvTipoCuenta.AllowUserToAddRows = false;
            this.dgvTipoCuenta.AllowUserToDeleteRows = false;
            this.dgvTipoCuenta.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTipoCuenta.BackgroundColor = System.Drawing.Color.White;
            this.dgvTipoCuenta.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTipoCuenta.ColumnHeadersHeight = 38;
            this.dgvTipoCuenta.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TipoCuentaID,
            this.Nombre,
            this.Descripcion,
            this.MontoMinimoApertura,
            this.SaldoMinimo,
            this.ComisionMantenimiento,
            this.TasaInteres,
            this.Estado});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTipoCuenta.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTipoCuenta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTipoCuenta.Location = new System.Drawing.Point(15, 8);
            this.dgvTipoCuenta.MultiSelect = false;
            this.dgvTipoCuenta.Name = "dgvTipoCuenta";
            this.dgvTipoCuenta.ReadOnly = true;
            this.dgvTipoCuenta.RowHeadersVisible = false;
            this.dgvTipoCuenta.RowTemplate.Height = 38;
            this.dgvTipoCuenta.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTipoCuenta.Size = new System.Drawing.Size(1070, 364);
            this.dgvTipoCuenta.TabIndex = 0;
            this.dgvTipoCuenta.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvTipoCuenta_CellFormatting);
            this.dgvTipoCuenta.SelectionChanged += new System.EventHandler(this.DgvTipoCuenta_SelectionChanged);
            // 
            // TipoCuentaID
            // 
            this.TipoCuentaID.DataPropertyName = "Id";
            this.TipoCuentaID.HeaderText = "ID";
            this.TipoCuentaID.Name = "TipoCuentaID";
            this.TipoCuentaID.ReadOnly = true;
            // 
            // Nombre
            // 
            this.Nombre.DataPropertyName = "Nombre";
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            // 
            // Descripcion
            // 
            this.Descripcion.DataPropertyName = "Descripcion";
            this.Descripcion.HeaderText = "Descripción";
            this.Descripcion.Name = "Descripcion";
            this.Descripcion.ReadOnly = true;
            // 
            // MontoMinimoApertura
            // 
            this.MontoMinimoApertura.DataPropertyName = "MontoMinimoApertura";
            this.MontoMinimoApertura.HeaderText = "Monto Mín. Apertura";
            this.MontoMinimoApertura.Name = "MontoMinimoApertura";
            this.MontoMinimoApertura.ReadOnly = true;
            // 
            // SaldoMinimo
            // 
            this.SaldoMinimo.DataPropertyName = "Saldominimo";
            this.SaldoMinimo.HeaderText = "Saldo Mínimo";
            this.SaldoMinimo.Name = "SaldoMinimo";
            this.SaldoMinimo.ReadOnly = true;
            // 
            // ComisionMantenimiento
            // 
            this.ComisionMantenimiento.DataPropertyName = "Comisionmantenimiento";
            this.ComisionMantenimiento.HeaderText = "Comisión Mant.";
            this.ComisionMantenimiento.Name = "ComisionMantenimiento";
            this.ComisionMantenimiento.ReadOnly = true;
            // 
            // TasaInteres
            // 
            this.TasaInteres.DataPropertyName = "TasaInteres";
            this.TasaInteres.HeaderText = "Tasa Interés";
            this.TasaInteres.Name = "TasaInteres";
            this.TasaInteres.ReadOnly = true;
            // 
            // Estado
            // 
            this.Estado.DataPropertyName = "Activo";
            this.Estado.HeaderText = "Estado";
            this.Estado.Name = "Estado";
            this.Estado.ReadOnly = true;
            // 
            // Frm_TipoCuenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = BankTheme.Gray50;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelAcciones);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelEstadisticas);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1116, 639);
            this.Name = "Frm_TipoCuenta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Bancario - Tipos de Cuenta";
            this.Load += new System.EventHandler(this.Frm_TipoCuenta_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelEstadisticas.ResumeLayout(false);
            this.cardStat3.ResumeLayout(false);
            this.cardStat2.ResumeLayout(false);
            this.cardStat1.ResumeLayout(false);
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelAcciones.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipoCuenta)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelEstadisticas;
        private System.Windows.Forms.Panel cardStat1;
        private System.Windows.Forms.Label lblTotalTipos;
        private System.Windows.Forms.Label lblTituloTotal;
        private System.Windows.Forms.Panel cardStat3;
        private System.Windows.Forms.Label lblStat3Valor;
        private System.Windows.Forms.Label lblStat3Titulo;
        private System.Windows.Forms.Panel cardStat2;
        private System.Windows.Forms.Label lblActivosTipos;
        private System.Windows.Forms.Label lblTituloActivos;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblIconoBuscar;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnEliminarTipo;
        private System.Windows.Forms.Button btnEditarTipo;
        private System.Windows.Forms.Button btnNuevoTipo;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dgvTipoCuenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn TipoCuentaID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn MontoMinimoApertura;
        private System.Windows.Forms.DataGridViewTextBoxColumn SaldoMinimo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ComisionMantenimiento;
        private System.Windows.Forms.DataGridViewTextBoxColumn TasaInteres;
        private System.Windows.Forms.DataGridViewTextBoxColumn Estado;
    }
}