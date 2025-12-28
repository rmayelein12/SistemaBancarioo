using Logica.Cuentas;
using Logica.Transacciones;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Presentacion.Transacciones
{
    public partial class FrmPagoServicios : Form
    {
        private readonly TransaccionesLN transaccionesLN;
        private readonly ServicioPagoLN servicioLN;
        private readonly PagoServicioLN pagoServicioLN;
        private readonly CuentaLN cuentaLN;
        private readonly int _cuentaOrigenID;
        private decimal _montoDisponible;
        private readonly decimal _montoPagar;
        private readonly string _descripcion;
        private int? _empleadoID;    // ✅ NUEVO
        private int? _sucursalID;    // ✅ NUEVO

        // ✅ CONSTRUCTOR ACTUALIZADO
        public FrmPagoServicios(
            int cuentaOrigenID,
            decimal monto,
            string descripcion,
            int cuentaClienteID,
            int? empleadoID = null,
            int? sucursalID = null)
        {
            InitializeComponent();
            transaccionesLN = new TransaccionesLN();
            servicioLN = new ServicioPagoLN();
            pagoServicioLN = new PagoServicioLN();
            cuentaLN = new CuentaLN();
            _cuentaOrigenID = cuentaOrigenID;
            _montoPagar = monto;
            _descripcion = descripcion;
            _empleadoID = empleadoID;    
            _sucursalID = sucursalID;   
        }

        private void FrmPagoServicios_Load(object sender, EventArgs e)
        {
            CrearIcono();
            CargarDatosCuenta();
            CargarCategorias();
            ConfigurarControles();
            AplicarEstilos();
        }

        private void CrearIcono()
        {
            var bmp = new Bitmap(50, 50);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(0, 0, 50, 50);
                    using (var brush = new LinearGradientBrush(new Rectangle(0, 0, 50, 50),
                        Color.FromArgb(67, 160, 71), Color.FromArgb(56, 142, 60), 45f))
                    {
                        g.FillPath(brush, path);
                    }
                }
                using (var pen = new Pen(Color.White, 2.5f))
                {
                    g.DrawRectangle(pen, 12, 18, 26, 18);
                    g.FillRectangle(Brushes.White, 12, 22, 26, 3);
                    g.DrawLine(pen, 15, 29, 23, 29);
                    g.DrawLine(pen, 15, 32, 35, 32);
                }
            }
            picIcono.Image = bmp;
        }

        private void CargarDatosCuenta()
        {
            try
            {
                var saldoInfo = cuentaLN.ConsultarSaldoConSP(_cuentaOrigenID);
                if (saldoInfo != null)
                {
                    txtCuentaOrigen.Text = saldoInfo.NumeroCuenta;
                    lblSaldoDisponible.Text = $"{saldoInfo.SaldoDisponible:C2}";
                    _montoDisponible = saldoInfo.SaldoDisponible;
                }
                else
                {
                    var cuenta = cuentaLN.ObtenerCuentaPorID(_cuentaOrigenID);
                    if (cuenta != null)
                    {
                        txtCuentaOrigen.Text = cuenta.NumeroCuenta;
                        lblSaldoDisponible.Text = $"{cuenta.SaldoDisponible:C2}";
                        _montoDisponible = cuenta.SaldoDisponible;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar cuenta: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCategorias()
        {
            try
            {
                var categorias = servicioLN.GetCategorias();
                cmbCategoria.Items.Clear();
                cmbCategoria.Items.Add("-- Seleccione Categoría --");
                foreach (var categoria in categorias)
                    cmbCategoria.Items.Add(categoria);
                cmbCategoria.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar categorías: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarControles()
        {
            txtCuentaOrigen.ReadOnly = true;
            txtMonto.Text = _montoPagar.ToString("F2");
            txtMonto.ReadOnly = true;
            txtDescripcion.Text = _descripcion;
            lblComisionValor.Text = "$0.00";
            lblTotalValor.Text = _montoPagar.ToString("C2");
            txtNumeroReferencia.ReadOnly = true;
            txtNumeroReferencia.BackColor = Color.FromArgb(240, 240, 240);

            cmbCategoria.SelectedIndexChanged += (s, e) => {
                if (cmbCategoria.SelectedIndex <= 0)
                {
                    cmbServicio.Items.Clear();
                    cmbServicio.Items.Add("-- Seleccione Servicio --");
                    cmbServicio.SelectedIndex = 0;
                    return;
                }
                CargarServicios();
            };

            cmbServicio.SelectedIndexChanged += (s, e) => ActualizarComision();
        }

        private void CargarServicios()
        {
            try
            {
                string categoria = cmbCategoria.SelectedItem.ToString();
                var servicios = servicioLN.GetServiciosPagoPorCategoria(categoria);
                cmbServicio.Items.Clear();
                cmbServicio.Items.Add("-- Seleccione Servicio --");
                foreach (var servicio in servicios)
                    cmbServicio.Items.Add($"{servicio.NombreServicio} - {servicio.Empresa}");
                cmbServicio.Tag = servicios;
                cmbServicio.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar servicios: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarComision()
        {
            if (cmbServicio.SelectedIndex <= 0 || cmbServicio.Tag == null) return;
            try
            {
                var servicios = cmbServicio.Tag as System.Collections.Generic.List<Entidades.Transacciones.ServicioPago>;
                if (servicios != null && cmbServicio.SelectedIndex > 0)
                {
                    var servicio = servicios[cmbServicio.SelectedIndex - 1];
                    lblComisionValor.Text = $"{servicio.Comisin:C2}";
                    CalcularTotal();
                }
            }
            catch { }
        }

        private void CalcularTotal()
        {
            try
            {
                string texto = lblComisionValor.Text.Replace("€", "").Replace("$", "").Replace(",", "").Trim();
                if (decimal.TryParse(texto, out decimal comision))
                {
                    decimal total = _montoPagar + comision;
                    lblTotalValor.Text = $"{total:C2}";
                    lblTotalValor.ForeColor = total > _montoDisponible
                        ? Color.FromArgb(211, 47, 47)
                        : Color.FromArgb(67, 160, 71);
                    lblSaldoDisponible.ForeColor = lblTotalValor.ForeColor;
                }
            }
            catch { }
        }

        private void btnConfirmarPago_Click(object sender, EventArgs e)
        {
            if (cmbCategoria.SelectedIndex <= 0)
            {
                MessageBox.Show("Seleccione una categoría.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbServicio.SelectedIndex <= 0)
            {
                MessageBox.Show("Seleccione un servicio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var servicios = cmbServicio.Tag as System.Collections.Generic.List<Entidades.Transacciones.ServicioPago>;
                var servicio = servicios[cmbServicio.SelectedIndex - 1];

                string texto = lblComisionValor.Text.Replace("€", "").Replace("$", "").Replace(",", "").Trim();
                decimal comision = decimal.Parse(texto);
                decimal total = _montoPagar + comision;

                if (total > _montoDisponible)
                {
                    MessageBox.Show($"Saldo insuficiente.\n\nTotal: {total:C2}\nDisponible: {_montoDisponible:C2}",
                        "Saldo Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ✅ VALIDAR QUE SE TENGAN EMPLEADO Y SUCURSAL
                if (!_empleadoID.HasValue || _empleadoID.Value <= 0)
                {
                    MessageBox.Show("❌ Error: No se pudo obtener el empleado.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!_sucursalID.HasValue || _sucursalID.Value <= 0)
                {
                    MessageBox.Show("❌ Error: No se pudo obtener la sucursal.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string referencia = $"PAG{DateTime.Now:yyyyMMddHHmmss}";
                txtNumeroReferencia.Text = referencia;

                var resultado = MessageBox.Show(
                    $"¿Confirmar pago?\n\n" +
                    $"Servicio: {servicio.NombreServicio}\n" +
                    $"Empresa: {servicio.Empresa}\n" +
                    $"Monto: {_montoPagar:C2}\n" +
                    $"Comisión: {comision:C2}\n" +
                    $"Total: {total:C2}\n" +
                    $"Referencia: {referencia}",
                    "Confirmar Pago", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    // ✅ USAR LOS DATOS RECIBIDOS
                    transaccionesLN.RealizarPagoServicios(
                        _cuentaOrigenID,
                        servicio.NombreServicio,
                        _montoPagar,
                        comision,
                        txtDescripcion.Text,
                        referencia,
                        _empleadoID.Value,  // ✅ USAR DATO RECIBIDO
                        _sucursalID.Value   // ✅ USAR DATO RECIBIDO
                    );

                    pagoServicioLN.RealizarPagoServicio(
                        _cuentaOrigenID,
                        servicio.Id,
                        referencia,
                        _montoPagar,
                        comision,
                        referencia
                    );

                    MessageBox.Show("Pago realizado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar pago: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void AplicarEstilos()
        {
            btnConfirmarPago.MouseEnter += (s, e) => btnConfirmarPago.BackColor = Color.FromArgb(56, 142, 60);
            btnConfirmarPago.MouseLeave += (s, e) => btnConfirmarPago.BackColor = Color.FromArgb(67, 160, 71);
            btnCancelar.MouseEnter += (s, e) => btnCancelar.BackColor = Color.FromArgb(224, 224, 224);
            btnCancelar.MouseLeave += (s, e) => btnCancelar.BackColor = Color.FromArgb(238, 238, 238);
        }
    }
}