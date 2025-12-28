using Datos;
using Datos.Cuentas;
using Datos.Transacciones;
using Logica.Transacciones;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Transacciones
{
    public partial class FrmTransferencia : Form
    {
        private TransaccionesLN transaccionesLN;
        private int _cuentaOrigenID;
        private decimal _monto;
        private string _descripcion;
        private int? _empleadoID;    // ✅ NUEVO
        private int? _sucursalID;    // ✅ NUEVO
        private string _canal;       // ✅ NUEVO

        // ✅ CONSTRUCTOR ACTUALIZADO CON NUEVOS PARÁMETROS
        public FrmTransferencia(
            int cuentaOrigenID,
            decimal monto,
            string descripcion,
            int clienteIDAsociado,
            int? empleadoID = null,
            int? sucursalID = null,
            string canal = "Sistema")
        {
            InitializeComponent();
            transaccionesLN = new TransaccionesLN();
            _cuentaOrigenID = cuentaOrigenID;
            _monto = monto;
            _descripcion = descripcion;
            _empleadoID = empleadoID;    // ✅ GUARDAR
            _sucursalID = sucursalID;    // ✅ GUARDAR
            _canal = canal ?? "Sistema"; // ✅ GUARDAR
            CargarDatosIniciales();
        }

        private void CargarDatosIniciales()
        {
            try
            {
                var cuentaOrigen = CuentaCD.ObtenerCuentaPorID(_cuentaOrigenID);
                if (cuentaOrigen != null)
                {
                    txtCuentaOrigen.Text = cuentaOrigen.NumeroCuenta;
                }
                else
                {
                    txtCuentaOrigen.Text = _cuentaOrigenID.ToString();
                }

                txtMonto.Text = _monto.ToString("C2");
                txtDescripcion.Text = _descripcion;

                txtReferencia.Text = $"TRF-{Guid.NewGuid().ToString("N").Substring(0, 16).ToUpper()}";

                CargarCuentasComboBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCuentasComboBox()
        {
            try
            {
                var cuentas = CuentaCD.ListarCuentaFiltro("", "Activa")
                                    .Where(c => c.CuentaID != _cuentaOrigenID)
                                    .Select(c => new {
                                        CuentaID = c.CuentaID,
                                        NumeroCuenta = c.NumeroCuenta,
                                        Display = $"{c.NumeroCuenta} - {c.ClienteNombre ?? "Cliente"}"
                                    })
                                    .ToList();

                cmbNumeroCuentaDestino.DataSource = cuentas;
                cmbNumeroCuentaDestino.DisplayMember = "Display";
                cmbNumeroCuentaDestino.ValueMember = "CuentaID";
                cmbNumeroCuentaDestino.SelectedIndex = -1;
            }
            catch (Exception)
            {
                cmbNumeroCuentaDestino.DataSource = null;
            }
        }

        private void btnConfirmarTransferencia_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones
                if (cmbNumeroCuentaDestino.SelectedValue == null)
                {
                    MessageBox.Show("❌ Seleccione una cuenta de destino", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int cuentaDestinoID = (int)cmbNumeroCuentaDestino.SelectedValue;

                if (_cuentaOrigenID == cuentaDestinoID)
                {
                    MessageBox.Show("❌ No se puede transferir a la misma cuenta", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ✅ VALIDAR QUE SE TENGAN EMPLEADO Y SUCURSAL
                if (!_empleadoID.HasValue || _empleadoID.Value <= 0)
                {
                    MessageBox.Show("❌ No se pudo obtener el empleado. Verifique que esté seleccionado.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!_sucursalID.HasValue || _sucursalID.Value <= 0)
                {
                    MessageBox.Show("❌ No se pudo obtener la sucursal. Verifique que esté seleccionada.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Confirmación
                DialogResult confirmacion = MessageBox.Show(
                    $"¿Confirma la transferencia?\n\n" +
                    $"Origen: {txtCuentaOrigen.Text}\n" +
                    $"Destino: {cmbNumeroCuentaDestino.Text}\n" +
                    $"Monto: {_monto:C2}\n" +
                    $"Descripción: {_descripcion}",
                    "Confirmar Transferencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion != DialogResult.Yes) return;

                btnConfirmarTransferencia.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                // ✅ Realizar transferencia CON LOS DATOS RECIBIDOS
                var (transaccionOrigenID, transaccionDestinoID) = TransaccionesCD.RealizarTransferencia(
                    _cuentaOrigenID,
                    cuentaDestinoID,
                    _monto,
                    _descripcion,
                    null,           // NumeroReferencia (se genera en el SP)
                    _empleadoID,    // ✅ USAR DATO RECIBIDO
                    _sucursalID,    // ✅ USAR DATO RECIBIDO
                    _canal          // ✅ USAR DATO RECIBIDO
                );

                if (transaccionOrigenID > 0 && transaccionDestinoID > 0)
                {
                    MessageBox.Show(
                        $"✅ Transferencia realizada exitosamente\n\n" +
                        $"ID Origen: {transaccionOrigenID}\n" +
                        $"ID Destino: {transaccionDestinoID}\n" +
                        $"Monto: {_monto:C2}",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("❌ Error: No se crearon las transacciones", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (DatosExcepciones dex)
            {
                MessageBox.Show($"❌ Error: {dex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error inesperado: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConfirmarTransferencia.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void CrearIcono(PictureBox pic, string emoji, Color color)
        {
            pic.SizeMode = PictureBoxSizeMode.CenterImage;
            var bmp = new Bitmap(40, 40);
            using (var g = Graphics.FromImage(bmp))
            using (var font = new Font("Segoe UI Emoji", 14, FontStyle.Regular))
            using (var brush = new SolidBrush(color))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillEllipse(new SolidBrush(Color.FromArgb(15, color)), 3, 3, 34, 34);
                g.DrawEllipse(new Pen(Color.FromArgb(60, color), 1.5f), 3, 3, 34, 34);
                var size = g.MeasureString(emoji, font);
                g.DrawString(emoji, font, brush, (40 - size.Width) / 2, (40 - size.Height) / 2);
            }
            pic.Image = bmp;
        }

        private void CrearIconos()
        {
            var iconos = new[]
            {
                (picIconoTransferencia, "💳", Color.FromArgb(116, 91, 188)),
                (picIconoCuentaOrigen,   "🏦", Color.FromArgb(70, 130, 180)),
                (picIconoMonto,          "💵", Color.FromArgb(34, 139, 34)),
                (picIconoDescripcion,    "📝", Color.FromArgb(105, 105, 105)),
                (picIconoCuentaDestino,  "📤", Color.FromArgb(32, 178, 170)),
                (picIconoReferencia,     "🔖", Color.FromArgb(255, 140, 0)),
                (picIconoConfirmar,      "✅", Color.FromArgb(60, 179, 113)),
                (picIconoCancelar,       "❌", Color.FromArgb(220, 20, 60)),
                (picIconoInfo,           "ℹ️", Color.FromArgb(30, 144, 255))
            };
            foreach (var (pic, emoji, color) in iconos) CrearIcono(pic, emoji, color);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void FrmTransferencia_Load(object sender, EventArgs e)
        {
            CrearIconos();
        }
    }
}