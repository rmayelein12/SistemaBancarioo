using System;
using System.Drawing;
using System.Windows.Forms;
using Entidades.Sistema;
using Logica.Sistema;
using Presentacion.Utilidades;

namespace Presentacion.Sistema
{
    public partial class FrmEditConfiguracion : Form
    {
        private ConfiguracionSistemaLN logica;
        private bool esNuevo = true;
        private string usuarioActual;

        public FrmEditConfiguracion(string usuario)
        {
            InitializeComponent();
            logica = new ConfiguracionSistemaLN();
            usuarioActual = usuario;
            ConfigurarComoNuevo();
            AplicarEstilos();
        }

        public FrmEditConfiguracion(ConfiguracionSistema config, string usuario)
        {
            InitializeComponent();
            logica = new ConfiguracionSistemaLN();
            usuarioActual = usuario;
            SetDatos(config);
            AplicarEstilos();
        }

        private void AplicarEstilos()
        {
            // Aplicar estilos a botones
            BankTheme.EstilarBotonSuccess(btnGuardar);
            BankTheme.EstilarBotonOutline(btnCancelar);

            // Aplicar estilos a textboxes
            BankTheme.EstilarTextBox(txtConfigID);
            BankTheme.EstilarTextBox(txtParametro);
            BankTheme.EstilarTextBox(txtValor);
            BankTheme.EstilarTextBox(txtModificadoPor);
            BankTheme.EstilarTextBox(txtDescripcion);
            BankTheme.EstilarTextBox(txtFechaModificacion);
            BankTheme.EstilarTextBox(txtCreadoPor);

            lblUsuario.Text = $"👤 {usuarioActual}";
        }

        private void FrmEditConfiguracion_Load(object sender, EventArgs e)
        {
            // Configuración inicial
        }

        private void ConfigurarComoNuevo()
        {
            esNuevo = true;
            txtConfigID.Text = "0";
            txtModificadoPor.Text = usuarioActual;
            txtCreadoPor.Text = usuarioActual;
            txtFechaModificacion.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            this.Text = "Nueva Configuración";
            lblTitulo.Text = "✏️ Nueva Configuración";
        }

        private void SetDatos(ConfiguracionSistema config)
        {
            esNuevo = false;
            txtConfigID.Text = config.ConfigID.ToString();
            txtParametro.Text = config.Parametro;
            txtValor.Text = config.Valor;
            txtDescripcion.Text = config.Descripcion;
            txtModificadoPor.Text = usuarioActual;
            txtFechaModificacion.Text = config.FechaModificacion?.ToString("dd/MM/yyyy HH:mm:ss");
            txtCreadoPor.Text = config.ModificadoPor;
            this.Text = "Editar Configuración";
            lblTitulo.Text = "✏️ Editar Configuración";
        }

        private ConfiguracionSistema CrearObjeto()
        {
            return new ConfiguracionSistema(
                int.Parse(txtConfigID.Text),
                txtParametro.Text.Trim(),
                txtValor.Text.Trim(),
                txtDescripcion.Text.Trim(),
                DateTime.Now,
                usuarioActual
            );
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtParametro.Text))
            {
                MessageBox.Show("El parámetro es obligatorio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtParametro.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtValor.Text))
            {
                MessageBox.Show("El valor es obligatorio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtValor.Focus();
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarDatos()) return;

                var config = CrearObjeto();
                bool resultado = esNuevo ?
                    logica.CrearConfiguracion(config) :
                    logica.ActualizarConfiguracion(config);

                if (resultado)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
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