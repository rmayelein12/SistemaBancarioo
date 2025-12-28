namespace Presentacion.Reportes
{
    partial class frmMenuReportes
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
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.panelEmpleados = new System.Windows.Forms.Panel();
            this.lblDescEmpleados = new System.Windows.Forms.Label();
            this.lblEmpleados = new System.Windows.Forms.Label();
            this.lblIconoEmpleados = new System.Windows.Forms.Label();
            this.panelProveedores = new System.Windows.Forms.Panel();
            this.lblDescProveedores = new System.Windows.Forms.Label();
            this.lblProveedores = new System.Windows.Forms.Label();
            this.lblIconoProveedores = new System.Windows.Forms.Label();
            this.panelCuentas = new System.Windows.Forms.Panel();
            this.lblDescCuentas = new System.Windows.Forms.Label();
            this.lblCuentas = new System.Windows.Forms.Label();
            this.lblIconoCuentas = new System.Windows.Forms.Label();
            this.panelClientes = new System.Windows.Forms.Panel();
            this.lblDescClientes = new System.Windows.Forms.Label();
            this.lblClientes = new System.Windows.Forms.Label();
            this.lblIconoClientes = new System.Windows.Forms.Label();
            this.panelPrestamos = new System.Windows.Forms.Panel();
            this.lblDescPrestamos = new System.Windows.Forms.Label();
            this.lblPrestamos = new System.Windows.Forms.Label();
            this.lblIconoPrestamos = new System.Windows.Forms.Label();
            this.panelTransacciones = new System.Windows.Forms.Panel();
            this.lblDescTransacciones = new System.Windows.Forms.Label();
            this.lblTransacciones = new System.Windows.Forms.Label();
            this.lblIconoTransacciones = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelContenedor.SuspendLayout();
            this.panelEmpleados.SuspendLayout();
            this.panelProveedores.SuspendLayout();
            this.panelCuentas.SuspendLayout();
            this.panelClientes.SuspendLayout();
            this.panelPrestamos.SuspendLayout();
            this.panelTransacciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelHeader.Controls.Add(this.btnCerrar);
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 74);
            this.panelHeader.TabIndex = 0;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(1100, 20);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(70, 29);
            this.btnCerrar.TabIndex = 1;
            this.btnCerrar.Text = "✕";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(322, 37);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📊 MENÚ DE REPORTES";
            // 
            // panelContenedor
            // 
            this.panelContenedor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelContenedor.Controls.Add(this.panelEmpleados);
            this.panelContenedor.Controls.Add(this.panelProveedores);
            this.panelContenedor.Controls.Add(this.panelCuentas);
            this.panelContenedor.Controls.Add(this.panelClientes);
            this.panelContenedor.Controls.Add(this.panelPrestamos);
            this.panelContenedor.Controls.Add(this.panelTransacciones);
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenedor.Location = new System.Drawing.Point(0, 74);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Padding = new System.Windows.Forms.Padding(30);
            this.panelContenedor.Size = new System.Drawing.Size(1200, 626);
            this.panelContenedor.TabIndex = 1;
            // 
            // panelEmpleados
            // 
            this.panelEmpleados.BackColor = System.Drawing.Color.White;
            this.panelEmpleados.Controls.Add(this.lblDescEmpleados);
            this.panelEmpleados.Controls.Add(this.lblEmpleados);
            this.panelEmpleados.Controls.Add(this.lblIconoEmpleados);
            this.panelEmpleados.Location = new System.Drawing.Point(820, 340);
            this.panelEmpleados.Name = "panelEmpleados";
            this.panelEmpleados.Size = new System.Drawing.Size(350, 240);
            this.panelEmpleados.TabIndex = 5;
            this.panelEmpleados.Click += new System.EventHandler(this.panelEmpleados_Click);
            // 
            // lblDescEmpleados
            // 
            this.lblDescEmpleados.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescEmpleados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblDescEmpleados.Location = new System.Drawing.Point(20, 140);
            this.lblDescEmpleados.Name = "lblDescEmpleados";
            this.lblDescEmpleados.Size = new System.Drawing.Size(310, 80);
            this.lblDescEmpleados.TabIndex = 2;
            this.lblDescEmpleados.Text = "Listado completo de empleados con sus datos personales y asignaciones";
            this.lblDescEmpleados.Click += new System.EventHandler(this.panelEmpleados_Click);
            // 
            // lblEmpleados
            // 
            this.lblEmpleados.AutoSize = true;
            this.lblEmpleados.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblEmpleados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblEmpleados.Location = new System.Drawing.Point(18, 100);
            this.lblEmpleados.Name = "lblEmpleados";
            this.lblEmpleados.Size = new System.Drawing.Size(126, 30);
            this.lblEmpleados.TabIndex = 1;
            this.lblEmpleados.Text = "Empleados";
            this.lblEmpleados.Click += new System.EventHandler(this.panelEmpleados_Click);
            // 
            // lblIconoEmpleados
            // 
            this.lblIconoEmpleados.Font = new System.Drawing.Font("Segoe UI", 48F);
            this.lblIconoEmpleados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblIconoEmpleados.Location = new System.Drawing.Point(20, 15);
            this.lblIconoEmpleados.Name = "lblIconoEmpleados";
            this.lblIconoEmpleados.Size = new System.Drawing.Size(310, 80);
            this.lblIconoEmpleados.TabIndex = 0;
            this.lblIconoEmpleados.Text = "👥";
            this.lblIconoEmpleados.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIconoEmpleados.Click += new System.EventHandler(this.panelEmpleados_Click);
            // 
            // panelProveedores
            // 
            this.panelProveedores.BackColor = System.Drawing.Color.White;
            this.panelProveedores.Controls.Add(this.lblDescProveedores);
            this.panelProveedores.Controls.Add(this.lblProveedores);
            this.panelProveedores.Controls.Add(this.lblIconoProveedores);
            this.panelProveedores.Location = new System.Drawing.Point(425, 340);
            this.panelProveedores.Name = "panelProveedores";
            this.panelProveedores.Size = new System.Drawing.Size(350, 240);
            this.panelProveedores.TabIndex = 4;
            this.panelProveedores.Click += new System.EventHandler(this.panelProveedores_Click);
            // 
            // lblDescProveedores
            // 
            this.lblDescProveedores.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescProveedores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblDescProveedores.Location = new System.Drawing.Point(20, 140);
            this.lblDescProveedores.Name = "lblDescProveedores";
            this.lblDescProveedores.Size = new System.Drawing.Size(310, 80);
            this.lblDescProveedores.TabIndex = 2;
            this.lblDescProveedores.Text = "Información detallada de beneficiarios, contactos y servicios ofrecidos";
            this.lblDescProveedores.Click += new System.EventHandler(this.panelProveedores_Click);
            // 
            // lblProveedores
            // 
            this.lblProveedores.AutoSize = true;
            this.lblProveedores.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblProveedores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblProveedores.Location = new System.Drawing.Point(18, 100);
            this.lblProveedores.Name = "lblProveedores";
            this.lblProveedores.Size = new System.Drawing.Size(145, 30);
            this.lblProveedores.TabIndex = 1;
            this.lblProveedores.Text = "Beneficiarios";
            this.lblProveedores.Click += new System.EventHandler(this.panelProveedores_Click);
            // 
            // lblIconoProveedores
            // 
            this.lblIconoProveedores.Font = new System.Drawing.Font("Segoe UI", 48F);
            this.lblIconoProveedores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.lblIconoProveedores.Location = new System.Drawing.Point(20, 15);
            this.lblIconoProveedores.Name = "lblIconoProveedores";
            this.lblIconoProveedores.Size = new System.Drawing.Size(310, 80);
            this.lblIconoProveedores.TabIndex = 0;
            this.lblIconoProveedores.Text = "🏢";
            this.lblIconoProveedores.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIconoProveedores.Click += new System.EventHandler(this.panelProveedores_Click);
            // 
            // panelCuentas
            // 
            this.panelCuentas.BackColor = System.Drawing.Color.White;
            this.panelCuentas.Controls.Add(this.lblDescCuentas);
            this.panelCuentas.Controls.Add(this.lblCuentas);
            this.panelCuentas.Controls.Add(this.lblIconoCuentas);
            this.panelCuentas.Location = new System.Drawing.Point(30, 340);
            this.panelCuentas.Name = "panelCuentas";
            this.panelCuentas.Size = new System.Drawing.Size(350, 240);
            this.panelCuentas.TabIndex = 3;
            this.panelCuentas.Click += new System.EventHandler(this.panelCuentas_Click);
            // 
            // lblDescCuentas
            // 
            this.lblDescCuentas.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescCuentas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblDescCuentas.Location = new System.Drawing.Point(20, 140);
            this.lblDescCuentas.Name = "lblDescCuentas";
            this.lblDescCuentas.Size = new System.Drawing.Size(310, 80);
            this.lblDescCuentas.TabIndex = 2;
            this.lblDescCuentas.Text = "Resumen de cuentas bancarias activas con saldos y estados";
            this.lblDescCuentas.Click += new System.EventHandler(this.panelCuentas_Click);
            // 
            // lblCuentas
            // 
            this.lblCuentas.AutoSize = true;
            this.lblCuentas.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCuentas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCuentas.Location = new System.Drawing.Point(18, 100);
            this.lblCuentas.Name = "lblCuentas";
            this.lblCuentas.Size = new System.Drawing.Size(96, 30);
            this.lblCuentas.TabIndex = 1;
            this.lblCuentas.Text = "Cuentas";
            this.lblCuentas.Click += new System.EventHandler(this.panelCuentas_Click);
            // 
            // lblIconoCuentas
            // 
            this.lblIconoCuentas.Font = new System.Drawing.Font("Segoe UI", 48F);
            this.lblIconoCuentas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.lblIconoCuentas.Location = new System.Drawing.Point(20, 15);
            this.lblIconoCuentas.Name = "lblIconoCuentas";
            this.lblIconoCuentas.Size = new System.Drawing.Size(310, 80);
            this.lblIconoCuentas.TabIndex = 0;
            this.lblIconoCuentas.Text = "💳";
            this.lblIconoCuentas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIconoCuentas.Click += new System.EventHandler(this.panelCuentas_Click);
            // 
            // panelClientes
            // 
            this.panelClientes.BackColor = System.Drawing.Color.White;
            this.panelClientes.Controls.Add(this.lblDescClientes);
            this.panelClientes.Controls.Add(this.lblClientes);
            this.panelClientes.Controls.Add(this.lblIconoClientes);
            this.panelClientes.Location = new System.Drawing.Point(820, 40);
            this.panelClientes.Name = "panelClientes";
            this.panelClientes.Size = new System.Drawing.Size(350, 240);
            this.panelClientes.TabIndex = 2;
            this.panelClientes.Click += new System.EventHandler(this.panelClientes_Click);
            // 
            // lblDescClientes
            // 
            this.lblDescClientes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblDescClientes.Location = new System.Drawing.Point(20, 140);
            this.lblDescClientes.Name = "lblDescClientes";
            this.lblDescClientes.Size = new System.Drawing.Size(310, 80);
            this.lblDescClientes.TabIndex = 2;
            this.lblDescClientes.Text = "Listado completo de clientes con información personal y de contacto";
            this.lblDescClientes.Click += new System.EventHandler(this.panelClientes_Click);
            // 
            // lblClientes
            // 
            this.lblClientes.AutoSize = true;
            this.lblClientes.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblClientes.Location = new System.Drawing.Point(18, 100);
            this.lblClientes.Name = "lblClientes";
            this.lblClientes.Size = new System.Drawing.Size(95, 30);
            this.lblClientes.TabIndex = 1;
            this.lblClientes.Text = "Clientes";
            this.lblClientes.Click += new System.EventHandler(this.panelClientes_Click);
            // 
            // lblIconoClientes
            // 
            this.lblIconoClientes.Font = new System.Drawing.Font("Segoe UI", 48F);
            this.lblIconoClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.lblIconoClientes.Location = new System.Drawing.Point(20, 15);
            this.lblIconoClientes.Name = "lblIconoClientes";
            this.lblIconoClientes.Size = new System.Drawing.Size(310, 80);
            this.lblIconoClientes.TabIndex = 0;
            this.lblIconoClientes.Text = "👤";
            this.lblIconoClientes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIconoClientes.Click += new System.EventHandler(this.panelClientes_Click);
            // 
            // panelPrestamos
            // 
            this.panelPrestamos.BackColor = System.Drawing.Color.White;
            this.panelPrestamos.Controls.Add(this.lblDescPrestamos);
            this.panelPrestamos.Controls.Add(this.lblPrestamos);
            this.panelPrestamos.Controls.Add(this.lblIconoPrestamos);
            this.panelPrestamos.Location = new System.Drawing.Point(425, 40);
            this.panelPrestamos.Name = "panelPrestamos";
            this.panelPrestamos.Size = new System.Drawing.Size(350, 240);
            this.panelPrestamos.TabIndex = 1;
            this.panelPrestamos.Click += new System.EventHandler(this.panelPrestamos_Click);
            // 
            // lblDescPrestamos
            // 
            this.lblDescPrestamos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescPrestamos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblDescPrestamos.Location = new System.Drawing.Point(20, 140);
            this.lblDescPrestamos.Name = "lblDescPrestamos";
            this.lblDescPrestamos.Size = new System.Drawing.Size(310, 80);
            this.lblDescPrestamos.TabIndex = 2;
            this.lblDescPrestamos.Text = "Visualiza todos los préstamos pendientes de aprobación o en proceso";
            this.lblDescPrestamos.Click += new System.EventHandler(this.panelPrestamos_Click);
            // 
            // lblPrestamos
            // 
            this.lblPrestamos.AutoSize = true;
            this.lblPrestamos.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPrestamos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPrestamos.Location = new System.Drawing.Point(18, 100);
            this.lblPrestamos.Name = "lblPrestamos";
            this.lblPrestamos.Size = new System.Drawing.Size(242, 30);
            this.lblPrestamos.TabIndex = 1;
            this.lblPrestamos.Text = "Préstamos Pendientes";
            this.lblPrestamos.Click += new System.EventHandler(this.panelPrestamos_Click);
            // 
            // lblIconoPrestamos
            // 
            this.lblIconoPrestamos.Font = new System.Drawing.Font("Segoe UI", 48F);
            this.lblIconoPrestamos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.lblIconoPrestamos.Location = new System.Drawing.Point(20, 15);
            this.lblIconoPrestamos.Name = "lblIconoPrestamos";
            this.lblIconoPrestamos.Size = new System.Drawing.Size(310, 80);
            this.lblIconoPrestamos.TabIndex = 0;
            this.lblIconoPrestamos.Text = "💰";
            this.lblIconoPrestamos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIconoPrestamos.Click += new System.EventHandler(this.panelPrestamos_Click);
            // 
            // panelTransacciones
            // 
            this.panelTransacciones.BackColor = System.Drawing.Color.White;
            this.panelTransacciones.Controls.Add(this.lblDescTransacciones);
            this.panelTransacciones.Controls.Add(this.lblTransacciones);
            this.panelTransacciones.Controls.Add(this.lblIconoTransacciones);
            this.panelTransacciones.Location = new System.Drawing.Point(30, 40);
            this.panelTransacciones.Name = "panelTransacciones";
            this.panelTransacciones.Size = new System.Drawing.Size(350, 240);
            this.panelTransacciones.TabIndex = 0;
            this.panelTransacciones.Click += new System.EventHandler(this.panelTransacciones_Click);
            // 
            // lblDescTransacciones
            // 
            this.lblDescTransacciones.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescTransacciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblDescTransacciones.Location = new System.Drawing.Point(20, 140);
            this.lblDescTransacciones.Name = "lblDescTransacciones";
            this.lblDescTransacciones.Size = new System.Drawing.Size(310, 80);
            this.lblDescTransacciones.TabIndex = 2;
            this.lblDescTransacciones.Text = "Consulta todas las transacciones realizadas en el día seleccionado";
            this.lblDescTransacciones.Click += new System.EventHandler(this.panelTransacciones_Click);
            // 
            // lblTransacciones
            // 
            this.lblTransacciones.AutoSize = true;
            this.lblTransacciones.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTransacciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTransacciones.Location = new System.Drawing.Point(18, 100);
            this.lblTransacciones.Name = "lblTransacciones";
            this.lblTransacciones.Size = new System.Drawing.Size(234, 30);
            this.lblTransacciones.TabIndex = 1;
            this.lblTransacciones.Text = "Transacciones del Día";
            this.lblTransacciones.Click += new System.EventHandler(this.panelTransacciones_Click);
            // 
            // lblIconoTransacciones
            // 
            this.lblIconoTransacciones.Font = new System.Drawing.Font("Segoe UI", 48F);
            this.lblIconoTransacciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblIconoTransacciones.Location = new System.Drawing.Point(20, 15);
            this.lblIconoTransacciones.Name = "lblIconoTransacciones";
            this.lblIconoTransacciones.Size = new System.Drawing.Size(310, 80);
            this.lblIconoTransacciones.TabIndex = 0;
            this.lblIconoTransacciones.Text = "📈";
            this.lblIconoTransacciones.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIconoTransacciones.Click += new System.EventHandler(this.panelTransacciones_Click);
            // 
            // frmMenuReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmMenuReportes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menú de Reportes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMenuReportes_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContenedor.ResumeLayout(false);
            this.panelEmpleados.ResumeLayout(false);
            this.panelEmpleados.PerformLayout();
            this.panelProveedores.ResumeLayout(false);
            this.panelProveedores.PerformLayout();
            this.panelCuentas.ResumeLayout(false);
            this.panelCuentas.PerformLayout();
            this.panelClientes.ResumeLayout(false);
            this.panelClientes.PerformLayout();
            this.panelPrestamos.ResumeLayout(false);
            this.panelPrestamos.PerformLayout();
            this.panelTransacciones.ResumeLayout(false);
            this.panelTransacciones.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Panel panelTransacciones;
        private System.Windows.Forms.Label lblIconoTransacciones;
        private System.Windows.Forms.Label lblTransacciones;
        private System.Windows.Forms.Label lblDescTransacciones;
        private System.Windows.Forms.Panel panelPrestamos;
        private System.Windows.Forms.Label lblDescPrestamos;
        private System.Windows.Forms.Label lblPrestamos;
        private System.Windows.Forms.Label lblIconoPrestamos;
        private System.Windows.Forms.Panel panelClientes;
        private System.Windows.Forms.Label lblDescClientes;
        private System.Windows.Forms.Label lblClientes;
        private System.Windows.Forms.Label lblIconoClientes;
        private System.Windows.Forms.Panel panelCuentas;
        private System.Windows.Forms.Label lblDescCuentas;
        private System.Windows.Forms.Label lblCuentas;
        private System.Windows.Forms.Label lblIconoCuentas;
        private System.Windows.Forms.Panel panelProveedores;
        private System.Windows.Forms.Label lblDescProveedores;
        private System.Windows.Forms.Label lblProveedores;
        private System.Windows.Forms.Label lblIconoProveedores;
        private System.Windows.Forms.Panel panelEmpleados;
        private System.Windows.Forms.Label lblDescEmpleados;
        private System.Windows.Forms.Label lblEmpleados;
        private System.Windows.Forms.Label lblIconoEmpleados;
    }
}