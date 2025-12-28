namespace Presentacion.Prestamos
{
    partial class FrmEditTipoPrestamo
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
            this.panelMain = new System.Windows.Forms.Panel();
            this.groupBoxDatos = new System.Windows.Forms.GroupBox();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.chkRequiereGarantia = new System.Windows.Forms.CheckBox();
            this.nudMontoMaximo = new System.Windows.Forms.NumericUpDown();
            this.lblMontoMaximo = new System.Windows.Forms.Label();
            this.nudMontoMinimo = new System.Windows.Forms.NumericUpDown();
            this.lblMontoMinimo = new System.Windows.Forms.Label();
            this.nudPlazoMaximo = new System.Windows.Forms.NumericUpDown();
            this.lblPlazoMaximo = new System.Windows.Forms.Label();
            this.nudPlazoMinimo = new System.Windows.Forms.NumericUpDown();
            this.lblPlazoMinimo = new System.Windows.Forms.Label();
            this.nudTasaInteres = new System.Windows.Forms.NumericUpDown();
            this.lblTasaInteres = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.groupBoxDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMontoMaximo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMontoMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPlazoMaximo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPlazoMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTasaInteres)).BeginInit();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(700, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(310, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "➕ Nuevo Tipo de Préstamo";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Controls.Add(this.groupBoxDatos);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 60);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(700, 510);
            this.panelMain.TabIndex = 1;
            // 
            // groupBoxDatos
            // 
            this.groupBoxDatos.Controls.Add(this.chkActivo);
            this.groupBoxDatos.Controls.Add(this.chkRequiereGarantia);
            this.groupBoxDatos.Controls.Add(this.nudMontoMaximo);
            this.groupBoxDatos.Controls.Add(this.lblMontoMaximo);
            this.groupBoxDatos.Controls.Add(this.nudMontoMinimo);
            this.groupBoxDatos.Controls.Add(this.lblMontoMinimo);
            this.groupBoxDatos.Controls.Add(this.nudPlazoMaximo);
            this.groupBoxDatos.Controls.Add(this.lblPlazoMaximo);
            this.groupBoxDatos.Controls.Add(this.nudPlazoMinimo);
            this.groupBoxDatos.Controls.Add(this.lblPlazoMinimo);
            this.groupBoxDatos.Controls.Add(this.nudTasaInteres);
            this.groupBoxDatos.Controls.Add(this.lblTasaInteres);
            this.groupBoxDatos.Controls.Add(this.txtDescripcion);
            this.groupBoxDatos.Controls.Add(this.lblDescripcion);
            this.groupBoxDatos.Controls.Add(this.txtNombre);
            this.groupBoxDatos.Controls.Add(this.lblNombre);
            this.groupBoxDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxDatos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxDatos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.groupBoxDatos.Location = new System.Drawing.Point(20, 20);
            this.groupBoxDatos.Name = "groupBoxDatos";
            this.groupBoxDatos.Padding = new System.Windows.Forms.Padding(15);
            this.groupBoxDatos.Size = new System.Drawing.Size(660, 470);
            this.groupBoxDatos.TabIndex = 0;
            this.groupBoxDatos.TabStop = false;
            this.groupBoxDatos.Text = "Información del Tipo de Préstamo";
            // 
            // chkActivo
            // 
            this.chkActivo.AutoSize = true;
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkActivo.Location = new System.Drawing.Point(180, 420);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(68, 23);
            this.chkActivo.TabIndex = 15;
            this.chkActivo.Text = "Activo";
            this.chkActivo.UseVisualStyleBackColor = true;
            // 
            // chkRequiereGarantia
            // 
            this.chkRequiereGarantia.AutoSize = true;
            this.chkRequiereGarantia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkRequiereGarantia.Location = new System.Drawing.Point(180, 385);
            this.chkRequiereGarantia.Name = "chkRequiereGarantia";
            this.chkRequiereGarantia.Size = new System.Drawing.Size(143, 23);
            this.chkRequiereGarantia.TabIndex = 14;
            this.chkRequiereGarantia.Text = "Requiere Garantía";
            this.chkRequiereGarantia.UseVisualStyleBackColor = true;
            // 
            // nudMontoMaximo
            // 
            this.nudMontoMaximo.DecimalPlaces = 2;
            this.nudMontoMaximo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudMontoMaximo.Location = new System.Drawing.Point(430, 340);
            this.nudMontoMaximo.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.nudMontoMaximo.Name = "nudMontoMaximo";
            this.nudMontoMaximo.Size = new System.Drawing.Size(200, 25);
            this.nudMontoMaximo.TabIndex = 13;
            this.nudMontoMaximo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudMontoMaximo.ThousandsSeparator = true;
            // 
            // lblMontoMaximo
            // 
            this.lblMontoMaximo.AutoSize = true;
            this.lblMontoMaximo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMontoMaximo.Location = new System.Drawing.Point(340, 342);
            this.lblMontoMaximo.Name = "lblMontoMaximo";
            this.lblMontoMaximo.Size = new System.Drawing.Size(86, 19);
            this.lblMontoMaximo.TabIndex = 12;
            this.lblMontoMaximo.Text = "Monto Máx.:";
            // 
            // nudMontoMinimo
            // 
            this.nudMontoMinimo.DecimalPlaces = 2;
            this.nudMontoMinimo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudMontoMinimo.Location = new System.Drawing.Point(180, 340);
            this.nudMontoMinimo.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.nudMontoMinimo.Name = "nudMontoMinimo";
            this.nudMontoMinimo.Size = new System.Drawing.Size(150, 25);
            this.nudMontoMinimo.TabIndex = 11;
            this.nudMontoMinimo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudMontoMinimo.ThousandsSeparator = true;
            // 
            // lblMontoMinimo
            // 
            this.lblMontoMinimo.AutoSize = true;
            this.lblMontoMinimo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMontoMinimo.Location = new System.Drawing.Point(25, 342);
            this.lblMontoMinimo.Name = "lblMontoMinimo";
            this.lblMontoMinimo.Size = new System.Drawing.Size(85, 19);
            this.lblMontoMinimo.TabIndex = 10;
            this.lblMontoMinimo.Text = "Monto Mín.:";
            // 
            // nudPlazoMaximo
            // 
            this.nudPlazoMaximo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudPlazoMaximo.Location = new System.Drawing.Point(430, 295);
            this.nudPlazoMaximo.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.nudPlazoMaximo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPlazoMaximo.Name = "nudPlazoMaximo";
            this.nudPlazoMaximo.Size = new System.Drawing.Size(120, 25);
            this.nudPlazoMaximo.TabIndex = 9;
            this.nudPlazoMaximo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudPlazoMaximo.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // lblPlazoMaximo
            // 
            this.lblPlazoMaximo.AutoSize = true;
            this.lblPlazoMaximo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPlazoMaximo.Location = new System.Drawing.Point(340, 297);
            this.lblPlazoMaximo.Name = "lblPlazoMaximo";
            this.lblPlazoMaximo.Size = new System.Drawing.Size(84, 19);
            this.lblPlazoMaximo.TabIndex = 8;
            this.lblPlazoMaximo.Text = "Plazo Máx.:";
            // 
            // nudPlazoMinimo
            // 
            this.nudPlazoMinimo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudPlazoMinimo.Location = new System.Drawing.Point(180, 295);
            this.nudPlazoMinimo.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.nudPlazoMinimo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPlazoMinimo.Name = "nudPlazoMinimo";
            this.nudPlazoMinimo.Size = new System.Drawing.Size(120, 25);
            this.nudPlazoMinimo.TabIndex = 7;
            this.nudPlazoMinimo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudPlazoMinimo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblPlazoMinimo
            // 
            this.lblPlazoMinimo.AutoSize = true;
            this.lblPlazoMinimo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPlazoMinimo.Location = new System.Drawing.Point(25, 297);
            this.lblPlazoMinimo.Name = "lblPlazoMinimo";
            this.lblPlazoMinimo.Size = new System.Drawing.Size(83, 19);
            this.lblPlazoMinimo.TabIndex = 6;
            this.lblPlazoMinimo.Text = "Plazo Mín.:";
            // 
            // nudTasaInteres
            // 
            this.nudTasaInteres.DecimalPlaces = 2;
            this.nudTasaInteres.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudTasaInteres.Location = new System.Drawing.Point(180, 250);
            this.nudTasaInteres.Name = "nudTasaInteres";
            this.nudTasaInteres.Size = new System.Drawing.Size(120, 25);
            this.nudTasaInteres.TabIndex = 5;
            this.nudTasaInteres.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTasaInteres
            // 
            this.lblTasaInteres.AutoSize = true;
            this.lblTasaInteres.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTasaInteres.Location = new System.Drawing.Point(25, 252);
            this.lblTasaInteres.Name = "lblTasaInteres";
            this.lblTasaInteres.Size = new System.Drawing.Size(140, 19);
            this.lblTasaInteres.TabIndex = 4;
            this.lblTasaInteres.Text = "Tasa de Interés (%):";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDescripcion.Location = new System.Drawing.Point(180, 100);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescripcion.Size = new System.Drawing.Size(450, 120);
            this.txtDescripcion.TabIndex = 3;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescripcion.Location = new System.Drawing.Point(25, 103);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(90, 19);
            this.lblDescripcion.TabIndex = 2;
            this.lblDescripcion.Text = "Descripción:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(180, 50);
            this.txtNombre.MaxLength = 100;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(450, 25);
            this.txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNombre.Location = new System.Drawing.Point(25, 53);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(68, 19);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelFooter.Controls.Add(this.btnGuardar);
            this.panelFooter.Controls.Add(this.btnCancelar);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 570);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new System.Windows.Forms.Padding(20);
            this.panelFooter.Size = new System.Drawing.Size(700, 70);
            this.panelFooter.TabIndex = 2;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(390, 15);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(140, 40);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(540, 15);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(140, 40);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "✖️ Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
        //    this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmEditTipoPrestamo
            // 
            this.AcceptButton = this.btnGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(700, 640);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmEditTipoPrestamo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tipo de Préstamo - BANKSYSTEM";
            this.Load += new System.EventHandler(this.FrmEditTipoPrestamo_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.groupBoxDatos.ResumeLayout(false);
            this.groupBoxDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMontoMaximo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMontoMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPlazoMaximo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPlazoMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTasaInteres)).EndInit();
            this.panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.GroupBox groupBoxDatos;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.NumericUpDown nudTasaInteres;
        private System.Windows.Forms.Label lblTasaInteres;
        private System.Windows.Forms.NumericUpDown nudPlazoMinimo;
        private System.Windows.Forms.Label lblPlazoMinimo;
        private System.Windows.Forms.NumericUpDown nudPlazoMaximo;
        private System.Windows.Forms.Label lblPlazoMaximo;
        private System.Windows.Forms.NumericUpDown nudMontoMinimo;
        private System.Windows.Forms.Label lblMontoMinimo;
        private System.Windows.Forms.NumericUpDown nudMontoMaximo;
        private System.Windows.Forms.Label lblMontoMaximo;
        private System.Windows.Forms.CheckBox chkRequiereGarantia;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}