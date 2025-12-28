using System;
using System.Drawing;
using System.Windows.Forms;
using Presentacion.Utilidades;

namespace Presentacion.Reportes
{
    public partial class frmMenuReportes : Form
    {
        public frmMenuReportes()
        {
            InitializeComponent();
            AplicarEstilos();
        }

        private void frmMenuReportes_Load(object sender, EventArgs e)
        {
            // Configuración adicional si es necesaria
        }

        private void AplicarEstilos()
        {
            // Aplicar efectos hover a los paneles
            AgregarEfectoHover(panelTransacciones, Color.FromArgb(52, 152, 219));
            AgregarEfectoHover(panelPrestamos, Color.FromArgb(46, 204, 113));
            AgregarEfectoHover(panelClientes, Color.FromArgb(155, 89, 182));
            AgregarEfectoHover(panelCuentas, Color.FromArgb(241, 196, 15));
            AgregarEfectoHover(panelProveedores, Color.FromArgb(230, 126, 34));
            AgregarEfectoHover(panelEmpleados, Color.FromArgb(231, 76, 60));
        }

        private void AgregarEfectoHover(Panel panel, Color colorHover)
        {
            Color colorOriginal = panel.BackColor;

            panel.MouseEnter += (s, e) =>
            {
                panel.BackColor = colorHover;
                panel.Cursor = Cursors.Hand;
            };

            panel.MouseLeave += (s, e) =>
            {
                panel.BackColor = colorOriginal;
            };

            // Aplicar el mismo efecto a los controles hijos
            foreach (Control ctrl in panel.Controls)
            {
                ctrl.MouseEnter += (s, e) =>
                {
                    panel.BackColor = colorHover;
                    panel.Cursor = Cursors.Hand;
                };

                ctrl.MouseLeave += (s, e) =>
                {
                    panel.BackColor = colorOriginal;
                };
            }
        }

        // Eventos Click para cada reporte
        private void panelTransacciones_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmReporteTransaccionsDia());
        }

        private void panelPrestamos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frm_PrestamosPendientes());
        }

        private void panelClientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmReportesClientes());
        }

        private void panelCuentas_Click(object sender, EventArgs e)
        {
           AbrirFormulario(new frmReportesCuentas());
        }

        private void panelProveedores_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmReportesBeneficiarios());
        }

        private void panelEmpleados_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmReportesEmpleados());
        }

        private void AbrirFormulario(Form formulario)
        {
            try
            {
                formulario.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el reporte: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}