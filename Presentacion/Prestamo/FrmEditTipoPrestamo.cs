using Logica.TipoPrestamos;
using System;
using System.Windows.Forms;
using Datos;

namespace Presentacion.Prestamos
{
    public partial class FrmEditTipoPrestamo : Form
    {
        #region Variables Privadas

        private readonly TipoPrestamoLN _tipoPrestamoLN = new TipoPrestamoLN();
        private TipoPrestamo _tipoActual;
        private bool _esNuevo = true;

        #endregion

        #region Constructor

        public FrmEditTipoPrestamo(TipoPrestamo tipo = null)
        {
            InitializeComponent();
            _tipoActual = tipo;
            _esNuevo = tipo == null;
        }

        #endregion

        #region Eventos del Formulario

        private void FrmEditTipoPrestamo_Load(object sender, EventArgs e)
        {
            lblTitulo.Text = _esNuevo ? "➕ Nuevo Tipo de Préstamo" : "✏️ Editar Tipo de Préstamo";

            if (!_esNuevo && _tipoActual != null)
            {
                CargarDatos();
            }
        }

        #endregion

        #region Métodos Privados

        private void CargarDatos()
        {
            txtNombre.Text = _tipoActual.Nombre;
            txtDescripcion.Text = _tipoActual.Descripcion;
            nudTasaInteres.Value = (decimal)(_tipoActual.TasaInteres * 100);
            nudPlazoMinimo.Value = _tipoActual.PlazoMinimoMeses ?? 1;
            nudPlazoMaximo.Value = _tipoActual.PlazoMaximoMeses ?? 12;
            nudMontoMinimo.Value = _tipoActual.MontoMinimo ?? 0;
            nudMontoMaximo.Value = _tipoActual.MontoMaximo ?? 0;
            chkRequiereGarantia.Checked = _tipoActual.RequiereGarantia ?? false;
            chkActivo.Checked = _tipoActual.Activo ?? true;
        }

        private bool ValidarCampos()
        {
            errorProvider1.Clear();
            bool valido = true;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "El nombre es requerido");
                valido = false;
            }

            if (nudTasaInteres.Value <= 0)
            {
                errorProvider1.SetError(nudTasaInteres, "La tasa debe ser mayor a 0");
                valido = false;
            }

            if (nudPlazoMinimo.Value > nudPlazoMaximo.Value)
            {
                errorProvider1.SetError(nudPlazoMaximo, "El plazo máximo debe ser mayor al mínimo");
                valido = false;
            }

            if (nudMontoMinimo.Value > nudMontoMaximo.Value)
            {
                errorProvider1.SetError(nudMontoMaximo, "El monto máximo debe ser mayor al mínimo");
                valido = false;
            }

            return valido;
        }

        #endregion

        #region Eventos de Botones

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                var tipo = new TipoPrestamo
                {
                    TipoPrestamoID = _esNuevo ? 0 : _tipoActual.TipoPrestamoID,
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    TasaInteres = nudTasaInteres.Value / 100,
                    PlazoMinimoMeses = (int)nudPlazoMinimo.Value,
                    PlazoMaximoMeses = (int)nudPlazoMaximo.Value,
                    MontoMinimo = nudMontoMinimo.Value,
                    MontoMaximo = nudMontoMaximo.Value,
                    RequiereGarantia = chkRequiereGarantia.Checked,
                    Activo = chkActivo.Checked
                };

                bool exito = _esNuevo
                    ? _tipoPrestamoLN.InsertarTipoPrestamo(tipo)
                    : _tipoPrestamoLN.ActualizarTipoPrestamo(tipo);

                if (exito)
                {
                    MessageBox.Show(
                        $"✅ Tipo de préstamo {(_esNuevo ? "creado" : "actualizado")} exitosamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "❌ Error al guardar el tipo de préstamo.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Error inesperado: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion
    }
}