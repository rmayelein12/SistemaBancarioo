using Entidades.Prestamos;
using Logica.Prestamos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Prestamos
{
    public partial class Frm_EditPagoPrestamo : Form
    {
        public Frm_EditPagoPrestamo()
        {
            InitializeComponent();
        }
        private void CargarComboBoxes()
        {
            try
            {
                PrestamoLN prestamoLN = new PrestamoLN();

                var prestamos = prestamoLN.ListarPrestamosFiltro(null, null, null, null, null);

                if (prestamos != null && prestamos.Any())
                {
                    comboBoxPrestamo.DataSource = prestamos;
                    comboBoxPrestamo.DisplayMember = "PrestamoID";
                    comboBoxPrestamo.ValueMember = "PrestamoID";
                }
                else
                {
                    comboBoxPrestamo.DataSource = null;
                    MessageBox.Show("No hay préstamos disponibles.", "Información");
                }

                // Cargar estados
                comboBoxEstado.Items.Clear();
                comboBoxEstado.Items.Add("Pendiente");
                comboBoxEstado.Items.Add("Pagado");
                comboBoxEstado.Items.Add("Vencida");
                comboBoxEstado.Items.Add("Parcial");
                comboBoxEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        public PagoPrestamo CrearObjeto()
        {
            try
            {
                int pagoID = string.IsNullOrEmpty(txtPagoID.Text) ? 0 : Convert.ToInt32(txtPagoID.Text);

                if (comboBoxPrestamo.SelectedValue == null)
                {
                    throw new Exception("Debe seleccionar un préstamo.");
                }

                int prestamoID = Convert.ToInt32(comboBoxPrestamo.SelectedValue);
                int numeroCuota = Convert.ToInt32(txtNumeroCuota.Text);
                DateTime fechaVencimiento = dtpFechaVencimiento.Value;
                decimal montoCapital = Convert.ToDecimal(txtMontoCapital.Text);
                decimal montoInteres = Convert.ToDecimal(txtMontoInteres.Text);
                decimal montoTotal = montoCapital + montoInteres;

                DateTime? fechaPago = null;
                if (chkFechaPago.Checked)
                {
                    fechaPago = dtpFechaPago.Value;
                }

                decimal montoPagado = Convert.ToDecimal(txtMontoPagado.Text);

                if (comboBoxEstado.SelectedItem == null)
                {
                    throw new Exception("Debe seleccionar un estado.");
                }

                string estado = comboBoxEstado.SelectedItem.ToString();
                int diasVencimiento = Convert.ToInt32(txtDiasVencimiento.Text);
                decimal moraAcumulada = Convert.ToDecimal(txtMoraAcumulada.Text);

                PagoPrestamo pago = new PagoPrestamo(
                    pagoID,
                    prestamoID,
                    numeroCuota,
                    fechaVencimiento,
                    montoCapital,
                    montoInteres,
                    montoTotal,
                    fechaPago,
                    montoPagado,
                    estado,
                    diasVencimiento,
                    moraAcumulada
                );

                return pago;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear objeto: " + ex.Message);
            }
        }

        public bool ValidarDatos()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNumeroCuota.Text))
                {
                    MessageBox.Show("El número de cuota es obligatorio.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (comboBoxPrestamo.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un préstamo.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtMontoCapital.Text))
                {
                    MessageBox.Show("El monto de capital es obligatorio.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtMontoInteres.Text))
                {
                    MessageBox.Show("El monto de interés es obligatorio.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (comboBoxEstado.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un estado.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validar que sean números válidos
                if (!decimal.TryParse(txtMontoCapital.Text, out decimal capital) || capital < 0)
                {
                    MessageBox.Show("El monto de capital debe ser un valor numérico válido y positivo.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (!decimal.TryParse(txtMontoInteres.Text, out decimal interes) || interes < 0)
                {
                    MessageBox.Show("El monto de interés debe ser un valor numérico válido y positivo.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (!decimal.TryParse(txtMontoPagado.Text, out decimal pagado) || pagado < 0)
                {
                    MessageBox.Show("El monto pagado debe ser un valor numérico válido y positivo.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (!decimal.TryParse(txtMoraAcumulada.Text, out decimal mora) || mora < 0)
                {
                    MessageBox.Show("La mora acumulada debe ser un valor numérico válido y positivo.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (!int.TryParse(txtNumeroCuota.Text, out int cuota) || cuota <= 0)
                {
                    MessageBox.Show("El número de cuota debe ser un valor entero positivo.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (!int.TryParse(txtDiasVencimiento.Text, out int dias) || dias < 0)
                {
                    MessageBox.Show("Los días de vencimiento deben ser un valor entero positivo o cero.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en validación: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void Guardar()
        {
            try
            {
                if (ValidarDatos())
                {
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LimpiarCampos()
        {
            txtPagoID.Clear();
            comboBoxPrestamo.SelectedIndex = -1;
            txtNumeroCuota.Clear();
            dtpFechaVencimiento.Value = DateTime.Now;
            txtMontoCapital.Text = "0.00";
            txtMontoInteres.Text = "0.00";
            txtMontoTotal.Text = "0.00";
            chkFechaPago.Checked = false;
            dtpFechaPago.Value = DateTime.Now;
            dtpFechaPago.Enabled = false;
            txtMontoPagado.Text = "0.00";
            comboBoxEstado.SelectedIndex = 0;
            txtDiasVencimiento.Text = "0";
            txtMoraAcumulada.Text = "0.00";
        }

        public void setDatos(PagoPrestamo pago)
        {
            try
            {
                txtPagoID.Text = pago.PagoID.ToString();
                comboBoxPrestamo.SelectedValue = pago.PrestamoID;
                txtNumeroCuota.Text = pago.NumeroCuota.ToString();
                dtpFechaVencimiento.Value = pago.FechaVencimiento;
                txtMontoCapital.Text = pago.MontoCapital.ToString("F2");
                txtMontoInteres.Text = pago.MontoInteres.ToString("F2");
                txtMontoTotal.Text = pago.MontoTotal.ToString("F2");

                if (pago.FechaPago.HasValue)
                {
                    chkFechaPago.Checked = true;
                    dtpFechaPago.Value = pago.FechaPago.Value;
                    dtpFechaPago.Enabled = true;
                }
                else
                {
                    chkFechaPago.Checked = false;
                    dtpFechaPago.Enabled = false;
                }

                txtMontoPagado.Text = pago.MontoPagado.ToString("F2");
                comboBoxEstado.SelectedItem = pago.Estado;
                txtDiasVencimiento.Text = pago.DiasVencimiento.ToString();
                txtMoraAcumulada.Text = pago.MoraAcumulada.ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalcularMontoTotal()
        {
            try
            {
                if (decimal.TryParse(txtMontoCapital.Text, out decimal capital) &&
                    decimal.TryParse(txtMontoInteres.Text, out decimal interes))
                {
                    decimal total = capital + interes;
                    txtMontoTotal.Text = total.ToString("F2");
                }
            }
            catch
            {
                txtMontoTotal.Text = "0.00";
            }
        }

        private void txtMontoCapital_TextChanged(object sender, EventArgs e)
        {
            CalcularMontoTotal();
        }

        private void txtMontoInteres_TextChanged(object sender, EventArgs e)
        {
            CalcularMontoTotal();
        }

        private void chkFechaPago_CheckedChanged(object sender, EventArgs e)
        {
            dtpFechaPago.Enabled = chkFechaPago.Checked;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void Frm_EditPagoPrestamo_Load(object sender, EventArgs e)
        {
            CargarComboBoxes();
            dtpFechaVencimiento.Value = DateTime.Now;
            dtpFechaPago.Value = DateTime.Now;
            dtpFechaPago.Enabled = false;

            // Valores por defecto
            txtMontoPagado.Text = "0.00";
            txtDiasVencimiento.Text = "0";
            txtMoraAcumulada.Text = "0.00";
            txtMontoCapital.Text = "0.00";
            txtMontoInteres.Text = "0.00";
        }

        private void btnCalcularMora_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que haya un estado seleccionado
                if (comboBoxEstado.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un estado.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string estadoActual = comboBoxEstado.SelectedItem.ToString();

                // Calcular días de vencimiento
                if (dtpFechaVencimiento.Value < DateTime.Now && estadoActual != "Pagado")
                {
                    TimeSpan diferencia = DateTime.Now - dtpFechaVencimiento.Value;
                    int dias = diferencia.Days;
                    txtDiasVencimiento.Text = dias.ToString();

                    // Calcular mora (ejemplo: 2% por mes de mora)
                    if (decimal.TryParse(txtMontoTotal.Text, out decimal montoTotal) && montoTotal > 0)
                    {
                        decimal mora = (montoTotal * 0.02m * dias) / 30;
                        txtMoraAcumulada.Text = mora.ToString("F2");

                        MessageBox.Show($"Días de vencimiento: {dias}\nMora calculada: {mora:C2}",
                            "Cálculo de Mora", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("El monto total debe ser mayor a cero para calcular la mora.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else if (estadoActual == "Pagado")
                {
                    MessageBox.Show("La cuota ya fue pagada.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("La cuota no está vencida aún.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular mora: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}