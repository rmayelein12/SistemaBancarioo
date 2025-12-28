namespace Presentacion.Sistema
{
    partial class FrmLogTransaccionesLista
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel pnlStat1;
        private System.Windows.Forms.Label lblStat1Valor;
        private System.Windows.Forms.Label lblStat1Titulo;
        private System.Windows.Forms.Panel pnlStat2;
        private System.Windows.Forms.Label lblStat2Valor;
        private System.Windows.Forms.Label lblStat2Titulo;
        private System.Windows.Forms.Panel pnlStat3;
        private System.Windows.Forms.Label lblStat3Valor;
        private System.Windows.Forms.Label lblStat3Titulo;
        private System.Windows.Forms.Panel pnlStat4;
        private System.Windows.Forms.Label lblStat4Valor;
        private System.Windows.Forms.Label lblStat4Titulo;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Label lblFiltros;
        private System.Windows.Forms.Label lblTipoOp;
        private System.Windows.Forms.ComboBox cboTipoOperacion;
        private System.Windows.Forms.Label lblUsuarioFiltro;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblCanal;
        private System.Windows.Forms.ComboBox cboCanal;
        private System.Windows.Forms.Label lblFechaDesde;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio;
        private System.Windows.Forms.Label lblFechaHasta;
        private System.Windows.Forms.DateTimePicker dtpFechaFin;
        private System.Windows.Forms.CheckBox chkFiltroFecha;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnExportarExcel;
        private System.Windows.Forms.Button btnExportarPDF;
        private System.Windows.Forms.Panel pnlTabla;
        private System.Windows.Forms.Label lblTituloTabla;
        private System.Windows.Forms.Label lblTotalRegistros;
        private System.Windows.Forms.DataGridView dgvLogs;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblTotalLogs;
        private System.Windows.Forms.Button btnCerrar;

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
            this.pnlStats = new System.Windows.Forms.Panel();
            this.pnlStat1 = new System.Windows.Forms.Panel();
            this.lblStat1Valor = new System.Windows.Forms.Label();
            this.lblStat1Titulo = new System.Windows.Forms.Label();
            this.pnlStat2 = new System.Windows.Forms.Panel();
            this.lblStat2Valor = new System.Windows.Forms.Label();
            this.lblStat2Titulo = new System.Windows.Forms.Label();
            this.pnlStat3 = new System.Windows.Forms.Panel();
            this.lblStat3Valor = new System.Windows.Forms.Label();
            this.lblStat3Titulo = new System.Windows.Forms.Label();
            this.pnlStat4 = new System.Windows.Forms.Panel();
            this.lblStat4Valor = new System.Windows.Forms.Label();
            this.lblStat4Titulo = new System.Windows.Forms.Label();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.lblFiltros = new System.Windows.Forms.Label();
            this.lblTipoOp = new System.Windows.Forms.Label();
            this.cboTipoOperacion = new System.Windows.Forms.ComboBox();
            this.lblUsuarioFiltro = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblCanal = new System.Windows.Forms.Label();
            this.cboCanal = new System.Windows.Forms.ComboBox();
            this.lblFechaDesde = new System.Windows.Forms.Label();
            this.dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.lblFechaHasta = new System.Windows.Forms.Label();
            this.dtpFechaFin = new System.Windows.Forms.DateTimePicker();
            this.chkFiltroFecha = new System.Windows.Forms.CheckBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.btnExportarPDF = new System.Windows.Forms.Button();
            this.pnlTabla = new System.Windows.Forms.Panel();
            this.lblTituloTabla = new System.Windows.Forms.Label();
            this.lblTotalRegistros = new System.Windows.Forms.Label();
            this.dgvLogs = new System.Windows.Forms.DataGridView();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblTotalLogs = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.pnlStats.SuspendLayout();
            this.pnlStat1.SuspendLayout();
            this.pnlStat2.SuspendLayout();
            this.pnlStat3.SuspendLayout();
            this.pnlStat4.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlStats
            // 
            this.pnlStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.pnlStats.Controls.Add(this.pnlStat1);
            this.pnlStats.Controls.Add(this.pnlStat2);
            this.pnlStats.Controls.Add(this.pnlStat3);
            this.pnlStats.Controls.Add(this.pnlStat4);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStats.Location = new System.Drawing.Point(0, 0);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Padding = new System.Windows.Forms.Padding(17);
            this.pnlStats.Size = new System.Drawing.Size(1139, 98);
            this.pnlStats.TabIndex = 1;
            // 
            // pnlStat1
            // 
            this.pnlStat1.BackColor = System.Drawing.Color.White;
            this.pnlStat1.Controls.Add(this.lblStat1Valor);
            this.pnlStat1.Controls.Add(this.lblStat1Titulo);
            this.pnlStat1.Location = new System.Drawing.Point(17, 12);
            this.pnlStat1.Name = "pnlStat1";
            this.pnlStat1.Size = new System.Drawing.Size(223, 69);
            this.pnlStat1.TabIndex = 0;
            this.pnlStat1.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintStatCard);
            // 
            // lblStat1Valor
            // 
            this.lblStat1Valor.AutoSize = true;
            this.lblStat1Valor.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblStat1Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStat1Valor.Location = new System.Drawing.Point(17, 30);
            this.lblStat1Valor.Name = "lblStat1Valor";
            this.lblStat1Valor.Size = new System.Drawing.Size(33, 37);
            this.lblStat1Valor.TabIndex = 1;
            this.lblStat1Valor.Text = "0";
            // 
            // lblStat1Titulo
            // 
            this.lblStat1Titulo.AutoSize = true;
            this.lblStat1Titulo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStat1Titulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblStat1Titulo.Location = new System.Drawing.Point(17, 13);
            this.lblStat1Titulo.Name = "lblStat1Titulo";
            this.lblStat1Titulo.Size = new System.Drawing.Size(98, 13);
            this.lblStat1Titulo.TabIndex = 0;
            this.lblStat1Titulo.Text = "Total de Registros";
            // 
            // pnlStat2
            // 
            this.pnlStat2.BackColor = System.Drawing.Color.White;
            this.pnlStat2.Controls.Add(this.lblStat2Valor);
            this.pnlStat2.Controls.Add(this.lblStat2Titulo);
            this.pnlStat2.Location = new System.Drawing.Point(288, 12);
            this.pnlStat2.Name = "pnlStat2";
            this.pnlStat2.Size = new System.Drawing.Size(223, 69);
            this.pnlStat2.TabIndex = 1;
            this.pnlStat2.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintStatCard);
            // 
            // lblStat2Valor
            // 
            this.lblStat2Valor.AutoSize = true;
            this.lblStat2Valor.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblStat2Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStat2Valor.Location = new System.Drawing.Point(17, 30);
            this.lblStat2Valor.Name = "lblStat2Valor";
            this.lblStat2Valor.Size = new System.Drawing.Size(33, 37);
            this.lblStat2Valor.TabIndex = 1;
            this.lblStat2Valor.Text = "0";
            // 
            // lblStat2Titulo
            // 
            this.lblStat2Titulo.AutoSize = true;
            this.lblStat2Titulo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStat2Titulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblStat2Titulo.Location = new System.Drawing.Point(17, 13);
            this.lblStat2Titulo.Name = "lblStat2Titulo";
            this.lblStat2Titulo.Size = new System.Drawing.Size(27, 13);
            this.lblStat2Titulo.TabIndex = 0;
            this.lblStat2Titulo.Text = "Hoy";
            // 
            // pnlStat3
            // 
            this.pnlStat3.BackColor = System.Drawing.Color.White;
            this.pnlStat3.Controls.Add(this.lblStat3Valor);
            this.pnlStat3.Controls.Add(this.lblStat3Titulo);
            this.pnlStat3.Location = new System.Drawing.Point(555, 12);
            this.pnlStat3.Name = "pnlStat3";
            this.pnlStat3.Size = new System.Drawing.Size(223, 69);
            this.pnlStat3.TabIndex = 2;
            this.pnlStat3.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintStatCard);
            // 
            // lblStat3Valor
            // 
            this.lblStat3Valor.AutoSize = true;
            this.lblStat3Valor.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblStat3Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStat3Valor.Location = new System.Drawing.Point(17, 30);
            this.lblStat3Valor.Name = "lblStat3Valor";
            this.lblStat3Valor.Size = new System.Drawing.Size(33, 37);
            this.lblStat3Valor.TabIndex = 1;
            this.lblStat3Valor.Text = "0";
            // 
            // lblStat3Titulo
            // 
            this.lblStat3Titulo.AutoSize = true;
            this.lblStat3Titulo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStat3Titulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblStat3Titulo.Location = new System.Drawing.Point(17, 13);
            this.lblStat3Titulo.Name = "lblStat3Titulo";
            this.lblStat3Titulo.Size = new System.Drawing.Size(71, 13);
            this.lblStat3Titulo.TabIndex = 0;
            this.lblStat3Titulo.Text = "Esta Semana";
            // 
            // pnlStat4
            // 
            this.pnlStat4.BackColor = System.Drawing.Color.White;
            this.pnlStat4.Controls.Add(this.lblStat4Valor);
            this.pnlStat4.Controls.Add(this.lblStat4Titulo);
            this.pnlStat4.Location = new System.Drawing.Point(829, 12);
            this.pnlStat4.Name = "pnlStat4";
            this.pnlStat4.Size = new System.Drawing.Size(223, 69);
            this.pnlStat4.TabIndex = 3;
            this.pnlStat4.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintStatCard);
            // 
            // lblStat4Valor
            // 
            this.lblStat4Valor.AutoSize = true;
            this.lblStat4Valor.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblStat4Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStat4Valor.Location = new System.Drawing.Point(17, 30);
            this.lblStat4Valor.Name = "lblStat4Valor";
            this.lblStat4Valor.Size = new System.Drawing.Size(33, 37);
            this.lblStat4Valor.TabIndex = 1;
            this.lblStat4Valor.Text = "0";
            // 
            // lblStat4Titulo
            // 
            this.lblStat4Titulo.AutoSize = true;
            this.lblStat4Titulo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStat4Titulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblStat4Titulo.Location = new System.Drawing.Point(17, 13);
            this.lblStat4Titulo.Name = "lblStat4Titulo";
            this.lblStat4Titulo.Size = new System.Drawing.Size(52, 13);
            this.lblStat4Titulo.TabIndex = 0;
            this.lblStat4Titulo.Text = "Este Mes";
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.pnlFiltros.Controls.Add(this.lblFiltros);
            this.pnlFiltros.Controls.Add(this.lblTipoOp);
            this.pnlFiltros.Controls.Add(this.cboTipoOperacion);
            this.pnlFiltros.Controls.Add(this.lblUsuarioFiltro);
            this.pnlFiltros.Controls.Add(this.txtUsuario);
            this.pnlFiltros.Controls.Add(this.lblCanal);
            this.pnlFiltros.Controls.Add(this.cboCanal);
            this.pnlFiltros.Controls.Add(this.lblFechaDesde);
            this.pnlFiltros.Controls.Add(this.dtpFechaInicio);
            this.pnlFiltros.Controls.Add(this.lblFechaHasta);
            this.pnlFiltros.Controls.Add(this.dtpFechaFin);
            this.pnlFiltros.Controls.Add(this.chkFiltroFecha);
            this.pnlFiltros.Controls.Add(this.btnBuscar);
            this.pnlFiltros.Controls.Add(this.btnLimpiar);
            this.pnlFiltros.Controls.Add(this.btnExportarExcel);
            this.pnlFiltros.Controls.Add(this.btnExportarPDF);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(0, 98);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Padding = new System.Windows.Forms.Padding(17);
            this.pnlFiltros.Size = new System.Drawing.Size(1139, 117);
            this.pnlFiltros.TabIndex = 2;
            // 
            // lblFiltros
            // 
            this.lblFiltros.AutoSize = true;
            this.lblFiltros.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblFiltros.Location = new System.Drawing.Point(20, 3);
            this.lblFiltros.Name = "lblFiltros";
            this.lblFiltros.Size = new System.Drawing.Size(155, 15);
            this.lblFiltros.TabIndex = 0;
            this.lblFiltros.Text = "🔍 FILTROS DE BÚSQUEDA";
            // 
            // lblTipoOp
            // 
            this.lblTipoOp.AutoSize = true;
            this.lblTipoOp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoOp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblTipoOp.Location = new System.Drawing.Point(20, 29);
            this.lblTipoOp.Name = "lblTipoOp";
            this.lblTipoOp.Size = new System.Drawing.Size(108, 15);
            this.lblTipoOp.TabIndex = 1;
            this.lblTipoOp.Text = "Tipo de Operación";
            // 
            // cboTipoOperacion
            // 
            this.cboTipoOperacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoOperacion.FormattingEnabled = true;
            this.cboTipoOperacion.Items.AddRange(new object[] {
            "Todas",
            "Depósito",
            "Retiro",
            "Transferencia",
            "Pago"});
            this.cboTipoOperacion.Location = new System.Drawing.Point(20, 47);
            this.cboTipoOperacion.Name = "cboTipoOperacion";
            this.cboTipoOperacion.Size = new System.Drawing.Size(172, 21);
            this.cboTipoOperacion.TabIndex = 2;
            // 
            // lblUsuarioFiltro
            // 
            this.lblUsuarioFiltro.AutoSize = true;
            this.lblUsuarioFiltro.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsuarioFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblUsuarioFiltro.Location = new System.Drawing.Point(233, 29);
            this.lblUsuarioFiltro.Name = "lblUsuarioFiltro";
            this.lblUsuarioFiltro.Size = new System.Drawing.Size(49, 15);
            this.lblUsuarioFiltro.TabIndex = 3;
            this.lblUsuarioFiltro.Text = "Usuario";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(233, 47);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(172, 20);
            this.txtUsuario.TabIndex = 4;
            // 
            // lblCanal
            // 
            this.lblCanal.AutoSize = true;
            this.lblCanal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCanal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblCanal.Location = new System.Drawing.Point(443, 29);
            this.lblCanal.Name = "lblCanal";
            this.lblCanal.Size = new System.Drawing.Size(36, 15);
            this.lblCanal.TabIndex = 5;
            this.lblCanal.Text = "Canal";
            // 
            // cboCanal
            // 
            this.cboCanal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCanal.FormattingEnabled = true;
            this.cboCanal.Items.AddRange(new object[] {
            "Todos",
            "Web",
            "Móvil",
            "Cajero",
            "Sucursal"});
            this.cboCanal.Location = new System.Drawing.Point(443, 47);
            this.cboCanal.Name = "cboCanal";
            this.cboCanal.Size = new System.Drawing.Size(172, 21);
            this.cboCanal.TabIndex = 6;
            // 
            // lblFechaDesde
            // 
            this.lblFechaDesde.AutoSize = true;
            this.lblFechaDesde.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFechaDesde.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblFechaDesde.Location = new System.Drawing.Point(669, 29);
            this.lblFechaDesde.Name = "lblFechaDesde";
            this.lblFechaDesde.Size = new System.Drawing.Size(77, 15);
            this.lblFechaDesde.TabIndex = 9;
            this.lblFechaDesde.Text = "Fecha Desde";
            // 
            // dtpFechaInicio
            // 
            this.dtpFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaInicio.Location = new System.Drawing.Point(669, 47);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.Size = new System.Drawing.Size(172, 20);
            this.dtpFechaInicio.TabIndex = 10;
            // 
            // lblFechaHasta
            // 
            this.lblFechaHasta.AutoSize = true;
            this.lblFechaHasta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFechaHasta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblFechaHasta.Location = new System.Drawing.Point(854, 29);
            this.lblFechaHasta.Name = "lblFechaHasta";
            this.lblFechaHasta.Size = new System.Drawing.Size(73, 15);
            this.lblFechaHasta.TabIndex = 11;
            this.lblFechaHasta.Text = "Fecha Hasta";
            // 
            // dtpFechaFin
            // 
            this.dtpFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaFin.Location = new System.Drawing.Point(854, 47);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.Size = new System.Drawing.Size(172, 20);
            this.dtpFechaFin.TabIndex = 12;
            // 
            // chkFiltroFecha
            // 
            this.chkFiltroFecha.AutoSize = true;
            this.chkFiltroFecha.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkFiltroFecha.Location = new System.Drawing.Point(669, 77);
            this.chkFiltroFecha.Name = "chkFiltroFecha";
            this.chkFiltroFecha.Size = new System.Drawing.Size(139, 19);
            this.chkFiltroFecha.TabIndex = 13;
            this.chkFiltroFecha.Text = "Aplicar filtro de fecha";
            this.chkFiltroFecha.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(20, 77);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(111, 31);
            this.btnBuscar.TabIndex = 14;
            this.btnBuscar.Text = "🔍 Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(140, 77);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(129, 31);
            this.btnLimpiar.TabIndex = 15;
            this.btnLimpiar.Text = "🗑️ Limpiar Filtros";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiarFiltros_Click);
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Location = new System.Drawing.Point(277, 77);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(146, 31);
            this.btnExportarExcel.TabIndex = 16;
            this.btnExportarExcel.Text = "📤 Exportar a Excel";
            this.btnExportarExcel.UseVisualStyleBackColor = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // btnExportarPDF
            // 
            this.btnExportarPDF.Location = new System.Drawing.Point(432, 77);
            this.btnExportarPDF.Name = "btnExportarPDF";
            this.btnExportarPDF.Size = new System.Drawing.Size(137, 31);
            this.btnExportarPDF.TabIndex = 17;
            this.btnExportarPDF.Text = "📄 Exportar a PDF";
            this.btnExportarPDF.UseVisualStyleBackColor = true;
            this.btnExportarPDF.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // pnlTabla
            // 
            this.pnlTabla.BackColor = System.Drawing.Color.White;
            this.pnlTabla.Controls.Add(this.lblTituloTabla);
            this.pnlTabla.Controls.Add(this.lblTotalRegistros);
            this.pnlTabla.Controls.Add(this.dgvLogs);
            this.pnlTabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTabla.Location = new System.Drawing.Point(0, 215);
            this.pnlTabla.Name = "pnlTabla";
            this.pnlTabla.Padding = new System.Windows.Forms.Padding(17);
            this.pnlTabla.Size = new System.Drawing.Size(1139, 388);
            this.pnlTabla.TabIndex = 3;
            // 
            // lblTituloTabla
            // 
            this.lblTituloTabla.AutoSize = true;
            this.lblTituloTabla.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTituloTabla.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTituloTabla.Location = new System.Drawing.Point(16, 3);
            this.lblTituloTabla.Name = "lblTituloTabla";
            this.lblTituloTabla.Size = new System.Drawing.Size(140, 20);
            this.lblTituloTabla.TabIndex = 0;
            this.lblTituloTabla.Text = "Historial Completo";
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalRegistros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblTotalRegistros.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalRegistros.ForeColor = System.Drawing.Color.White;
            this.lblTotalRegistros.Location = new System.Drawing.Point(949, 3);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Padding = new System.Windows.Forms.Padding(9, 4, 9, 4);
            this.lblTotalRegistros.Size = new System.Drawing.Size(103, 26);
            this.lblTotalRegistros.TabIndex = 1;
            this.lblTotalRegistros.Text = "0 registros";
            this.lblTotalRegistros.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvLogs
            // 
            this.dgvLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLogs.Location = new System.Drawing.Point(20, 32);
            this.dgvLogs.Name = "dgvLogs";
            this.dgvLogs.Size = new System.Drawing.Size(1105, 318);
            this.dgvLogs.TabIndex = 2;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.pnlFooter.Controls.Add(this.lblTotalLogs);
            this.pnlFooter.Controls.Add(this.btnCerrar);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 603);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1139, 46);
            this.pnlFooter.TabIndex = 4;
            // 
            // lblTotalLogs
            // 
            this.lblTotalLogs.AutoSize = true;
            this.lblTotalLogs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalLogs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblTotalLogs.Location = new System.Drawing.Point(17, 19);
            this.lblTotalLogs.Name = "lblTotalLogs";
            this.lblTotalLogs.Size = new System.Drawing.Size(99, 15);
            this.lblTotalLogs.TabIndex = 0;
            this.lblTotalLogs.Text = "Total: 0 registros";
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.Location = new System.Drawing.Point(1019, 10);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(103, 31);
            this.btnCerrar.TabIndex = 1;
            this.btnCerrar.Text = "❌ Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // FrmLogTransaccionesLista
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1139, 649);
            this.Controls.Add(this.pnlTabla);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.pnlFooter);
            this.MaximizeBox = false;
            this.Name = "FrmLogTransaccionesLista";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Log de Transacciones - Sistema Bancario";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmLogTransaccionesLista_Load);
            this.pnlStats.ResumeLayout(false);
            this.pnlStat1.ResumeLayout(false);
            this.pnlStat1.PerformLayout();
            this.pnlStat2.ResumeLayout(false);
            this.pnlStat2.PerformLayout();
            this.pnlStat3.ResumeLayout(false);
            this.pnlStat3.PerformLayout();
            this.pnlStat4.ResumeLayout(false);
            this.pnlStat4.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlTabla.ResumeLayout(false);
            this.pnlTabla.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}