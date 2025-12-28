namespace Presentacion.Transacciones
{
    partial class FrmEditarTipoTransaccion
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
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.grpComisiones = new System.Windows.Forms.GroupBox();
            this.lblMoneda3 = new System.Windows.Forms.Label();
            this.lblMoneda2 = new System.Windows.Forms.Label();
            this.lblMoneda1 = new System.Windows.Forms.Label();
            this.txtMontoMaximo = new System.Windows.Forms.TextBox();
            this.lblMontoMaximo = new System.Windows.Forms.Label();
            this.lblPorcentaje = new System.Windows.Forms.Label();
            this.txtComisionPorcentaje = new System.Windows.Forms.TextBox();
            this.lblComisionPorcentaje = new System.Windows.Forms.Label();
            this.txtComisionFija = new System.Windows.Forms.TextBox();
            this.lblComisionFija = new System.Windows.Forms.Label();
            this.grpConfiguracion = new System.Windows.Forms.GroupBox();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.chkRequiereAutorizacion = new System.Windows.Forms.CheckBox();
            this.grpInformacionBasica = new System.Windows.Forms.GroupBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlPrincipal.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.grpComisiones.SuspendLayout();
            this.grpConfiguracion.SuspendLayout();
            this.grpInformacionBasica.SuspendLayout();
            this.pnlTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.BackColor = System.Drawing.Color.White;
            this.pnlPrincipal.Controls.Add(this.pnlBotones);
            this.pnlPrincipal.Controls.Add(this.grpComisiones);
            this.pnlPrincipal.Controls.Add(this.grpConfiguracion);
            this.pnlPrincipal.Controls.Add(this.grpInformacionBasica);
            this.pnlPrincipal.Controls.Add(this.pnlTitulo);
            this.pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPrincipal.Location = new System.Drawing.Point(0, 0);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Padding = new System.Windows.Forms.Padding(10);
            this.pnlPrincipal.Size = new System.Drawing.Size(520, 580);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // pnlBotones
            // 
            this.pnlBotones.Controls.Add(this.btnCancelar);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnGuardar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Location = new System.Drawing.Point(10, 520);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.pnlBotones.Size = new System.Drawing.Size(500, 50);
            this.pnlBotones.TabIndex = 4;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(375, 15);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnCancelar.Size = new System.Drawing.Size(115, 35);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpiar.Location = new System.Drawing.Point(195, 15);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnLimpiar.Size = new System.Drawing.Size(115, 35);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGuardar.Location = new System.Drawing.Point(15, 15);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnGuardar.Size = new System.Drawing.Size(115, 35);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // grpComisiones
            // 
            this.grpComisiones.Controls.Add(this.lblMoneda3);
            this.grpComisiones.Controls.Add(this.lblMoneda2);
            this.grpComisiones.Controls.Add(this.lblMoneda1);
            this.grpComisiones.Controls.Add(this.txtMontoMaximo);
            this.grpComisiones.Controls.Add(this.lblMontoMaximo);
            this.grpComisiones.Controls.Add(this.lblPorcentaje);
            this.grpComisiones.Controls.Add(this.txtComisionPorcentaje);
            this.grpComisiones.Controls.Add(this.lblComisionPorcentaje);
            this.grpComisiones.Controls.Add(this.txtComisionFija);
            this.grpComisiones.Controls.Add(this.lblComisionFija);
            this.grpComisiones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpComisiones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.grpComisiones.Location = new System.Drawing.Point(20, 365);
            this.grpComisiones.Name = "grpComisiones";
            this.grpComisiones.Padding = new System.Windows.Forms.Padding(15, 10, 15, 15);
            this.grpComisiones.Size = new System.Drawing.Size(480, 140);
            this.grpComisiones.TabIndex = 3;
            this.grpComisiones.TabStop = false;
            this.grpComisiones.Text = "💰 Comisiones y Límites";
            // 
            // lblMoneda3
            // 
            this.lblMoneda3.AutoSize = true;
            this.lblMoneda3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoneda3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblMoneda3.Location = new System.Drawing.Point(435, 105);
            this.lblMoneda3.Name = "lblMoneda3";
            this.lblMoneda3.Size = new System.Drawing.Size(13, 15);
            this.lblMoneda3.TabIndex = 9;
            this.lblMoneda3.Text = "€";
            // 
            // lblMoneda2
            // 
            this.lblMoneda2.AutoSize = true;
            this.lblMoneda2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoneda2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblMoneda2.Location = new System.Drawing.Point(435, 35);
            this.lblMoneda2.Name = "lblMoneda2";
            this.lblMoneda2.Size = new System.Drawing.Size(13, 15);
            this.lblMoneda2.TabIndex = 8;
            this.lblMoneda2.Text = "€";
            // 
            // lblMoneda1
            // 
            this.lblMoneda1.AutoSize = true;
            this.lblMoneda1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoneda1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblMoneda1.Location = new System.Drawing.Point(192, 35);
            this.lblMoneda1.Name = "lblMoneda1";
            this.lblMoneda1.Size = new System.Drawing.Size(13, 15);
            this.lblMoneda1.TabIndex = 7;
            this.lblMoneda1.Text = "€";
            // 
            // txtMontoMaximo
            // 
            this.txtMontoMaximo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMontoMaximo.Location = new System.Drawing.Point(260, 105);
            this.txtMontoMaximo.Name = "txtMontoMaximo";
            this.txtMontoMaximo.Size = new System.Drawing.Size(169, 23);
            this.txtMontoMaximo.TabIndex = 6;
            this.txtMontoMaximo.Text = "0.00";
            this.txtMontoMaximo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMontoMaximo.Enter += new System.EventHandler(this.txtMontoMaximo_Enter);
            this.txtMontoMaximo.Leave += new System.EventHandler(this.txtMontoMaximo_Leave);
            // 
            // lblMontoMaximo
            // 
            this.lblMontoMaximo.AutoSize = true;
            this.lblMontoMaximo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMontoMaximo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblMontoMaximo.Location = new System.Drawing.Point(257, 85);
            this.lblMontoMaximo.Name = "lblMontoMaximo";
            this.lblMontoMaximo.Size = new System.Drawing.Size(92, 15);
            this.lblMontoMaximo.TabIndex = 5;
            this.lblMontoMaximo.Text = "Monto Máximo:";
            // 
            // lblPorcentaje
            // 
            this.lblPorcentaje.AutoSize = true;
            this.lblPorcentaje.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPorcentaje.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPorcentaje.Location = new System.Drawing.Point(192, 70);
            this.lblPorcentaje.Name = "lblPorcentaje";
            this.lblPorcentaje.Size = new System.Drawing.Size(17, 15);
            this.lblPorcentaje.TabIndex = 4;
            this.lblPorcentaje.Text = "%";
            // 
            // txtComisionPorcentaje
            // 
            this.txtComisionPorcentaje.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComisionPorcentaje.Location = new System.Drawing.Point(17, 70);
            this.txtComisionPorcentaje.Name = "txtComisionPorcentaje";
            this.txtComisionPorcentaje.Size = new System.Drawing.Size(169, 23);
            this.txtComisionPorcentaje.TabIndex = 3;
            this.txtComisionPorcentaje.Text = "0.00";
            this.txtComisionPorcentaje.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtComisionPorcentaje.Enter += new System.EventHandler(this.txtComisionPorcentaje_Enter);
            this.txtComisionPorcentaje.Leave += new System.EventHandler(this.txtComisionPorcentaje_Leave);
            // 
            // lblComisionPorcentaje
            // 
            this.lblComisionPorcentaje.AutoSize = true;
            this.lblComisionPorcentaje.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComisionPorcentaje.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblComisionPorcentaje.Location = new System.Drawing.Point(14, 50);
            this.lblComisionPorcentaje.Name = "lblComisionPorcentaje";
            this.lblComisionPorcentaje.Size = new System.Drawing.Size(120, 15);
            this.lblComisionPorcentaje.TabIndex = 2;
            this.lblComisionPorcentaje.Text = "Comisión Porcentaje:";
            // 
            // txtComisionFija
            // 
            this.txtComisionFija.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComisionFija.Location = new System.Drawing.Point(17, 35);
            this.txtComisionFija.Name = "txtComisionFija";
            this.txtComisionFija.Size = new System.Drawing.Size(169, 23);
            this.txtComisionFija.TabIndex = 1;
            this.txtComisionFija.Text = "0.00";
            this.txtComisionFija.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtComisionFija.Enter += new System.EventHandler(this.txtComisionFija_Enter);
            this.txtComisionFija.Leave += new System.EventHandler(this.txtComisionFija_Leave);
            // 
            // lblComisionFija
            // 
            this.lblComisionFija.AutoSize = true;
            this.lblComisionFija.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComisionFija.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblComisionFija.Location = new System.Drawing.Point(14, 15);
            this.lblComisionFija.Name = "lblComisionFija";
            this.lblComisionFija.Size = new System.Drawing.Size(82, 15);
            this.lblComisionFija.TabIndex = 0;
            this.lblComisionFija.Text = "Comisión Fija:";
            // 
            // grpConfiguracion
            // 
            this.grpConfiguracion.Controls.Add(this.chkActivo);
            this.grpConfiguracion.Controls.Add(this.chkRequiereAutorizacion);
            this.grpConfiguracion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpConfiguracion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.grpConfiguracion.Location = new System.Drawing.Point(20, 250);
            this.grpConfiguracion.Name = "grpConfiguracion";
            this.grpConfiguracion.Padding = new System.Windows.Forms.Padding(15, 10, 15, 15);
            this.grpConfiguracion.Size = new System.Drawing.Size(480, 100);
            this.grpConfiguracion.TabIndex = 2;
            this.grpConfiguracion.TabStop = false;
            this.grpConfiguracion.Text = "⚙️ Configuración";
            // 
            // chkActivo
            // 
            this.chkActivo.AutoSize = true;
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkActivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.chkActivo.Location = new System.Drawing.Point(18, 65);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(60, 19);
            this.chkActivo.TabIndex = 1;
            this.chkActivo.Text = "Activo";
            this.chkActivo.UseVisualStyleBackColor = true;
            // 
            // chkRequiereAutorizacion
            // 
            this.chkRequiereAutorizacion.AutoSize = true;
            this.chkRequiereAutorizacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRequiereAutorizacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.chkRequiereAutorizacion.Location = new System.Drawing.Point(18, 35);
            this.chkRequiereAutorizacion.Name = "chkRequiereAutorizacion";
            this.chkRequiereAutorizacion.Size = new System.Drawing.Size(142, 19);
            this.chkRequiereAutorizacion.TabIndex = 0;
            this.chkRequiereAutorizacion.Text = "Requiere Autorización";
            this.chkRequiereAutorizacion.UseVisualStyleBackColor = true;
            // 
            // grpInformacionBasica
            // 
            this.grpInformacionBasica.Controls.Add(this.txtDescripcion);
            this.grpInformacionBasica.Controls.Add(this.lblDescripcion);
            this.grpInformacionBasica.Controls.Add(this.txtNombre);
            this.grpInformacionBasica.Controls.Add(this.lblNombre);
            this.grpInformacionBasica.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpInformacionBasica.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.grpInformacionBasica.Location = new System.Drawing.Point(20, 85);
            this.grpInformacionBasica.Name = "grpInformacionBasica";
            this.grpInformacionBasica.Padding = new System.Windows.Forms.Padding(15, 10, 15, 15);
            this.grpInformacionBasica.Size = new System.Drawing.Size(480, 150);
            this.grpInformacionBasica.TabIndex = 1;
            this.grpInformacionBasica.TabStop = false;
            this.grpInformacionBasica.Text = "📋 Información Básica";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcion.Location = new System.Drawing.Point(18, 105);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescripcion.Size = new System.Drawing.Size(444, 32);
            this.txtDescripcion.TabIndex = 3;
            this.txtDescripcion.Enter += new System.EventHandler(this.txtDescripcion_Enter);
            this.txtDescripcion.Leave += new System.EventHandler(this.txtDescripcion_Leave);
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDescripcion.Location = new System.Drawing.Point(15, 85);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(72, 15);
            this.lblDescripcion.TabIndex = 2;
            this.lblDescripcion.Text = "Descripción:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(18, 50);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(444, 23);
            this.txtNombre.TabIndex = 1;
            this.txtNombre.Enter += new System.EventHandler(this.txtNombre_Enter);
            this.txtNombre.Leave += new System.EventHandler(this.txtNombre_Leave);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblNombre.Location = new System.Drawing.Point(15, 30);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(54, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";
            // 
            // pnlTitulo
            // 
            this.pnlTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.pnlTitulo.Controls.Add(this.pictureBox1);
            this.pnlTitulo.Controls.Add(this.lblTitulo);
            this.pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitulo.Location = new System.Drawing.Point(10, 10);
            this.pnlTitulo.Name = "pnlTitulo";
            this.pnlTitulo.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlTitulo.Size = new System.Drawing.Size(500, 60);
            this.pnlTitulo.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Location = new System.Drawing.Point(275, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(40, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(15, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Padding = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.lblTitulo.Size = new System.Drawing.Size(260, 36);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "GESTIÓN TIPO DE TRANSACCIÓN";
            // 
            // FrmEditarTipoTransaccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(520, 580);
            this.Controls.Add(this.pnlPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmEditarTipoTransaccion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gestión Tipo de Transacción";
            this.Load += new System.EventHandler(this.FrmEditarTipoTransaccion_Load);
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlBotones.ResumeLayout(false);
            this.grpComisiones.ResumeLayout(false);
            this.grpComisiones.PerformLayout();
            this.grpConfiguracion.ResumeLayout(false);
            this.grpConfiguracion.PerformLayout();
            this.grpInformacionBasica.ResumeLayout(false);
            this.grpInformacionBasica.PerformLayout();
            this.pnlTitulo.ResumeLayout(false);
            this.pnlTitulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox grpInformacionBasica;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.GroupBox grpConfiguracion;
        private System.Windows.Forms.CheckBox chkRequiereAutorizacion;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.GroupBox grpComisiones;
        private System.Windows.Forms.Label lblComisionFija;
        private System.Windows.Forms.TextBox txtComisionFija;
        private System.Windows.Forms.Label lblComisionPorcentaje;
        private System.Windows.Forms.TextBox txtComisionPorcentaje;
        private System.Windows.Forms.Label lblPorcentaje;
        private System.Windows.Forms.Label lblMontoMaximo;
        private System.Windows.Forms.TextBox txtMontoMaximo;
        private System.Windows.Forms.Label lblMoneda1;
        private System.Windows.Forms.Label lblMoneda2;
        private System.Windows.Forms.Label lblMoneda3;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCancelar;
    }
}