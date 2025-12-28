namespace Presentacion
{
    partial class Menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.cuentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sucursalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tipoTransaccionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transaccionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.beneficiciarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.empleadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.servicioPagoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tipoCuenatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cuentaToolStripMenuItem,
            this.sucursalToolStripMenuItem,
            this.tipoTransaccionToolStripMenuItem,
            this.transaccionToolStripMenuItem,
            this.beneficiciarioToolStripMenuItem,
            this.clienteToolStripMenuItem,
            this.empleadoToolStripMenuItem,
            this.servicioPagoToolStripMenuItem,
            this.tipoCuenatToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // cuentaToolStripMenuItem
            // 
            this.cuentaToolStripMenuItem.Name = "cuentaToolStripMenuItem";
            this.cuentaToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.cuentaToolStripMenuItem.Text = "Cuenta";
            this.cuentaToolStripMenuItem.Click += new System.EventHandler(this.cuentaToolStripMenuItem_Click);
            // 
            // sucursalToolStripMenuItem
            // 
            this.sucursalToolStripMenuItem.Name = "sucursalToolStripMenuItem";
            this.sucursalToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
            this.sucursalToolStripMenuItem.Text = "Sucursal";
            this.sucursalToolStripMenuItem.Click += new System.EventHandler(this.sucursalToolStripMenuItem_Click);
            // 
            // tipoTransaccionToolStripMenuItem
            // 
            this.tipoTransaccionToolStripMenuItem.Name = "tipoTransaccionToolStripMenuItem";
            this.tipoTransaccionToolStripMenuItem.Size = new System.Drawing.Size(109, 20);
            this.tipoTransaccionToolStripMenuItem.Text = "Tipo Transaccion";
            this.tipoTransaccionToolStripMenuItem.Click += new System.EventHandler(this.tipoTransaccionToolStripMenuItem_Click);
            // 
            // transaccionToolStripMenuItem
            // 
            this.transaccionToolStripMenuItem.Name = "transaccionToolStripMenuItem";
            this.transaccionToolStripMenuItem.Size = new System.Drawing.Size(82, 20);
            this.transaccionToolStripMenuItem.Text = "Transaccion";
            this.transaccionToolStripMenuItem.Click += new System.EventHandler(this.transaccionToolStripMenuItem_Click);
            // 
            // beneficiciarioToolStripMenuItem
            // 
            this.beneficiciarioToolStripMenuItem.Name = "beneficiciarioToolStripMenuItem";
            this.beneficiciarioToolStripMenuItem.Size = new System.Drawing.Size(90, 20);
            this.beneficiciarioToolStripMenuItem.Text = "Beneficiciario";
            this.beneficiciarioToolStripMenuItem.Click += new System.EventHandler(this.beneficiciarioToolStripMenuItem_Click);
            // 
            // clienteToolStripMenuItem
            // 
            this.clienteToolStripMenuItem.Name = "clienteToolStripMenuItem";
            this.clienteToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.clienteToolStripMenuItem.Text = "Cliente";
            this.clienteToolStripMenuItem.Click += new System.EventHandler(this.clienteToolStripMenuItem_Click);
            // 
            // empleadoToolStripMenuItem
            // 
            this.empleadoToolStripMenuItem.Name = "empleadoToolStripMenuItem";
            this.empleadoToolStripMenuItem.Size = new System.Drawing.Size(72, 20);
            this.empleadoToolStripMenuItem.Text = "Empleado";
            this.empleadoToolStripMenuItem.Click += new System.EventHandler(this.empleadoToolStripMenuItem_Click);
            // 
            // servicioPagoToolStripMenuItem
            // 
            this.servicioPagoToolStripMenuItem.Name = "servicioPagoToolStripMenuItem";
            this.servicioPagoToolStripMenuItem.Size = new System.Drawing.Size(87, 20);
            this.servicioPagoToolStripMenuItem.Text = "ServicioPago";
            this.servicioPagoToolStripMenuItem.Click += new System.EventHandler(this.servicioPagoToolStripMenuItem_Click_1);
            // 
            // tipoCuenatToolStripMenuItem
            // 
            this.tipoCuenatToolStripMenuItem.Name = "tipoCuenatToolStripMenuItem";
            this.tipoCuenatToolStripMenuItem.Size = new System.Drawing.Size(84, 20);
            this.tipoCuenatToolStripMenuItem.Text = "Tipo Cuenat";
            this.tipoCuenatToolStripMenuItem.Click += new System.EventHandler(this.tipoCuenatToolStripMenuItem_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Menu";
            this.Text = "Menu";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cuentaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sucursalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tipoTransaccionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem transaccionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem beneficiciarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem empleadoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem servicioPagoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tipoCuenatToolStripMenuItem;
    }
}