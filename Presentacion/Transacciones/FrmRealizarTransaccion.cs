using Datos.Cuentas;
using Entidades.Cuentas;
using Logica.Cuentas;
using Logica.Transacciones;
using Presentacion.Utilidades;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Transacciones
{
    public partial class FrmRealizarTransaccion : Form
    {
        private TransaccionesLN transaccionesLN;
        private CuentaLN cuentaLN;
        private TipoTransaccionesLN tipoTransaccionesLN;

        private const int ID_TIPO_DEPOSITO = 1;
        private const int ID_TIPO_RETIRO = 2;
        private const int ID_TIPO_TRANSFERENCIA = 3;
        private const int ID_TIPO_PAGO_SERVICIOS = 4;

        public FrmRealizarTransaccion()
        {
            InitializeComponent();
            transaccionesLN = new TransaccionesLN();
            cuentaLN = new CuentaLN();
            tipoTransaccionesLN = new TipoTransaccionesLN();
            CrearIconos();
            InicializarFormulario();
            
        }

        private void InicializarFormulario()
        {
            CargarCuentasOrigen();
            CargarTiposTransaccion();
            CargarEmpleados();  // ✅ AGREGAR
            CargarSucursales(); // ✅ AGREGAR
            LimpiarFormulario();
        }
        private void CargarEmpleados()
        {
            try
            {
                var empleados = transaccionesLN.ObtenerEmpleados();
                if (empleados != null && empleados.Any())
                {
                    cmbEmpleado.DataSource = empleados;
                    cmbEmpleado.DisplayMember = "Nombre";
                    cmbEmpleado.ValueMember = "EmpleadoID";

                    // ✅ MODIFICADO: Dejar sin selección
                    cmbEmpleado.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("No se encontraron empleados disponibles.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbEmpleado.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar empleados: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbEmpleado.DataSource = null;
            }
        }

        private void CargarSucursales()
        {
            try
            {
                var sucursales = transaccionesLN.ObtenerSucursales();
                if (sucursales != null && sucursales.Any())
                {
                    cmbSucursal.DataSource = sucursales;
                    cmbSucursal.DisplayMember = "Nombre";
                    cmbSucursal.ValueMember = "SucursalID";

                    // ✅ MODIFICADO: Dejar sin selección
                    cmbSucursal.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("No se encontraron sucursales disponibles.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbSucursal.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar sucursales: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbSucursal.DataSource = null;
            }
        }
        private void CargarCuentasOrigen()
        {
            try
            {
                var cuentas = transaccionesLN.ObtenerCuentas();

                if (cuentas != null && cuentas.Any())
                {
                    cmbCuentaOrigen.DataSource = cuentas;
                    cmbCuentaOrigen.DisplayMember = "NumeroCuenta";
                    cmbCuentaOrigen.ValueMember = "CuentaID";
                    cmbCuentaOrigen.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("No se encontraron cuentas disponibles.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbCuentaOrigen.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar cuentas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCuentaOrigen.DataSource = null;
            }
        }

        private void CargarTiposTransaccion()
        {
            try
            {
                var tipos = tipoTransaccionesLN.GetTiposTransaccionesActivos();
                var lista = tipos.Select(t => new { Id = t.Id, Nombre = t.Nombre })
                                 .Prepend(new { Id = 0, Nombre = "Seleccione Tipo" })
                                 .ToList();

                cmbTipoTransaccion.DataSource = lista;
                cmbTipoTransaccion.DisplayMember = "Nombre";
                cmbTipoTransaccion.ValueMember = "Id";
                cmbTipoTransaccion.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tipos de transacción: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbTipoTransaccion.DataSource = null;
            }
        }

        private void CrearIconos()
        {
            (PictureBox pic, string simbolo, Color color)[] iconos =
            {
                (picIconoTransaccion, "🏦", Color.Blue),
                (picIconoSaldo,       "💰", Color.Green),
                (picIconoMonto,       "💵", Color.Orange),
                (picIconoDescripcion, "📝", Color.Gray),
                (picIconoProcesar,    "✓", Color.Green),
                (picIconoLimpiar,     "↻", Color.Orange),
                (picIconoCerrar,      "✕", Color.Red)
            };

            foreach (var (pic, simbolo, color) in iconos)
                CrearIcono(pic, simbolo, color);
        }

        private void CrearIcono(PictureBox pic, string simbolo, Color color)
        {
            int size = 32;
            var bmp = new Bitmap(size, size);
            var g = Graphics.FromImage(bmp);

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            g.Clear(Color.Transparent);

            var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                new Rectangle(0, 0, size, size),
                ControlPaint.Light(color, 0.4f),
                ControlPaint.Dark(color, 0.4f),
                45f);
            g.FillEllipse(brush, 2, 2, size - 4, size - 4);

            var borderPen = new Pen(Color.White, 2);
            g.DrawEllipse(borderPen, 2, 2, size - 4, size - 4);

            var fuente = new Font("Segoe UI Emoji", 11, FontStyle.Bold);

            SizeF textSize = g.MeasureString(simbolo, fuente);
            float x = (size - textSize.Width) / 2;
            float y = (size - textSize.Height) / 2;

            g.DrawString(simbolo, fuente, Brushes.White, x, y);

            pic.Image = (Bitmap)bmp.Clone();
            pic.SizeMode = PictureBoxSizeMode.CenterImage;
        }

        private void ActualizarIconoTipoTransaccion()
        {
            if (cmbTipoTransaccion.SelectedValue != null &&
                int.TryParse(cmbTipoTransaccion.SelectedValue.ToString(), out int tipoId))
            {
                string icono;
                switch (tipoId)
                {
                    case 1:
                        icono = "💰"; // Depósito
                        break;
                    case 2:
                        icono = "💸"; // Retiro
                        break;
                    case 3:
                        icono = "🔄"; // Transferencia
                        break;
                    case 4:
                        icono = "🧾"; // Pago Servicios
                        break;
                    default:
                        icono = "💱"; // Por defecto
                        break;
                }

                // Actualizar en el evento SelectedIndexChanged del combo
                lblTipoTransaccion.Text = icono + " Tipo de Transacción";
            }
        }
        private void LimpiarFormulario()
        {
            cmbCuentaOrigen.SelectedIndex = -1;
            cmbTipoTransaccion.SelectedIndex = 0;
            txtMonto.Clear();
            txtDescripcion.Clear();
            lblValorSaldo.Text = "$ 0.00";
            btnProcesarTransaccion.Enabled = false;
        }

        private void cmbCuentaOrigen_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblValorSaldo.Text = "$ 0.00";

            if (cmbCuentaOrigen.SelectedValue == null ||
                !int.TryParse(cmbCuentaOrigen.SelectedValue.ToString(), out int cuentaID))
            {
                ValidarCampos();
                return;
            }

            try
            {
                var saldoInfo = cuentaLN.ConsultarSaldoConSP(cuentaID);

                if (saldoInfo != null)
                {
                    lblValorSaldo.Text = saldoInfo.SaldoDisponible.ToString("C2");
                }
                else
                {
                    lblValorSaldo.Text = "$ 0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar saldo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblValorSaldo.Text = "$ 0.00";
            }
            finally
            {
                ValidarCampos();
            }
        }

        private void cmbTipoTransaccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarIconoTipoTransaccion();
            ValidarCampos();
        }

        private void txtMonto_TextChanged(object sender, EventArgs e)
        {
            ValidarCampos();
        }

        private void ValidarCampos()
        {
            bool cuentaSeleccionada = cmbCuentaOrigen.SelectedValue != null &&
                int.TryParse(cmbCuentaOrigen.SelectedValue.ToString(), out int cId) && cId > 0;

            bool tipoSeleccionado = cmbTipoTransaccion.SelectedValue != null &&
                int.TryParse(cmbTipoTransaccion.SelectedValue.ToString(), out int selectedTypeId) &&
                selectedTypeId > 0;

            bool montoValido = decimal.TryParse(txtMonto.Text, out decimal monto) && monto > 0;

            // ✅ AGREGAR VALIDACIÓN DE EMPLEADO Y SUCURSAL
            bool empleadoSeleccionado = cmbEmpleado.SelectedValue != null &&
                int.TryParse(cmbEmpleado.SelectedValue.ToString(), out int empId) && empId > 0;

            bool sucursalSeleccionada = cmbSucursal.SelectedValue != null &&
                int.TryParse(cmbSucursal.SelectedValue.ToString(), out int sucId) && sucId > 0;

            // ✅ HABILITAR BOTÓN SOLO SI TODO ESTÁ CORRECTO
            btnProcesarTransaccion.Enabled = cuentaSeleccionada && tipoSeleccionado &&
                                              montoValido && empleadoSeleccionado && sucursalSeleccionada;
        }

        private void btnProcesarTransaccion_Click(object sender, EventArgs e)
        {
            try
            {
                // ✅ VALIDACIONES
                if (cmbCuentaOrigen.SelectedValue == null ||
                    !int.TryParse(cmbCuentaOrigen.SelectedValue.ToString(), out int cuentaOrigenID) ||
                    cuentaOrigenID <= 0)
                {
                    MessageBox.Show("❌ Seleccione una cuenta de origen válida", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCuentaOrigen.Focus();
                    return;
                }

                if (cmbTipoTransaccion.SelectedValue == null ||
                    !int.TryParse(cmbTipoTransaccion.SelectedValue.ToString(), out int tipoTransaccionID) ||
                    tipoTransaccionID <= 0)
                {
                    MessageBox.Show("❌ Seleccione un tipo de transacción válido", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbTipoTransaccion.Focus();
                    return;
                }

                if (!decimal.TryParse(txtMonto.Text, out decimal monto) || monto <= 0)
                {
                    MessageBox.Show("❌ Ingrese un monto válido mayor a cero", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMonto.Focus();
                    return;
                }

                string descripcion = txtDescripcion.Text.Trim();
                if (string.IsNullOrEmpty(descripcion))
                {
                    descripcion = $"Transacción {cmbTipoTransaccion.Text}";
                }

                // ✅ Validar límites
                var limitesValidos = transaccionesLN.ValidarLimitesTransaccion(cuentaOrigenID, monto, tipoTransaccionID);
                bool esValido = (bool)limitesValidos.EsValido;

                if (!esValido)
                {
                    string mensajeLimite = (string)limitesValidos.Mensaje;
                    MessageBox.Show(mensajeLimite, "Límite Excedido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ✅ PROCESAR SEGÚN TIPO
                btnProcesarTransaccion.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                if (tipoTransaccionID == ID_TIPO_DEPOSITO)
                {
                    ProcesarDeposito(cuentaOrigenID, monto, descripcion);
                }
                else if (tipoTransaccionID == ID_TIPO_RETIRO)
                {
                    ProcesarRetiro(cuentaOrigenID, monto, descripcion);
                }
                else if (tipoTransaccionID == ID_TIPO_TRANSFERENCIA)
                {
                    ProcesarTransferencia(cuentaOrigenID, monto, descripcion);
                }
                else if (tipoTransaccionID == ID_TIPO_PAGO_SERVICIOS)
                {
                    ProcesarPagoServicios(cuentaOrigenID, monto, descripcion);
                }
                else
                {
                    MessageBox.Show("❌ Tipo de transacción no soportado", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error inesperado: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnProcesarTransaccion.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void ProcesarDeposito(int cuentaOrigenID, decimal monto, string descripcion)
        {
            DialogResult result = MessageBox.Show(
                $"¿Confirma el depósito?\n\n" +
                $"Cuenta: {cmbCuentaOrigen.Text}\n" +
                $"Monto: {monto:C2}\n" +
                $"Descripción: {descripcion}",
                "Confirmar Depósito",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string referencia = null;

                // ✅ OBTENER LOS VALORES SELECCIONADOS DE LOS COMBOBOX
                int empleadoID = Convert.ToInt32(cmbEmpleado.SelectedValue);
                int sucursalID = Convert.ToInt32(cmbSucursal.SelectedValue);
                string canal = "Sistema"; // O puedes agregar un combo para seleccionar el canal

                // ✅ PASAR LOS VALORES OBTENIDOS
                bool exito = transaccionesLN.InsertarTransaccion(
                    ID_TIPO_DEPOSITO, cuentaOrigenID, monto,
                    descripcion, referencia, "Completada",
                    empleadoID,    // ✅ Del ComboBox
                    sucursalID,    // ✅ Del ComboBox
                    canal);        // ✅ Fijo o de un ComboBox

                if (exito)
                {
                    MessageBox.Show($"✅ Depósito realizado con éxito\n\nMonto: {monto:C2}",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarCuentasOrigen();
                }
                else
                {
                    MessageBox.Show("❌ No se pudo completar el depósito", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ProcesarRetiro(int cuentaOrigenID, decimal monto, string descripcion)
        {
            try
            {
                var saldoInfo = cuentaLN.ConsultarSaldoConSP(cuentaOrigenID);

                if (saldoInfo == null)
                {
                    MessageBox.Show("❌ No se pudo consultar el saldo de la cuenta", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal saldoDisponible = saldoInfo.SaldoDisponible;

                if (saldoDisponible < monto)
                {
                    MessageBox.Show(
                        $"❌ Saldo insuficiente\n\n" +
                        $"Saldo disponible: {saldoDisponible:C2}\n" +
                        $"Monto solicitado: {monto:C2}",
                        "Saldo Insuficiente",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"¿Confirma el retiro?\n\n" +
                    $"Cuenta: {cmbCuentaOrigen.Text}\n" +
                    $"Monto: {monto:C2}\n" +
                    $"Saldo actual: {saldoDisponible:C2}\n" +
                    $"Saldo después: {(saldoDisponible - monto):C2}",
                    "Confirmar Retiro",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string referencia = null;

                    // ✅ OBTENER LOS VALORES SELECCIONADOS DE LOS COMBOBOX
                    int empleadoID = Convert.ToInt32(cmbEmpleado.SelectedValue);
                    int sucursalID = Convert.ToInt32(cmbSucursal.SelectedValue);
                    string canal = "Sistema"; // O puedes agregar un combo para seleccionar el canal

                    // ✅ PASAR LOS VALORES OBTENIDOS
                    bool exito = transaccionesLN.InsertarTransaccion(
                        ID_TIPO_RETIRO, cuentaOrigenID, monto,
                        descripcion, referencia, "Completada",
                        empleadoID,    // ✅ Del ComboBox
                        sucursalID,    // ✅ Del ComboBox
                        canal);        // ✅ Fijo o de un ComboBox

                    if (exito)
                    {
                        MessageBox.Show($"✅ Retiro realizado con éxito\n\nMonto: {monto:C2}",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        CargarCuentasOrigen();
                    }
                    else
                    {
                        MessageBox.Show("❌ No se pudo completar el retiro", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al procesar retiro: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ProcesarTransferencia(int cuentaOrigenID, decimal monto, string descripcion)
        {
            // ✅ VALIDAR QUE HAYA EMPLEADO Y SUCURSAL SELECCIONADOS
            if (cmbEmpleado.SelectedValue == null || Convert.ToInt32(cmbEmpleado.SelectedValue) <= 0)
            {
                MessageBox.Show("❌ Debe seleccionar un empleado", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEmpleado.Focus();
                return;
            }

            if (cmbSucursal.SelectedValue == null || Convert.ToInt32(cmbSucursal.SelectedValue) <= 0)
            {
                MessageBox.Show("❌ Debe seleccionar una sucursal", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSucursal.Focus();
                return;
            }

            // ✅ OBTENER LOS VALORES
            int empleadoID = Convert.ToInt32(cmbEmpleado.SelectedValue);
            int sucursalID = Convert.ToInt32(cmbSucursal.SelectedValue);
            string canal = "Sistema";

            // ✅ PASAR LOS VALORES AL CONSTRUCTOR
            using (FrmTransferencia frm = new FrmTransferencia(
                cuentaOrigenID,
                monto,
                descripcion,
                0,
                empleadoID,    // ✅ PASAR EMPLEADO
                sucursalID,    // ✅ PASAR SUCURSAL
                canal))        // ✅ PASAR CANAL
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("✅ Transferencia completada con éxito", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarCuentasOrigen();
                }
            }
        }

        private void ProcesarPagoServicios(int cuentaOrigenID, decimal monto, string descripcion)
        {
            // ✅ VALIDAR QUE HAYA EMPLEADO Y SUCURSAL SELECCIONADOS
            if (cmbEmpleado.SelectedValue == null || Convert.ToInt32(cmbEmpleado.SelectedValue) <= 0)
            {
                MessageBox.Show("❌ Debe seleccionar un empleado", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEmpleado.Focus();
                return;
            }

            if (cmbSucursal.SelectedValue == null || Convert.ToInt32(cmbSucursal.SelectedValue) <= 0)
            {
                MessageBox.Show("❌ Debe seleccionar una sucursal", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSucursal.Focus();
                return;
            }

            // ✅ OBTENER LOS VALORES
            int empleadoID = Convert.ToInt32(cmbEmpleado.SelectedValue);
            int sucursalID = Convert.ToInt32(cmbSucursal.SelectedValue);

            // ✅ PASAR LOS VALORES AL CONSTRUCTOR
            using (FrmPagoServicios frm = new FrmPagoServicios(
                cuentaOrigenID,
                monto,
                descripcion,
                0,
                empleadoID,    // ✅ PASAR EMPLEADO
                sucursalID))   // ✅ PASAR SUCURSAL
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("✅ Pago de servicios completado", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarCuentasOrigen();
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMonto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void FrmRealizarTransaccion_Load(object sender, EventArgs e)
        {
            // Inicialización ya se hace en el constructor
        }
    }
}