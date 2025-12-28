using Logica.Sistema;
using Presentacion.Utilidades;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Sistema
{
    public partial class FrmLogTransaccionesLista : Form
    {
        private LogTransaccionesLN logicaLog;

        public FrmLogTransaccionesLista()
        {
            InitializeComponent();
            logicaLog = new LogTransaccionesLN();
            AplicarEstilos();
        }

        private void AplicarEstilos()
        {
            // Aplicar estilos a botones
            BankTheme.EstilarBotonPrimario(btnBuscar);
            BankTheme.EstilarBotonOutline(btnLimpiar);
            BankTheme.EstilarBotonSuccess(btnExportarExcel);
            BankTheme.EstilarBotonWarning(btnExportarPDF);
            BankTheme.EstilarBotonOutline(btnCerrar);

            // Aplicar estilos a controles
            BankTheme.EstilarTextBox(txtUsuario);
          //  BankTheme.EstilarTextBox(txtCuentaID);
            BankTheme.EstilarComboBox(cboTipoOperacion);
            BankTheme.EstilarComboBox(cboCanal);
            BankTheme.EstilarDataGridView(dgvLogs);

            // Configurar valores iniciales
            cboTipoOperacion.SelectedIndex = 0;
            cboCanal.SelectedIndex = 0;
        }

        private void FrmLogTransaccionesLista_Load(object sender, EventArgs e)
        {
            dtpFechaInicio.Value = DateTime.Now.AddMonths(-1);
            dtpFechaFin.Value = DateTime.Now;
            CargarLogs();
        }

        private void CargarLogs()
        {
            try
            {
                var listaLogs = logicaLog.ListarTodosLosLogs();
                dgvLogs.DataSource = null;
                dgvLogs.DataSource = listaLogs;
              
                ActualizarEstadisticas(listaLogs);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar logs: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método mejorado para ActualizarEstadisticas en FrmLogTransaccionesLista
        private void ActualizarEstadisticas(dynamic lista)
        {
            if (lista == null)
            {
                lblStat1Valor.Text = "0";
                lblStat2Valor.Text = "0";
                lblStat3Valor.Text = "0";
                lblStat4Valor.Text = "0";
                lblTotalLogs.Text = "Total: 0 registros";
                lblTotalRegistros.Text = "0 registros";
                return;
            }

            var logs = lista as System.Collections.IEnumerable;
            if (logs == null)
            {
                lblStat1Valor.Text = "0";
                lblStat2Valor.Text = "0";
                lblStat3Valor.Text = "0";
                lblStat4Valor.Text = "0";
                lblTotalLogs.Text = "Total: 0 registros";
                lblTotalRegistros.Text = "0 registros";
                return;
            }

            // Convertir a lista para evitar múltiples enumeraciones
            var listaLogs = logs.Cast<dynamic>().ToList();
            int total = listaLogs.Count;

            // Contar logs de HOY
            DateTime hoy = DateTime.Now.Date;
            int logsHoy = listaLogs.Count(l =>
            {
                DateTime? fechaLog = l.FechaLog as DateTime?;
                return fechaLog.HasValue && fechaLog.Value.Date == hoy;
            });

            // Contar logs de ESTA SEMANA (de lunes a domingo)
            DateTime inicioSemana = hoy.AddDays(-(int)hoy.DayOfWeek + (hoy.DayOfWeek == DayOfWeek.Sunday ? -6 : 1));
            DateTime finSemana = inicioSemana.AddDays(7);
            int logsSemana = listaLogs.Count(l =>
            {
                DateTime? fechaLog = l.FechaLog as DateTime?;
                return fechaLog.HasValue && fechaLog.Value.Date >= inicioSemana && fechaLog.Value.Date < finSemana;
            });

            // Contar logs de ESTE MES
            int mesActual = DateTime.Now.Month;
            int añoActual = DateTime.Now.Year;
            int logsMes = listaLogs.Count(l =>
            {
                DateTime? fechaLog = l.FechaLog as DateTime?;
                return fechaLog.HasValue && fechaLog.Value.Month == mesActual && fechaLog.Value.Year == añoActual;
            });

            // Actualizar las etiquetas
            lblStat1Valor.Text = total.ToString();
            lblStat2Valor.Text = logsHoy.ToString();
            lblStat3Valor.Text = logsSemana.ToString();
            lblStat4Valor.Text = logsMes.ToString();

            lblTotalLogs.Text = $"Total: {total} registros";
            lblTotalRegistros.Text = $"{total} registros";
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? fechaInicio = chkFiltroFecha.Checked ? dtpFechaInicio.Value : (DateTime?)null;
                DateTime? fechaFin = chkFiltroFecha.Checked ? dtpFechaFin.Value : (DateTime?)null;
                string usuario = string.IsNullOrWhiteSpace(txtUsuario.Text) ? null : txtUsuario.Text;
                string tipoOperacion = cboTipoOperacion.SelectedIndex > 0 ? cboTipoOperacion.Text : null;

                var listaFiltrada = logicaLog.ListarLogsConFiltro(fechaInicio, fechaFin, usuario, tipoOperacion);
                dgvLogs.DataSource = null;
                dgvLogs.DataSource = listaFiltrada;
                ActualizarEstadisticas(listaFiltrada);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            chkFiltroFecha.Checked = false;
            txtUsuario.Clear();
            //txtCuentaID.Clear();
            cboTipoOperacion.SelectedIndex = 0;
            cboCanal.SelectedIndex = 0;
            dtpFechaInicio.Value = DateTime.Now.AddMonths(-1);
            dtpFechaFin.Value = DateTime.Now;
            CargarLogs();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Función de exportación en desarrollo", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Método para pintar el borde izquierdo de las tarjetas
        private void PaintStatCard(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;

            using (SolidBrush brush = new SolidBrush(BankTheme.Primary))
            {
                e.Graphics.FillRectangle(brush, 0, 0, 4, panel.Height);
            }
        }
    }
}