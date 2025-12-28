using Datos;
using Logica.Cuentas;
using Logica.Prestamos;
using Logica.Transacciones;
using Logica.Usuarios;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Prestamos
{
    public partial class FrmPagarCuotaPrestamo : Form
    {
        private PrestamoLN _prestamoLN;
        private CuentaLN _cuentaLN;
        private ClienteLN _clienteLN;
        private TransaccionesLN _transaccionesLN;
        private Entidades.Prestamos.Prestamo _prestamoActual;

        public FrmPagarCuotaPrestamo(int? prestamoID = null)
        {
            InitializeComponent();
            _prestamoLN = new PrestamoLN();
            _cuentaLN = new CuentaLN();
            _clienteLN = new ClienteLN();
            _transaccionesLN = new TransaccionesLN();

            CargarEmpleados();
            CargarSucursales();

            if (prestamoID.HasValue)
            {
                txtPrestamoID.Text = prestamoID.Value.ToString();
                CargarDatosPrestamo(prestamoID.Value);
            }
            dtpFechaPago.Value = DateTime.Now;
            dtpFechaPago.Enabled = false;
        }


        private void CargarEmpleados()
        {
            try
            {
                var empleados = _transaccionesLN.ObtenerEmpleados();
                if (empleados != null && empleados.Any())
                {
                    cmbEmpleado.DataSource = empleados;
                    cmbEmpleado.DisplayMember = "Nombre";
                    cmbEmpleado.ValueMember = "EmpleadoID";
                    cmbEmpleado.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar empleados: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarSucursales()
        {
            try
            {
                var sucursales = _transaccionesLN.ObtenerSucursales();
                if (sucursales != null && sucursales.Any())
                {
                    cmbSucursal.DataSource = sucursales;
                    cmbSucursal.DisplayMember = "Nombre";
                    cmbSucursal.ValueMember = "SucursalID";
                    cmbSucursal.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar sucursales: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCuentasCliente()
        {
            try
            {
                if (_prestamoActual != null)
                {
                    var cuentas = _cuentaLN.GetCuentasByClienteID(_prestamoActual.ClienteID);
                    if (cuentas != null && cuentas.Any())
                    {
                        cmbCuentaOrigen.DataSource = null;
                        cmbCuentaOrigen.Items.Clear();
                        cmbCuentaOrigen.DataSource = cuentas;
                        cmbCuentaOrigen.DisplayMember = "NumeroCuenta";
                        cmbCuentaOrigen.ValueMember = "Id";
                        cmbCuentaOrigen.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cuentas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscarPrestamo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrestamoID.Text) ||
                !int.TryParse(txtPrestamoID.Text, out int prestamoID))
            {
                MessageBox.Show("Ingrese un ID válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            CargarDatosPrestamo(prestamoID);
        }

        public void CargarDatosPrestamo(int prestamoID)
        {
            try
            {
                _prestamoActual = _prestamoLN.ObtenerPrestamoPorID(prestamoID);

                if (_prestamoActual != null)
                {
                    if (_prestamoActual.Estado != "Aprobado" &&
                        _prestamoActual.Estado != "Activo" &&
                        _prestamoActual.Estado != "Desembolsado")
                    {
                        MessageBox.Show($"Estado inválido: {_prestamoActual.Estado}", "Advertencia",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        LimpiarCamposPrestamo();
                        return;
                    }

                    var cuotas = _prestamoLN.GetCuotasPrestamo(_prestamoActual.Id);
                    if (cuotas == null || !cuotas.Any())
                    {
                        MessageBox.Show("No hay cuotas generadas.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        LimpiarCamposPrestamo();
                        return;
                    }

                    lblMontoPrestamo.Text = _prestamoActual.Montosolicitado.ToString("C2");
                    var cliente = _clienteLN.ObtenerClientePorID(_prestamoActual.ClienteID);
                    lblCliente.Text = cliente != null ? $"{cliente.Nombre} {cliente.Apellido}" : "No encontrado";
                    txtMontoAPagar.Text = _prestamoActual.CuotaMensual.ToString("F2");
                    txtMontoAPagar.Enabled = true;
                    btnPagarCuota.Enabled = true;
                    CargarCuentasCliente();
                }
                else
                {
                    MessageBox.Show("Préstamo no encontrado.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCamposPrestamo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LimpiarCamposPrestamo();
            }
        }


        private void btnPagarCuota_Click(object sender, EventArgs e)
        {
            if (_prestamoActual == null || !decimal.TryParse(txtMontoAPagar.Text, out decimal montoPagado) ||
                montoPagado <= 0 || cmbCuentaOrigen.SelectedValue == null)
            {
                MessageBox.Show("Complete todos los campos correctamente.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (cmbEmpleado.SelectedValue == null || Convert.ToInt32(cmbEmpleado.SelectedValue) <= 0)
            {
                MessageBox.Show("Seleccione un empleado.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbSucursal.SelectedValue == null || Convert.ToInt32(cmbSucursal.SelectedValue) <= 0)
            {
                MessageBox.Show("Seleccione una sucursal.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int cuentaOrigenID = Convert.ToInt32(cmbCuentaOrigen.SelectedValue);
                int empleadoID = Convert.ToInt32(cmbEmpleado.SelectedValue);
                int sucursalID = Convert.ToInt32(cmbSucursal.SelectedValue);

                var cuenta = _cuentaLN.ObtenerCuentaPorID(cuentaOrigenID);
                if (cuenta == null || cuenta.Saldo < montoPagado)
                {
                    MessageBox.Show("Saldo insuficiente.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int numeroCuotaActual = ObtenerNumeroCuotaActual(_prestamoActual.Id);

                var resultado = MessageBox.Show(
                    $"¿Confirmar pago cuota #{numeroCuotaActual}?\n\n" +
                    $"Monto: {montoPagado:C2}\n" +
                    $"Empleado: {cmbEmpleado.Text}\n" +
                    $"Sucursal: {cmbSucursal.Text}",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado != DialogResult.Yes) return;


                bool exitoPago = _prestamoLN.PagarCuotaPrestamo(
                    _prestamoActual.Id, numeroCuotaActual, montoPagado,
                    dtpFechaPago.Value, cuentaOrigenID,
                    empleadoID, sucursalID, "Sucursal");

                if (exitoPago)
                {
                    MessageBox.Show("✅ Cuota pagada exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ObtenerNumeroCuotaActual(int prestamoID)
        {
            try
            {
                var cuotas = _prestamoLN.GetCuotasPrestamo(prestamoID);
                if (cuotas != null && cuotas.Any())
                {
                    var pendiente = cuotas.Where(c => c.Estado == "Pendiente")
                                             .OrderBy(c => c.NumeroCuota).FirstOrDefault();
                    return pendiente?.NumeroCuota ?? cuotas.Max(c => c.NumeroCuota) + 1;
                }
                return 1;
            }
            catch { return 1; }
        }

        private void LimpiarCamposPrestamo()
        {
            txtPrestamoID.Clear();
            lblMontoPrestamo.Text = "";
            lblCliente.Text = "";
            txtMontoAPagar.Clear();
            cmbCuentaOrigen.DataSource = null;
            _prestamoActual = null;
            btnPagarCuota.Enabled = false;
            txtMontoAPagar.Enabled = false;
        }

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
        private void FrmPagarCuotaPrestamo_Load(object sender, EventArgs e) { }
        private void gbxCuenta_Enter(object sender, EventArgs e) { }
        private void gbxDatosPrestamo_Enter(object sender, EventArgs e) { }
    }
}