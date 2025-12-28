// FrmTipoTarjetaLista.cs
using System;
using System.Linq;
using System.Windows.Forms;
using Entidades.Tarjetas;
using Logica.Facturacion;

namespace Presentacion.Tarjetas
{
    public partial class FrmTipoTarjetaLista : Form
    {
        private TipoTarjetaLN logicaTipoTarjeta;

        public FrmTipoTarjetaLista()
        {
            InitializeComponent();
            logicaTipoTarjeta = new TipoTarjetaLN();
        }

        private void FrmTipoTarjetaLista_Load(object sender, EventArgs e)
        {
            CargarTiposTarjeta();
        }

        private void CargarTiposTarjeta()
        {
            try
            {
                var listaTipos = logicaTipoTarjeta.ShowTipoTarjetaFiltro("");
                dgvTiposTarjeta.DataSource = null;
                dgvTiposTarjeta.DataSource = listaTipos;
                ActualizarEstadisticas(listaTipos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tipos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadisticas(dynamic lista)
        {
            if (lista == null)
            {
                lblTotalValue.Text = lblActivosValue.Text = lblInactivosValue.Text = "0";
                return;
            }

            var tipos = lista as System.Collections.IEnumerable;
            int total = tipos?.Cast<object>().Count() ?? 0;
            int activos = tipos?.Cast<dynamic>().Count(t => t.Activo) ?? 0;
            int inactivos = total - activos;

            lblTotalValue.Text = total.ToString();
            lblActivosValue.Text = activos.ToString();
            lblInactivosValue.Text = inactivos.ToString();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frm = new FrmEditTipoTarjeta())
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CargarTiposTarjeta();
                        MessageBox.Show("Tipo de tarjeta creado exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTiposTarjeta.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un tipo de tarjeta para editar", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TipoTarjeta tipo = dgvTiposTarjeta.SelectedRows[0].DataBoundItem as TipoTarjeta;
                using (var frm = new FrmEditTipoTarjeta(tipo))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CargarTiposTarjeta();
                        MessageBox.Show("Tipo de tarjeta actualizado exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTiposTarjeta.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un tipo de tarjeta para eliminar", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TipoTarjeta tipo = dgvTiposTarjeta.SelectedRows[0].DataBoundItem as TipoTarjeta;

                var resultado = MessageBox.Show(
                    $"¿Está seguro de eliminar el tipo de tarjeta?\n\n" +
                    $"Nombre: {tipo.Nombre}\n" +
                    $"Límite: {tipo.Limitecredito:C2}\n\n" +
                    "Esta acción no se puede deshacer.",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (resultado == DialogResult.Yes)
                {
                    if (logicaTipoTarjeta.DeleteTipoTarjeta(tipo))
                    {
                        MessageBox.Show("Tipo de tarjeta eliminado exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarTiposTarjeta();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTiposTarjeta_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnEditar_Click(sender, e);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            // Evento vacío para el designer
        }
    }
}