using Datos;
using Logica.TipoPrestamos;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Prestamos
{
    public partial class FrmTiposPrestamo : Form
    {
        private readonly TipoPrestamoLN _tipoPrestamoLN = new TipoPrestamoLN();

        public FrmTiposPrestamo()
        {
            InitializeComponent();

            
        }
        private void FrmTiposPrestamo_Load(object sender, EventArgs e)
        {
            CargarTiposPrestamo();
        }
        private void CargarTiposPrestamo()
        {
            try
            {
                var tipos = _tipoPrestamoLN.ObtenerTodosLosTiposPrestamo();
                dgvTipos.DataSource = tipos;
                lblTotalTipos.Text = tipos?.Count.ToString() ?? "0";
                ActualizarEstadisticas(tipos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tipos de préstamo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmEditTipoPrestamo())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarTiposPrestamo();
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvTipos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un tipo de préstamo para editar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var tipo = dgvTipos.SelectedRows[0].DataBoundItem as TipoPrestamo;
                using (var frm = new FrmEditTipoPrestamo(tipo))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CargarTiposPrestamo();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTipos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un tipo de préstamo para eliminar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var tipo = dgvTipos.SelectedRows[0].DataBoundItem as TipoPrestamo;

                if (MessageBox.Show($"¿Desea desactivar el tipo de préstamo '{tipo.Nombre}'?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (_tipoPrestamoLN.EliminarTipoPrestamo(tipo.TipoPrestamoID))
                    {
                        MessageBox.Show("Tipo de préstamo desactivado exitosamente.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarTiposPrestamo();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTipos_SelectionChanged(object sender, EventArgs e)
        {
            bool haySeleccion = dgvTipos.SelectedRows.Count > 0;
            btnEditar.Enabled = haySeleccion;
            btnEliminar.Enabled = haySeleccion;
        }

        private void dgvTipos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, e);
            }
        }
        private void ActualizarEstadisticas(dynamic tipos)
        {
            // Total de registros
            int total = tipos?.Count ?? 0;
            lblTotalTipos.Text = total.ToString();

            // Tipos activos
            int activos = 0;
            if (tipos != null)
            {
                foreach (var tipo in tipos)
                {
                    if ((tipo.Activo ?? true) == true)  // Ajusta según tu propiedad
                        activos++;
                }
            }
            lblActivosTipos.Text = activos.ToString();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var tipos = _tipoPrestamoLN.ObtenerTodosLosTiposPrestamo();
                var filtro = txtBuscar.Text.ToLower();

                if (!string.IsNullOrEmpty(filtro))
                {
                    tipos = tipos.Where(t =>
                        t.Nombre.ToLower().Contains(filtro) ||
                        (t.Descripcion != null && t.Descripcion.ToLower().Contains(filtro))
                    ).ToList();
                }

                dgvTipos.DataSource = tipos;

                lblTotalTipos.Text = tipos.Count.ToString();
            }
            catch { }
        }
    }
}