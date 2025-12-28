using System;
using System.Drawing;
using System.Windows.Forms;
using Entidades.Tarjetas;
using Logica.Facturacion;

namespace Presentacion.Tarjetas
{
    public partial class FrmEditTipoTarjeta : Form
    {
        private TipoTarjetaLN logica;
        private bool esNuevo = true;

        public FrmEditTipoTarjeta()
        {
            InitializeComponent();
            logica = new TipoTarjetaLN();
            ConfigurarComoNuevo();
        }

        public FrmEditTipoTarjeta(TipoTarjeta tipo)
        {
            InitializeComponent();
            logica = new TipoTarjetaLN();
            SetDatos(tipo);
        }

        private void FrmEditTipoTarjeta_Load(object sender, EventArgs e)
        {
            ActualizarEstadoVisual();
        }

        public void ConfigurarComoNuevo()
        {
            esNuevo = true;
            txtId.Text = "0";
            chkActivo.Checked = true;
            ActualizarEstadoVisual();
        }

        public void SetDatos(TipoTarjeta tipo)
        {
            esNuevo = false;
            txtId.Text = tipo.Id.ToString();
            txtNombre.Text = tipo.Nombre;
            txtDescripcion.Text = tipo.Descripcion;
            numLimiteCredito.Value = tipo.Limitecredito;
            numTasaInteres.Value = tipo.TasaInteres;
            numComisionAnual.Value = tipo.ComisionAnual;
            chkActivo.Checked = tipo.Activo;
            ActualizarEstadoVisual();
        }

        public TipoTarjeta CrearObjeto()
        {
            return new TipoTarjeta(
                int.Parse(txtId.Text),
                txtNombre.Text.Trim(),
                txtDescripcion.Text.Trim(),
                numLimiteCredito.Value,
                numTasaInteres.Value,
                numComisionAnual.Value,
                chkActivo.Checked
            );
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (numLimiteCredito.Value <= 0)
            {
                MessageBox.Show("El límite de crédito debe ser mayor a 0", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numLimiteCredito.Focus();
                return false;
            }

            return true;
        }

        private void ActualizarEstadoVisual()
        {
            if (chkActivo.Checked)
            {
                chkActivo.ForeColor = Color.FromArgb(72, 219, 151);
                chkActivo.Text = "✓ Activo";
            }
            else
            {
                chkActivo.ForeColor = Color.FromArgb(255, 107, 107);
                chkActivo.Text = "✗ Inactivo";
            }
        }

        private void chkActivo_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEstadoVisual();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarDatos()) return;

                var tipo = CrearObjeto();
                bool resultado = esNuevo ? logica.CreateTipoTarjeta(tipo) : logica.UpdateTipoTarjeta(tipo);

                if (resultado)
                {
                    MessageBox.Show($"Tipo de tarjeta {(esNuevo ? "creado" : "actualizado")} exitosamente", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}