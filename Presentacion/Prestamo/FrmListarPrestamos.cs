using Datos;
using Logica.Cuentas;
using Logica.Prestamos;
using Logica.TipoPrestamos;
using Logica.Transacciones;
using Logica.Usuarios;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Prestamos
{
    public partial class FrmListarPrestamos : Form
    {
        private readonly PrestamoLN _prestamoLN = new PrestamoLN();
        private readonly TipoPrestamoLN _tipoPrestamoLN = new TipoPrestamoLN();
        private readonly ClienteLN _clienteLN = new ClienteLN();
        private readonly CuentaLN _cuentaLN = new CuentaLN();
        private readonly TransaccionesLN _transaccionLN = new TransaccionesLN();

        public FrmListarPrestamos()
        {
            InitializeComponent();
            ConfigurarHoverButtons();
            CargarTiposPrestamo();
            CargarEstadosPrestamo();
        }

        private void FrmListarPrestamos_Load(object sender, EventArgs e)
        {
            CargarPrestamos();
            ActualizarEstadisticas();
        }
        private void ConfigurarHoverButtons()
        {
            // Botones outline con hover effect
            foreach (var btn in new[] { btnVerDetalles, btnGenerarCuotas, btnGestionarTipos, btnLimpiarFiltros })
            {
                btn.MouseEnter += (s, e) =>
                {
                    btn.BackColor = Presentacion.Utilidades.BankTheme.Gray50;
                    btn.ForeColor = Presentacion.Utilidades.BankTheme.Primary;
                    btn.FlatAppearance.BorderColor = Presentacion.Utilidades.BankTheme.Primary;
                };
                btn.MouseLeave += (s, e) =>
                {
                    btn.BackColor = System.Drawing.Color.White;
                    btn.ForeColor = Presentacion.Utilidades.BankTheme.Gray700;
                    btn.FlatAppearance.BorderColor = Presentacion.Utilidades.BankTheme.Gray300;
                };
            }

            // Hover para botones de color
            btnNuevoPrestamo.MouseEnter += (s, e) => btnNuevoPrestamo.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            btnNuevoPrestamo.MouseLeave += (s, e) => btnNuevoPrestamo.BackColor = Presentacion.Utilidades.BankTheme.Success;

            btnAprobarPrestamo.MouseEnter += (s, e) => btnAprobarPrestamo.BackColor = Presentacion.Utilidades.BankTheme.PrimaryDark;
            btnAprobarPrestamo.MouseLeave += (s, e) => btnAprobarPrestamo.BackColor = Presentacion.Utilidades.BankTheme.Primary;

            btnRechazarPrestamo.MouseEnter += (s, e) => btnRechazarPrestamo.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnRechazarPrestamo.MouseLeave += (s, e) => btnRechazarPrestamo.BackColor = Presentacion.Utilidades.BankTheme.Danger;

            btnPagarCuota.MouseEnter += (s, e) => btnPagarCuota.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            btnPagarCuota.MouseLeave += (s, e) => btnPagarCuota.BackColor = Presentacion.Utilidades.BankTheme.Warning;

            btnBuscar.MouseEnter += (s, e) => btnBuscar.BackColor = Presentacion.Utilidades.BankTheme.PrimaryDark;
            btnBuscar.MouseLeave += (s, e) => btnBuscar.BackColor = Presentacion.Utilidades.BankTheme.Primary;
        }
        #region Configuración Inicial

        private void CargarTiposPrestamo()
        {
            try
            {
                
                var tipos = _tipoPrestamoLN.GetTiposPrestamoActivos();

                if (tipos != null && tipos.Any())
                {
                    var tiposConTodos = tipos.ToList();
                    tiposConTodos.Insert(0, new TipoPrestamo { TipoPrestamoID = 0, Nombre = "Todos" });

                    cmbFiltroTipoPrestamo.DataSource = tiposConTodos;
                    cmbFiltroTipoPrestamo.DisplayMember = "Nombre";
                    cmbFiltroTipoPrestamo.ValueMember = "TipoPrestamoID";
                    cmbFiltroTipoPrestamo.SelectedIndex = 0;
                }
                else
                {
                    cmbFiltroTipoPrestamo.DataSource = null;
                    cmbFiltroTipoPrestamo.Items.Clear();
                    cmbFiltroTipoPrestamo.Items.Add("Todos");
                    cmbFiltroTipoPrestamo.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tipos de préstamo: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbFiltroTipoPrestamo.Items.Clear();
                cmbFiltroTipoPrestamo.Items.Add("Todos");
                cmbFiltroTipoPrestamo.SelectedIndex = 0;
            }
        }

        private void CargarEstadosPrestamo()
        {
            var estados = new[] { "Todos", "Pendiente", "Aprobado", "Rechazado", "Activo", "Pagado", "Vencido", "Desembolsado" };
            cmbFiltroEstado.Items.AddRange(estados);
            cmbFiltroEstado.SelectedIndex = 0;
        }

        #endregion

        #region Carga de Datos

        private void CargarPrestamos()
        {
            try
            {
                int? clienteID = ObtenerClienteID();
                int? tipoPrestamoID = ObtenerTipoPrestamoID();
                string estado = ObtenerEstado();
                var (fechaDesde, fechaHasta) = ObtenerRangoFechas();

                var prestamos = _prestamoLN.ListarPrestamosFiltro(clienteID, tipoPrestamoID, estado, fechaDesde, fechaHasta);
                dgvPrestamos.DataSource = prestamos;

                if (!prestamos.Any())
                    MessageBox.Show("No se encontraron préstamos.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ActualizarEstadisticas();
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar préstamos", ex);
            }
        }
        private void ActualizarEstadisticas()
        {
            try
            {
                // Calcular desde las filas visibles del DataGridView
                if (dgvPrestamos.Rows.Count == 0)
                {
                    lblTotalPrestamos.Text = "0";
                    lblPendientes.Text = "0";
                    lblAprobados.Text = "0";
                    lblMontoTotal.Text = "$0.00";
                    return;
                }

                int totalPrestamos = 0;
                int pendientes = 0;
                int aprobados = 0;
                decimal montoTotal = 0;

                foreach (DataGridViewRow row in dgvPrestamos.Rows)
                {
                    if (row.IsNewRow) continue;

                    totalPrestamos++;

                    // Obtener Estado
                    string estado = row.Cells["Estado"].Value?.ToString() ?? "";

                    if (estado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase))
                        pendientes++;

                    if (estado.Equals("Aprobado", StringComparison.OrdinalIgnoreCase) ||
                        estado.Equals("Activo", StringComparison.OrdinalIgnoreCase) ||
                        estado.Equals("Desembolsado", StringComparison.OrdinalIgnoreCase))
                        aprobados++;

                    // Sumar MontoSolicitado
                    if (row.Cells["MontoSolicitado"].Value != null)
                    {
                        decimal monto = Convert.ToDecimal(row.Cells["MontoSolicitado"].Value);
                        montoTotal += monto;
                    }
                }

                // Actualizar labels
                lblTotalPrestamos.Text = totalPrestamos.ToString();
                lblPendientes.Text = pendientes.ToString();
                lblAprobados.Text = aprobados.ToString();
                lblMontoTotal.Text = montoTotal.ToString("C2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular estadísticas: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblTotalPrestamos.Text = "0";
                lblPendientes.Text = "0";
                lblAprobados.Text = "0";
                lblMontoTotal.Text = "$0.00";
            }
        }

        #endregion

        #region Obtención de Filtros

        private int? ObtenerClienteID()
        {
            if (string.IsNullOrWhiteSpace(txtFiltroClienteID.Text)) return null;

            if (int.TryParse(txtFiltroClienteID.Text, out int id))
                return id;

            MessageBox.Show("ID de Cliente no válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        private int? ObtenerTipoPrestamoID()
        {
            if (cmbFiltroTipoPrestamo.SelectedValue != null &&
                int.TryParse(cmbFiltroTipoPrestamo.SelectedValue.ToString(), out int tipoID) &&
                tipoID != 0)
                return tipoID;

            return null;
        }

        private string ObtenerEstado()
        {
            var estado = cmbFiltroEstado.SelectedItem?.ToString();
            return estado == "Todos" ? null : estado;
        }

        private (DateTime? desde, DateTime? hasta) ObtenerRangoFechas()
        {
            DateTime? desde = dtpFiltroFechaDesde.Checked ? dtpFiltroFechaDesde.Value.Date : (DateTime?)null;
            DateTime? hasta = dtpFiltroFechaHasta.Checked ? dtpFiltroFechaHasta.Value.Date.AddDays(1).AddMilliseconds(-1) : (DateTime?)null;
            return (desde, hasta);
        }

        #endregion

        #region Eventos de Botones

        private void btnBuscar_Click(object sender, EventArgs e) => CargarPrestamos();

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtFiltroClienteID.Clear();
            cmbFiltroTipoPrestamo.SelectedIndex = 0;
            cmbFiltroEstado.SelectedIndex = 0;
            dtpFiltroFechaDesde.Checked = false;
            dtpFiltroFechaHasta.Checked = false;
            CargarPrestamos();
        }

        private void btnNuevoPrestamo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmCrearPrestamo())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarPrestamos();
                    ActualizarEstadisticas();
                }
            }
        }

        private void btnAprobarPrestamo_Click(object sender, EventArgs e)
        {
            if (!ValidarSeleccion()) return;

            try
            {
                var (prestamoID, estado, monto) = ObtenerDatosSeleccion();

                if (estado != "Pendiente")
                {
                    MessageBox.Show("Solo se pueden aprobar préstamos pendientes.", "Advertencia");
                    return;
                }

                if (MessageBox.Show($"¿Aprobar préstamo {prestamoID} por {monto:C2}?",
                    "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                var prestamo = _prestamoLN.ObtenerPrestamoPorID(prestamoID);
                if (prestamo == null)
                {
                    MessageBox.Show("Préstamo no encontrado.", "Error");
                    return;
                }

                // VALIDACIÓN CRÍTICA: ClienteID
                if (prestamo.ClienteID <= 0)
                {
                    MessageBox.Show($"El préstamo no tiene ClienteID asignado.\n\nEjecute en SQL:\nUPDATE Prestamos SET ClienteID = ? WHERE PrestamoID = {prestamoID}", "Error");
                    return;
                }

                // Obtener cuenta
                var cuentas = _cuentaLN.GetCuentasByClienteID(prestamo.ClienteID);
                if (cuentas == null || !cuentas.Any())
                {
                    MessageBox.Show($"Cliente {prestamo.ClienteID} no tiene cuentas.\nCree una cuenta primero.", "Error");
                    return;
                }

                var cuenta = cuentas.First();

                // Tasa de interés
                decimal tasaInteres = 0.1125M;
                try
                {
                    var tipo = _tipoPrestamoLN.ObtenerTipoPrestamosPorID(prestamo.TipoPrestamo);
                    if (tipo?.TasaInteres > 0)
                        tasaInteres = (decimal)(tipo.TasaInteres.Value / 100);
                }
                catch { }

                // Aprobar
                if (!_prestamoLN.AprobarPrestamo(prestamoID, DateTime.Now, DateTime.Now.AddMonths(prestamo.PlazoMeses), tasaInteres, monto))
                {
                    MessageBox.Show("No se pudo aprobar.", "Error");
                    return;
                }

                // Transacción
                try
                {
                    _transaccionLN.InsertarTransaccion(4, cuenta.Id, monto, $"Desembolso Préstamo {prestamoID}", null, "Completada");
                }
                catch { }

                MessageBox.Show($"✅ Préstamo {prestamoID} aprobado\nMonto: {monto:C2}", "Éxito");
                CargarPrestamos();
                ActualizarEstadisticas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }
        private void btnRechazarPrestamo_Click(object sender, EventArgs e)
        {
            if (!ValidarSeleccion()) return;

            try
            {
                var (prestamoID, estado, monto) = ObtenerDatosSeleccion();

                if (estado != "Pendiente")
                {
                    MessageBox.Show("Solo se pueden rechazar préstamos en estado 'Pendiente'.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"¿Desea rechazar el préstamo ID: {prestamoID}?", "Confirmar Rechazo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (_prestamoLN.RechazarPrestamo(prestamoID))
                    {
                        MessageBox.Show("Préstamo rechazado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarPrestamos();
                        ActualizarEstadisticas();
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al rechazar préstamo", ex);
            }
        }

        private void btnPagarCuota_Click(object sender, EventArgs e)
        {
            if (!ValidarSeleccion()) return;

            try
            {
                int prestamoID = Convert.ToInt32(dgvPrestamos.SelectedRows[0].Cells["PrestamoID"].Value);

                using (var frm = new FrmPagarCuotaPrestamo(prestamoID))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CargarPrestamos();
                        ActualizarEstadisticas();
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al abrir pago de cuota", ex);
            }
        }

        private void btnVerDetalles_Click(object sender, EventArgs e)
        {
            if (!ValidarSeleccion()) return;

            try
            {
                int prestamoID = Convert.ToInt32(dgvPrestamos.SelectedRows[0].Cells["PrestamoID"].Value);
               
                using (var frm = new FrmDetallesPrestamo(prestamoID))
                 {
                     frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al ver detalles", ex);
            }
        }

        private void btnGestionarTipos_Click(object sender, EventArgs e)
        {
            
            using (var frm = new FrmTiposPrestamo())
             {
                if (frm.ShowDialog() == DialogResult.OK)
               {
                 CargarTiposPrestamo();
              }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e) => this.Close();

        #endregion

        #region Validaciones y Utilidades

        private bool ValidarSeleccion()
        {
            if (dgvPrestamos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione un préstamo de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private (int prestamoID, string estado, decimal monto) ObtenerDatosSeleccion()
        {
            var row = dgvPrestamos.SelectedRows[0];
            return (
                Convert.ToInt32(row.Cells["PrestamoID"].Value),
                row.Cells["Estado"].Value?.ToString() ?? "",
                Convert.ToDecimal(row.Cells["MontoSolicitado"].Value)
            );
        }

        private void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show($"{mensaje}:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvPrestamos_SelectionChanged(object sender, EventArgs e)
        {
            bool seleccionado = dgvPrestamos.SelectedRows.Count > 0;

            if (seleccionado)
            {
                try
                {
                    string estado = dgvPrestamos.SelectedRows[0].Cells["Estado"].Value?.ToString() ?? "";

                    btnVerDetalles.Enabled = true;
                    btnAprobarPrestamo.Enabled = estado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase);
                    btnRechazarPrestamo.Enabled = estado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase);
                    btnPagarCuota.Enabled = estado.Equals("Aprobado", StringComparison.OrdinalIgnoreCase) ||
                                           estado.Equals("Activo", StringComparison.OrdinalIgnoreCase) ||
                                           estado.Equals("Desembolsado", StringComparison.OrdinalIgnoreCase);

                    btnGenerarCuotas.Enabled = estado.Equals("Aprobado", StringComparison.OrdinalIgnoreCase) ||
                                               estado.Equals("Activo", StringComparison.OrdinalIgnoreCase) ||
                                               estado.Equals("Desembolsado", StringComparison.OrdinalIgnoreCase);
                }
                catch
                {
                    btnVerDetalles.Enabled = false;
                    btnAprobarPrestamo.Enabled = false;
                    btnRechazarPrestamo.Enabled = false;
                    btnPagarCuota.Enabled = false;
                    btnGenerarCuotas.Enabled = false;
                }
            }
            else
            {
                btnVerDetalles.Enabled = false;
                btnAprobarPrestamo.Enabled = false;
                btnRechazarPrestamo.Enabled = false;
                btnPagarCuota.Enabled = false;
                btnGenerarCuotas.Enabled = false;
            }
        }
        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frm = new Presentacion.Prestamos.FrmCrearPrestamo())
                {
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de crear préstamo: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerarCuotas_Click(object sender, EventArgs e)
        {
            if (!ValidarSeleccion()) return;

            try
            {
                int prestamoID = Convert.ToInt32(dgvPrestamos.SelectedRows[0].Cells["PrestamoID"].Value);
                string estado = dgvPrestamos.SelectedRows[0].Cells["Estado"].Value?.ToString() ?? "";

                if (estado != "Aprobado" && estado != "Activo" && estado != "Desembolsado")
                {
                    MessageBox.Show($"Solo se pueden generar cuotas para préstamos Aprobados, Activos o Desembolsados.\nEstado actual: {estado}",
                                   "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var resultado = MessageBox.Show(
                    $"¿Desea generar/regenerar el plan de pagos para el préstamo ID: {prestamoID}?\n\n" +
                    "Esto eliminará las cuotas existentes (si las hay) y creará nuevas.",
                    "Confirmar Generación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado != DialogResult.Yes)
                    return;

                bool exito = _prestamoLN.GenerarCuotasPrestamo(prestamoID);

                if (exito)
                {
                    MessageBox.Show("✅ Plan de pagos generado exitosamente.", "Éxito",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se pudo generar el plan de pagos.", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al generar cuotas", ex);
            }
        }
        private void panelEstadisticas_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}