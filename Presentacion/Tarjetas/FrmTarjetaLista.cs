using Entidades.Tarjetas;
using Logica.Facturacion;
using Logica.Tarjetas;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Tarjetas
{
    public partial class FrmTarjetaLista : Form
    {
        private TarjetaLN logicaTarjeta = new TarjetaLN();

        public FrmTarjetaLista()
        {
            InitializeComponent();
            dgvTarjetas.CellFormatting += DgvTarjetas_CellFormatting;
        }

        private void FrmTarjetaLista_Load(object sender, EventArgs e)
        {
            CargarTarjetas();
            this.WindowState = FormWindowState.Maximized;
        }

        private void CargarTarjetas()
        {
            try
            {
                var tarjetas = logicaTarjeta.ShowTarjetaFiltro("");
                dgvTarjetas.DataSource = tarjetas;
                ActualizarEstadisticas(tarjetas);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvTarjetas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;
            var colName = dgvTarjetas.Columns[e.ColumnIndex].Name;

            // Ocultar PIN y CVV
            if (colName == "Pin" && !string.IsNullOrEmpty(e.Value.ToString()))
            {
                e.Value = "●●●●";
                e.CellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
                e.CellStyle.ForeColor = Color.Gray;
                e.FormattingApplied = true;
            }
            else if (colName == "Cvv" && !string.IsNullOrEmpty(e.Value.ToString()))
            {
                e.Value = "●●●";
                e.CellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
                e.CellStyle.ForeColor = Color.Gray;
                e.FormattingApplied = true;
            }
            // Colorear estados
            else if (colName == "Estado")
            {
                var estado = e.Value.ToString();
                e.CellStyle.Font = new Font(dgvTarjetas.Font, FontStyle.Bold);
                switch (estado)
                {
                    case "Activo":
                        e.CellStyle.BackColor = Color.FromArgb(220, 255, 220);
                        e.CellStyle.ForeColor = Color.FromArgb(0, 120, 0);
                        break;
                    case "Bloqueado":
                        e.CellStyle.BackColor = Color.FromArgb(255, 220, 220);
                        e.CellStyle.ForeColor = Color.FromArgb(180, 0, 0);
                        break;
                    case "Inactivo":
                        e.CellStyle.BackColor = Color.FromArgb(240, 240, 240);
                        e.CellStyle.ForeColor = Color.Gray;
                        break;
                }
                e.FormattingApplied = true;
            }
            // Mostrar nombre del tipo de tarjeta
            else if (colName == "TipoTarjeta")
            {
                try
                {
                    var tipo = Convert.ToInt32(e.Value);
                    var tipoTarjeta = new TipoTarjetaLN().ShowTipoTarjetaFiltro("").FirstOrDefault(t => t.Id == tipo);
                    if (tipoTarjeta != null)
                    {
                        e.Value = tipoTarjeta.Nombre;
                        e.CellStyle.Font = new Font(dgvTarjetas.Font, FontStyle.Bold);
                        e.CellStyle.ForeColor = tipo == 1 ? Color.FromArgb(0, 100, 200) : Color.FromArgb(200, 100, 0);
                        e.FormattingApplied = true;
                    }
                }
                catch { }
            }
            // Formatear número de tarjeta
            else if (colName == "NumeroTarjeta")
            {
                var numero = e.Value.ToString();
                if (!string.IsNullOrEmpty(numero) && numero.Length == 16)
                {
                    e.Value = $"{numero.Substring(0, 4)} •••• •••• {numero.Substring(12, 4)}";
                    e.CellStyle.Font = new Font("Consolas", 10);
                    e.FormattingApplied = true;
                }
            }
        }

        private void ActualizarEstadisticas(dynamic tarjetas)
        {
            if (tarjetas == null)
            {
                lblTotalValue.Text = lblActivasValue.Text = lblBloqueadasValue.Text = "0";
                lblCreditoValue.Text = "$0.00";
                return;
            }

            var lista = tarjetas as System.Collections.IEnumerable;
            lblTotalValue.Text = (lista?.Cast<object>().Count() ?? 0).ToString();
            lblActivasValue.Text = (lista?.Cast<dynamic>().Count(t => t.Estado == "Activo") ?? 0).ToString();
            lblBloqueadasValue.Text = (lista?.Cast<dynamic>().Count(t => t.Estado == "Bloqueado") ?? 0).ToString();
            lblCreditoValue.Text = (lista?.Cast<dynamic>().Sum(t => (decimal)t.LimiteDisponible) ?? 0).ToString("C2");
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmTarjeta())
                if (frm.ShowDialog() == DialogResult.OK) CargarTarjetas();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvTarjetas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una tarjeta", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var frm = new FrmTarjeta(dgvTarjetas.SelectedRows[0].DataBoundItem as Tarjeta))
                if (frm.ShowDialog() == DialogResult.OK) CargarTarjetas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTarjetas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una tarjeta", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Eliminar tarjeta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    logicaTarjeta.DeleteTarjeta(dgvTarjetas.SelectedRows[0].DataBoundItem as Tarjeta);
                    MessageBox.Show("Eliminada", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarTarjetas();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPagarCargo_Click(object sender, EventArgs e)
        {
            if (dgvTarjetas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una tarjeta", "Aviso");
                return;
            }

            var tarjeta = (Entidades.Tarjetas.Tarjeta)dgvTarjetas.SelectedRows[0].DataBoundItem;

            using (var frm = new FrmPagarCargoTarjeta(tarjeta.Id))
            {
                frm.ShowDialog();
                CargarTarjetas();
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            try
            {
                var tarjetasActivas = logicaTarjeta.ShowTarjetaFiltro("").Where(t => t.Estado == "Activo");
                int cargos = 0;
                foreach (var tarjeta in tarjetasActivas)
                {
                    try
                    {
                        if (logicaTarjeta.GenerarCargoMensualAutomatico(tarjeta.Id)) cargos++;
                    }
                    catch { }
                }
                MessageBox.Show($"{cargos} cargos generados", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e) => new FrmTipoTarjetaLista().Show();
        private void dgvTarjetas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnEditar_Click(sender, e);
        }
    }
}