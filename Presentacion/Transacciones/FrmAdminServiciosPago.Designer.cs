namespace Presentacion.Transacciones
{
    partial class FrmAdminServiciosPago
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlInfoBar = new System.Windows.Forms.Panel();
            this.pnlCategorias = new System.Windows.Forms.Panel();
            this.lblCategoriasCount = new System.Windows.Forms.Label();
            this.lblCategoriasSubtitle = new System.Windows.Forms.Label();
            this.pbCategoriasIcon = new System.Windows.Forms.PictureBox();
            this.pnlServiciosActivos = new System.Windows.Forms.Panel();
            this.lblServiciosActivosCount = new System.Windows.Forms.Label();
            this.lblServiciosActivosSubtitle = new System.Windows.Forms.Label();
            this.pbServiciosActivosIcon = new System.Windows.Forms.PictureBox();
            this.pnlTotalServicios = new System.Windows.Forms.Panel();
            this.lblTotalServiciosCount = new System.Windows.Forms.Label();
            this.lblTotalServiciosSubtitle = new System.Windows.Forms.Label();
            this.pbTotalServiciosIcon = new System.Windows.Forms.PictureBox();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlFiltersAndActions = new System.Windows.Forms.Panel();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnActivateDeactivate = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerDateTime = new System.Windows.Forms.Timer(this.components);
            this.pnlInfoBar.SuspendLayout();
            this.pnlCategorias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCategoriasIcon)).BeginInit();
            this.pnlServiciosActivos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbServiciosActivosIcon)).BeginInit();
            this.pnlTotalServicios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTotalServiciosIcon)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlFiltersAndActions.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlInfoBar
            // 
            this.pnlInfoBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(165)))));
            this.pnlInfoBar.Controls.Add(this.pnlCategorias);
            this.pnlInfoBar.Controls.Add(this.pnlServiciosActivos);
            this.pnlInfoBar.Controls.Add(this.pnlTotalServicios);
            this.pnlInfoBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInfoBar.Location = new System.Drawing.Point(0, 0);
            this.pnlInfoBar.Name = "pnlInfoBar";
            this.pnlInfoBar.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.pnlInfoBar.Size = new System.Drawing.Size(1184, 86);
            this.pnlInfoBar.TabIndex = 1;
            this.pnlInfoBar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlInfoBar_Paint);
            // 
            // pnlCategorias
            // 
            this.pnlCategorias.BackColor = System.Drawing.Color.Transparent;
            this.pnlCategorias.Controls.Add(this.lblCategoriasCount);
            this.pnlCategorias.Controls.Add(this.lblCategoriasSubtitle);
            this.pnlCategorias.Controls.Add(this.pbCategoriasIcon);
            this.pnlCategorias.Location = new System.Drawing.Point(557, 12);
            this.pnlCategorias.Name = "pnlCategorias";
            this.pnlCategorias.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlCategorias.Size = new System.Drawing.Size(304, 60);
            this.pnlCategorias.TabIndex = 2;
            // 
            // lblCategoriasCount
            // 
            this.lblCategoriasCount.AutoSize = true;
            this.lblCategoriasCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCategoriasCount.ForeColor = System.Drawing.Color.White;
            this.lblCategoriasCount.Location = new System.Drawing.Point(78, 12);
            this.lblCategoriasCount.Name = "lblCategoriasCount";
            this.lblCategoriasCount.Size = new System.Drawing.Size(28, 32);
            this.lblCategoriasCount.TabIndex = 2;
            this.lblCategoriasCount.Text = "0";
            // 
            // lblCategoriasSubtitle
            // 
            this.lblCategoriasSubtitle.AutoSize = true;
            this.lblCategoriasSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCategoriasSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(255)))));
            this.lblCategoriasSubtitle.Location = new System.Drawing.Point(124, 22);
            this.lblCategoriasSubtitle.Name = "lblCategoriasSubtitle";
            this.lblCategoriasSubtitle.Size = new System.Drawing.Size(127, 15);
            this.lblCategoriasSubtitle.TabIndex = 1;
            this.lblCategoriasSubtitle.Text = "Categorías Disponibles";
            // 
            // pbCategoriasIcon
            // 
            this.pbCategoriasIcon.Location = new System.Drawing.Point(20, 10);
            this.pbCategoriasIcon.Name = "pbCategoriasIcon";
            this.pbCategoriasIcon.Size = new System.Drawing.Size(40, 40);
            this.pbCategoriasIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbCategoriasIcon.TabIndex = 0;
            this.pbCategoriasIcon.TabStop = false;
            // 
            // pnlServiciosActivos
            // 
            this.pnlServiciosActivos.BackColor = System.Drawing.Color.Transparent;
            this.pnlServiciosActivos.Controls.Add(this.lblServiciosActivosCount);
            this.pnlServiciosActivos.Controls.Add(this.lblServiciosActivosSubtitle);
            this.pnlServiciosActivos.Controls.Add(this.pbServiciosActivosIcon);
            this.pnlServiciosActivos.Location = new System.Drawing.Point(294, 12);
            this.pnlServiciosActivos.Name = "pnlServiciosActivos";
            this.pnlServiciosActivos.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlServiciosActivos.Size = new System.Drawing.Size(263, 60);
            this.pnlServiciosActivos.TabIndex = 1;
            // 
            // lblServiciosActivosCount
            // 
            this.lblServiciosActivosCount.AutoSize = true;
            this.lblServiciosActivosCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblServiciosActivosCount.ForeColor = System.Drawing.Color.White;
            this.lblServiciosActivosCount.Location = new System.Drawing.Point(78, 12);
            this.lblServiciosActivosCount.Name = "lblServiciosActivosCount";
            this.lblServiciosActivosCount.Size = new System.Drawing.Size(28, 32);
            this.lblServiciosActivosCount.TabIndex = 2;
            this.lblServiciosActivosCount.Text = "0";
            // 
            // lblServiciosActivosSubtitle
            // 
            this.lblServiciosActivosSubtitle.AutoSize = true;
            this.lblServiciosActivosSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblServiciosActivosSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(255)))));
            this.lblServiciosActivosSubtitle.Location = new System.Drawing.Point(128, 22);
            this.lblServiciosActivosSubtitle.Name = "lblServiciosActivosSubtitle";
            this.lblServiciosActivosSubtitle.Size = new System.Drawing.Size(71, 15);
            this.lblServiciosActivosSubtitle.TabIndex = 1;
            this.lblServiciosActivosSubtitle.Text = "0% del Total";
            // 
            // pbServiciosActivosIcon
            // 
            this.pbServiciosActivosIcon.Location = new System.Drawing.Point(20, 10);
            this.pbServiciosActivosIcon.Name = "pbServiciosActivosIcon";
            this.pbServiciosActivosIcon.Size = new System.Drawing.Size(40, 40);
            this.pbServiciosActivosIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbServiciosActivosIcon.TabIndex = 0;
            this.pbServiciosActivosIcon.TabStop = false;
            // 
            // pnlTotalServicios
            // 
            this.pnlTotalServicios.BackColor = System.Drawing.Color.Transparent;
            this.pnlTotalServicios.Controls.Add(this.lblTotalServiciosCount);
            this.pnlTotalServicios.Controls.Add(this.lblTotalServiciosSubtitle);
            this.pnlTotalServicios.Controls.Add(this.pbTotalServiciosIcon);
            this.pnlTotalServicios.Location = new System.Drawing.Point(33, 12);
            this.pnlTotalServicios.Name = "pnlTotalServicios";
            this.pnlTotalServicios.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlTotalServicios.Size = new System.Drawing.Size(261, 60);
            this.pnlTotalServicios.TabIndex = 0;
            // 
            // lblTotalServiciosCount
            // 
            this.lblTotalServiciosCount.AutoSize = true;
            this.lblTotalServiciosCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalServiciosCount.ForeColor = System.Drawing.Color.White;
            this.lblTotalServiciosCount.Location = new System.Drawing.Point(78, 12);
            this.lblTotalServiciosCount.Name = "lblTotalServiciosCount";
            this.lblTotalServiciosCount.Size = new System.Drawing.Size(28, 32);
            this.lblTotalServiciosCount.TabIndex = 2;
            this.lblTotalServiciosCount.Text = "0";
            // 
            // lblTotalServiciosSubtitle
            // 
            this.lblTotalServiciosSubtitle.AutoSize = true;
            this.lblTotalServiciosSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotalServiciosSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(255)))));
            this.lblTotalServiciosSubtitle.Location = new System.Drawing.Point(122, 22);
            this.lblTotalServiciosSubtitle.Name = "lblTotalServiciosSubtitle";
            this.lblTotalServiciosSubtitle.Size = new System.Drawing.Size(117, 15);
            this.lblTotalServiciosSubtitle.TabIndex = 1;
            this.lblTotalServiciosSubtitle.Text = "Servicios Registrados";
            // 
            // pbTotalServiciosIcon
            // 
            this.pbTotalServiciosIcon.Location = new System.Drawing.Point(20, 10);
            this.pbTotalServiciosIcon.Name = "pbTotalServiciosIcon";
            this.pbTotalServiciosIcon.Size = new System.Drawing.Size(40, 40);
            this.pbTotalServiciosIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbTotalServiciosIcon.TabIndex = 0;
            this.pbTotalServiciosIcon.TabStop = false;
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlMain.Controls.Add(this.pnlContent);
            this.pnlMain.Controls.Add(this.pnlFiltersAndActions);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 86);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.pnlMain.Size = new System.Drawing.Size(1184, 641);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Controls.Add(this.dataGridView1);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(30, 140);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(1);
            this.pnlContent.Size = new System.Drawing.Size(1124, 481);
            this.pnlContent.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 45;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(165)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.dataGridView1.Location = new System.Drawing.Point(1, 1);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(5);
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.RowTemplate.Height = 50;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1122, 479);
            this.dataGridView1.TabIndex = 0;
            // 
            // pnlFiltersAndActions
            // 
            this.pnlFiltersAndActions.BackColor = System.Drawing.Color.White;
            this.pnlFiltersAndActions.Controls.Add(this.pnlActions);
            this.pnlFiltersAndActions.Controls.Add(this.pnlFilters);
            this.pnlFiltersAndActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltersAndActions.Location = new System.Drawing.Point(30, 20);
            this.pnlFiltersAndActions.Name = "pnlFiltersAndActions";
            this.pnlFiltersAndActions.Size = new System.Drawing.Size(1124, 120);
            this.pnlFiltersAndActions.TabIndex = 0;
            // 
            // pnlActions
            // 
            this.pnlActions.Controls.Add(this.btnRefresh);
            this.pnlActions.Controls.Add(this.btnActivateDeactivate);
            this.pnlActions.Controls.Add(this.btnEdit);
            this.pnlActions.Controls.Add(this.btnNew);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlActions.Location = new System.Drawing.Point(0, 60);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlActions.Size = new System.Drawing.Size(1124, 60);
            this.pnlActions.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnRefresh.Location = new System.Drawing.Point(470, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 38);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "🔄 Actualizar";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnActivateDeactivate
            // 
            this.btnActivateDeactivate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnActivateDeactivate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActivateDeactivate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnActivateDeactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivateDeactivate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActivateDeactivate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnActivateDeactivate.Location = new System.Drawing.Point(320, 10);
            this.btnActivateDeactivate.Name = "btnActivateDeactivate";
            this.btnActivateDeactivate.Size = new System.Drawing.Size(140, 38);
            this.btnActivateDeactivate.TabIndex = 2;
            this.btnActivateDeactivate.Text = "⚡ Activar/Desact.";
            this.btnActivateDeactivate.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnEdit.Location = new System.Drawing.Point(170, 10);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(140, 38);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "✎ Editar";
            this.btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(109)))), ((int)(((byte)(184)))));
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(20, 10);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(140, 38);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "+ Nuevo Servicio";
            this.btnNew.UseVisualStyleBackColor = false;
            // 
            // pnlFilters
            // 
            this.pnlFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilters.Controls.Add(this.btnClearFilter);
            this.pnlFilters.Controls.Add(this.btnApplyFilter);
            this.pnlFilters.Controls.Add(this.cmbCategoria);
            this.pnlFilters.Controls.Add(this.txtSearch);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilters.Location = new System.Drawing.Point(0, 0);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlFilters.Size = new System.Drawing.Size(1124, 60);
            this.pnlFilters.TabIndex = 0;
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnClearFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnClearFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClearFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClearFilter.Location = new System.Drawing.Point(863, 10);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(80, 34);
            this.btnClearFilter.TabIndex = 3;
            this.btnClearFilter.Text = "Limpiar";
            this.btnClearFilter.UseVisualStyleBackColor = false;
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(109)))), ((int)(((byte)(184)))));
            this.btnApplyFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApplyFilter.FlatAppearance.BorderSize = 0;
            this.btnApplyFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnApplyFilter.ForeColor = System.Drawing.Color.White;
            this.btnApplyFilter.Location = new System.Drawing.Point(750, 11);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(80, 34);
            this.btnApplyFilter.TabIndex = 2;
            this.btnApplyFilter.Text = "🔍 Buscar";
            this.btnApplyFilter.UseVisualStyleBackColor = false;
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(420, 16);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(300, 25);
            this.cmbCategoria.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.txtSearch.Location = new System.Drawing.Point(20, 14);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(364, 27);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.Text = "Buscar por nombre, empresa o código...";
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.White;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabelTime});
            this.statusStrip1.Location = new System.Drawing.Point(0, 727);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1184, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripStatusLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(32, 17);
            this.toolStripStatusLabel1.Text = "Listo";
            // 
            // toolStripStatusLabelTime
            // 
            this.toolStripStatusLabelTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripStatusLabelTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.toolStripStatusLabelTime.Name = "toolStripStatusLabelTime";
            this.toolStripStatusLabelTime.Size = new System.Drawing.Size(1137, 17);
            this.toolStripStatusLabelTime.Spring = true;
            this.toolStripStatusLabelTime.Text = "Fecha y Hora";
            this.toolStripStatusLabelTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timerDateTime
            // 
            this.timerDateTime.Enabled = true;
            this.timerDateTime.Interval = 1000;
            // 
            // FrmAdminServiciosPago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1184, 749);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.pnlInfoBar);
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "FrmAdminServiciosPago";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Administración de Servicios de Pago";
            this.Load += new System.EventHandler(this.FrmAdminServiciosPago_Load);
            this.pnlInfoBar.ResumeLayout(false);
            this.pnlCategorias.ResumeLayout(false);
            this.pnlCategorias.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCategoriasIcon)).EndInit();
            this.pnlServiciosActivos.ResumeLayout(false);
            this.pnlServiciosActivos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbServiciosActivosIcon)).EndInit();
            this.pnlTotalServicios.ResumeLayout(false);
            this.pnlTotalServicios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTotalServiciosIcon)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlFiltersAndActions.ResumeLayout(false);
            this.pnlActions.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlInfoBar;
        private System.Windows.Forms.Panel pnlCategorias;
        private System.Windows.Forms.Label lblCategoriasCount;
        private System.Windows.Forms.Label lblCategoriasSubtitle;
        private System.Windows.Forms.PictureBox pbCategoriasIcon;
        private System.Windows.Forms.Panel pnlServiciosActivos;
        private System.Windows.Forms.Label lblServiciosActivosCount;
        private System.Windows.Forms.Label lblServiciosActivosSubtitle;
        private System.Windows.Forms.PictureBox pbServiciosActivosIcon;
        private System.Windows.Forms.Panel pnlTotalServicios;
        private System.Windows.Forms.Label lblTotalServiciosCount;
        private System.Windows.Forms.Label lblTotalServiciosSubtitle;
        private System.Windows.Forms.PictureBox pbTotalServiciosIcon;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel pnlFiltersAndActions;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnActivateDeactivate;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelTime;
        private System.Windows.Forms.Timer timerDateTime;
    }
}