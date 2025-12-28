namespace Presentacion.Prestamos
{
    partial class Frm_AdminPagoPrestamo
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelEstadisticas;
        private System.Windows.Forms.Panel cardStat1;
        private System.Windows.Forms.Panel cardStat2;
        private System.Windows.Forms.Panel cardStat3;
        private System.Windows.Forms.Panel iconTotal;
        private System.Windows.Forms.Panel iconPendientes;
        private System.Windows.Forms.Panel iconVencidas;
        private System.Windows.Forms.Label lblTotalCuotasNum;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPendientesNum;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblVencidasNum;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnPagar;
        private System.Windows.Forms.Button btnVencidas;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dataGridView1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelEstadisticas = new System.Windows.Forms.Panel();
            this.cardStat1 = new System.Windows.Forms.Panel();
            this.iconTotal = new System.Windows.Forms.Panel();
            this.lblTotalCuotasNum = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cardStat2 = new System.Windows.Forms.Panel();
            this.iconPendientes = new System.Windows.Forms.Panel();
            this.lblPendientesNum = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cardStat3 = new System.Windows.Forms.Panel();
            this.iconVencidas = new System.Windows.Forms.Panel();
            this.lblVencidasNum = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panelAcciones = new System.Windows.Forms.Panel();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnPagar = new System.Windows.Forms.Button();
            this.btnVencidas = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelEstadisticas.SuspendLayout();
            this.cardStat1.SuspendLayout();
            this.cardStat2.SuspendLayout();
            this.cardStat3.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelAcciones.SuspendLayout();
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
            this.lblTitulo.Size = new System.Drawing.Size(251, 21);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "💳 Gestión de Pagos Préstamos";
            // 
            // panelEstadisticas
            // 
            this.panelEstadisticas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.panelEstadisticas.Controls.Add(this.cardStat1);
            this.panelEstadisticas.Controls.Add(this.cardStat2);
            this.panelEstadisticas.Controls.Add(this.cardStat3);
            this.panelEstadisticas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEstadisticas.Location = new System.Drawing.Point(0, 50);
            this.panelEstadisticas.Name = "panelEstadisticas";
            this.panelEstadisticas.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.panelEstadisticas.Size = new System.Drawing.Size(1100, 80);
            this.panelEstadisticas.TabIndex = 1;
            // 
            // cardStat1
            // 
            this.cardStat1.BackColor = System.Drawing.Color.White;
            this.cardStat1.Controls.Add(this.iconTotal);
            this.cardStat1.Controls.Add(this.lblTotalCuotasNum);
            this.cardStat1.Controls.Add(this.label1);
            this.cardStat1.Location = new System.Drawing.Point(18, 13);
            this.cardStat1.Name = "cardStat1";
            this.cardStat1.Size = new System.Drawing.Size(340, 60);
            this.cardStat1.TabIndex = 0;
            this.cardStat1.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // iconTotal
            // 
            this.iconTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.iconTotal.Location = new System.Drawing.Point(5, 6);
            this.iconTotal.Name = "iconTotal";
            this.iconTotal.Size = new System.Drawing.Size(48, 48);
            this.iconTotal.TabIndex = 0;
            this.iconTotal.Paint += new System.Windows.Forms.PaintEventHandler(this.IconTotal_Paint);
            // 
            // lblTotalCuotasNum
            // 
            this.lblTotalCuotasNum.AutoSize = true;
            this.lblTotalCuotasNum.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalCuotasNum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalCuotasNum.Location = new System.Drawing.Point(56, 6);
            this.lblTotalCuotasNum.Name = "lblTotalCuotasNum";
            this.lblTotalCuotasNum.Size = new System.Drawing.Size(28, 32);
            this.lblTotalCuotasNum.TabIndex = 1;
            this.lblTotalCuotasNum.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label1.Location = new System.Drawing.Point(59, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Total Cuotas";
            // 
            // cardStat2
            // 
            this.cardStat2.BackColor = System.Drawing.Color.White;
            this.cardStat2.Controls.Add(this.iconPendientes);
            this.cardStat2.Controls.Add(this.lblPendientesNum);
            this.cardStat2.Controls.Add(this.label3);
            this.cardStat2.Location = new System.Drawing.Point(378, 13);
            this.cardStat2.Name = "cardStat2";
            this.cardStat2.Size = new System.Drawing.Size(340, 60);
            this.cardStat2.TabIndex = 1;
            this.cardStat2.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // iconPendientes
            // 
            this.iconPendientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.iconPendientes.Location = new System.Drawing.Point(5, 6);
            this.iconPendientes.Name = "iconPendientes";
            this.iconPendientes.Size = new System.Drawing.Size(48, 48);
            this.iconPendientes.TabIndex = 0;
            this.iconPendientes.Paint += new System.Windows.Forms.PaintEventHandler(this.IconPendientes_Paint);
            // 
            // lblPendientesNum
            // 
            this.lblPendientesNum.AutoSize = true;
            this.lblPendientesNum.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPendientesNum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPendientesNum.Location = new System.Drawing.Point(56, 6);
            this.lblPendientesNum.Name = "lblPendientesNum";
            this.lblPendientesNum.Size = new System.Drawing.Size(28, 32);
            this.lblPendientesNum.TabIndex = 1;
            this.lblPendientesNum.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label3.Location = new System.Drawing.Point(59, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Cuotas Pendientes";
            // 
            // cardStat3
            // 
            this.cardStat3.BackColor = System.Drawing.Color.White;
            this.cardStat3.Controls.Add(this.iconVencidas);
            this.cardStat3.Controls.Add(this.lblVencidasNum);
            this.cardStat3.Controls.Add(this.label5);
            this.cardStat3.Location = new System.Drawing.Point(738, 13);
            this.cardStat3.Name = "cardStat3";
            this.cardStat3.Size = new System.Drawing.Size(340, 60);
            this.cardStat3.TabIndex = 2;
            this.cardStat3.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // iconVencidas
            // 
            this.iconVencidas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.iconVencidas.Location = new System.Drawing.Point(5, 6);
            this.iconVencidas.Name = "iconVencidas";
            this.iconVencidas.Size = new System.Drawing.Size(48, 48);
            this.iconVencidas.TabIndex = 0;
            this.iconVencidas.Paint += new System.Windows.Forms.PaintEventHandler(this.IconVencidas_Paint);
            // 
            // lblVencidasNum
            // 
            this.lblVencidasNum.AutoSize = true;
            this.lblVencidasNum.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblVencidasNum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblVencidasNum.Location = new System.Drawing.Point(56, 6);
            this.lblVencidasNum.Name = "lblVencidasNum";
            this.lblVencidasNum.Size = new System.Drawing.Size(28, 32);
            this.lblVencidasNum.TabIndex = 1;
            this.lblVencidasNum.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label5.Location = new System.Drawing.Point(59, 36);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Cuotas Vencidas";
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.White;
            this.panelFiltros.Controls.Add(this.lblBuscar);
            this.panelFiltros.Controls.Add(this.textBox1);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 130);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelFiltros.Size = new System.Drawing.Size(1100, 45);
            this.panelFiltros.TabIndex = 2;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblBuscar.Location = new System.Drawing.Point(18, 14);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(63, 15);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "🔍 Buscar:";
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBox1.Location = new System.Drawing.Point(86, 11);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(400, 23);
            this.textBox1.TabIndex = 1;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // panelAcciones
            // 
            this.panelAcciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panelAcciones.Controls.Add(this.btnNuevo);
            this.panelAcciones.Controls.Add(this.btnEditar);
            this.panelAcciones.Controls.Add(this.btnEliminar);
            this.panelAcciones.Controls.Add(this.btnPagar);
            this.panelAcciones.Controls.Add(this.btnVencidas);
            this.panelAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAcciones.Location = new System.Drawing.Point(0, 175);
            this.panelAcciones.Name = "panelAcciones";
            this.panelAcciones.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelAcciones.Size = new System.Drawing.Size(1100, 45);
            this.panelAcciones.TabIndex = 3;
            // 
            // btnNuevo
            // 
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnNuevo.FlatAppearance.BorderSize = 0;
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.Location = new System.Drawing.Point(18, 8);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(100, 30);
            this.btnNuevo.TabIndex = 0;
            this.btnNuevo.Text = "➕ Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnEditar.FlatAppearance.BorderSize = 0;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.Location = new System.Drawing.Point(128, 8);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(100, 30);
            this.btnEditar.TabIndex = 1;
            this.btnEditar.Text = "✏️ Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(238, 8);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(100, 30);
            this.btnEliminar.TabIndex = 2;
            this.btnEliminar.Text = "🗑️ Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // btnPagar
            // 
            this.btnPagar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(92)))), ((int)(((byte)(246)))));
            this.btnPagar.FlatAppearance.BorderSize = 0;
            this.btnPagar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPagar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPagar.ForeColor = System.Drawing.Color.White;
            this.btnPagar.Location = new System.Drawing.Point(348, 8);
            this.btnPagar.Name = "btnPagar";
            this.btnPagar.Size = new System.Drawing.Size(100, 30);
            this.btnPagar.TabIndex = 3;
            this.btnPagar.Text = "💰 Pagar";
            this.btnPagar.UseVisualStyleBackColor = false;
            this.btnPagar.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // btnVencidas
            // 
            this.btnVencidas.BackColor = System.Drawing.Color.White;
            this.btnVencidas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnVencidas.FlatAppearance.BorderSize = 2;
            this.btnVencidas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVencidas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVencidas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnVencidas.Location = new System.Drawing.Point(458, 8);
            this.btnVencidas.Name = "btnVencidas";
            this.btnVencidas.Size = new System.Drawing.Size(120, 30);
            this.btnVencidas.TabIndex = 4;
            this.btnVencidas.Text = "⚠️ Ver Vencidas";
            this.btnVencidas.UseVisualStyleBackColor = false;
            this.btnVencidas.Click += new System.EventHandler(this.btnVerCuotasVencidas_Click);
            // 
            // panelGrid
            // 
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Controls.Add(this.dataGridView1);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 220);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(15, 8, 15, 15);
            this.panelGrid.Size = new System.Drawing.Size(1100, 380);
            this.panelGrid.TabIndex = 4;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView1.ColumnHeadersHeight = 38;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dataGridView1.Location = new System.Drawing.Point(15, 8);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 38;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1070, 357);
            this.dataGridView1.TabIndex = 0;
            // 
            // Frm_AdminPagoPrestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelAcciones);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelEstadisticas);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(1116, 639);
            this.Name = "Frm_AdminPagoPrestamo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Pagos de Préstamos";
            this.Load += new System.EventHandler(this.Frm_AdminPagoPrestamo_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelEstadisticas.ResumeLayout(false);
            this.cardStat1.ResumeLayout(false);
            this.cardStat1.PerformLayout();
            this.cardStat2.ResumeLayout(false);
            this.cardStat2.PerformLayout();
            this.cardStat3.ResumeLayout(false);
            this.cardStat3.PerformLayout();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelAcciones.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        private void Card_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var panel = sender as System.Windows.Forms.Panel;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(229, 231, 235), 1))
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }

        private void IconTotal_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(16, 185, 129)))
            using (var font = new System.Drawing.Font("Segoe UI Emoji", 20F))
                e.Graphics.DrawString("📊", font, brush, 4, 2);
        }

        private void IconPendientes_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(245, 158, 11)))
            using (var font = new System.Drawing.Font("Segoe UI Emoji", 18F))
                e.Graphics.DrawString("⏳", font, brush, 4, 4);
        }

        private void IconVencidas_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(239, 68, 68)))
            using (var font = new System.Drawing.Font("Segoe UI Emoji", 18F))
                e.Graphics.DrawString("⚠️", font, brush, 4, 4);
        }
    }
}