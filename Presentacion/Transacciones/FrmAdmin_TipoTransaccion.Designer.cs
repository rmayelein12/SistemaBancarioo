namespace Presentacion.Transacciones
{
    partial class FrmAdmin_TipoTransaccion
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
            this.components = new System.ComponentModel.Container();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelStats = new System.Windows.Forms.Panel();
            this.cardStat1 = new System.Windows.Forms.Panel();
            this.lblTotalTiposCount = new System.Windows.Forms.Label();
            this.lblTotalTiposSubtitle = new System.Windows.Forms.Label();
            this.pbTotalTiposIcon = new System.Windows.Forms.PictureBox();
            this.cardStat2 = new System.Windows.Forms.Panel();
            this.lblTiposActivosCount = new System.Windows.Forms.Label();
            this.lblTiposActivosSubtitle = new System.Windows.Forms.Label();
            this.pbTiposActivosIcon = new System.Windows.Forms.PictureBox();
            this.cardStat3 = new System.Windows.Forms.Panel();
            this.lblTiposInactivosCount = new System.Windows.Forms.Label();
            this.lblTiposInactivosSubtitle = new System.Windows.Forms.Label();
            this.pbTiposInactivosIcon = new System.Windows.Forms.PictureBox();
            this.cardStat4 = new System.Windows.Forms.Panel();
            this.lblPendientesCount = new System.Windows.Forms.Label();
            this.lblPendientesSubtitle = new System.Windows.Forms.Label();
            this.pbPendientesIcon = new System.Windows.Forms.PictureBox();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnActivateDeactivate = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.timerDateTime = new System.Windows.Forms.Timer(this.components);
            this.panelHeader.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.cardStat1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTotalTiposIcon)).BeginInit();
            this.cardStat2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTiposActivosIcon)).BeginInit();
            this.cardStat3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTiposInactivosIcon)).BeginInit();
            this.cardStat4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPendientesIcon)).BeginInit();
            this.panelFiltros.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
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
            this.lblTitulo.Size = new System.Drawing.Size(339, 21);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "⚙️ Administración de Tipos de Transacción";
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.panelStats.Controls.Add(this.cardStat1);
            this.panelStats.Controls.Add(this.cardStat2);
            this.panelStats.Controls.Add(this.cardStat3);
            this.panelStats.Controls.Add(this.cardStat4);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStats.Location = new System.Drawing.Point(0, 50);
            this.panelStats.Name = "panelStats";
            this.panelStats.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.panelStats.Size = new System.Drawing.Size(1100, 74);
            this.panelStats.TabIndex = 1;
            // 
            // cardStat1
            // 
            this.cardStat1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.cardStat1.Controls.Add(this.lblTotalTiposCount);
            this.cardStat1.Controls.Add(this.lblTotalTiposSubtitle);
            this.cardStat1.Controls.Add(this.pbTotalTiposIcon);
            this.cardStat1.Location = new System.Drawing.Point(18, 6);
            this.cardStat1.Name = "cardStat1";
            this.cardStat1.Size = new System.Drawing.Size(250, 60);
            this.cardStat1.TabIndex = 0;
            // 
            // lblTotalTiposCount
            // 
            this.lblTotalTiposCount.AutoSize = true;
            this.lblTotalTiposCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalTiposCount.ForeColor = System.Drawing.Color.White;
            this.lblTotalTiposCount.Location = new System.Drawing.Point(52, 6);
            this.lblTotalTiposCount.Name = "lblTotalTiposCount";
            this.lblTotalTiposCount.Size = new System.Drawing.Size(28, 32);
            this.lblTotalTiposCount.TabIndex = 1;
            this.lblTotalTiposCount.Text = "0";
            // 
            // lblTotalTiposSubtitle
            // 
            this.lblTotalTiposSubtitle.AutoSize = true;
            this.lblTotalTiposSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTotalTiposSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lblTotalTiposSubtitle.Location = new System.Drawing.Point(52, 36);
            this.lblTotalTiposSubtitle.Name = "lblTotalTiposSubtitle";
            this.lblTotalTiposSubtitle.Size = new System.Drawing.Size(85, 13);
            this.lblTotalTiposSubtitle.TabIndex = 2;
            this.lblTotalTiposSubtitle.Text = "TOTAL DE TIPOS";
            // 
            // pbTotalTiposIcon
            // 
            this.pbTotalTiposIcon.Location = new System.Drawing.Point(8, 6);
            this.pbTotalTiposIcon.Name = "pbTotalTiposIcon";
            this.pbTotalTiposIcon.Size = new System.Drawing.Size(40, 40);
            this.pbTotalTiposIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbTotalTiposIcon.TabIndex = 0;
            this.pbTotalTiposIcon.TabStop = false;
            // 
            // cardStat2
            // 
            this.cardStat2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.cardStat2.Controls.Add(this.lblTiposActivosCount);
            this.cardStat2.Controls.Add(this.lblTiposActivosSubtitle);
            this.cardStat2.Controls.Add(this.pbTiposActivosIcon);
            this.cardStat2.Location = new System.Drawing.Point(288, 6);
            this.cardStat2.Name = "cardStat2";
            this.cardStat2.Size = new System.Drawing.Size(250, 60);
            this.cardStat2.TabIndex = 1;
            // 
            // lblTiposActivosCount
            // 
            this.lblTiposActivosCount.AutoSize = true;
            this.lblTiposActivosCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTiposActivosCount.ForeColor = System.Drawing.Color.White;
            this.lblTiposActivosCount.Location = new System.Drawing.Point(52, 6);
            this.lblTiposActivosCount.Name = "lblTiposActivosCount";
            this.lblTiposActivosCount.Size = new System.Drawing.Size(28, 32);
            this.lblTiposActivosCount.TabIndex = 1;
            this.lblTiposActivosCount.Text = "0";
            // 
            // lblTiposActivosSubtitle
            // 
            this.lblTiposActivosSubtitle.AutoSize = true;
            this.lblTiposActivosSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTiposActivosSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lblTiposActivosSubtitle.Location = new System.Drawing.Point(52, 36);
            this.lblTiposActivosSubtitle.Name = "lblTiposActivosSubtitle";
            this.lblTiposActivosSubtitle.Size = new System.Drawing.Size(83, 13);
            this.lblTiposActivosSubtitle.TabIndex = 2;
            this.lblTiposActivosSubtitle.Text = "TIPOS ACTIVOS";
            // 
            // pbTiposActivosIcon
            // 
            this.pbTiposActivosIcon.Location = new System.Drawing.Point(8, 6);
            this.pbTiposActivosIcon.Name = "pbTiposActivosIcon";
            this.pbTiposActivosIcon.Size = new System.Drawing.Size(40, 40);
            this.pbTiposActivosIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbTiposActivosIcon.TabIndex = 0;
            this.pbTiposActivosIcon.TabStop = false;
            // 
            // cardStat3
            // 
            this.cardStat3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.cardStat3.Controls.Add(this.lblTiposInactivosCount);
            this.cardStat3.Controls.Add(this.lblTiposInactivosSubtitle);
            this.cardStat3.Controls.Add(this.pbTiposInactivosIcon);
            this.cardStat3.Location = new System.Drawing.Point(558, 6);
            this.cardStat3.Name = "cardStat3";
            this.cardStat3.Size = new System.Drawing.Size(250, 60);
            this.cardStat3.TabIndex = 2;
            // 
            // lblTiposInactivosCount
            // 
            this.lblTiposInactivosCount.AutoSize = true;
            this.lblTiposInactivosCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTiposInactivosCount.ForeColor = System.Drawing.Color.White;
            this.lblTiposInactivosCount.Location = new System.Drawing.Point(52, 6);
            this.lblTiposInactivosCount.Name = "lblTiposInactivosCount";
            this.lblTiposInactivosCount.Size = new System.Drawing.Size(28, 32);
            this.lblTiposInactivosCount.TabIndex = 1;
            this.lblTiposInactivosCount.Text = "0";
            // 
            // lblTiposInactivosSubtitle
            // 
            this.lblTiposInactivosSubtitle.AutoSize = true;
            this.lblTiposInactivosSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTiposInactivosSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lblTiposInactivosSubtitle.Location = new System.Drawing.Point(52, 36);
            this.lblTiposInactivosSubtitle.Name = "lblTiposInactivosSubtitle";
            this.lblTiposInactivosSubtitle.Size = new System.Drawing.Size(94, 13);
            this.lblTiposInactivosSubtitle.TabIndex = 2;
            this.lblTiposInactivosSubtitle.Text = "TIPOS INACTIVOS";
            // 
            // pbTiposInactivosIcon
            // 
            this.pbTiposInactivosIcon.Location = new System.Drawing.Point(8, 6);
            this.pbTiposInactivosIcon.Name = "pbTiposInactivosIcon";
            this.pbTiposInactivosIcon.Size = new System.Drawing.Size(40, 40);
            this.pbTiposInactivosIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbTiposInactivosIcon.TabIndex = 0;
            this.pbTiposInactivosIcon.TabStop = false;
            // 
            // cardStat4
            // 
            this.cardStat4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.cardStat4.Controls.Add(this.lblPendientesCount);
            this.cardStat4.Controls.Add(this.lblPendientesSubtitle);
            this.cardStat4.Controls.Add(this.pbPendientesIcon);
            this.cardStat4.Location = new System.Drawing.Point(828, 6);
            this.cardStat4.Name = "cardStat4";
            this.cardStat4.Size = new System.Drawing.Size(250, 60);
            this.cardStat4.TabIndex = 3;
            // 
            // lblPendientesCount
            // 
            this.lblPendientesCount.AutoSize = true;
            this.lblPendientesCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPendientesCount.ForeColor = System.Drawing.Color.White;
            this.lblPendientesCount.Location = new System.Drawing.Point(52, 6);
            this.lblPendientesCount.Name = "lblPendientesCount";
            this.lblPendientesCount.Size = new System.Drawing.Size(28, 32);
            this.lblPendientesCount.TabIndex = 1;
            this.lblPendientesCount.Text = "0";
            this.lblPendientesCount.Click += new System.EventHandler(this.lblPendientesCount_Click);
            // 
            // lblPendientesSubtitle
            // 
            this.lblPendientesSubtitle.AutoSize = true;
            this.lblPendientesSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPendientesSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lblPendientesSubtitle.Location = new System.Drawing.Point(52, 36);
            this.lblPendientesSubtitle.Name = "lblPendientesSubtitle";
            this.lblPendientesSubtitle.Size = new System.Drawing.Size(69, 13);
            this.lblPendientesSubtitle.TabIndex = 2;
            this.lblPendientesSubtitle.Text = "PENDIENTES";
            // 
            // pbPendientesIcon
            // 
            this.pbPendientesIcon.Location = new System.Drawing.Point(8, 6);
            this.pbPendientesIcon.Name = "pbPendientesIcon";
            this.pbPendientesIcon.Size = new System.Drawing.Size(40, 40);
            this.pbPendientesIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbPendientesIcon.TabIndex = 0;
            this.pbPendientesIcon.TabStop = false;
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.White;
            this.panelFiltros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFiltros.Controls.Add(this.btnClearFilter);
            this.panelFiltros.Controls.Add(this.btnApplyFilter);
            this.panelFiltros.Controls.Add(this.comboBox1);
            this.panelFiltros.Controls.Add(this.lblEstado);
            this.panelFiltros.Controls.Add(this.txtSearch);
            this.panelFiltros.Controls.Add(this.lblBuscar);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 124);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelFiltros.Size = new System.Drawing.Size(1100, 50);
            this.panelFiltros.TabIndex = 2;
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.BackColor = System.Drawing.Color.White;
            this.btnClearFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnClearFilter.FlatAppearance.BorderSize = 2;
            this.btnClearFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnClearFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnClearFilter.Location = new System.Drawing.Point(685, 11);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(90, 28);
            this.btnClearFilter.TabIndex = 5;
            this.btnClearFilter.Text = "Limpiar";
            this.btnClearFilter.UseVisualStyleBackColor = false;
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.btnApplyFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApplyFilter.FlatAppearance.BorderSize = 0;
            this.btnApplyFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnApplyFilter.ForeColor = System.Drawing.Color.White;
            this.btnApplyFilter.Location = new System.Drawing.Point(580, 11);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(90, 28);
            this.btnApplyFilter.TabIndex = 4;
            this.btnApplyFilter.Text = "Aplicar";
            this.btnApplyFilter.UseVisualStyleBackColor = false;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(410, 13);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(150, 23);
            this.comboBox1.TabIndex = 3;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblEstado.Location = new System.Drawing.Point(350, 16);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(46, 15);
            this.lblEstado.TabIndex = 2;
            this.lblEstado.Text = "Estado:";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(80, 13);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 23);
            this.txtSearch.TabIndex = 1;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblBuscar.Location = new System.Drawing.Point(15, 16);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(63, 15);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "🔍 Buscar:";
            // 
            // panelActions
            // 
            this.panelActions.BackColor = System.Drawing.Color.White;
            this.panelActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelActions.Controls.Add(this.btnRefresh);
            this.panelActions.Controls.Add(this.btnActivateDeactivate);
            this.panelActions.Controls.Add(this.btnEdit);
            this.panelActions.Controls.Add(this.btnNew);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelActions.Location = new System.Drawing.Point(0, 174);
            this.panelActions.Name = "panelActions";
            this.panelActions.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelActions.Size = new System.Drawing.Size(1100, 50);
            this.panelActions.TabIndex = 3;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(388, 11);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "🔄 Refrescar";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnActivateDeactivate
            // 
            this.btnActivateDeactivate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnActivateDeactivate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActivateDeactivate.FlatAppearance.BorderSize = 0;
            this.btnActivateDeactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivateDeactivate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnActivateDeactivate.ForeColor = System.Drawing.Color.White;
            this.btnActivateDeactivate.Location = new System.Drawing.Point(238, 11);
            this.btnActivateDeactivate.Name = "btnActivateDeactivate";
            this.btnActivateDeactivate.Size = new System.Drawing.Size(140, 30);
            this.btnActivateDeactivate.TabIndex = 2;
            this.btnActivateDeactivate.Text = "⚡ Activar/Desactivar";
            this.btnActivateDeactivate.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(128, 11);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 30);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "✏️ Editar";
            this.btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(18, 11);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 30);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "➕ Nuevo";
            this.btnNew.UseVisualStyleBackColor = false;
            // 
            // panelGrid
            // 
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Controls.Add(this.dataGridView1);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 224);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(15, 10, 15, 15);
            this.panelGrid.Size = new System.Drawing.Size(1100, 376);
            this.panelGrid.TabIndex = 4;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridView1.ColumnHeadersHeight = 38;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dataGridView1.Location = new System.Drawing.Point(18, 13);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 38;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1064, 348);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // timerDateTime
            // 
            this.timerDateTime.Enabled = true;
            this.timerDateTime.Interval = 1000;
            // 
            // FrmAdmin_TipoTransaccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelActions);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(1116, 639);
            this.Name = "FrmAdmin_TipoTransaccion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administración de Tipos de Transacción";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmAdmin_TipoTransaccion_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelStats.ResumeLayout(false);
            this.cardStat1.ResumeLayout(false);
            this.cardStat1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTotalTiposIcon)).EndInit();
            this.cardStat2.ResumeLayout(false);
            this.cardStat2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTiposActivosIcon)).EndInit();
            this.cardStat3.ResumeLayout(false);
            this.cardStat3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTiposInactivosIcon)).EndInit();
            this.cardStat4.ResumeLayout(false);
            this.cardStat4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPendientesIcon)).EndInit();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelActions.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Panel cardStat1;
        private System.Windows.Forms.Label lblTotalTiposCount;
        private System.Windows.Forms.Label lblTotalTiposSubtitle;
        private System.Windows.Forms.PictureBox pbTotalTiposIcon;
        private System.Windows.Forms.Label lblTiposActivosCount;
        private System.Windows.Forms.Label lblTiposActivosSubtitle;
        private System.Windows.Forms.PictureBox pbTiposActivosIcon;
        private System.Windows.Forms.Panel cardStat3;
        private System.Windows.Forms.Label lblTiposInactivosCount;
        private System.Windows.Forms.Label lblTiposInactivosSubtitle;
        private System.Windows.Forms.PictureBox pbTiposInactivosIcon;
        private System.Windows.Forms.Panel cardStat4;
        private System.Windows.Forms.Label lblPendientesCount;
        private System.Windows.Forms.Label lblPendientesSubtitle;
        private System.Windows.Forms.PictureBox pbPendientesIcon;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnActivateDeactivate;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Timer timerDateTime;
        private System.Windows.Forms.Panel cardStat2;
    }
}