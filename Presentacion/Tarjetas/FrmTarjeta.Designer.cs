using System.Windows.Forms;
using System.Drawing;

namespace Presentacion.Tarjetas
{
    partial class FrmTarjeta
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
            this.panelCardBack = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblInfoBanco = new System.Windows.Forms.Label();
            this.lblUltimosDigitos = new System.Windows.Forms.Label();
            this.lblCVVBack = new System.Windows.Forms.Label();
            this.pnlFirmaPanel = new System.Windows.Forms.Panel();
            this.pnlBandaMagnetica = new System.Windows.Forms.Panel();
            this.panelCardPreview = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.pnlChipIcon = new System.Windows.Forms.Panel();
            this.pnlWifiIcon = new System.Windows.Forms.Panel();
            this.lblCardHolderPreview = new System.Windows.Forms.Label();
            this.lblExpiryPreview = new System.Windows.Forms.Label();
            this.lblCardNumberPreview = new System.Windows.Forms.Label();
            this.pnlLunaLogo = new System.Windows.Forms.Panel();
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelMain = new Guna.UI2.WinForms.Guna2Panel();
            this.panelForm = new Guna.UI2.WinForms.Guna2Panel();
            this.btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.txtIntentosBloqueos = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblIntentosBloqueos = new System.Windows.Forms.Label();
            this.dtpFechaEmision = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblFechaEmision = new System.Windows.Forms.Label();
            this.cmbEstado = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtLimiteDisponible = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblLimiteDisponible = new System.Windows.Forms.Label();
            this.txtLimiteCredito = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblLimiteCredito = new System.Windows.Forms.Label();
            this.txtPin = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPin = new System.Windows.Forms.Label();
            this.txtCVV = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCVV = new System.Windows.Forms.Label();
            this.dtpFechaExpiracion = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblFechaExpiracion = new System.Windows.Forms.Label();
            this.txtNumeroTarjeta = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNumeroTarjeta = new System.Windows.Forms.Label();
            this.cmbTipoTarjeta = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblTipoTarjeta = new System.Windows.Forms.Label();
            this.txtIdCuenta = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblIdCuenta = new System.Windows.Forms.Label();
            this.txtId = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.panelCardBack.SuspendLayout();
            this.panelCardPreview.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelCardBack
            // 
            this.panelCardBack.BackColor = System.Drawing.Color.Transparent;
            this.panelCardBack.BorderRadius = 14;
            this.panelCardBack.Controls.Add(this.panel1);
            this.panelCardBack.Controls.Add(this.lblInfoBanco);
            this.panelCardBack.Controls.Add(this.lblUltimosDigitos);
            this.panelCardBack.Controls.Add(this.lblCVVBack);
            this.panelCardBack.Controls.Add(this.pnlFirmaPanel);
            this.panelCardBack.Controls.Add(this.pnlBandaMagnetica);
            this.panelCardBack.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.panelCardBack.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.panelCardBack.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.panelCardBack.Location = new System.Drawing.Point(453, 30);
            this.panelCardBack.Name = "panelCardBack";
            this.panelCardBack.Size = new System.Drawing.Size(400, 250);
            this.panelCardBack.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Location = new System.Drawing.Point(283, 171);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(66, 59);
            this.panel1.TabIndex = 7;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblInfoBanco
            // 
            this.lblInfoBanco.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoBanco.Font = new System.Drawing.Font("Arial", 8F);
            this.lblInfoBanco.ForeColor = System.Drawing.Color.White;
            this.lblInfoBanco.Location = new System.Drawing.Point(20, 153);
            this.lblInfoBanco.Name = "lblInfoBanco";
            this.lblInfoBanco.Size = new System.Drawing.Size(360, 77);
            this.lblInfoBanco.TabIndex = 4;
            this.lblInfoBanco.Text = "Esta tarjeta es propiedad de\r\nSISTEMA BANCARIO\r\n\r\nTel: 1-800-BANCO-01\r\nwww.sistem" +
    "abancario.com";
            // 
            // lblUltimosDigitos
            // 
            this.lblUltimosDigitos.BackColor = System.Drawing.Color.Transparent;
            this.lblUltimosDigitos.Font = new System.Drawing.Font("Consolas", 10F);
            this.lblUltimosDigitos.ForeColor = System.Drawing.Color.White;
            this.lblUltimosDigitos.Location = new System.Drawing.Point(320, 210);
            this.lblUltimosDigitos.Name = "lblUltimosDigitos";
            this.lblUltimosDigitos.Size = new System.Drawing.Size(60, 20);
            this.lblUltimosDigitos.TabIndex = 3;
            this.lblUltimosDigitos.Text = "•••";
            this.lblUltimosDigitos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCVVBack
            // 
            this.lblCVVBack.BackColor = System.Drawing.Color.White;
            this.lblCVVBack.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblCVVBack.ForeColor = System.Drawing.Color.Black;
            this.lblCVVBack.Location = new System.Drawing.Point(320, 115);
            this.lblCVVBack.Name = "lblCVVBack";
            this.lblCVVBack.Size = new System.Drawing.Size(50, 20);
            this.lblCVVBack.TabIndex = 2;
            this.lblCVVBack.Text = "•••";
            this.lblCVVBack.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFirmaPanel
            // 
            this.pnlFirmaPanel.BackColor = System.Drawing.Color.White;
            this.pnlFirmaPanel.Location = new System.Drawing.Point(20, 100);
            this.pnlFirmaPanel.Name = "pnlFirmaPanel";
            this.pnlFirmaPanel.Size = new System.Drawing.Size(360, 50);
            this.pnlFirmaPanel.TabIndex = 1;
            // 
            // pnlBandaMagnetica
            // 
            this.pnlBandaMagnetica.BackColor = System.Drawing.Color.Black;
            this.pnlBandaMagnetica.Location = new System.Drawing.Point(0, 30);
            this.pnlBandaMagnetica.Name = "pnlBandaMagnetica";
            this.pnlBandaMagnetica.Size = new System.Drawing.Size(400, 50);
            this.pnlBandaMagnetica.TabIndex = 0;
            // 
            // panelCardPreview
            // 
            this.panelCardPreview.BackColor = System.Drawing.Color.Transparent;
            this.panelCardPreview.BorderRadius = 14;
            this.panelCardPreview.Controls.Add(this.pnlChipIcon);
            this.panelCardPreview.Controls.Add(this.pnlWifiIcon);
            this.panelCardPreview.Controls.Add(this.lblCardHolderPreview);
            this.panelCardPreview.Controls.Add(this.lblExpiryPreview);
            this.panelCardPreview.Controls.Add(this.lblCardNumberPreview);
            this.panelCardPreview.Controls.Add(this.pnlLunaLogo);
            this.panelCardPreview.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.panelCardPreview.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.panelCardPreview.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.panelCardPreview.Location = new System.Drawing.Point(28, 30);
            this.panelCardPreview.Name = "panelCardPreview";
            this.panelCardPreview.Size = new System.Drawing.Size(400, 250);
            this.panelCardPreview.TabIndex = 0;
            // 
            // pnlChipIcon
            // 
            this.pnlChipIcon.BackColor = System.Drawing.Color.White;
            this.pnlChipIcon.Location = new System.Drawing.Point(24, 30);
            this.pnlChipIcon.Name = "pnlChipIcon";
            this.pnlChipIcon.Size = new System.Drawing.Size(61, 50);
            this.pnlChipIcon.TabIndex = 5;
            this.pnlChipIcon.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChipIcon_Paint);
            // 
            // pnlWifiIcon
            // 
            this.pnlWifiIcon.BackColor = System.Drawing.Color.Transparent;
            this.pnlWifiIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlWifiIcon.Location = new System.Drawing.Point(319, 30);
            this.pnlWifiIcon.Name = "pnlWifiIcon";
            this.pnlWifiIcon.Size = new System.Drawing.Size(61, 40);
            this.pnlWifiIcon.TabIndex = 4;
            this.pnlWifiIcon.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlWifiIcon_Paint);
            // 
            // lblCardHolderPreview
            // 
            this.lblCardHolderPreview.BackColor = System.Drawing.Color.Transparent;
            this.lblCardHolderPreview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCardHolderPreview.ForeColor = System.Drawing.Color.White;
            this.lblCardHolderPreview.Location = new System.Drawing.Point(20, 215);
            this.lblCardHolderPreview.Name = "lblCardHolderPreview";
            this.lblCardHolderPreview.Size = new System.Drawing.Size(360, 25);
            this.lblCardHolderPreview.TabIndex = 2;
            this.lblCardHolderPreview.Text = "CARD HOLDER";
            this.lblCardHolderPreview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblExpiryPreview
            // 
            this.lblExpiryPreview.BackColor = System.Drawing.Color.Transparent;
            this.lblExpiryPreview.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblExpiryPreview.ForeColor = System.Drawing.Color.White;
            this.lblExpiryPreview.Location = new System.Drawing.Point(20, 190);
            this.lblExpiryPreview.Name = "lblExpiryPreview";
            this.lblExpiryPreview.Size = new System.Drawing.Size(100, 25);
            this.lblExpiryPreview.TabIndex = 1;
            this.lblExpiryPreview.Text = "MM/YY";
            this.lblExpiryPreview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCardNumberPreview
            // 
            this.lblCardNumberPreview.BackColor = System.Drawing.Color.Transparent;
            this.lblCardNumberPreview.Font = new System.Drawing.Font("Consolas", 18F, System.Drawing.FontStyle.Bold);
            this.lblCardNumberPreview.ForeColor = System.Drawing.Color.White;
            this.lblCardNumberPreview.Location = new System.Drawing.Point(21, 120);
            this.lblCardNumberPreview.Name = "lblCardNumberPreview";
            this.lblCardNumberPreview.Size = new System.Drawing.Size(360, 30);
            this.lblCardNumberPreview.TabIndex = 0;
            this.lblCardNumberPreview.Text = "•••• •••• •••• ••••";
            this.lblCardNumberPreview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlLunaLogo
            // 
            this.pnlLunaLogo.BackColor = System.Drawing.Color.Transparent;
            this.pnlLunaLogo.Location = new System.Drawing.Point(311, 156);
            this.pnlLunaLogo.Name = "pnlLunaLogo";
            this.pnlLunaLogo.Size = new System.Drawing.Size(69, 59);
            this.pnlLunaLogo.TabIndex = 6;
            this.pnlLunaLogo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLunaLogo_Paint);
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.ContainerControl = this;
            this.guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl1.TargetControl = this.lblTitulo;
            this.guna2DragControl1.UseTransparentDrag = true;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(247, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Información de Tarjeta";
            // 
            // panelMain
            // 
            this.panelMain.AutoScroll = true;
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.panelMain.Controls.Add(this.panelCardBack);
            this.panelMain.Controls.Add(this.panelCardPreview);
            this.panelMain.Controls.Add(this.panelForm);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(885, 700);
            this.panelMain.TabIndex = 0;
            this.panelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMain_Paint_1);
            // 
            // panelForm
            // 
            this.panelForm.BackColor = System.Drawing.Color.White;
            this.panelForm.BorderRadius = 10;
            this.panelForm.Controls.Add(this.btnCancelar);
            this.panelForm.Controls.Add(this.btnGuardar);
            this.panelForm.Controls.Add(this.txtIntentosBloqueos);
            this.panelForm.Controls.Add(this.lblIntentosBloqueos);
            this.panelForm.Controls.Add(this.dtpFechaEmision);
            this.panelForm.Controls.Add(this.lblFechaEmision);
            this.panelForm.Controls.Add(this.cmbEstado);
            this.panelForm.Controls.Add(this.lblEstado);
            this.panelForm.Controls.Add(this.txtLimiteDisponible);
            this.panelForm.Controls.Add(this.lblLimiteDisponible);
            this.panelForm.Controls.Add(this.txtLimiteCredito);
            this.panelForm.Controls.Add(this.lblLimiteCredito);
            this.panelForm.Controls.Add(this.txtPin);
            this.panelForm.Controls.Add(this.lblPin);
            this.panelForm.Controls.Add(this.txtCVV);
            this.panelForm.Controls.Add(this.lblCVV);
            this.panelForm.Controls.Add(this.dtpFechaExpiracion);
            this.panelForm.Controls.Add(this.lblFechaExpiracion);
            this.panelForm.Controls.Add(this.txtNumeroTarjeta);
            this.panelForm.Controls.Add(this.lblNumeroTarjeta);
            this.panelForm.Controls.Add(this.cmbTipoTarjeta);
            this.panelForm.Controls.Add(this.lblTipoTarjeta);
            this.panelForm.Controls.Add(this.txtIdCuenta);
            this.panelForm.Controls.Add(this.lblIdCuenta);
            this.panelForm.Controls.Add(this.txtId);
            this.panelForm.Controls.Add(this.lblId);
            this.panelForm.Controls.Add(this.lblTitulo);
            this.panelForm.Location = new System.Drawing.Point(29, 298);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new System.Drawing.Size(824, 380);
            this.panelForm.TabIndex = 2;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BorderRadius = 8;
            this.btnCancelar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancelar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancelar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(623, 300);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(150, 45);
            this.btnCancelar.TabIndex = 26;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BorderRadius = 8;
            this.btnGuardar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuardar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuardar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuardar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuardar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(453, 300);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(150, 45);
            this.btnGuardar.TabIndex = 25;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // txtIntentosBloqueos
            // 
            this.txtIntentosBloqueos.BorderRadius = 6;
            this.txtIntentosBloqueos.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtIntentosBloqueos.DefaultText = "0";
            this.txtIntentosBloqueos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtIntentosBloqueos.Location = new System.Drawing.Point(215, 309);
            this.txtIntentosBloqueos.MaxLength = 2;
            this.txtIntentosBloqueos.Name = "txtIntentosBloqueos";
            this.txtIntentosBloqueos.PlaceholderText = "0";
            this.txtIntentosBloqueos.SelectedText = "";
            this.txtIntentosBloqueos.Size = new System.Drawing.Size(180, 36);
            this.txtIntentosBloqueos.TabIndex = 24;
            this.txtIntentosBloqueos.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumerico_KeyPress);
            // 
            // lblIntentosBloqueos
            // 
            this.lblIntentosBloqueos.AutoSize = true;
            this.lblIntentosBloqueos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIntentosBloqueos.Location = new System.Drawing.Point(215, 291);
            this.lblIntentosBloqueos.Name = "lblIntentosBloqueos";
            this.lblIntentosBloqueos.Size = new System.Drawing.Size(102, 15);
            this.lblIntentosBloqueos.TabIndex = 23;
            this.lblIntentosBloqueos.Text = "Intentos Bloqueos";
            // 
            // dtpFechaEmision
            // 
            this.dtpFechaEmision.BorderRadius = 6;
            this.dtpFechaEmision.Checked = true;
            this.dtpFechaEmision.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.dtpFechaEmision.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaEmision.ForeColor = System.Drawing.Color.White;
            this.dtpFechaEmision.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaEmision.Location = new System.Drawing.Point(25, 309);
            this.dtpFechaEmision.MaxDate = new System.DateTime(2050, 12, 31, 0, 0, 0, 0);
            this.dtpFechaEmision.MinDate = new System.DateTime(2020, 1, 1, 0, 0, 0, 0);
            this.dtpFechaEmision.Name = "dtpFechaEmision";
            this.dtpFechaEmision.Size = new System.Drawing.Size(180, 36);
            this.dtpFechaEmision.TabIndex = 22;
            this.dtpFechaEmision.Value = new System.DateTime(2025, 11, 27, 15, 20, 36, 299);
            // 
            // lblFechaEmision
            // 
            this.lblFechaEmision.AutoSize = true;
            this.lblFechaEmision.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaEmision.Location = new System.Drawing.Point(25, 291);
            this.lblFechaEmision.Name = "lblFechaEmision";
            this.lblFechaEmision.Size = new System.Drawing.Size(83, 15);
            this.lblFechaEmision.TabIndex = 21;
            this.lblFechaEmision.Text = "Fecha Emisión";
            // 
            // cmbEstado
            // 
            this.cmbEstado.BackColor = System.Drawing.Color.Transparent;
            this.cmbEstado.BorderRadius = 6;
            this.cmbEstado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEstado.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbEstado.ItemHeight = 30;
            this.cmbEstado.Location = new System.Drawing.Point(550, 218);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(180, 36);
            this.cmbEstado.TabIndex = 20;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstado.Location = new System.Drawing.Point(547, 200);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(42, 15);
            this.lblEstado.TabIndex = 19;
            this.lblEstado.Text = "Estado";
            // 
            // txtLimiteDisponible
            // 
            this.txtLimiteDisponible.BorderRadius = 6;
            this.txtLimiteDisponible.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLimiteDisponible.DefaultText = "";
            this.txtLimiteDisponible.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLimiteDisponible.Location = new System.Drawing.Point(289, 218);
            this.txtLimiteDisponible.MaxLength = 10;
            this.txtLimiteDisponible.Name = "txtLimiteDisponible";
            this.txtLimiteDisponible.PlaceholderText = "5000.00";
            this.txtLimiteDisponible.SelectedText = "";
            this.txtLimiteDisponible.Size = new System.Drawing.Size(180, 36);
            this.txtLimiteDisponible.TabIndex = 18;
            this.txtLimiteDisponible.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDecimal_KeyPress);
            // 
            // lblLimiteDisponible
            // 
            this.lblLimiteDisponible.AutoSize = true;
            this.lblLimiteDisponible.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLimiteDisponible.Location = new System.Drawing.Point(289, 200);
            this.lblLimiteDisponible.Name = "lblLimiteDisponible";
            this.lblLimiteDisponible.Size = new System.Drawing.Size(99, 15);
            this.lblLimiteDisponible.TabIndex = 17;
            this.lblLimiteDisponible.Text = "Límite Disponible";
            // 
            // txtLimiteCredito
            // 
            this.txtLimiteCredito.BorderRadius = 6;
            this.txtLimiteCredito.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLimiteCredito.DefaultText = "";
            this.txtLimiteCredito.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLimiteCredito.Location = new System.Drawing.Point(25, 218);
            this.txtLimiteCredito.MaxLength = 10;
            this.txtLimiteCredito.Name = "txtLimiteCredito";
            this.txtLimiteCredito.PlaceholderText = "5000.00";
            this.txtLimiteCredito.SelectedText = "";
            this.txtLimiteCredito.Size = new System.Drawing.Size(180, 36);
            this.txtLimiteCredito.TabIndex = 16;
            this.txtLimiteCredito.TextChanged += new System.EventHandler(this.txtLimiteCredito_TextChanged);
            this.txtLimiteCredito.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDecimal_KeyPress);
            // 
            // lblLimiteCredito
            // 
            this.lblLimiteCredito.AutoSize = true;
            this.lblLimiteCredito.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLimiteCredito.Location = new System.Drawing.Point(25, 200);
            this.lblLimiteCredito.Name = "lblLimiteCredito";
            this.lblLimiteCredito.Size = new System.Drawing.Size(98, 15);
            this.lblLimiteCredito.TabIndex = 15;
            this.lblLimiteCredito.Text = "Límite de Crédito";
            // 
            // txtPin
            // 
            this.txtPin.BorderRadius = 6;
            this.txtPin.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPin.DefaultText = "";
            this.txtPin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPin.Location = new System.Drawing.Point(697, 148);
            this.txtPin.MaxLength = 4;
            this.txtPin.Name = "txtPin";
            this.txtPin.PasswordChar = '•';
            this.txtPin.PlaceholderText = "1234";
            this.txtPin.SelectedText = "";
            this.txtPin.Size = new System.Drawing.Size(100, 36);
            this.txtPin.TabIndex = 14;
            this.txtPin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumerico_KeyPress);
            // 
            // lblPin
            // 
            this.lblPin.AutoSize = true;
            this.lblPin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPin.Location = new System.Drawing.Point(697, 130);
            this.lblPin.Name = "lblPin";
            this.lblPin.Size = new System.Drawing.Size(26, 15);
            this.lblPin.TabIndex = 13;
            this.lblPin.Text = "PIN";
            // 
            // txtCVV
            // 
            this.txtCVV.BorderRadius = 6;
            this.txtCVV.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCVV.DefaultText = "";
            this.txtCVV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCVV.Location = new System.Drawing.Point(587, 148);
            this.txtCVV.MaxLength = 3;
            this.txtCVV.Name = "txtCVV";
            this.txtCVV.PasswordChar = '•';
            this.txtCVV.PlaceholderText = "123";
            this.txtCVV.SelectedText = "";
            this.txtCVV.Size = new System.Drawing.Size(100, 36);
            this.txtCVV.TabIndex = 12;
            this.txtCVV.TextChanged += new System.EventHandler(this.txtCVV_TextChanged);
            this.txtCVV.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumerico_KeyPress);
            // 
            // lblCVV
            // 
            this.lblCVV.AutoSize = true;
            this.lblCVV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCVV.Location = new System.Drawing.Point(587, 130);
            this.lblCVV.Name = "lblCVV";
            this.lblCVV.Size = new System.Drawing.Size(29, 15);
            this.lblCVV.TabIndex = 11;
            this.lblCVV.Text = "CVV";
            // 
            // dtpFechaExpiracion
            // 
            this.dtpFechaExpiracion.BorderRadius = 6;
            this.dtpFechaExpiracion.Checked = true;
            this.dtpFechaExpiracion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.dtpFechaExpiracion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaExpiracion.ForeColor = System.Drawing.Color.White;
            this.dtpFechaExpiracion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaExpiracion.Location = new System.Drawing.Point(387, 148);
            this.dtpFechaExpiracion.MaxDate = new System.DateTime(2050, 12, 31, 0, 0, 0, 0);
            this.dtpFechaExpiracion.MinDate = new System.DateTime(2024, 1, 1, 0, 0, 0, 0);
            this.dtpFechaExpiracion.Name = "dtpFechaExpiracion";
            this.dtpFechaExpiracion.Size = new System.Drawing.Size(180, 36);
            this.dtpFechaExpiracion.TabIndex = 10;
            this.dtpFechaExpiracion.Value = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.dtpFechaExpiracion.ValueChanged += new System.EventHandler(this.dtpFechaExpiracion_ValueChanged);
            // 
            // lblFechaExpiracion
            // 
            this.lblFechaExpiracion.AutoSize = true;
            this.lblFechaExpiracion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaExpiracion.Location = new System.Drawing.Point(387, 130);
            this.lblFechaExpiracion.Name = "lblFechaExpiracion";
            this.lblFechaExpiracion.Size = new System.Drawing.Size(95, 15);
            this.lblFechaExpiracion.TabIndex = 9;
            this.lblFechaExpiracion.Text = "Fecha Expiración";
            // 
            // txtNumeroTarjeta
            // 
            this.txtNumeroTarjeta.BorderRadius = 6;
            this.txtNumeroTarjeta.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNumeroTarjeta.DefaultText = "";
            this.txtNumeroTarjeta.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtNumeroTarjeta.Location = new System.Drawing.Point(25, 148);
            this.txtNumeroTarjeta.MaxLength = 16;
            this.txtNumeroTarjeta.Name = "txtNumeroTarjeta";
            this.txtNumeroTarjeta.PlaceholderText = "1234567890123456";
            this.txtNumeroTarjeta.SelectedText = "";
            this.txtNumeroTarjeta.Size = new System.Drawing.Size(335, 36);
            this.txtNumeroTarjeta.TabIndex = 8;
            this.txtNumeroTarjeta.TextChanged += new System.EventHandler(this.txtNumeroTarjeta_TextChanged);
            this.txtNumeroTarjeta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumerico_KeyPress);
            // 
            // lblNumeroTarjeta
            // 
            this.lblNumeroTarjeta.AutoSize = true;
            this.lblNumeroTarjeta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNumeroTarjeta.Location = new System.Drawing.Point(25, 130);
            this.lblNumeroTarjeta.Name = "lblNumeroTarjeta";
            this.lblNumeroTarjeta.Size = new System.Drawing.Size(105, 15);
            this.lblNumeroTarjeta.TabIndex = 7;
            this.lblNumeroTarjeta.Text = "Número de Tarjeta";
            // 
            // cmbTipoTarjeta
            // 
            this.cmbTipoTarjeta.BackColor = System.Drawing.Color.Transparent;
            this.cmbTipoTarjeta.BorderRadius = 6;
            this.cmbTipoTarjeta.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbTipoTarjeta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoTarjeta.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbTipoTarjeta.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbTipoTarjeta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbTipoTarjeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbTipoTarjeta.ItemHeight = 30;
            this.cmbTipoTarjeta.Location = new System.Drawing.Point(387, 78);
            this.cmbTipoTarjeta.Name = "cmbTipoTarjeta";
            this.cmbTipoTarjeta.Size = new System.Drawing.Size(180, 36);
            this.cmbTipoTarjeta.TabIndex = 6;
            // 
            // lblTipoTarjeta
            // 
            this.lblTipoTarjeta.AutoSize = true;
            this.lblTipoTarjeta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipoTarjeta.Location = new System.Drawing.Point(387, 60);
            this.lblTipoTarjeta.Name = "lblTipoTarjeta";
            this.lblTipoTarjeta.Size = new System.Drawing.Size(85, 15);
            this.lblTipoTarjeta.TabIndex = 5;
            this.lblTipoTarjeta.Text = "Tipo de Tarjeta";
            // 
            // txtIdCuenta
            // 
            this.txtIdCuenta.BorderRadius = 6;
            this.txtIdCuenta.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtIdCuenta.DefaultText = "";
            this.txtIdCuenta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtIdCuenta.Location = new System.Drawing.Point(201, 78);
            this.txtIdCuenta.MaxLength = 10;
            this.txtIdCuenta.Name = "txtIdCuenta";
            this.txtIdCuenta.PlaceholderText = "ID de la cuenta";
            this.txtIdCuenta.SelectedText = "";
            this.txtIdCuenta.Size = new System.Drawing.Size(116, 36);
            this.txtIdCuenta.TabIndex = 4;
            this.txtIdCuenta.TextChanged += new System.EventHandler(this.txtIdCuenta_TextChanged);
            this.txtIdCuenta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumerico_KeyPress);
            // 
            // lblIdCuenta
            // 
            this.lblIdCuenta.AutoSize = true;
            this.lblIdCuenta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdCuenta.Location = new System.Drawing.Point(201, 60);
            this.lblIdCuenta.Name = "lblIdCuenta";
            this.lblIdCuenta.Size = new System.Drawing.Size(59, 15);
            this.lblIdCuenta.TabIndex = 3;
            this.lblIdCuenta.Text = "ID Cuenta";
            // 
            // txtId
            // 
            this.txtId.BorderRadius = 6;
            this.txtId.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtId.DefaultText = "";
            this.txtId.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtId.Location = new System.Drawing.Point(25, 78);
            this.txtId.MaxLength = 10;
            this.txtId.Name = "txtId";
            this.txtId.PlaceholderText = "ID (Auto)";
            this.txtId.ReadOnly = true;
            this.txtId.SelectedText = "";
            this.txtId.Size = new System.Drawing.Size(80, 36);
            this.txtId.TabIndex = 2;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblId.Location = new System.Drawing.Point(25, 60);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(18, 15);
            this.lblId.TabIndex = 1;
            this.lblId.Text = "ID";
            // 
            // FrmTarjeta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(885, 700);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmTarjeta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Formulario de Tarjeta";
            this.Load += new System.EventHandler(this.FrmTarjeta_Load);
            this.panelCardBack.ResumeLayout(false);
            this.panelCardPreview.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.panelForm.ResumeLayout(false);
            this.panelForm.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        // ==============================================
        // DECLARACIÓN DE VARIABLES DE COMPONENTES
        // ==============================================

        #region Variables de Componentes
        private Guna.UI2.WinForms.Guna2GradientPanel panelCardPreview;
        private Guna.UI2.WinForms.Guna2GradientPanel panelCardBack;

        // Componentes Vista Previa Tarjeta (Frente)
        private System.Windows.Forms.Label lblCardNumberPreview;
        private System.Windows.Forms.Label lblExpiryPreview;
        private System.Windows.Forms.Label lblCardHolderPreview;
        private System.Windows.Forms.Panel pnlChipIcon;
        private System.Windows.Forms.Panel pnlWifiIcon;
        private System.Windows.Forms.Panel pnlLunaLogo;

        // Componentes Vista Previa Tarjeta (Reverso)
        private Panel pnlBandaMagnetica;
        private Panel pnlFirmaPanel;
        private Label lblCVVBack;
        private Label lblUltimosDigitos;
        private Label lblInfoBanco;

        // Componente para desplazar el formulario
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;

        #endregion

        private Panel panel1;
        private Guna.UI2.WinForms.Guna2Panel panelMain;
        private Guna.UI2.WinForms.Guna2Panel panelForm;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2TextBox txtIntentosBloqueos;
        private Label lblIntentosBloqueos;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFechaEmision;
        private Label lblFechaEmision;
        private Guna.UI2.WinForms.Guna2ComboBox cmbEstado;
        private Label lblEstado;
        private Guna.UI2.WinForms.Guna2TextBox txtLimiteDisponible;
        private Label lblLimiteDisponible;
        private Guna.UI2.WinForms.Guna2TextBox txtLimiteCredito;
        private Label lblLimiteCredito;
        private Guna.UI2.WinForms.Guna2TextBox txtPin;
        private Label lblPin;
        private Guna.UI2.WinForms.Guna2TextBox txtCVV;
        private Label lblCVV;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFechaExpiracion;
        private Label lblFechaExpiracion;
        private Guna.UI2.WinForms.Guna2TextBox txtNumeroTarjeta;
        private Label lblNumeroTarjeta;
        private Guna.UI2.WinForms.Guna2ComboBox cmbTipoTarjeta;
        private Label lblTipoTarjeta;
        private Guna.UI2.WinForms.Guna2TextBox txtIdCuenta;
        private Label lblIdCuenta;
        private Guna.UI2.WinForms.Guna2TextBox txtId;
        private Label lblId;
        private Label lblTitulo;
    }
}