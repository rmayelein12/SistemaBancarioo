using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Entidades.Sistema;
using Logica.Sistema;
using Presentacion.Utilidades;

namespace Presentacion.Sistema
{
    public partial class FrmConfiguracionSistema : Form
    {
        private ConfiguracionSistemaLN logicaConfig;
        private string usuarioActual;

        public FrmConfiguracionSistema(string usuario = "Admin")
        {
            InitializeComponent();
            logicaConfig = new ConfiguracionSistemaLN();
            usuarioActual = usuario;
            AplicarEstilos();
        }

        private void AplicarEstilos()
        {
            // Aplicar estilos a botones
            BankTheme.EstilarBotonSuccess(btnNuevo);
            BankTheme.EstilarBotonPrimario(btnEditar);
            BankTheme.EstilarBotonDanger(btnEliminar);
            BankTheme.EstilarBotonOutline(btnActualizar);
            BankTheme.EstilarBotonOutline(btnCerrar);

            // Aplicar estilos al DataGridView
            BankTheme.EstilarDataGridView(dgvConfiguracion);

            // Fecha actual
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            lblUsuario.Text = $"👤 {usuarioActual}";
        }

        private void FrmConfiguracionSistema_Load(object sender, EventArgs e)
        {
            CargarConfiguraciones();
        }

        private void CargarConfiguraciones()
        {
            try
            {
                var listaConfig = logicaConfig.ListarTodasLasConfiguraciones();
                dgvConfiguracion.DataSource = null;
                dgvConfiguracion.DataSource = listaConfig;
                ActualizarContador(listaConfig.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar configuraciones: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarContador(int total)
        {
            lblTotalRegistros.Text = $"{total} parámetros";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frm = new FrmEditConfiguracion(usuarioActual))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CargarConfiguraciones();
                        MessageBox.Show("Configuración creada exitosamente", "Éxito",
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
                if (dgvConfiguracion.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una configuración para editar", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ConfiguracionSistema config = dgvConfiguracion.SelectedRows[0].DataBoundItem as ConfiguracionSistema;
                using (var frm = new FrmEditConfiguracion(config, usuarioActual))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CargarConfiguraciones();
                        MessageBox.Show("Configuración actualizada exitosamente", "Éxito",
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
                if (dgvConfiguracion.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una configuración para eliminar", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ConfiguracionSistema config = dgvConfiguracion.SelectedRows[0].DataBoundItem as ConfiguracionSistema;

                var resultado = MessageBox.Show(
                    $"¿Está seguro de eliminar esta configuración?\n\n" +
                    $"Parámetro: {config.Parametro}\n" +
                    $"Valor: {config.Valor}\n\n" +
                    "Esta acción no se puede deshacer.",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (resultado == DialogResult.Yes)
                {
                    if (logicaConfig.EliminarConfiguracion(config.ConfigID))
                    {
                        MessageBox.Show("Configuración eliminada exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarConfiguraciones();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarConfiguraciones();
        }

        private void dgvConfiguracion_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnEditar_Click(sender, e);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Pintar borde izquierdo del panel de información
        private void PaintInfoBox(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(67, 88, 149)))
            {
                e.Graphics.FillRectangle(brush, 0, 0, 4, panel.Height);
            }
        }
    }
}