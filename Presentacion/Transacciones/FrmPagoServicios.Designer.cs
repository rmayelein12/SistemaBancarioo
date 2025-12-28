namespace Presentacion.Transacciones
{
    partial class FrmPagoServicios
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picIcono;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.GroupBox grpCuenta;
        private System.Windows.Forms.Label lblCuentaOrigen;
        private System.Windows.Forms.TextBox txtCuentaOrigen;
        private System.Windows.Forms.Label lblSaldo;
        private System.Windows.Forms.Label lblSaldoDisponible;
        private System.Windows.Forms.GroupBox grpServicio;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.ComboBox cmbServicio;
        private System.Windows.Forms.GroupBox grpDetalle;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.TextBox txtMonto;
        private System.Windows.Forms.Label lblComision;
        private System.Windows.Forms.Label lblComisionValor;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalValor;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblReferencia;
        private System.Windows.Forms.TextBox txtNumeroReferencia;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnConfirmarPago;
        private System.Windows.Forms.Button btnCancelar;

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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.picIcono = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.grpCuenta = new System.Windows.Forms.GroupBox();
            this.lblSaldoDisponible = new System.Windows.Forms.Label();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.txtCuentaOrigen = new System.Windows.Forms.TextBox();
            this.lblCuentaOrigen = new System.Windows.Forms.Label();
            this.grpServicio = new System.Windows.Forms.GroupBox();
            this.cmbServicio = new System.Windows.Forms.ComboBox();
            this.lblServicio = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.grpDetalle = new System.Windows.Forms.GroupBox();
            this.txtNumeroReferencia = new System.Windows.Forms.TextBox();
            this.lblReferencia = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblTotalValor = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblComisionValor = new System.Windows.Forms.Label();
            this.lblComision = new System.Windows.Forms.Label();
            this.txtMonto = new System.Windows.Forms.TextBox();
            this.lblMonto = new System.Windows.Forms.Label();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnConfirmarPago = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).BeginInit();
            this.pnlContenido.SuspendLayout();
            this.grpCuenta.SuspendLayout();
            this.grpServicio.SuspendLayout();
            this.grpDetalle.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.picIcono);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(650, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // picIcono
            // 
            this.picIcono.Location = new System.Drawing.Point(20, 15);
            this.picIcono.Name = "picIcono";
            this.picIcono.Size = new System.Drawing.Size(50, 50);
            this.picIcono.TabIndex = 0;
            this.picIcono.TabStop = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(80, 25);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(218, 30);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Pago de Servicios";
            // 
            // pnlContenido
            // 
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.pnlContenido.Controls.Add(this.grpDetalle);
            this.pnlContenido.Controls.Add(this.grpServicio);
            this.pnlContenido.Controls.Add(this.grpCuenta);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 80);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(20);
            this.pnlContenido.Size = new System.Drawing.Size(650, 470);
            this.pnlContenido.TabIndex = 1;
            // 
            // grpCuenta
            // 
            this.grpCuenta.Controls.Add(this.lblSaldoDisponible);
            this.grpCuenta.Controls.Add(this.lblSaldo);
            this.grpCuenta.Controls.Add(this.txtCuentaOrigen);
            this.grpCuenta.Controls.Add(this.lblCuentaOrigen);
            this.grpCuenta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpCuenta.Location = new System.Drawing.Point(20, 10);
            this.grpCuenta.Name = "grpCuenta";
            this.grpCuenta.Size = new System.Drawing.Size(610, 80);
            this.grpCuenta.TabIndex = 0;
            this.grpCuenta.TabStop = false;
            this.grpCuenta.Text = "💳 Cuenta de Origen";
            // 
            // lblCuentaOrigen
            // 
            this.lblCuentaOrigen.AutoSize = true;
            this.lblCuentaOrigen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCuentaOrigen.Location = new System.Drawing.Point(15, 28);
            this.lblCuentaOrigen.Name = "lblCuentaOrigen";
            this.lblCuentaOrigen.Size = new System.Drawing.Size(107, 15);
            this.lblCuentaOrigen.TabIndex = 0;
            this.lblCuentaOrigen.Text = "Número de Cuenta:";
            // 
            // txtCuentaOrigen
            // 
            this.txtCuentaOrigen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCuentaOrigen.Location = new System.Drawing.Point(15, 46);
            this.txtCuentaOrigen.Name = "txtCuentaOrigen";
            this.txtCuentaOrigen.Size = new System.Drawing.Size(280, 23);
            this.txtCuentaOrigen.TabIndex = 1;
            // 
            // lblSaldo
            // 
            this.lblSaldo.AutoSize = true;
            this.lblSaldo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSaldo.Location = new System.Drawing.Point(320, 28);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(101, 15);
            this.lblSaldo.TabIndex = 2;
            this.lblSaldo.Text = "Saldo Disponible:";
            // 
            // lblSaldoDisponible
            // 
            this.lblSaldoDisponible.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSaldoDisponible.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(160)))), ((int)(((byte)(71)))));
            this.lblSaldoDisponible.Location = new System.Drawing.Point(320, 43);
            this.lblSaldoDisponible.Name = "lblSaldoDisponible";
            this.lblSaldoDisponible.Size = new System.Drawing.Size(280, 25);
            this.lblSaldoDisponible.TabIndex = 3;
            this.lblSaldoDisponible.Text = "$0.00";
            // 
            // grpServicio
            // 
            this.grpServicio.Controls.Add(this.cmbServicio);
            this.grpServicio.Controls.Add(this.lblServicio);
            this.grpServicio.Controls.Add(this.cmbCategoria);
            this.grpServicio.Controls.Add(this.lblCategoria);
            this.grpServicio.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpServicio.Location = new System.Drawing.Point(20, 100);
            this.grpServicio.Name = "grpServicio";
            this.grpServicio.Size = new System.Drawing.Size(610, 100);
            this.grpServicio.TabIndex = 1;
            this.grpServicio.TabStop = false;
            this.grpServicio.Text = "🔧 Selección de Servicio";
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCategoria.Location = new System.Drawing.Point(15, 28);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(61, 15);
            this.lblCategoria.TabIndex = 0;
            this.lblCategoria.Text = "Categoría:";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(15, 46);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(280, 23);
            this.cmbCategoria.TabIndex = 1;
            // 
            // lblServicio
            // 
            this.lblServicio.AutoSize = true;
            this.lblServicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblServicio.Location = new System.Drawing.Point(315, 28);
            this.lblServicio.Name = "lblServicio";
            this.lblServicio.Size = new System.Drawing.Size(51, 15);
            this.lblServicio.TabIndex = 2;
            this.lblServicio.Text = "Servicio:";
            // 
            // cmbServicio
            // 
            this.cmbServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbServicio.FormattingEnabled = true;
            this.cmbServicio.Location = new System.Drawing.Point(315, 46);
            this.cmbServicio.Name = "cmbServicio";
            this.cmbServicio.Size = new System.Drawing.Size(280, 23);
            this.cmbServicio.TabIndex = 3;
            // 
            // grpDetalle
            // 
            this.grpDetalle.Controls.Add(this.txtNumeroReferencia);
            this.grpDetalle.Controls.Add(this.lblReferencia);
            this.grpDetalle.Controls.Add(this.txtDescripcion);
            this.grpDetalle.Controls.Add(this.lblDescripcion);
            this.grpDetalle.Controls.Add(this.lblTotalValor);
            this.grpDetalle.Controls.Add(this.lblTotal);
            this.grpDetalle.Controls.Add(this.lblComisionValor);
            this.grpDetalle.Controls.Add(this.lblComision);
            this.grpDetalle.Controls.Add(this.txtMonto);
            this.grpDetalle.Controls.Add(this.lblMonto);
            this.grpDetalle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDetalle.Location = new System.Drawing.Point(20, 210);
            this.grpDetalle.Name = "grpDetalle";
            this.grpDetalle.Size = new System.Drawing.Size(610, 190);
            this.grpDetalle.TabIndex = 2;
            this.grpDetalle.TabStop = false;
            this.grpDetalle.Text = "💰 Detalle del Pago";
            // 
            // lblMonto
            // 
            this.lblMonto.AutoSize = true;
            this.lblMonto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMonto.Location = new System.Drawing.Point(15, 28);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(46, 15);
            this.lblMonto.TabIndex = 0;
            this.lblMonto.Text = "Monto:";
            // 
            // txtMonto
            // 
            this.txtMonto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txtMonto.Location = new System.Drawing.Point(15, 46);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new System.Drawing.Size(150, 25);
            this.txtMonto.TabIndex = 1;
            // 
            // lblComision
            // 
            this.lblComision.AutoSize = true;
            this.lblComision.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblComision.Location = new System.Drawing.Point(185, 28);
            this.lblComision.Name = "lblComision";
            this.lblComision.Size = new System.Drawing.Size(62, 15);
            this.lblComision.TabIndex = 2;
            this.lblComision.Text = "Comisión:";
            // 
            // lblComisionValor
            // 
            this.lblComisionValor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblComisionValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.lblComisionValor.Location = new System.Drawing.Point(185, 46);
            this.lblComisionValor.Name = "lblComisionValor";
            this.lblComisionValor.Size = new System.Drawing.Size(150, 25);
            this.lblComisionValor.TabIndex = 3;
            this.lblComisionValor.Text = "$0.00";
            this.lblComisionValor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotal.Location = new System.Drawing.Point(355, 28);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(73, 15);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "Total a Pagar:";
            // 
            // lblTotalValor
            // 
            this.lblTotalValor.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.lblTotalValor.Location = new System.Drawing.Point(355, 43);
            this.lblTotalValor.Name = "lblTotalValor";
            this.lblTotalValor.Size = new System.Drawing.Size(240, 30);
            this.lblTotalValor.TabIndex = 5;
            this.lblTotalValor.Text = "$0.00";
            this.lblTotalValor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescripcion.Location = new System.Drawing.Point(15, 85);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(72, 15);
            this.lblDescripcion.TabIndex = 6;
            this.lblDescripcion.Text = "Descripción:";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDescripcion.Location = new System.Drawing.Point(15, 103);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(580, 35);
            this.txtDescripcion.TabIndex = 7;
            // 
            // lblReferencia
            // 
            this.lblReferencia.AutoSize = true;
            this.lblReferencia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReferencia.Location = new System.Drawing.Point(15, 145);
            this.lblReferencia.Name = "lblReferencia";
            this.lblReferencia.Size = new System.Drawing.Size(127, 15);
            this.lblReferencia.TabIndex = 8;
            this.lblReferencia.Text = "Número de Referencia:";
            // 
            // txtNumeroReferencia
            // 
            this.txtNumeroReferencia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNumeroReferencia.Location = new System.Drawing.Point(15, 163);
            this.txtNumeroReferencia.Name = "txtNumeroReferencia";
            this.txtNumeroReferencia.ReadOnly = true;
            this.txtNumeroReferencia.Size = new System.Drawing.Size(280, 23);
            this.txtNumeroReferencia.TabIndex = 9;
            // 
            // pnlBotones
            // 
            this.pnlBotones.BackColor = System.Drawing.Color.White;
            this.pnlBotones.Controls.Add(this.btnCancelar);
            this.pnlBotones.Controls.Add(this.btnConfirmarPago);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Location = new System.Drawing.Point(0, 550);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(650, 70);
            this.pnlBotones.TabIndex = 2;
            // 
            // btnConfirmarPago
            // 
            this.btnConfirmarPago.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(160)))), ((int)(((byte)(71)))));
            this.btnConfirmarPago.FlatAppearance.BorderSize = 0;
            this.btnConfirmarPago.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmarPago.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirmarPago.ForeColor = System.Drawing.Color.White;
            this.btnConfirmarPago.Location = new System.Drawing.Point(430, 15);
            this.btnConfirmarPago.Name = "btnConfirmarPago";
            this.btnConfirmarPago.Size = new System.Drawing.Size(200, 40);
            this.btnConfirmarPago.TabIndex = 0;
            this.btnConfirmarPago.Text = "✓ Confirmar Pago";
            this.btnConfirmarPago.UseVisualStyleBackColor = false;
            this.btnConfirmarPago.Click += new System.EventHandler(this.btnConfirmarPago_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.btnCancelar.Location = new System.Drawing.Point(220, 15);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(200, 40);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "✕ Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FrmPagoServicios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 620);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPagoServicios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pago de Servicios";
            this.Load += new System.EventHandler(this.FrmPagoServicios_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).EndInit();
            this.pnlContenido.ResumeLayout(false);
            this.grpCuenta.ResumeLayout(false);
            this.grpCuenta.PerformLayout();
            this.grpServicio.ResumeLayout(false);
            this.grpServicio.PerformLayout();
            this.grpDetalle.ResumeLayout(false);
            this.grpDetalle.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
