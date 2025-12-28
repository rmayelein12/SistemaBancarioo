using Entidades.Tarjetas;
using Logica.Facturacion;
using Logica.Tarjetas;
using Logica.Usuarios;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Presentacion.Tarjetas
{
    public partial class FrmTarjeta : Form
    {

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        private TarjetaLN logicaTarjeta;
        private Tarjeta tarjetaActual;
        private bool modoEdicion = false;

        public FrmTarjeta()
        {
            InitializeComponent();
            logicaTarjeta = new TarjetaLN();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            HacerFormularioArrastrable();
        
        }
        private void HacerFormularioArrastrable()
        {
            this.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                }
            };
            foreach (Control control in this.Controls)
            {
                control.MouseDown += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        ReleaseCapture();
                        SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                    }
                };
            }
        }
        public FrmTarjeta(Tarjeta tarjeta) : this()
        {
            tarjetaActual = tarjeta;
            modoEdicion = true;
        }

        private void FrmTarjeta_Load(object sender, EventArgs e)
        {
            CargarCombos();
            if (modoEdicion && tarjetaActual != null) CargarDatosTarjeta();
        }
        private void CargarCombos()
        {
            TipoTarjetaLN tipoTarjetaLN = new TipoTarjetaLN();
            var tiposTarjeta = tipoTarjetaLN.ShowTipoTarjetaFiltro("");
            cmbTipoTarjeta.Items.Clear();
            foreach (var tipo in tiposTarjeta)
            {
                cmbTipoTarjeta.Items.Add(new ComboBoxItem(tipo.Nombre, tipo.Id));
            }

            if (cmbTipoTarjeta.Items.Count > 0)
                cmbTipoTarjeta.SelectedIndex = 0;

            cmbEstado.Items.AddRange(new object[] { "Activo", "Bloqueado", "Inactivo" });
            cmbEstado.SelectedIndex = 0;
        }
        private void CargarDatosTarjeta()
        {
            txtId.Text = tarjetaActual.Id.ToString();
            txtIdCuenta.Text = tarjetaActual.IdCuenta.ToString();
            txtNumeroTarjeta.Text = tarjetaActual.NumeroTarjeta;
            txtCVV.Text = tarjetaActual.Cvv;
            txtPin.Text = tarjetaActual.Pin;
            dtpFechaExpiracion.Value = tarjetaActual.FechaExpiracion;
            dtpFechaEmision.Value = tarjetaActual.FechaEmision;
            txtLimiteCredito.Text = tarjetaActual.LimiteCredito.ToString("F2");
            txtLimiteDisponible.Text = tarjetaActual.LimiteDisponible.ToString("F2");
            txtIntentosBloqueos.Text = tarjetaActual.IntentosBloqueos.ToString();

            for (int i = 0; i < cmbTipoTarjeta.Items.Count; i++)
            {
                if (((ComboBoxItem)cmbTipoTarjeta.Items[i]).Value == tarjetaActual.TipoTarjeta)
                {
                    cmbTipoTarjeta.SelectedIndex = i;
                    break;
                }
            }
            cmbEstado.SelectedItem = tarjetaActual.Estado;
            ActualizarVistaPrevia();
        }

        private void ActualizarVistaPrevia()
        {
            string numero = txtNumeroTarjeta.Text.PadRight(16, '•');
            lblCardNumberPreview.Text = $"{numero.Substring(0, 4)}  {numero.Substring(4, 4)}  {numero.Substring(8, 4)}  {numero.Substring(12, 4)}";
            lblExpiryPreview.Text = dtpFechaExpiracion.Value.ToString("MM/yy");
            lblCardHolderPreview.Text = string.IsNullOrEmpty(txtIdCuenta.Text) ? "CARD HOLDER" : $"CUENTA: {txtIdCuenta.Text}";

            lblCVVBack.Text = string.IsNullOrEmpty(txtCVV.Text) ? "•••" : txtCVV.Text;

            if (!string.IsNullOrEmpty(txtNumeroTarjeta.Text) && txtNumeroTarjeta.Text.Length >= 4)
            {
                string ultimos = txtNumeroTarjeta.Text.Substring(txtNumeroTarjeta.Text.Length - 4);
                lblUltimosDigitos.Text = "*" + ultimos;
            }
            else
            {
                lblUltimosDigitos.Text = "*••••";
            }
        }

        private void txtNumeroTarjeta_TextChanged(object sender, EventArgs e)
        {
            ActualizarVistaPrevia();
        }

        private void dtpFechaExpiracion_ValueChanged(object sender, EventArgs e)
        {
            ActualizarVistaPrevia();
        }

        private void txtIdCuenta_TextChanged(object sender, EventArgs e)
        {
            ActualizarVistaPrevia();
        }

        private void txtCVV_TextChanged(object sender, EventArgs e)
        {
            ActualizarVistaPrevia();
        }

        private void txtNumerico_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            var txt = sender as Guna.UI2.WinForms.Guna2TextBox;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;
            if (e.KeyChar == '.' && txt.Text.Contains("."))
                e.Handled = true;
        }

        private void txtLimiteCredito_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLimiteDisponible.Text) || !modoEdicion)
                txtLimiteDisponible.Text = txtLimiteCredito.Text;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                Tarjeta tarjeta = new Tarjeta
                {
                    Id = modoEdicion && tarjetaActual != null ? tarjetaActual.Id : 0,
                    IdCuenta = int.Parse(txtIdCuenta.Text),
                    TipoTarjeta = ((ComboBoxItem)cmbTipoTarjeta.SelectedItem).Value,
                    NumeroTarjeta = txtNumeroTarjeta.Text,
                    Cvv = txtCVV.Text,
                    Pin = txtPin.Text,
                    FechaExpiracion = dtpFechaExpiracion.Value,
                    FechaEmision = dtpFechaEmision.Value,
                    LimiteCredito = decimal.Parse(txtLimiteCredito.Text),
                    LimiteDisponible = decimal.Parse(txtLimiteDisponible.Text),
                    Estado = cmbEstado.SelectedItem.ToString(),
                    IntentosBloqueos = int.Parse(txtIntentosBloqueos.Text)
                };

                bool resultado = modoEdicion ? logicaTarjeta.UpdateTarjeta(tarjeta) : logicaTarjeta.CreateTarjeta(tarjeta);

                if (resultado)
                {
                    MessageBox.Show(modoEdicion ? "Tarjeta actualizada exitosamente" : "Tarjeta creada exitosamente",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la tarjeta: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtIdCuenta.Text))
                return MostrarError("Debe ingresar el ID de cuenta", txtIdCuenta);

            if (cmbTipoTarjeta.SelectedIndex == -1)
                return MostrarError("Debe seleccionar el tipo de tarjeta", cmbTipoTarjeta);

            if (string.IsNullOrWhiteSpace(txtNumeroTarjeta.Text) || txtNumeroTarjeta.Text.Length != 16)
                return MostrarError("El número de tarjeta debe tener 16 dígitos", txtNumeroTarjeta);

            if (string.IsNullOrWhiteSpace(txtCVV.Text) || txtCVV.Text.Length != 3)
                return MostrarError("El CVV debe tener 3 dígitos", txtCVV);

            if (string.IsNullOrWhiteSpace(txtPin.Text) || txtPin.Text.Length != 4)
                return MostrarError("El PIN debe tener 4 dígitos", txtPin);

            if (string.IsNullOrWhiteSpace(txtLimiteCredito.Text) || !decimal.TryParse(txtLimiteCredito.Text, out decimal limite) || limite < 0)
                return MostrarError("El límite de crédito debe ser un número mayor o igual a cero", txtLimiteCredito);

            if (string.IsNullOrWhiteSpace(txtLimiteDisponible.Text) || !decimal.TryParse(txtLimiteDisponible.Text, out decimal limiteDisp) || limiteDisp < 0)
                return MostrarError("El límite disponible debe ser un número mayor o igual a cero", txtLimiteDisponible);

            if (cmbEstado.SelectedIndex == -1)
                return MostrarError("Debe seleccionar el estado", cmbEstado);

            return true;
        }

        private bool MostrarError(string mensaje, Control control)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {
            var pnl = sender as Panel;
            if (pnl == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = pnl.ClientRectangle;

            using (LinearGradientBrush brush = new LinearGradientBrush(r,
                Color.FromArgb(33, 150, 243), Color.FromArgb(13, 71, 161), 135f))
            {
                using (GraphicsPath gp = GetRoundedRect(r, 15))
                {
                    e.Graphics.FillPath(brush, gp);
                }
            }
        }

        private void pnlChipIcon_Paint(object sender, PaintEventArgs e)
        {
            var pnl = sender as Panel;
            if (pnl == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = pnl.ClientRectangle;

            using (LinearGradientBrush brush = new LinearGradientBrush(r,
                Color.FromArgb(218, 165, 32), Color.FromArgb(184, 134, 11), 90f))
            {
                using (GraphicsPath gp = GetRoundedRect(r, 6))
                {
                    e.Graphics.FillPath(brush, gp);
                }
            }

            using (Pen pen = new Pen(Color.FromArgb(139, 90, 0), 2))
            {
                e.Graphics.DrawRectangle(pen, 8, 6, r.Width - 16, r.Height - 12);
                e.Graphics.DrawLine(pen, 10, r.Height / 2, r.Width - 10, r.Height / 2);
                e.Graphics.DrawLine(pen, r.Width / 2, 8, r.Width / 2, r.Height - 8);
                pen.Width = 1;
                e.Graphics.DrawLine(pen, 10, r.Height / 4, r.Width - 10, r.Height / 4);
                e.Graphics.DrawLine(pen, 10, r.Height * 3 / 4, r.Width - 10, r.Height * 3 / 4);
            }
        }

        private void pnlWifiIcon_Paint(object sender, PaintEventArgs e)
        {
            var pnl = sender as Panel;
            if (pnl == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int centerX = pnl.Width / 2;
            int centerY = pnl.Height / 2;

            using (Pen pen = new Pen(Color.White, 2.5f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                e.Graphics.DrawArc(pen, centerX - 18, centerY - 18, 36, 36, -45, 90);
                pen.Width = 2.2f;
                e.Graphics.DrawArc(pen, centerX - 12, centerY - 12, 24, 24, -45, 90);
                pen.Width = 2f;
                e.Graphics.DrawArc(pen, centerX - 6, centerY - 6, 12, 12, -45, 90);

                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillEllipse(brush, centerX - 2, centerY - 2, 4, 4);
                }
            }
        }

        private void pnlLunaLogo_Paint(object sender, PaintEventArgs e)
        {
            var pnl = sender as Panel;
            if (pnl == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int cx = pnl.Width / 2;
            int cy = pnl.Height / 2;
            int radius = Math.Min(pnl.Width, pnl.Height) / 2 - 3;

            using (SolidBrush brush1 = new SolidBrush(Color.FromArgb(220, 235, 0, 27)))
            {
                e.Graphics.FillEllipse(brush1, cx - radius - 6, cy - radius, radius * 2, radius * 2);
            }

            using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(220, 255, 209, 0)))
            {
                e.Graphics.FillEllipse(brush2, cx - radius + 6, cy - radius, radius * 2, radius * 2);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            var pnl = sender as Panel;
            if (pnl == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int cx = pnl.Width / 2;
            int cy = pnl.Height / 2;
            int radius = Math.Min(pnl.Width, pnl.Height) / 2 - 3;

            using (SolidBrush brush1 = new SolidBrush(Color.FromArgb(220, 255, 209, 0)))
            {
                e.Graphics.FillEllipse(brush1, cx - radius - 6, cy - radius, radius * 2, radius * 2);
            }

            using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(220, 235, 0, 27)))
            {
                e.Graphics.FillEllipse(brush2, cx - radius + 6, cy - radius, radius * 2, radius * 2);
            }
        }

        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        public class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }
            public ComboBoxItem(string t, int v) { Text = t; Value = v; }
            public override string ToString() => Text;
        }

        private void panelMain_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}