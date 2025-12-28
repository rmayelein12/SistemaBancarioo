using System;
using System.Drawing;
using System.Windows.Forms;
using Entidades.Cuentas;
using Logica.Cuentas;

namespace Presentacion.cuenta
{
    public partial class FormTipoCuentaDetalle : Form
    {
        private readonly TipoCuentaLN _tipoCuentaLogic;
        private TipoCuenta _currentTipoCuenta;
        private readonly bool _isNew;

        public FormTipoCuentaDetalle()
        {
            InitializeComponent();
            _tipoCuentaLogic = new TipoCuentaLN();
            _isNew = true;
            InitializeEventHandlers();
        }

        public FormTipoCuentaDetalle(TipoCuenta tipoCuenta) : this()
        {
            _currentTipoCuenta = tipoCuenta ?? throw new ArgumentNullException(nameof(tipoCuenta));
            _isNew = false;
        }

        private void InitializeEventHandlers()
        {
            txtMontoMinimo.KeyPress += NumericValidation;
            txtSaldoMinimo.KeyPress += NumericValidation;
            txtComisionMantenimiento.KeyPress += NumericValidation;
            txtTasaInteres.KeyPress += NumericValidation;
            txtNombre.Enter += TextBox_Enter;
            txtNombre.Leave += TextBox_Leave;
            txtDescripcion.Enter += TextBox_Enter;
            txtDescripcion.Leave += TextBox_Leave;

            if (_isNew)
            {
                txtId.KeyPress += IntegerNumericValidation;
            }
        }

        private void FormTipoCuentaDetalle_Load(object sender, EventArgs e)
        {
            ConfigureForm();
            if (!_isNew && _currentTipoCuenta != null)
            {
                LoadData();
            }
        }

        private void ConfigureForm()
        {
            Text = _isNew ? "Nuevo Tipo de Cuenta" : "Editar Tipo de Cuenta";

            txtId.Enabled = false;
            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(240, 240, 240);

            if (_isNew)
            {
                txtId.Text = "(Se asignará automáticamente)";
            }
        }

        private void LoadData()
        {
            txtId.Text = _currentTipoCuenta.Id.ToString();
            txtNombre.Text = _currentTipoCuenta.Nombre;
            txtDescripcion.Text = _currentTipoCuenta.Descripcion;
            txtMontoMinimo.Text = _currentTipoCuenta.MontoMinimoApertura.ToString("N2");
            txtSaldoMinimo.Text = _currentTipoCuenta.Saldominimo.ToString("N2");
            txtComisionMantenimiento.Text = _currentTipoCuenta.Comisionmantenimiento.ToString("N2");
            txtTasaInteres.Text = _currentTipoCuenta.TasaInteres.ToString("N2");
            chkActivo.Checked = _currentTipoCuenta.Activo;
        }

        private void NumericValidation(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            if ((e.KeyChar == '.') && (sender is TextBox textBox) && textBox.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void IntegerNumericValidation(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private bool ValidateRequiredField(TextBox textBox, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                MessageBox.Show($"El campo '{fieldName}' es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox.Focus();
                return false;
            }
            return true;
        }

        private bool ValidateDecimalField(TextBox textBox, string fieldName)
        {
            if (!decimal.TryParse(textBox.Text, out decimal value) || value < 0)
            {
                MessageBox.Show($"'{fieldName}' debe ser un número válido y no negativo.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox.Focus();
                return false;
            }
            return true;
        }

        private bool ValidateFormFields()
        {
            if (!ValidateRequiredField(txtNombre, "Nombre")) return false;

            if (_isNew && txtId.Enabled && !string.IsNullOrWhiteSpace(txtId.Text) && txtId.Text != "(Se asignará automáticamente)")
            {
                if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                {
                    MessageBox.Show("El ID debe ser un número entero positivo.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtId.Focus();
                    return false;
                }
            }

            if (!ValidateDecimalField(txtMontoMinimo, "Monto Mínimo")) return false;
            if (!ValidateDecimalField(txtSaldoMinimo, "Saldo Mínimo")) return false;
            if (!ValidateDecimalField(txtComisionMantenimiento, "Comisión de Mantenimiento")) return false;
            if (!ValidateDecimalField(txtTasaInteres, "Tasa de Interés")) return false;

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidateFormFields()) return;

            try
            {
                int idTipoCuenta = _isNew ? 0 : _currentTipoCuenta.Id;
                if (_isNew && txtId.Enabled && !string.IsNullOrWhiteSpace(txtId.Text) && txtId.Text != "(Se asignará automáticamente)")
                {
                    int.TryParse(txtId.Text, out idTipoCuenta);
                }

                var tipoCuenta = new TipoCuenta(
                    idTipoCuenta,
                    txtNombre.Text.Trim(),
                    txtDescripcion.Text.Trim(),
                    decimal.Parse(txtMontoMinimo.Text),
                    decimal.Parse(txtSaldoMinimo.Text),
                    decimal.Parse(txtComisionMantenimiento.Text),
                    decimal.Parse(txtTasaInteres.Text),
                    chkActivo.Checked
                );

                string message;
                bool result;

                if (_isNew)
                {
                    result = _tipoCuentaLogic.CreateTipoCuenta(tipoCuenta);
                    message = "Tipo de cuenta creado exitosamente.";
                }
                else
                {
                    result = _tipoCuentaLogic.UpdateTipoCuenta(tipoCuenta);
                    message = "Tipo de cuenta actualizado exitosamente.";
                }

                if (result)
                {
                    MessageBox.Show(message, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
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
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (_isNew)
            {
                txtId.Text = txtId.Enabled ? string.Empty : "(Se asignará automáticamente)";
            }

            txtNombre.Clear();
            txtDescripcion.Clear();
            txtMontoMinimo.Text = "0.00";
            txtSaldoMinimo.Text = "0.00";
            txtComisionMantenimiento.Text = "0.00";
            txtTasaInteres.Text = "0.00";
            chkActivo.Checked = true;
            txtNombre.Focus();
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.BackColor = Color.FromArgb(230, 244, 255);
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.BackColor = Color.White;
            }
        }
    }
}