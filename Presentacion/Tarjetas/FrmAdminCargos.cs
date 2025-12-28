using Logica.Tarjetas;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Tarjetas
{
    public partial class FrmAdminCargos : Form
    {
        private TarjetaLN _tarjetaLN = new TarjetaLN();

        public FrmAdminCargos()
        {
            InitializeComponent();
        }

        private void FrmAdminCargos_Load(object sender, EventArgs e)
        {
            ConfigurarFiltros();
            CargarCargos();
        }

        private void ConfigurarFiltros()
        {
            cmbEstado.Items.AddRange(new[] { "Todos", "Pendiente", "Pagado", "Vencido" });
            cmbEstado.SelectedIndex = 0;
        }

        private void CargarCargos()
        {
            try
            {
                string estado = cmbEstado.Text == "Todos" ? null : cmbEstado.Text;

                var cargos = _tarjetaLN.ListarCargosTarjeta(null, estado);

                dgvCargos.DataSource = cargos;

                if (dgvCargos.Columns.Count > 0)
                {
                    foreach (var col in new[] { "TarjetaID", "CuentaPagoID", "EmpleadoID", "SucursalID" })
                        if (dgvCargos.Columns[col] != null) dgvCargos.Columns[col].Visible = false;
                }

                ActualizarEstadisticas(cargos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadisticas(dynamic cargos)
        {
            try
            {
                var lista = cargos as System.Collections.Generic.List<Entidades.Tarjetas.CargoTarjeta>;

                lblTotalCargos.Text = lista.Count.ToString();
                lblPendientes.Text = lista.Count(c => c.Estado == "Pendiente").ToString();
                lblPagados.Text = lista.Count(c => c.Estado == "Pagado").ToString();
                lblMontoPendiente.Text = lista.Where(c => c.Estado == "Pendiente").Sum(c => c.MontoCargo).ToString("C2");
            }
            catch { }
        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarCargos();
        }

        private void btnGenerarCargosMensuales_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Generar cargos mensuales para todas las tarjetas activas?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var tarjetas = _tarjetaLN.ShowTarjetaFiltro("").Where(t => t.Estado == "Activa" || t.Estado == "Activo");
                int generados = 0;

                foreach (var tarjeta in tarjetas)
                {
                    try
                    {
                        if (_tarjetaLN.GenerarCargoMensualAutomatico(tarjeta.Id))
                            generados++;
                    }
                    catch { }
                }

                MessageBox.Show($"✅ {generados} cargos generados", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarCargos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarCargos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}