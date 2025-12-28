using Presentacion.Utilidades;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmAdmin_Sucursal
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
            this.label8 = new System.Windows.Forms.Label();
            this.cardStat3 = new System.Windows.Forms.Panel();
            this.lblStat3Valor = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cardStat2 = new System.Windows.Forms.Panel();
            this.lblStat2Valor = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cardStat1 = new System.Windows.Forms.Panel();
            this.lblStat1Valor = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.btnLimpiarFiltro = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lblIconoBuscar = new System.Windows.Forms.Label();
            this.panelAcciones = new System.Windows.Forms.Panel();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnInsertar = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelTotal = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelFecha = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelHeader.SuspendLayout();
            this.panelEstadisticas.SuspendLayout();
            this.cardStat4.SuspendLayout();
            this.cardStat3.SuspendLayout();
            this.cardStat2.SuspendLayout();
            this.cardStat1.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelAcciones.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.statusStrip1.SuspendLayout();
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
            this.lblTitulo.Size = new System.Drawing.Size(202, 21);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "🏢 Gestión de Sucursales";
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
            this.cardStat4.Controls.Add(this.label8);
            this.cardStat4.Location = new System.Drawing.Point(828, 13);
            this.cardStat4.Name = "cardStat4";
            this.cardStat4.Size = new System.Drawing.Size(250, 60);
            this.cardStat4.TabIndex = 3;
            this.cardStat4.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblStat4Valor
            // 
            this.lblStat4Valor.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblStat4Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblStat4Valor.Location = new System.Drawing.Point(45, 8);
            this.lblStat4Valor.Name = "lblStat4Valor";
            this.lblStat4Valor.Size = new System.Drawing.Size(195, 24);
            this.lblStat4Valor.TabIndex = 1;
            this.lblStat4Valor.Text = "$0.00";
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label8.Location = new System.Drawing.Point(45, 34);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(195, 18);
            this.label8.TabIndex = 0;
            this.label8.Text = "💰 Promedio Transacciones";
            // 
            // cardStat3
            // 
            this.cardStat3.BackColor = System.Drawing.Color.White;
            this.cardStat3.Controls.Add(this.lblStat3Valor);
            this.cardStat3.Controls.Add(this.label6);
            this.cardStat3.Location = new System.Drawing.Point(558, 13);
            this.cardStat3.Name = "cardStat3";
            this.cardStat3.Size = new System.Drawing.Size(250, 60);
            this.cardStat3.TabIndex = 2;
            this.cardStat3.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblStat3Valor
            // 
            this.lblStat3Valor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStat3Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblStat3Valor.Location = new System.Drawing.Point(45, 10);
            this.lblStat3Valor.Name = "lblStat3Valor";
            this.lblStat3Valor.Size = new System.Drawing.Size(195, 20);
            this.lblStat3Valor.TabIndex = 1;
            this.lblStat3Valor.Text = "N/A";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label6.Location = new System.Drawing.Point(45, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(195, 18);
            this.label6.TabIndex = 0;
            this.label6.Text = "⭐ Sucursal Más Activa";
            // 
            // cardStat2
            // 
            this.cardStat2.BackColor = System.Drawing.Color.White;
            this.cardStat2.Controls.Add(this.lblStat2Valor);
            this.cardStat2.Controls.Add(this.label4);
            this.cardStat2.Location = new System.Drawing.Point(288, 13);
            this.cardStat2.Name = "cardStat2";
            this.cardStat2.Size = new System.Drawing.Size(250, 60);
            this.cardStat2.TabIndex = 1;
            this.cardStat2.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblStat2Valor
            // 
            this.lblStat2Valor.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStat2Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblStat2Valor.Location = new System.Drawing.Point(45, 6);
            this.lblStat2Valor.Name = "lblStat2Valor";
            this.lblStat2Valor.Size = new System.Drawing.Size(195, 28);
            this.lblStat2Valor.TabIndex = 1;
            this.lblStat2Valor.Text = "0";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label4.Location = new System.Drawing.Point(45, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(195, 18);
            this.label4.TabIndex = 0;
            this.label4.Text = "✅ Sucursales Activas";
            // 
            // cardStat1
            // 
            this.cardStat1.BackColor = System.Drawing.Color.White;
            this.cardStat1.Controls.Add(this.lblStat1Valor);
            this.cardStat1.Controls.Add(this.label1);
            this.cardStat1.Location = new System.Drawing.Point(18, 13);
            this.cardStat1.Name = "cardStat1";
            this.cardStat1.Size = new System.Drawing.Size(250, 60);
            this.cardStat1.TabIndex = 0;
            this.cardStat1.Paint += new System.Windows.Forms.PaintEventHandler(this.CardStat_Paint);
            // 
            // lblStat1Valor
            // 
            this.lblStat1Valor.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStat1Valor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblStat1Valor.Location = new System.Drawing.Point(45, 6);
            this.lblStat1Valor.Name = "lblStat1Valor";
            this.lblStat1Valor.Size = new System.Drawing.Size(195, 28);
            this.lblStat1Valor.TabIndex = 1;
            this.lblStat1Valor.Text = "0";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label1.Location = new System.Drawing.Point(45, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "🏢 Total Sucursales";
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.White;
            this.panelFiltros.Controls.Add(this.btnLimpiarFiltro);
            this.panelFiltros.Controls.Add(this.textBox1);
            this.panelFiltros.Controls.Add(this.lblIconoBuscar);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 130);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelFiltros.Size = new System.Drawing.Size(1100, 45);
            this.panelFiltros.TabIndex = 2;
            // 
            // btnLimpiarFiltro
            // 
            this.btnLimpiarFiltro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnLimpiarFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiarFiltro.FlatAppearance.BorderSize = 0;
            this.btnLimpiarFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiarFiltro.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnLimpiarFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnLimpiarFiltro.Location = new System.Drawing.Point(398, 10);
            this.btnLimpiarFiltro.Name = "btnLimpiarFiltro";
            this.btnLimpiarFiltro.Size = new System.Drawing.Size(75, 26);
            this.btnLimpiarFiltro.TabIndex = 2;
            this.btnLimpiarFiltro.Text = "🧹 Limpiar";
            this.btnLimpiarFiltro.UseVisualStyleBackColor = false;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBox1.Location = new System.Drawing.Point(55, 11);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(330, 23);
            this.textBox1.TabIndex = 1;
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
            this.panelAcciones.Controls.Add(this.btnRefrescar);
            this.panelAcciones.Controls.Add(this.btnEliminar);
            this.panelAcciones.Controls.Add(this.btnModificar);
            this.panelAcciones.Controls.Add(this.btnInsertar);
            this.panelAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAcciones.Location = new System.Drawing.Point(0, 175);
            this.panelAcciones.Name = "panelAcciones";
            this.panelAcciones.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelAcciones.Size = new System.Drawing.Size(1100, 45);
            this.panelAcciones.TabIndex = 3;
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(318, 8);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(95, 30);
            this.btnRefrescar.TabIndex = 3;
            this.btnRefrescar.Text = "🔄 Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(218, 8);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(95, 30);
            this.btnEliminar.TabIndex = 2;
            this.btnEliminar.Text = "🗑️ Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(118, 8);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(95, 30);
            this.btnModificar.TabIndex = 1;
            this.btnModificar.Text = "✏️ Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click_1);
            // 
            // btnInsertar
            // 
            this.btnInsertar.Location = new System.Drawing.Point(18, 8);
            this.btnInsertar.Name = "btnInsertar";
            this.btnInsertar.Size = new System.Drawing.Size(95, 30);
            this.btnInsertar.TabIndex = 0;
            this.btnInsertar.Text = "➕ Nueva";
            this.btnInsertar.UseVisualStyleBackColor = true;
            this.btnInsertar.Click += new System.EventHandler(this.btnInsertar_Click_1);
            // 
            // panelGrid
            // 
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Controls.Add(this.dataGridView1);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 220);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelGrid.Size = new System.Drawing.Size(1100, 358);
            this.panelGrid.TabIndex = 4;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeight = 38;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(15, 8);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 38;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1070, 342);
            this.dataGridView1.TabIndex = 0;
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabelTotal,
            this.toolStripStatusLabel2,
            this.toolStripStatusLabelFecha});
            this.statusStrip1.Location = new System.Drawing.Point(0, 578);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(15, 0, 1, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1100, 22);
            this.statusStrip1.TabIndex = 5;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.toolStripStatusLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(98, 17);
            this.toolStripStatusLabel1.Text = "Total de registros:";
            // 
            // toolStripStatusLabelTotal
            // 
            this.toolStripStatusLabelTotal.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.toolStripStatusLabelTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.toolStripStatusLabelTotal.Name = "toolStripStatusLabelTotal";
            this.toolStripStatusLabelTotal.Size = new System.Drawing.Size(13, 17);
            this.toolStripStatusLabelTotal.Text = "0";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(874, 17);
            this.toolStripStatusLabel2.Spring = true;
            // 
            // toolStripStatusLabelFecha
            // 
            this.toolStripStatusLabelFecha.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.toolStripStatusLabelFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.toolStripStatusLabelFecha.Name = "toolStripStatusLabelFecha";
            this.toolStripStatusLabelFecha.Size = new System.Drawing.Size(99, 17);
            this.toolStripStatusLabelFecha.Text = "Fecha: 23/12/2025";
            // 
            // FrmAdmin_Sucursal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panelAcciones);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelEstadisticas);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1116, 639);
            this.Name = "FrmAdmin_Sucursal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Bancario - Gestión de Sucursales";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmAdmin_Sucursal_Load);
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
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelEstadisticas;
        private System.Windows.Forms.Panel cardStat1;
        private System.Windows.Forms.Label lblStat1Valor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel cardStat4;
        private System.Windows.Forms.Label lblStat4Valor;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel cardStat3;
        private System.Windows.Forms.Label lblStat3Valor;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel cardStat2;
        private System.Windows.Forms.Label lblStat2Valor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Button btnLimpiarFiltro;
        public System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lblIconoBuscar;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnInsertar;
        private System.Windows.Forms.Panel panelGrid;
        public System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelTotal;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelFecha;

    
    }
}