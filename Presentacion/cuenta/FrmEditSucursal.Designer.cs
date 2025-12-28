namespace Datos.Cuentas
{
    partial class FrmEditSucursal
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelFormulario = new System.Windows.Forms.Panel();
            this.groupBoxGestion = new System.Windows.Forms.GroupBox();
            this.txtGerente = new System.Windows.Forms.TextBox();
            this.lblGerente = new System.Windows.Forms.Label();
            this.dtpFechaApertura = new System.Windows.Forms.DateTimePicker();
            this.lblFechaApertura = new System.Windows.Forms.Label();
            this.groupBoxUbicacion = new System.Windows.Forms.GroupBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.groupBoxDatosGenerales = new System.Windows.Forms.GroupBox();
            this.chkActiva = new System.Windows.Forms.CheckBox();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtSucursalID = new System.Windows.Forms.TextBox();
            this.lblSucursalID = new System.Windows.Forms.Label();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.panelSeparador = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            this.panelFormulario.SuspendLayout();
            this.groupBoxGestion.SuspendLayout();
            this.groupBoxUbicacion.SuspendLayout();
            this.groupBoxDatosGenerales.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(650, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(75, 25);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(311, 32);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "🏬➕ Ingresar Sucursales";
            // 
            // panelFormulario
            // 
            this.panelFormulario.BackColor = System.Drawing.Color.White;
            this.panelFormulario.Controls.Add(this.groupBoxGestion);
            this.panelFormulario.Controls.Add(this.groupBoxUbicacion);
            this.panelFormulario.Controls.Add(this.groupBoxDatosGenerales);
            this.panelFormulario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFormulario.Location = new System.Drawing.Point(0, 80);
            this.panelFormulario.Name = "panelFormulario";
            this.panelFormulario.Padding = new System.Windows.Forms.Padding(20);
            this.panelFormulario.Size = new System.Drawing.Size(650, 458);
            this.panelFormulario.TabIndex = 1;
            // 
            // groupBoxGestion
            // 
            this.groupBoxGestion.Controls.Add(this.txtGerente);
            this.groupBoxGestion.Controls.Add(this.lblGerente);
            this.groupBoxGestion.Controls.Add(this.dtpFechaApertura);
            this.groupBoxGestion.Controls.Add(this.lblFechaApertura);
            this.groupBoxGestion.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxGestion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.groupBoxGestion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.groupBoxGestion.Location = new System.Drawing.Point(20, 270);
            this.groupBoxGestion.Name = "groupBoxGestion";
            this.groupBoxGestion.Padding = new System.Windows.Forms.Padding(15);
            this.groupBoxGestion.Size = new System.Drawing.Size(610, 110);
            this.groupBoxGestion.TabIndex = 2;
            this.groupBoxGestion.TabStop = false;
            this.groupBoxGestion.Text = "👤 Gestión";
            // 
            // txtGerente
            // 
            this.txtGerente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGerente.Location = new System.Drawing.Point(320, 65);
            this.txtGerente.MaxLength = 100;
            this.txtGerente.Name = "txtGerente";
            this.txtGerente.Size = new System.Drawing.Size(200, 25);
            this.txtGerente.TabIndex = 3;
            // 
            // lblGerente
            // 
            this.lblGerente.AutoSize = true;
            this.lblGerente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGerente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblGerente.Location = new System.Drawing.Point(320, 45);
            this.lblGerente.Name = "lblGerente";
            this.lblGerente.Size = new System.Drawing.Size(61, 19);
            this.lblGerente.TabIndex = 2;
            this.lblGerente.Text = "Gerente:";
            // 
            // dtpFechaApertura
            // 
            this.dtpFechaApertura.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaApertura.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaApertura.Location = new System.Drawing.Point(18, 65);
            this.dtpFechaApertura.Name = "dtpFechaApertura";
            this.dtpFechaApertura.Size = new System.Drawing.Size(150, 25);
            this.dtpFechaApertura.TabIndex = 1;
            // 
            // lblFechaApertura
            // 
            this.lblFechaApertura.AutoSize = true;
            this.lblFechaApertura.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFechaApertura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblFechaApertura.Location = new System.Drawing.Point(18, 45);
            this.lblFechaApertura.Name = "lblFechaApertura";
            this.lblFechaApertura.Size = new System.Drawing.Size(124, 19);
            this.lblFechaApertura.TabIndex = 0;
            this.lblFechaApertura.Text = "Fecha de Apertura:";
            // 
            // groupBoxUbicacion
            // 
            this.groupBoxUbicacion.Controls.Add(this.txtTelefono);
            this.groupBoxUbicacion.Controls.Add(this.lblTelefono);
            this.groupBoxUbicacion.Controls.Add(this.txtDireccion);
            this.groupBoxUbicacion.Controls.Add(this.lblDireccion);
            this.groupBoxUbicacion.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxUbicacion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.groupBoxUbicacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.groupBoxUbicacion.Location = new System.Drawing.Point(20, 160);
            this.groupBoxUbicacion.Name = "groupBoxUbicacion";
            this.groupBoxUbicacion.Padding = new System.Windows.Forms.Padding(15);
            this.groupBoxUbicacion.Size = new System.Drawing.Size(610, 110);
            this.groupBoxUbicacion.TabIndex = 1;
            this.groupBoxUbicacion.TabStop = false;
            this.groupBoxUbicacion.Text = "📍 Ubicación y Contacto";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelefono.Location = new System.Drawing.Point(320, 65);
            this.txtTelefono.MaxLength = 15;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(150, 25);
            this.txtTelefono.TabIndex = 3;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblTelefono.Location = new System.Drawing.Point(320, 45);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(63, 19);
            this.lblTelefono.TabIndex = 2;
            this.lblTelefono.Text = "Teléfono:";
            // 
            // txtDireccion
            // 
            this.txtDireccion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDireccion.Location = new System.Drawing.Point(18, 65);
            this.txtDireccion.MaxLength = 200;
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(280, 25);
            this.txtDireccion.TabIndex = 1;
            // 
            // lblDireccion
            // 
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblDireccion.Location = new System.Drawing.Point(18, 45);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(68, 19);
            this.lblDireccion.TabIndex = 0;
            this.lblDireccion.Text = "Dirección:";
            // 
            // groupBoxDatosGenerales
            // 
            this.groupBoxDatosGenerales.Controls.Add(this.chkActiva);
            this.groupBoxDatosGenerales.Controls.Add(this.txtCodigo);
            this.groupBoxDatosGenerales.Controls.Add(this.lblCodigo);
            this.groupBoxDatosGenerales.Controls.Add(this.txtNombre);
            this.groupBoxDatosGenerales.Controls.Add(this.lblNombre);
            this.groupBoxDatosGenerales.Controls.Add(this.txtSucursalID);
            this.groupBoxDatosGenerales.Controls.Add(this.lblSucursalID);
            this.groupBoxDatosGenerales.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxDatosGenerales.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.groupBoxDatosGenerales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.groupBoxDatosGenerales.Location = new System.Drawing.Point(20, 20);
            this.groupBoxDatosGenerales.Name = "groupBoxDatosGenerales";
            this.groupBoxDatosGenerales.Padding = new System.Windows.Forms.Padding(15);
            this.groupBoxDatosGenerales.Size = new System.Drawing.Size(610, 140);
            this.groupBoxDatosGenerales.TabIndex = 0;
            this.groupBoxDatosGenerales.TabStop = false;
            this.groupBoxDatosGenerales.Text = "🏢 Datos Generales";
            // 
            // chkActiva
            // 
            this.chkActiva.AutoSize = true;
            this.chkActiva.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkActiva.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.chkActiva.Location = new System.Drawing.Point(500, 35);
            this.chkActiva.Name = "chkActiva";
            this.chkActiva.Size = new System.Drawing.Size(70, 23);
            this.chkActiva.TabIndex = 6;
            this.chkActiva.Text = "Activa";
            this.chkActiva.UseVisualStyleBackColor = true;
            // 
            // txtCodigo
            // 
            this.txtCodigo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCodigo.Location = new System.Drawing.Point(320, 95);
            this.txtCodigo.MaxLength = 10;
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(150, 25);
            this.txtCodigo.TabIndex = 5;
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCodigo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblCodigo.Location = new System.Drawing.Point(320, 75);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(56, 19);
            this.lblCodigo.TabIndex = 4;
            this.lblCodigo.Text = "Código:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(18, 95);
            this.txtNombre.MaxLength = 100;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(280, 25);
            this.txtNombre.TabIndex = 3;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblNombre.Location = new System.Drawing.Point(18, 75);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(62, 19);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "Nombre:";
            // 
            // txtSucursalID
            // 
            this.txtSucursalID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.txtSucursalID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSucursalID.Location = new System.Drawing.Point(18, 45);
            this.txtSucursalID.Name = "txtSucursalID";
            this.txtSucursalID.ReadOnly = true;
            this.txtSucursalID.Size = new System.Drawing.Size(100, 25);
            this.txtSucursalID.TabIndex = 1;
            // 
            // lblSucursalID
            // 
            this.lblSucursalID.AutoSize = true;
            this.lblSucursalID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSucursalID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblSucursalID.Location = new System.Drawing.Point(18, 25);
            this.lblSucursalID.Name = "lblSucursalID";
            this.lblSucursalID.Size = new System.Drawing.Size(80, 19);
            this.lblSucursalID.TabIndex = 0;
            this.lblSucursalID.Text = "ID Sucursal:";
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelBotones.Controls.Add(this.btnCancelar);
            this.panelBotones.Controls.Add(this.btnGuardar);
            this.panelBotones.Controls.Add(this.btnLimpiar);
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Location = new System.Drawing.Point(0, 540);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.panelBotones.Size = new System.Drawing.Size(650, 70);
            this.panelBotones.TabIndex = 2;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(510, 15);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnCancelar.Size = new System.Drawing.Size(120, 40);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Text = "♻ Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGuardar.Location = new System.Drawing.Point(344, 15);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnGuardar.Size = new System.Drawing.Size(134, 40);
            this.btnGuardar.TabIndex = 1;
            this.btnGuardar.Text = "✔💾 Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click_1);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpiar.Location = new System.Drawing.Point(20, 15);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnLimpiar.Size = new System.Drawing.Size(120, 40);
            this.btnLimpiar.TabIndex = 0;
            this.btnLimpiar.Text = "🧹Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // panelSeparador
            // 
            this.panelSeparador.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.panelSeparador.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelSeparador.Location = new System.Drawing.Point(0, 538);
            this.panelSeparador.Name = "panelSeparador";
            this.panelSeparador.Size = new System.Drawing.Size(650, 2);
            this.panelSeparador.TabIndex = 3;
            // 
            // FrmEditSucursal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(650, 610);
            this.Controls.Add(this.panelFormulario);
            this.Controls.Add(this.panelSeparador);
            this.Controls.Add(this.panelBotones);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmEditSucursal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sistema Bancario - Editar Sucursal";
            this.Load += new System.EventHandler(this.FrmEditSucursal_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelFormulario.ResumeLayout(false);
            this.groupBoxGestion.ResumeLayout(false);
            this.groupBoxGestion.PerformLayout();
            this.groupBoxUbicacion.ResumeLayout(false);
            this.groupBoxUbicacion.PerformLayout();
            this.groupBoxDatosGenerales.ResumeLayout(false);
            this.groupBoxDatosGenerales.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelFormulario;
        private System.Windows.Forms.GroupBox groupBoxDatosGenerales;
        private System.Windows.Forms.CheckBox chkActiva;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        public System.Windows.Forms.TextBox txtSucursalID;
        private System.Windows.Forms.Label lblSucursalID;
        private System.Windows.Forms.GroupBox groupBoxUbicacion;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.GroupBox groupBoxGestion;
        private System.Windows.Forms.Label lblFechaApertura;
        private System.Windows.Forms.DateTimePicker dtpFechaApertura;
        private System.Windows.Forms.Label lblGerente;
        private System.Windows.Forms.TextBox txtGerente;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Panel panelSeparador;
    }
}
