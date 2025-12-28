namespace Presentacion.Tarjetas
{
    partial class FrmTipoTarjetaLista
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelEstadisticas;
        private System.Windows.Forms.Panel cardStat1;
        private System.Windows.Forms.Panel cardStat2;
        private System.Windows.Forms.Panel cardStat3;
        private System.Windows.Forms.Panel iconTotal;
        private System.Windows.Forms.Panel iconActivos;
        private System.Windows.Forms.Panel iconInactivos;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblActivosValue;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblInactivosValue;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dgvTiposTarjeta;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelEstadisticas = new System.Windows.Forms.Panel();
            this.cardStat1 = new System.Windows.Forms.Panel();
            this.iconTotal = new System.Windows.Forms.Panel();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cardStat2 = new System.Windows.Forms.Panel();
            this.iconActivos = new System.Windows.Forms.Panel();
            this.lblActivosValue = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cardStat3 = new System.Windows.Forms.Panel();
            this.iconInactivos = new System.Windows.Forms.Panel();
            this.lblInactivosValue = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panelAcciones = new System.Windows.Forms.Panel();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dgvTiposTarjeta = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelEstadisticas.SuspendLayout();
            this.cardStat1.SuspendLayout();
            this.cardStat2.SuspendLayout();
            this.cardStat3.SuspendLayout();
            this.panelAcciones.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTiposTarjeta)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1000, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(157, 21);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "🏷️ Tipos de Tarjeta";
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
            this.panelEstadisticas.Size = new System.Drawing.Size(1000, 80);
            this.panelEstadisticas.TabIndex = 1;
            // 
            // cardStat1
            // 
            this.cardStat1.BackColor = System.Drawing.Color.White;
            this.cardStat1.Controls.Add(this.iconTotal);
            this.cardStat1.Controls.Add(this.lblTotalValue);
            this.cardStat1.Controls.Add(this.label1);
            this.cardStat1.Location = new System.Drawing.Point(18, 13);
            this.cardStat1.Name = "cardStat1";
            this.cardStat1.Size = new System.Drawing.Size(310, 60);
            this.cardStat1.TabIndex = 0;
            this.cardStat1.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // iconTotal
            // 
            this.iconTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.iconTotal.Location = new System.Drawing.Point(5, 6);
            this.iconTotal.Name = "iconTotal";
            this.iconTotal.Size = new System.Drawing.Size(48, 48);
            this.iconTotal.TabIndex = 0;
            this.iconTotal.Paint += new System.Windows.Forms.PaintEventHandler(this.IconTotal_Paint);
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalValue.Location = new System.Drawing.Point(56, 6);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(28, 32);
            this.lblTotalValue.TabIndex = 1;
            this.lblTotalValue.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label1.Location = new System.Drawing.Point(59, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Total Tipos";
            // 
            // cardStat2
            // 
            this.cardStat2.BackColor = System.Drawing.Color.White;
            this.cardStat2.Controls.Add(this.iconActivos);
            this.cardStat2.Controls.Add(this.lblActivosValue);
            this.cardStat2.Controls.Add(this.label3);
            this.cardStat2.Location = new System.Drawing.Point(343, 13);
            this.cardStat2.Name = "cardStat2";
            this.cardStat2.Size = new System.Drawing.Size(310, 60);
            this.cardStat2.TabIndex = 1;
            this.cardStat2.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // iconActivos
            // 
            this.iconActivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.iconActivos.Location = new System.Drawing.Point(5, 6);
            this.iconActivos.Name = "iconActivos";
            this.iconActivos.Size = new System.Drawing.Size(48, 48);
            this.iconActivos.TabIndex = 0;
            this.iconActivos.Paint += new System.Windows.Forms.PaintEventHandler(this.IconActivos_Paint);
            // 
            // lblActivosValue
            // 
            this.lblActivosValue.AutoSize = true;
            this.lblActivosValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblActivosValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblActivosValue.Location = new System.Drawing.Point(56, 6);
            this.lblActivosValue.Name = "lblActivosValue";
            this.lblActivosValue.Size = new System.Drawing.Size(28, 32);
            this.lblActivosValue.TabIndex = 1;
            this.lblActivosValue.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label3.Location = new System.Drawing.Point(59, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tipos Activos";
            // 
            // cardStat3
            // 
            this.cardStat3.BackColor = System.Drawing.Color.White;
            this.cardStat3.Controls.Add(this.iconInactivos);
            this.cardStat3.Controls.Add(this.lblInactivosValue);
            this.cardStat3.Controls.Add(this.label5);
            this.cardStat3.Location = new System.Drawing.Point(668, 13);
            this.cardStat3.Name = "cardStat3";
            this.cardStat3.Size = new System.Drawing.Size(310, 60);
            this.cardStat3.TabIndex = 2;
            this.cardStat3.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // iconInactivos
            // 
            this.iconInactivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.iconInactivos.Location = new System.Drawing.Point(5, 6);
            this.iconInactivos.Name = "iconInactivos";
            this.iconInactivos.Size = new System.Drawing.Size(48, 48);
            this.iconInactivos.TabIndex = 0;
            this.iconInactivos.Paint += new System.Windows.Forms.PaintEventHandler(this.IconInactivos_Paint);
            // 
            // lblInactivosValue
            // 
            this.lblInactivosValue.AutoSize = true;
            this.lblInactivosValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblInactivosValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblInactivosValue.Location = new System.Drawing.Point(56, 6);
            this.lblInactivosValue.Name = "lblInactivosValue";
            this.lblInactivosValue.Size = new System.Drawing.Size(28, 32);
            this.lblInactivosValue.TabIndex = 1;
            this.lblInactivosValue.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label5.Location = new System.Drawing.Point(59, 36);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Tipos Inactivos";
            // 
            // panelAcciones
            // 
            this.panelAcciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panelAcciones.Controls.Add(this.btnNuevo);
            this.panelAcciones.Controls.Add(this.btnEditar);
            this.panelAcciones.Controls.Add(this.btnEliminar);
            this.panelAcciones.Controls.Add(this.btnCerrar);
            this.panelAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAcciones.Location = new System.Drawing.Point(0, 130);
            this.panelAcciones.Name = "panelAcciones";
            this.panelAcciones.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelAcciones.Size = new System.Drawing.Size(1000, 45);
            this.panelAcciones.TabIndex = 2;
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
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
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
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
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
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.White;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnCerrar.FlatAppearance.BorderSize = 2;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCerrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCerrar.Location = new System.Drawing.Point(348, 8);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 30);
            this.btnCerrar.TabIndex = 3;
            this.btnCerrar.Text = "❌ Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // panelGrid
            // 
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Controls.Add(this.dgvTiposTarjeta);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 175);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(15, 8, 15, 15);
            this.panelGrid.Size = new System.Drawing.Size(1000, 375);
            this.panelGrid.TabIndex = 3;
            // 
            // dgvTiposTarjeta
            // 
            this.dgvTiposTarjeta.AllowUserToAddRows = false;
            this.dgvTiposTarjeta.AllowUserToDeleteRows = false;
            this.dgvTiposTarjeta.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTiposTarjeta.BackgroundColor = System.Drawing.Color.White;
            this.dgvTiposTarjeta.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTiposTarjeta.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTiposTarjeta.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTiposTarjeta.ColumnHeadersHeight = 38;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTiposTarjeta.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTiposTarjeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTiposTarjeta.EnableHeadersVisualStyles = false;
            this.dgvTiposTarjeta.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvTiposTarjeta.Location = new System.Drawing.Point(15, 8);
            this.dgvTiposTarjeta.MultiSelect = false;
            this.dgvTiposTarjeta.Name = "dgvTiposTarjeta";
            this.dgvTiposTarjeta.ReadOnly = true;
            this.dgvTiposTarjeta.RowHeadersVisible = false;
            this.dgvTiposTarjeta.RowTemplate.Height = 38;
            this.dgvTiposTarjeta.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTiposTarjeta.Size = new System.Drawing.Size(970, 352);
            this.dgvTiposTarjeta.TabIndex = 0;
            this.dgvTiposTarjeta.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTiposTarjeta_CellDoubleClick);
            // 
            // FrmTipoTarjetaLista
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelAcciones);
            this.Controls.Add(this.panelEstadisticas);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(1016, 589);
            this.Name = "FrmTipoTarjetaLista";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tipos de Tarjeta";
            this.Load += new System.EventHandler(this.FrmTipoTarjetaLista_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelEstadisticas.ResumeLayout(false);
            this.cardStat1.ResumeLayout(false);
            this.cardStat1.PerformLayout();
            this.cardStat2.ResumeLayout(false);
            this.cardStat2.PerformLayout();
            this.cardStat3.ResumeLayout(false);
            this.cardStat3.PerformLayout();
            this.panelAcciones.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTiposTarjeta)).EndInit();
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
            using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(59, 130, 246)))
            using (var font = new System.Drawing.Font("Segoe UI Emoji", 20F))
                e.Graphics.DrawString("🏷️", font, brush, 4, 2);
        }

        private void IconActivos_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(16, 185, 129)))
            using (var font = new System.Drawing.Font("Segoe UI Emoji", 18F))
                e.Graphics.DrawString("✅", font, brush, 4, 4);
        }

        private void IconInactivos_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(245, 158, 11)))
            using (var font = new System.Drawing.Font("Segoe UI Emoji", 18F))
                e.Graphics.DrawString("⚠️", font, brush, 4, 4);
        }
    }
}