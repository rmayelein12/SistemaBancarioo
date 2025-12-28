using Logica.Cuentas;
using Logica.Tarjetas;
using Logica.Transacciones;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Tarjetas
{
    public partial class FrmPagarCargoTarjeta : Form
    {
        private TarjetaLN _tarjetaLN = new TarjetaLN();
        private CuentaLN _cuentaLN = new CuentaLN();
        private TransaccionesLN _transaccionesLN = new TransaccionesLN();
        private Entidades.Tarjetas.Tarjeta _tarjetaActual;
        private Entidades.Tarjetas.CargoTarjeta _cargoSeleccionado;

        public FrmPagarCargoTarjeta(int? tarjetaID = null)
        {
            InitializeComponent();
            dtpFechaPago.Value = DateTime.Now;
            dtpFechaPago.Enabled = false;

            CargarEmpleados();
            CargarSucursales();

            if (tarjetaID.HasValue && tarjetaID.Value > 0)
            {
                txtTarjetaID.Text = tarjetaID.Value.ToString();
                CargarDatosTarjeta(tarjetaID.Value);
            }
        }

        private void CargarEmpleados()
        {
            try
            {
                var empleados = _transaccionesLN?.ObtenerEmpleados();
                if (empleados != null && empleados.Any())
                {
                    cmbEmpleado.DataSource = empleados;
                    cmbEmpleado.DisplayMember = "Nombre";
                    cmbEmpleado.ValueMember = "EmpleadoID";
                    cmbEmpleado.SelectedIndex = -1;
                }
            }
            catch { }
        }

        private void CargarSucursales()
        {
            try
            {
                var sucursales = _transaccionesLN?.ObtenerSucursales();
                if (sucursales != null && sucursales.Any())
                {
                    cmbSucursal.DataSource = sucursales;
                    cmbSucursal.DisplayMember = "Nombre";
                    cmbSucursal.ValueMember = "SucursalID";
                    cmbSucursal.SelectedIndex = -1;
                }
            }
            catch { }
        }

        private void btnBuscarTarjeta_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtTarjetaID.Text, out int tarjetaID) || tarjetaID <= 0)
            {
                MessageBox.Show("Ingrese un ID válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            CargarDatosTarjeta(tarjetaID);
        }

        private void CargarDatosTarjeta(int tarjetaID)
        {
            try
            {
                _tarjetaActual = _tarjetaLN?.ObtenerTarjetaPorID(tarjetaID);

                if (_tarjetaActual == null)
                {
                    MessageBox.Show("Tarjeta no encontrada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LimpiarCampos();
                    return;
                }

                if (_tarjetaActual.Estado != "Activa" && _tarjetaActual.Estado != "Activo")
                {
                    MessageBox.Show($"Tarjeta no activa: {_tarjetaActual.Estado}", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LimpiarCampos();
                    return;
                }

                lblNumeroTarjeta.Text = FormatearNumeroTarjeta(_tarjetaActual.NumeroTarjeta ?? "");
                lblLimiteCredito.Text = _tarjetaActual.LimiteCredito.ToString("C2");
                lblLimiteDisponible.Text = _tarjetaActual.LimiteDisponible.ToString("C2");

                CargarCargosPendientes(tarjetaID);

                var cuenta = _cuentaLN?.ObtenerCuentaPorID(_tarjetaActual.IdCuenta);
                if (cuenta != null && cuenta.IdCliente > 0)
                {
                    var cuentas = _cuentaLN?.GetCuentasByClienteID(cuenta.IdCliente);
                    if (cuentas != null && cuentas.Any())
                    {
                        cmbCuentaPago.DataSource = cuentas;
                        cmbCuentaPago.DisplayMember = "NumeroCuenta";
                        cmbCuentaPago.ValueMember = "Id";
                        cmbCuentaPago.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LimpiarCampos();
            }
        }

        private void CargarCargosPendientes(int tarjetaID)
        {
            try
            {
                var cargos = _tarjetaLN?.ObtenerCargosPendientes(tarjetaID);

                dgvCargosPendientes.DataSource = cargos;

                if (dgvCargosPendientes.Columns.Count > 0)
                {
                    foreach (var col in new[] { "TarjetaID", "FechaPago", "MontoPagado", "CuentaPagoID", "EmpleadoID", "SucursalID", "NumeroTarjeta", "NombreCliente", "LimiteDisponible" })
                        if (dgvCargosPendientes.Columns[col] != null) dgvCargosPendientes.Columns[col].Visible = false;
                }

                lblTotalPendiente.Text = (cargos?.Sum(c => c.MontoCargo) ?? 0).ToString("C2");
                btnPagarCargo.Enabled = false;
            }
            catch { lblTotalPendiente.Text = "$0.00"; }
        }

        private void dgvCargosPendientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCargosPendientes.SelectedRows.Count > 0)
            {
                _cargoSeleccionado = dgvCargosPendientes.SelectedRows[0].DataBoundItem as Entidades.Tarjetas.CargoTarjeta;
                if (_cargoSeleccionado != null)
                {
                    txtMontoAPagar.Text = _cargoSeleccionado.MontoCargo.ToString("F2");
                    txtMontoAPagar.Enabled = true;
                    btnPagarCargo.Enabled = true;
                    return;
                }
            }
            _cargoSeleccionado = null;
            txtMontoAPagar.Clear();
            txtMontoAPagar.Enabled = false;
            btnPagarCargo.Enabled = false;
        }

        private void btnPagarCargo_Click(object sender, EventArgs e)
        {
            if (_cargoSeleccionado == null || !decimal.TryParse(txtMontoAPagar.Text, out decimal monto) || monto <= 0 ||
                cmbCuentaPago.SelectedValue == null || cmbEmpleado.SelectedValue == null || cmbSucursal.SelectedValue == null)
            {
                MessageBox.Show("Complete todos los campos", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int cuentaID = Convert.ToInt32(cmbCuentaPago.SelectedValue);
                int empleadoID = Convert.ToInt32(cmbEmpleado.SelectedValue);
                int sucursalID = Convert.ToInt32(cmbSucursal.SelectedValue);

                var cuenta = _cuentaLN?.ObtenerCuentaPorID(cuentaID);
                if (cuenta == null || cuenta.Saldo < monto)
                {
                    MessageBox.Show("Saldo insuficiente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"¿Confirmar pago de {monto:C2}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (_tarjetaLN.PagarCargoTarjeta(_cargoSeleccionado.CargoID, cuentaID, monto, empleadoID, sucursalID, "Sucursal"))
                {
                    MessageBox.Show("✅ Pago exitoso", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatosTarjeta(_tarjetaActual.Id);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtTarjetaID.Clear();
            lblNumeroTarjeta.Text = lblLimiteCredito.Text = lblLimiteDisponible.Text = lblTotalPendiente.Text = "";
            txtMontoAPagar.Clear();
            cmbCuentaPago.DataSource = null;
            dgvCargosPendientes.DataSource = null;
            _tarjetaActual = null;
            _cargoSeleccionado = null;
            btnPagarCargo.Enabled = txtMontoAPagar.Enabled = false;
        }

        private string FormatearNumeroTarjeta(string numero)
        {
            return (numero?.Length == 16) ? $"{numero.Substring(0, 4)} •••• •••• {numero.Substring(12, 4)}" : numero ?? "";
        }

        private void btnCancelar_Click(object sender, EventArgs e) => Close();
        private void FrmPagarCargoTarjeta_Load(object sender, EventArgs e) { }
    }
}