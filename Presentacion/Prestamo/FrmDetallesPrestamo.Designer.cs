namespace Presentacion.Prestamos
{
    partial class FrmDetallesPrestamo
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
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelCuotas = new System.Windows.Forms.Panel();
            this.dgvCuotas = new System.Windows.Forms.DataGridView();
            this.lblSinCuotas = new System.Windows.Forms.Label();
            this.lblTituloCuotas = new System.Windows.Forms.Label();
            this.panelProgreso = new System.Windows.Forms.Panel();
            this.lblMontoPendiente = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.lblPorcentaje = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblCuotasPagadas = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.lblTituloProgreso = new System.Windows.Forms.Label();
            this.panelObservaciones = new System.Windows.Forms.Panel();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.lblTituloObservaciones = new System.Windows.Forms.Label();
            this.panelInfoCards = new System.Windows.Forms.Panel();
            this.cardInfoBasica = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblTipoPrestamo = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblClienteDNI = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblClienteNombre = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPrestamoID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTituloInfoBasica = new System.Windows.Forms.Label();
            this.cardMontos = new System.Windows.Forms.Panel();
            this.lblCuotaMensual = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lblTasaInteres = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblMontoAprobado = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lblMontoSolicitado = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblTituloMontos = new System.Windows.Forms.Label();
            this.cardPlazos = new System.Windows.Forms.Panel();
            this.lblFechaAprobacion = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.lblFechaSolicitud = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.lblPlazoMeses = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lblTituloPlazos = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelCuotas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuotas)).BeginInit();
            this.panelProgreso.SuspendLayout();
            this.panelObservaciones.SuspendLayout();
            this.panelInfoCards.SuspendLayout();
            this.cardInfoBasica.SuspendLayout();
            this.cardMontos.SuspendLayout();
            this.cardPlazos.SuspendLayout();
            this.panelFooter.SuspendLayout();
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
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(229, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📊 Detalles del Préstamo";
            // 
            // panelContent
            // 
            this.panelContent.AutoScroll = true;
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panelContent.Controls.Add(this.panelCuotas);
            this.panelContent.Controls.Add(this.panelProgreso);
            this.panelContent.Controls.Add(this.panelObservaciones);
            this.panelContent.Controls.Add(this.panelInfoCards);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 50);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(15);
            this.panelContent.Size = new System.Drawing.Size(1100, 595);
            this.panelContent.TabIndex = 1;
            // 
            // panelCuotas
            // 
            this.panelCuotas.BackColor = System.Drawing.Color.White;
            this.panelCuotas.Controls.Add(this.dgvCuotas);
            this.panelCuotas.Controls.Add(this.lblSinCuotas);
            this.panelCuotas.Controls.Add(this.lblTituloCuotas);
            this.panelCuotas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCuotas.Location = new System.Drawing.Point(15, 415);
            this.panelCuotas.Name = "panelCuotas";
            this.panelCuotas.Padding = new System.Windows.Forms.Padding(15);
            this.panelCuotas.Size = new System.Drawing.Size(1053, 300);
            this.panelCuotas.TabIndex = 3;
            this.panelCuotas.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // dgvCuotas
            // 
            this.dgvCuotas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCuotas.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.dgvCuotas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCuotas.Location = new System.Drawing.Point(15, 34);
            this.dgvCuotas.Name = "dgvCuotas";
            this.dgvCuotas.Size = new System.Drawing.Size(1020, 226);
            this.dgvCuotas.TabIndex = 3;
            // 
            // lblSinCuotas
            // 
            this.lblSinCuotas.AutoSize = true;
            this.lblSinCuotas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblSinCuotas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblSinCuotas.Location = new System.Drawing.Point(380, 140);
            this.lblSinCuotas.Name = "lblSinCuotas";
            this.lblSinCuotas.Size = new System.Drawing.Size(299, 19);
            this.lblSinCuotas.TabIndex = 2;
            this.lblSinCuotas.Text = "No hay cuotas registradas para este préstamo";
            this.lblSinCuotas.Visible = false;
            // 
            // lblTituloCuotas
            // 
            this.lblTituloCuotas.AutoSize = true;
            this.lblTituloCuotas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloCuotas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblTituloCuotas.Location = new System.Drawing.Point(12, 12);
            this.lblTituloCuotas.Name = "lblTituloCuotas";
            this.lblTituloCuotas.Size = new System.Drawing.Size(143, 19);
            this.lblTituloCuotas.TabIndex = 0;
            this.lblTituloCuotas.Text = "DETALLE DE CUOTAS";
            // 
            // panelProgreso
            // 
            this.panelProgreso.BackColor = System.Drawing.Color.White;
            this.panelProgreso.Controls.Add(this.lblMontoPendiente);
            this.panelProgreso.Controls.Add(this.label28);
            this.panelProgreso.Controls.Add(this.lblPorcentaje);
            this.panelProgreso.Controls.Add(this.progressBar);
            this.panelProgreso.Controls.Add(this.lblCuotasPagadas);
            this.panelProgreso.Controls.Add(this.label25);
            this.panelProgreso.Controls.Add(this.lblTituloProgreso);
            this.panelProgreso.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelProgreso.Location = new System.Drawing.Point(15, 295);
            this.panelProgreso.Name = "panelProgreso";
            this.panelProgreso.Padding = new System.Windows.Forms.Padding(15);
            this.panelProgreso.Size = new System.Drawing.Size(1053, 120);
            this.panelProgreso.TabIndex = 1;
            this.panelProgreso.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // lblMontoPendiente
            // 
            this.lblMontoPendiente.AutoSize = true;
            this.lblMontoPendiente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMontoPendiente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.lblMontoPendiente.Location = new System.Drawing.Point(500, 40);
            this.lblMontoPendiente.Name = "lblMontoPendiente";
            this.lblMontoPendiente.Size = new System.Drawing.Size(38, 15);
            this.lblMontoPendiente.TabIndex = 6;
            this.lblMontoPendiente.Text = "$0.00";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label28.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label28.Location = new System.Drawing.Point(400, 40);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(100, 13);
            this.label28.TabIndex = 5;
            this.label28.Text = "Monto Pendiente:";
            // 
            // lblPorcentaje
            // 
            this.lblPorcentaje.AutoSize = true;
            this.lblPorcentaje.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPorcentaje.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblPorcentaje.Location = new System.Drawing.Point(945, 68);
            this.lblPorcentaje.Name = "lblPorcentaje";
            this.lblPorcentaje.Size = new System.Drawing.Size(24, 15);
            this.lblPorcentaje.TabIndex = 4;
            this.lblPorcentaje.Text = "0%";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(15, 65);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(920, 25);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar.TabIndex = 3;
            // 
            // lblCuotasPagadas
            // 
            this.lblCuotasPagadas.AutoSize = true;
            this.lblCuotasPagadas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCuotasPagadas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCuotasPagadas.Location = new System.Drawing.Point(110, 40);
            this.lblCuotasPagadas.Name = "lblCuotasPagadas";
            this.lblCuotasPagadas.Size = new System.Drawing.Size(38, 15);
            this.lblCuotasPagadas.TabIndex = 2;
            this.lblCuotasPagadas.Text = "0 de 0";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label25.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label25.Location = new System.Drawing.Point(12, 40);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(92, 13);
            this.label25.TabIndex = 1;
            this.label25.Text = "Cuotas Pagadas:";
            // 
            // lblTituloProgreso
            // 
            this.lblTituloProgreso.AutoSize = true;
            this.lblTituloProgreso.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloProgreso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblTituloProgreso.Location = new System.Drawing.Point(12, 12);
            this.lblTituloProgreso.Name = "lblTituloProgreso";
            this.lblTituloProgreso.Size = new System.Drawing.Size(147, 19);
            this.lblTituloProgreso.TabIndex = 0;
            this.lblTituloProgreso.Text = "PROGRESO DE PAGO";
            // 
            // panelObservaciones
            // 
            this.panelObservaciones.BackColor = System.Drawing.Color.White;
            this.panelObservaciones.Controls.Add(this.txtObservaciones);
            this.panelObservaciones.Controls.Add(this.lblTituloObservaciones);
            this.panelObservaciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelObservaciones.Location = new System.Drawing.Point(15, 195);
            this.panelObservaciones.Name = "panelObservaciones";
            this.panelObservaciones.Padding = new System.Windows.Forms.Padding(15);
            this.panelObservaciones.Size = new System.Drawing.Size(1053, 100);
            this.panelObservaciones.TabIndex = 2;
            this.panelObservaciones.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.txtObservaciones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtObservaciones.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtObservaciones.Location = new System.Drawing.Point(15, 34);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.ReadOnly = true;
            this.txtObservaciones.Size = new System.Drawing.Size(1040, 51);
            this.txtObservaciones.TabIndex = 1;
            // 
            // lblTituloObservaciones
            // 
            this.lblTituloObservaciones.AutoSize = true;
            this.lblTituloObservaciones.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloObservaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblTituloObservaciones.Location = new System.Drawing.Point(12, 12);
            this.lblTituloObservaciones.Name = "lblTituloObservaciones";
            this.lblTituloObservaciones.Size = new System.Drawing.Size(121, 19);
            this.lblTituloObservaciones.TabIndex = 0;
            this.lblTituloObservaciones.Text = "OBSERVACIONES";
            // 
            // panelInfoCards
            // 
            this.panelInfoCards.Controls.Add(this.cardInfoBasica);
            this.panelInfoCards.Controls.Add(this.cardMontos);
            this.panelInfoCards.Controls.Add(this.cardPlazos);
            this.panelInfoCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInfoCards.Location = new System.Drawing.Point(15, 15);
            this.panelInfoCards.Name = "panelInfoCards";
            this.panelInfoCards.Size = new System.Drawing.Size(1053, 180);
            this.panelInfoCards.TabIndex = 0;
            // 
            // cardInfoBasica
            // 
            this.cardInfoBasica.BackColor = System.Drawing.Color.White;
            this.cardInfoBasica.Controls.Add(this.lblEstado);
            this.cardInfoBasica.Controls.Add(this.label9);
            this.cardInfoBasica.Controls.Add(this.lblTipoPrestamo);
            this.cardInfoBasica.Controls.Add(this.label7);
            this.cardInfoBasica.Controls.Add(this.lblClienteDNI);
            this.cardInfoBasica.Controls.Add(this.label5);
            this.cardInfoBasica.Controls.Add(this.lblClienteNombre);
            this.cardInfoBasica.Controls.Add(this.label3);
            this.cardInfoBasica.Controls.Add(this.lblPrestamoID);
            this.cardInfoBasica.Controls.Add(this.label1);
            this.cardInfoBasica.Controls.Add(this.lblTituloInfoBasica);
            this.cardInfoBasica.Location = new System.Drawing.Point(0, 0);
            this.cardInfoBasica.Name = "cardInfoBasica";
            this.cardInfoBasica.Padding = new System.Windows.Forms.Padding(15);
            this.cardInfoBasica.Size = new System.Drawing.Size(340, 180);
            this.cardInfoBasica.TabIndex = 0;
            this.cardInfoBasica.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.White;
            this.lblEstado.Location = new System.Drawing.Point(173, 129);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblEstado.Size = new System.Drawing.Size(59, 23);
            this.lblEstado.TabIndex = 10;
            this.lblEstado.Text = "Estado";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label9.Location = new System.Drawing.Point(30, 133);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(45, 13);
            this.label9.TabIndex = 9;
            this.label9.Text = "Estado:";
            // 
            // lblTipoPrestamo
            // 
            this.lblTipoPrestamo.AutoSize = true;
            this.lblTipoPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipoPrestamo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTipoPrestamo.Location = new System.Drawing.Point(173, 113);
            this.lblTipoPrestamo.Name = "lblTipoPrestamo";
            this.lblTipoPrestamo.Size = new System.Drawing.Size(29, 15);
            this.lblTipoPrestamo.TabIndex = 8;
            this.lblTipoPrestamo.Text = "N/A";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label7.Location = new System.Drawing.Point(30, 113);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "Tipo Préstamo:";
            // 
            // lblClienteDNI
            // 
            this.lblClienteDNI.AutoSize = true;
            this.lblClienteDNI.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblClienteDNI.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblClienteDNI.Location = new System.Drawing.Point(173, 93);
            this.lblClienteDNI.Name = "lblClienteDNI";
            this.lblClienteDNI.Size = new System.Drawing.Size(29, 15);
            this.lblClienteDNI.TabIndex = 6;
            this.lblClienteDNI.Text = "N/A";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label5.Location = new System.Drawing.Point(30, 93);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "DNI:";
            // 
            // lblClienteNombre
            // 
            this.lblClienteNombre.AutoSize = true;
            this.lblClienteNombre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblClienteNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblClienteNombre.Location = new System.Drawing.Point(173, 73);
            this.lblClienteNombre.Name = "lblClienteNombre";
            this.lblClienteNombre.Size = new System.Drawing.Size(29, 15);
            this.lblClienteNombre.TabIndex = 4;
            this.lblClienteNombre.Text = "N/A";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label3.Location = new System.Drawing.Point(30, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Cliente:";
            // 
            // lblPrestamoID
            // 
            this.lblPrestamoID.AutoSize = true;
            this.lblPrestamoID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrestamoID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPrestamoID.Location = new System.Drawing.Point(173, 53);
            this.lblPrestamoID.Name = "lblPrestamoID";
            this.lblPrestamoID.Size = new System.Drawing.Size(13, 15);
            this.lblPrestamoID.TabIndex = 2;
            this.lblPrestamoID.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label1.Location = new System.Drawing.Point(30, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "ID Préstamo:";
            // 
            // lblTituloInfoBasica
            // 
            this.lblTituloInfoBasica.AutoSize = true;
            this.lblTituloInfoBasica.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloInfoBasica.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.lblTituloInfoBasica.Location = new System.Drawing.Point(12, 12);
            this.lblTituloInfoBasica.Name = "lblTituloInfoBasica";
            this.lblTituloInfoBasica.Size = new System.Drawing.Size(163, 19);
            this.lblTituloInfoBasica.TabIndex = 0;
            this.lblTituloInfoBasica.Text = "INFORMACIÓN BÁSICA";
            // 
            // cardMontos
            // 
            this.cardMontos.BackColor = System.Drawing.Color.White;
            this.cardMontos.Controls.Add(this.lblCuotaMensual);
            this.cardMontos.Controls.Add(this.label17);
            this.cardMontos.Controls.Add(this.lblTasaInteres);
            this.cardMontos.Controls.Add(this.label15);
            this.cardMontos.Controls.Add(this.lblMontoAprobado);
            this.cardMontos.Controls.Add(this.label13);
            this.cardMontos.Controls.Add(this.lblMontoSolicitado);
            this.cardMontos.Controls.Add(this.label11);
            this.cardMontos.Controls.Add(this.lblTituloMontos);
            this.cardMontos.Location = new System.Drawing.Point(355, 0);
            this.cardMontos.Name = "cardMontos";
            this.cardMontos.Padding = new System.Windows.Forms.Padding(15);
            this.cardMontos.Size = new System.Drawing.Size(340, 180);
            this.cardMontos.TabIndex = 1;
            this.cardMontos.Paint += new System.Windows.Forms.PaintEventHandler(this.CardSuccess_Paint);
            // 
            // lblCuotaMensual
            // 
            this.lblCuotaMensual.AutoSize = true;
            this.lblCuotaMensual.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCuotaMensual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCuotaMensual.Location = new System.Drawing.Point(193, 127);
            this.lblCuotaMensual.Name = "lblCuotaMensual";
            this.lblCuotaMensual.Size = new System.Drawing.Size(34, 15);
            this.lblCuotaMensual.TabIndex = 8;
            this.lblCuotaMensual.Text = "$0.00";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label17.Location = new System.Drawing.Point(35, 127);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(88, 13);
            this.label17.TabIndex = 7;
            this.label17.Text = "Cuota Mensual:";
            // 
            // lblTasaInteres
            // 
            this.lblTasaInteres.AutoSize = true;
            this.lblTasaInteres.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTasaInteres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTasaInteres.Location = new System.Drawing.Point(193, 102);
            this.lblTasaInteres.Name = "lblTasaInteres";
            this.lblTasaInteres.Size = new System.Drawing.Size(23, 15);
            this.lblTasaInteres.TabIndex = 6;
            this.lblTasaInteres.Text = "0%";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label15.Location = new System.Drawing.Point(35, 102);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(85, 13);
            this.label15.TabIndex = 5;
            this.label15.Text = "Tasa de Interés:";
            // 
            // lblMontoAprobado
            // 
            this.lblMontoAprobado.AutoSize = true;
            this.lblMontoAprobado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMontoAprobado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblMontoAprobado.Location = new System.Drawing.Point(193, 77);
            this.lblMontoAprobado.Name = "lblMontoAprobado";
            this.lblMontoAprobado.Size = new System.Drawing.Size(34, 15);
            this.lblMontoAprobado.TabIndex = 4;
            this.lblMontoAprobado.Text = "$0.00";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label13.Location = new System.Drawing.Point(35, 77);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(100, 13);
            this.label13.TabIndex = 3;
            this.label13.Text = "Monto Aprobado:";
            // 
            // lblMontoSolicitado
            // 
            this.lblMontoSolicitado.AutoSize = true;
            this.lblMontoSolicitado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMontoSolicitado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblMontoSolicitado.Location = new System.Drawing.Point(193, 52);
            this.lblMontoSolicitado.Name = "lblMontoSolicitado";
            this.lblMontoSolicitado.Size = new System.Drawing.Size(34, 15);
            this.lblMontoSolicitado.TabIndex = 2;
            this.lblMontoSolicitado.Text = "$0.00";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label11.Location = new System.Drawing.Point(35, 52);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(99, 13);
            this.label11.TabIndex = 1;
            this.label11.Text = "Monto Solicitado:";
            // 
            // lblTituloMontos
            // 
            this.lblTituloMontos.AutoSize = true;
            this.lblTituloMontos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloMontos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblTituloMontos.Location = new System.Drawing.Point(12, 12);
            this.lblTituloMontos.Name = "lblTituloMontos";
            this.lblTituloMontos.Size = new System.Drawing.Size(130, 19);
            this.lblTituloMontos.TabIndex = 0;
            this.lblTituloMontos.Text = "MONTOS Y TASAS";
            // 
            // cardPlazos
            // 
            this.cardPlazos.BackColor = System.Drawing.Color.White;
            this.cardPlazos.Controls.Add(this.lblFechaAprobacion);
            this.cardPlazos.Controls.Add(this.label23);
            this.cardPlazos.Controls.Add(this.lblFechaSolicitud);
            this.cardPlazos.Controls.Add(this.label21);
            this.cardPlazos.Controls.Add(this.lblPlazoMeses);
            this.cardPlazos.Controls.Add(this.label19);
            this.cardPlazos.Controls.Add(this.lblTituloPlazos);
            this.cardPlazos.Location = new System.Drawing.Point(710, 0);
            this.cardPlazos.Name = "cardPlazos";
            this.cardPlazos.Padding = new System.Windows.Forms.Padding(15);
            this.cardPlazos.Size = new System.Drawing.Size(340, 180);
            this.cardPlazos.TabIndex = 2;
            this.cardPlazos.Paint += new System.Windows.Forms.PaintEventHandler(this.CardWarning_Paint);
            // 
            // lblFechaAprobacion
            // 
            this.lblFechaAprobacion.AutoSize = true;
            this.lblFechaAprobacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaAprobacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblFechaAprobacion.Location = new System.Drawing.Point(176, 113);
            this.lblFechaAprobacion.Name = "lblFechaAprobacion";
            this.lblFechaAprobacion.Size = new System.Drawing.Size(29, 15);
            this.lblFechaAprobacion.TabIndex = 6;
            this.lblFechaAprobacion.Text = "N/A";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label23.Location = new System.Drawing.Point(21, 113);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(103, 13);
            this.label23.TabIndex = 5;
            this.label23.Text = "Fecha Aprobación:";
            // 
            // lblFechaSolicitud
            // 
            this.lblFechaSolicitud.AutoSize = true;
            this.lblFechaSolicitud.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaSolicitud.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblFechaSolicitud.Location = new System.Drawing.Point(176, 83);
            this.lblFechaSolicitud.Name = "lblFechaSolicitud";
            this.lblFechaSolicitud.Size = new System.Drawing.Size(65, 15);
            this.lblFechaSolicitud.TabIndex = 4;
            this.lblFechaSolicitud.Text = "00/00/0000";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label21.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label21.Location = new System.Drawing.Point(21, 83);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(88, 13);
            this.label21.TabIndex = 3;
            this.label21.Text = "Fecha Solicitud:";
            // 
            // lblPlazoMeses
            // 
            this.lblPlazoMeses.AutoSize = true;
            this.lblPlazoMeses.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlazoMeses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPlazoMeses.Location = new System.Drawing.Point(176, 53);
            this.lblPlazoMeses.Name = "lblPlazoMeses";
            this.lblPlazoMeses.Size = new System.Drawing.Size(49, 15);
            this.lblPlazoMeses.TabIndex = 2;
            this.lblPlazoMeses.Text = "0 meses";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.label19.Location = new System.Drawing.Point(21, 53);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(37, 13);
            this.label19.TabIndex = 1;
            this.label19.Text = "Plazo:";
            // 
            // lblTituloPlazos
            // 
            this.lblTituloPlazos.AutoSize = true;
            this.lblTituloPlazos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloPlazos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.lblTituloPlazos.Location = new System.Drawing.Point(12, 12);
            this.lblTituloPlazos.Name = "lblTituloPlazos";
            this.lblTituloPlazos.Size = new System.Drawing.Size(132, 19);
            this.lblTituloPlazos.TabIndex = 0;
            this.lblTituloPlazos.Text = "PLAZOS Y FECHAS";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panelFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFooter.Controls.Add(this.btnCerrar);
            this.panelFooter.Controls.Add(this.btnExportar);
            this.panelFooter.Controls.Add(this.btnImprimir);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 645);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.panelFooter.Size = new System.Drawing.Size(1100, 55);
            this.panelFooter.TabIndex = 2;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.BackColor = System.Drawing.Color.White;
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnCerrar.FlatAppearance.BorderSize = 2;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCerrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCerrar.Location = new System.Drawing.Point(998, 10);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(85, 32);
            this.btnCerrar.TabIndex = 2;
            this.btnCerrar.Text = "✖️ Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(88)))), ((int)(((byte)(149)))));
            this.btnExportar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportar.FlatAppearance.BorderSize = 0;
            this.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportar.ForeColor = System.Drawing.Color.White;
            this.btnExportar.Location = new System.Drawing.Point(148, 10);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(140, 32);
            this.btnExportar.TabIndex = 1;
            this.btnExportar.Text = "📄 Exportar PDF";
            this.btnExportar.UseVisualStyleBackColor = false;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnImprimir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImprimir.FlatAppearance.BorderSize = 0;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.Location = new System.Drawing.Point(18, 10);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(120, 32);
            this.btnImprimir.TabIndex = 0;
            this.btnImprimir.Text = "🖨️ Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // FrmDetallesPrestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(1116, 718);
            this.Name = "FrmDetallesPrestamo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Detalles del Préstamo";
            this.Load += new System.EventHandler(this.FrmDetallesPrestamo_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelCuotas.ResumeLayout(false);
            this.panelCuotas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuotas)).EndInit();
            this.panelProgreso.ResumeLayout(false);
            this.panelProgreso.PerformLayout();
            this.panelObservaciones.ResumeLayout(false);
            this.panelObservaciones.PerformLayout();
            this.panelInfoCards.ResumeLayout(false);
            this.cardInfoBasica.ResumeLayout(false);
            this.cardInfoBasica.PerformLayout();
            this.cardMontos.ResumeLayout(false);
            this.cardMontos.PerformLayout();
            this.cardPlazos.ResumeLayout(false);
            this.cardPlazos.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelInfoCards;
        private System.Windows.Forms.Panel cardInfoBasica;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblTipoPrestamo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblClienteDNI;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblClienteNombre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPrestamoID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTituloInfoBasica;
        private System.Windows.Forms.Panel cardMontos;
        private System.Windows.Forms.Label lblCuotaMensual;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lblTasaInteres;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblMontoAprobado;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblMontoSolicitado;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblTituloMontos;
        private System.Windows.Forms.Panel cardPlazos;
        private System.Windows.Forms.Label lblFechaAprobacion;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label lblFechaSolicitud;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label lblPlazoMeses;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lblTituloPlazos;
        private System.Windows.Forms.Panel panelProgreso;
        private System.Windows.Forms.Label lblMontoPendiente;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label lblPorcentaje;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblCuotasPagadas;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label lblTituloProgreso;
        private System.Windows.Forms.Panel panelObservaciones;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Label lblTituloObservaciones;
        private System.Windows.Forms.Panel panelCuotas;
        private System.Windows.Forms.Label lblSinCuotas;
        private System.Windows.Forms.Label lblTituloCuotas;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnImprimir;

        // Métodos Paint para bordes de cards
        private void Card_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var panel = sender as System.Windows.Forms.Panel;
            using (var pen = new System.Drawing.Pen(Presentacion.Utilidades.BankTheme.Primary, 4))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, panel.Height);
            }
        }

        private void CardSuccess_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var panel = sender as System.Windows.Forms.Panel;
            using (var pen = new System.Drawing.Pen(Presentacion.Utilidades.BankTheme.Success, 4))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, panel.Height);
            }
        }

        private void CardWarning_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var panel = sender as System.Windows.Forms.Panel;
            using (var pen = new System.Drawing.Pen(Presentacion.Utilidades.BankTheme.Warning, 4))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, panel.Height);
            }
        }

        private System.Windows.Forms.DataGridView dgvCuotas;
    }
}