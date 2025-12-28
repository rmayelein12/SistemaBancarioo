using Logica.Cuentas;
using Logica.Transacciones;
using Presentacion.Transacciones;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Tu.Namespace.Formularios
{
    public partial class FrmAdminTransacciones : Form
    {
        private TransaccionesLN transaccionesLN;
        private CuentaLN cuentaLN;

        public FrmAdminTransacciones()
        {
            InitializeComponent();
            transaccionesLN = new TransaccionesLN();
            cuentaLN = new CuentaLN();
        }

        private void InicializarFormulario()
        {
            // Configurar fechas
            dtpFechaInicio.Value = DateTime.Today.AddDays(-30);
            dtpFechaFin.Value = DateTime.Today;
            dtpFechaInicio.Enabled = false;
            dtpFechaFin.Enabled = false;

            // Configurar ComboBox Estado
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new string[] { "Todos", "Pendiente", "Completada", "Cancelada" });
            cmbEstado.SelectedIndex = 0;

            // Configurar cantidad de registros
            nudCantidadRegistros.Minimum = 10;
            nudCantidadRegistros.Maximum = 5000;
            nudCantidadRegistros.Value = 100;

            // Configurar checkbox
            chkFiltroFecha.Checked = false;

            // Configurar label
            lblTotalRegistros.Text = "Total de registros: 0";
        }

        // OPCIÓN 1: Por ID (más corta posible)
        private void CargarTiposTransaccionFiltro()
        {
            try
            {
                var tipos = new TipoTransaccionesLN().GetTiposTransaccionesActivos();
                var lista = tipos.Select(t => new { TipoTransaccionID = t.Id, Nombre = t.Nombre })
                                 .Prepend(new { TipoTransaccionID = 0, Nombre = "Todos" })
                                 .ToList();

                cmbTipoTransaccionFiltro.DataSource = lista;
                cmbTipoTransaccionFiltro.DisplayMember = "Nombre";
                cmbTipoTransaccionFiltro.ValueMember = "TipoTransaccionID";
                cmbTipoTransaccionFiltro.SelectedIndex = 0;
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        private void CargarNumerosCuentaFiltro()
        {
            try
            {
                cmbNumeroCuenta.DataSource = cuentaLN.ShowCuenta("")
                    .Select(c => c.NumeroCuenta)
                    .Where(num => !string.IsNullOrEmpty(num))
                    .Prepend("Todas")
                    .ToList();

                cmbNumeroCuenta.SelectedIndex = 0;
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        // Método para obtener el número de cuenta seleccionado
        private string ObtenerNumeroCuentaSeleccionado()
        {
            return cmbNumeroCuenta.Text == "Todas" ? null : cmbNumeroCuenta.Text;
        }

        // ✅ NUEVOS MÉTODOS PARA ESTADÍSTICAS
        private void ActualizarEstadisticas()
        {
            try
            {
                // Obtener transacciones con los filtros actuales para estadísticas más precisas
                DateTime? fechaDesde = chkFiltroFecha.Checked ? (DateTime?)dtpFechaInicio.Value.Date : null;
                DateTime? fechaHasta = chkFiltroFecha.Checked ? (DateTime?)dtpFechaFin.Value.Date.AddDays(1).AddSeconds(-1) : null;

                int? tipoTransaccionID = null;
                if (cmbTipoTransaccionFiltro.SelectedValue != null)
                {
                    int valor = Convert.ToInt32(cmbTipoTransaccionFiltro.SelectedValue);
                    tipoTransaccionID = valor == 0 ? null : (int?)valor;
                }

                string estado = cmbEstado.Text == "Todos" ? null : cmbEstado.Text;
                string numeroCuenta = ObtenerNumeroCuentaSeleccionado();

                // Obtener transacciones con un límite alto para estadísticas completas
                var todasTransacciones = transaccionesLN.ListarTodasLasTransacciones(
                    fechaDesde, fechaHasta, tipoTransaccionID, estado, numeroCuenta, 10000);

                // Calcular estadísticas
                int totalRegistros = todasTransacciones?.Count ?? 0;
                decimal montoTotal = 0;

                if (todasTransacciones != null && todasTransacciones.Any())
                {
                    // Sumar solo transacciones completadas para el monto total
                    montoTotal = todasTransacciones
                        .Where(t => t.Estado == "Completada")
                        .Sum(t => t.MontoTotal);
                }

                // Transacciones de hoy (sin filtros de fecha para esta estadística)
                var hoy = DateTime.Today;
                var transaccionesHoy = transaccionesLN.ListarTodasLasTransacciones(
                    hoy, hoy.AddDays(1).AddSeconds(-1), null, null, null, 1000);
                int cantidadHoy = transaccionesHoy?.Count ?? 0;

                // Actualizar labels manteniendo el color blanco original
                lblStatValue1.Text = totalRegistros.ToString("N0");
                lblStatValue1.ForeColor = System.Drawing.Color.White;

                lblStatValue2.Text = montoTotal.ToString("C2");
                lblStatValue2.ForeColor = System.Drawing.Color.White;

                lblStatValue3.Text = cantidadHoy.ToString("N0");
                lblStatValue3.ForeColor = System.Drawing.Color.White;
            }
            catch (Exception )
            {
                lblStatValue1.Text = "0";
                lblStatValue1.ForeColor = System.Drawing.Color.White;

                lblStatValue2.Text = "€ 0.00";
                lblStatValue2.ForeColor = System.Drawing.Color.White;

                lblStatValue3.Text = "0";
                lblStatValue3.ForeColor = System.Drawing.Color.White;
            }
        }

        // ✅ MÉTODO MODIFICADO: Actualizar el método CargarTodasLasTransacciones para incluir estadísticas
        private void CargarTodasLasTransacciones()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                // Obtener filtros
                DateTime? fechaDesde = chkFiltroFecha.Checked ? (DateTime?)dtpFechaInicio.Value.Date : null;
                DateTime? fechaHasta = chkFiltroFecha.Checked ? (DateTime?)dtpFechaFin.Value.Date.AddDays(1).AddSeconds(-1) : null;

                int? tipoTransaccionID = null;
                if (cmbTipoTransaccionFiltro.SelectedValue != null)
                {
                    int valor = Convert.ToInt32(cmbTipoTransaccionFiltro.SelectedValue);
                    tipoTransaccionID = valor == 0 ? null : (int?)valor;
                }

                string estado = cmbEstado.Text == "Todos" ? null : cmbEstado.Text;
                string numeroCuenta = ObtenerNumeroCuentaSeleccionado();
                int limite = (int)nudCantidadRegistros.Value;

                // ✅ CORRECCIÓN: Usar la sobrecarga correcta
                var transacciones = transaccionesLN.ListarTodasLasTransacciones(
                    fechaDesde, fechaHasta, tipoTransaccionID, estado, (string)numeroCuenta, limite);

                dgvTransacciones.DataSource = null;
                dgvTransacciones.DataSource = transacciones;
                ConfigurarColumnas();
                int total = transacciones?.Count ?? 0;
                lblTotalRegistros.Text = $"Total de registros: {total}";
                lblTotalRegistros.ForeColor = total == 0 ? System.Drawing.Color.Red : System.Drawing.Color.Green;

                // ✅ AGREGAR: Actualizar estadísticas después de cargar los datos
                ActualizarEstadisticas();
            }
            catch (Exception )
            {
                // MessageBox.Show($"Error al cargar transacciones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvTransacciones.Columns.Count == 0) return;

            try
            {
                ConfigurarColumna("TransaccionID", "ID", 60);
                ConfigurarColumna("NumeroCuentaOrigen", "Cuenta Origen", 120);
                ConfigurarColumna("CuentaDestinoNumeroCuenta", "Cuenta Destino", 120);
                ConfigurarColumna("Cliente", "Cliente", 150);
                ConfigurarColumna("TipoTransaccionNombre", "Tipo Transacción", 120);
                ConfigurarColumnaFecha("FechaTransaccion", "Fecha", 140);
                ConfigurarColumnaMoneda("Monto", "Monto", 100);
                ConfigurarColumnaMoneda("MontoTotal", "Monto Total", 100);
                ConfigurarColumna("NumeroReferencia", "Núm. Referencia", 120);
                ConfigurarColumna("Estado", "Estado", 80);
                ConfigurarColumna("Descripcion", "Descripción", 150);
                ConfigurarColumna("NombreEmpleado", "Empleado", 150);
                ConfigurarColumna("NombreSucursal", "Sucursal", 100);
                ConfigurarColumna("Canal", "Canal", 80);

                // Ocultar columnas que ya no necesitas o son redundantes
                OcultarColumna("CuentaID");
                OcultarColumna("TipoTransaccionID");
                OcultarColumna("CuentaDestinoID");
                OcultarColumna("SucursalID");
                OcultarColumna("EmpleadoID");

                dgvTransacciones.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);
            }
            catch { }
        }

        private void ConfigurarColumna(string nombre, string titulo, int ancho)
        {
            if (dgvTransacciones.Columns[nombre] != null)
            {
                dgvTransacciones.Columns[nombre].HeaderText = titulo;
                dgvTransacciones.Columns[nombre].Width = ancho;
            }
        }

        private void ConfigurarColumnaFecha(string nombre, string titulo, int ancho)
        {
            if (dgvTransacciones.Columns[nombre] != null)
            {
                dgvTransacciones.Columns[nombre].HeaderText = titulo;
                dgvTransacciones.Columns[nombre].Width = ancho;
                dgvTransacciones.Columns[nombre].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
        }

        private void ConfigurarColumnaMoneda(string nombre, string titulo, int ancho)
        {
            if (dgvTransacciones.Columns[nombre] != null)
            {
                dgvTransacciones.Columns[nombre].HeaderText = titulo;
                dgvTransacciones.Columns[nombre].Width = ancho;
                dgvTransacciones.Columns[nombre].DefaultCellStyle.Format = "C2";
                dgvTransacciones.Columns[nombre].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void OcultarColumna(string nombre)
        {
            if (dgvTransacciones.Columns[nombre] != null)
                dgvTransacciones.Columns[nombre].Visible = false;
        }

        // EVENTOS DE BOTONES
        private void btnConsultarHistorial_Click(object sender, EventArgs e)
        {
            CargarTodasLasTransacciones();
        }

        private void btnLimpiarFiltro_Click(object sender, EventArgs e)
        {
            try
            {
                cmbTipoTransaccionFiltro.SelectedIndex = 0;
                cmbEstado.SelectedIndex = 0;
                cmbNumeroCuenta.SelectedIndex = 0; // ✅ AGREGAR: Limpiar filtro de cuenta
                chkFiltroFecha.Checked = false;
                nudCantidadRegistros.Value = 100;
                dtpFechaInicio.Value = DateTime.Today.AddDays(-30);
                dtpFechaFin.Value = DateTime.Today;
                dtpFechaInicio.Enabled = false;
                dtpFechaFin.Enabled = false;

                CargarTodasLasTransacciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al limpiar filtros: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Eventos para refrescar automáticamente al cambiar filtros
        private void cmbTipoTransaccionFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarTodasLasTransacciones();
        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarTodasLasTransacciones();
        }

        private void cmbNumeroCuenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarTodasLasTransacciones();
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Función de exportar Excel pendiente de implementar",
                          "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRealizarTransaccion_Click(object sender, EventArgs e)
        {
            try
            {
                FrmRealizarTransaccion frm = new FrmRealizarTransaccion();
                frm.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ MÉTODO MODIFICADO: Cargar estadísticas al inicializar el formulario
        private void FrmAdminTransacciones_Load(object sender, EventArgs e)
        {
            try
            {
                InicializarFormulario();
                ConfigurarIconosEstadisticas();
                CargarTiposTransaccionFiltro();
                CargarNumerosCuentaFiltro();
                CargarTodasLasTransacciones(); // Esto ya incluye ActualizarEstadisticas()
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpFechaFin_ValueChanged_1(object sender, EventArgs e)
        {
            if (dtpFechaFin.Value < dtpFechaInicio.Value)
                dtpFechaInicio.Value = dtpFechaFin.Value;

            // ✅ AGREGAR: Actualizar datos cuando cambie la fecha
            if (chkFiltroFecha.Checked)
                CargarTodasLasTransacciones();
        }

        private void dtpFechaInicio_ValueChanged_1(object sender, EventArgs e)
        {
            if (dtpFechaInicio.Value > dtpFechaFin.Value)
                dtpFechaFin.Value = dtpFechaInicio.Value;

            // ✅ AGREGAR: Actualizar datos cuando cambie la fecha
            if (chkFiltroFecha.Checked)
                CargarTodasLasTransacciones();
        }

        private void chkFiltroFecha_CheckedChanged_1(object sender, EventArgs e)
        {
            dtpFechaInicio.Enabled = chkFiltroFecha.Checked;
            dtpFechaFin.Enabled = chkFiltroFecha.Checked;

            // ✅ AGREGAR: Actualizar datos cuando se active/desactive el filtro de fecha
            CargarTodasLasTransacciones();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGestionTipos_Click(object sender, EventArgs e)
        {
           
        }
        // Agregar este método en tu clase FrmAdminTransacciones
     
        private void ConfigurarIconosEstadisticas()
        {
            var datos = new[]
            {
        (picStatIcon1, "📊"),
        (picStatIcon2, "💵"),
        (picStatIcon3, "⏰")
    };

            foreach (var (pic, e) in datos)
            {
                var bmp = new Bitmap(48, 48);
                var g = Graphics.FromImage(bmp);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Fondo circular semitransparente blanco
                g.FillEllipse(new SolidBrush(Color.FromArgb(40, Color.White)), 4, 4, 40, 40);
                g.DrawEllipse(new Pen(Color.White, 2), 4, 4, 40, 40);

                // Emoji en blanco
                 var f = new Font("Segoe UI Emoji", 22);
                var sz = g.MeasureString(e, f);
                g.DrawString(e, f, Brushes.White, (48 - sz.Width) / 2, (48 - sz.Height) / 2);

                pic.Image = bmp;
                pic.SizeMode = PictureBoxSizeMode.CenterImage;
                pic.BackColor = Color.Transparent;
            }
        }
        private void pnlStats_Paint(object sender, PaintEventArgs e)
        {
            // Método para eventos de paint del panel si es necesario
        }

        // ✅ MÉTODO ADICIONAL: Refrescar estadísticas manualmente si es necesario
        public void RefrescarEstadisticas()
        {
            ActualizarEstadisticas();
        }

        private void pnlActions_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmAdminServiciosPago frm = new FrmAdminServiciosPago();
            frm.Visible = true;
        }
    }
}