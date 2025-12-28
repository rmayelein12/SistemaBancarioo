using Datos;
using Entidades;
using Logica;
using Logica.Cuentas;
using Logica.Prestamos;
using Logica.TipoPrestamos;
using Logica.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Prestamos
{
    public partial class FrmCrearPrestamo : Form
    {
        private PrestamoLN _prestamoLN;
        private ClienteLN _clienteLN;
        private TipoPrestamoLN _tipoPrestamoLN;
        private SucursalLN _sucursalLN;
        private EmpleadoLN _empleadoLN;

        public FrmCrearPrestamo()
        {
            InitializeComponent();
            _prestamoLN = new PrestamoLN();
            _clienteLN = new ClienteLN();
            _tipoPrestamoLN = new TipoPrestamoLN();
            _sucursalLN = new SucursalLN();
            _empleadoLN = new EmpleadoLN();
            CargarDatosIniciales();
        }

        private void CargarDatosIniciales()
        {
            try
            {

                cmbTipoPrestamo.DataSource = _tipoPrestamoLN.ObtenerTodosLosTiposPrestamo();
                cmbTipoPrestamo.DisplayMember = "Nombre";
                cmbTipoPrestamo.ValueMember = "TipoPrestamoID";
                cmbTipoPrestamo.SelectedIndex = -1;


                cmbSucursal.DataSource = _sucursalLN.ShowSucursalFiltro("");
                cmbSucursal.DisplayMember = "Nombre";
                cmbSucursal.ValueMember = "SucursalID";
                cmbSucursal.SelectedIndex = -1;


                cmbEjecutivo.DataSource = _empleadoLN.ShowEmpleado("");
                cmbEjecutivo.DisplayMember = "NombreCompleto";
                cmbEjecutivo.ValueMember = "EmpleadoID";
                cmbEjecutivo.SelectedIndex = -1;


                dtpFechaSolicitud.Value = DateTime.Now;
                dtpFechaSolicitud.Enabled = false;


                SuscribirEventos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos iniciales: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SuscribirEventos()
        {
            txtMontoSolicitado.TextChanged += txtMontoSolicitado_TextChanged;
            txtPlazoMeses.TextChanged += txtPlazoMeses_TextChanged;
            cmbTipoPrestamo.SelectedIndexChanged += cmbTipoPrestamo_SelectedIndexChanged;
        }

        private void ActualizarResumen()
        {
            try
            {

                if (string.IsNullOrWhiteSpace(txtMontoSolicitado.Text) ||
                    string.IsNullOrWhiteSpace(txtPlazoMeses.Text) ||
                    cmbTipoPrestamo.SelectedValue == null)
                {
                    lblMontoTotal.Text = "$0.00";
                    lblCuotaMensual.Text = "$0.00";
                    lblPlazoTotal.Text = "0 meses";
                    lblTasaInteres.Text = "0.00%";
                    return;
                }


                decimal monto = Convert.ToDecimal(txtMontoSolicitado.Text);
                int plazo = Convert.ToInt32(txtPlazoMeses.Text);
                int tipoPrestamoID = Convert.ToInt32(cmbTipoPrestamo.SelectedValue);


                var tipoPrestamo = _tipoPrestamoLN.ObtenerTipoPrestamosPorID(tipoPrestamoID);
                decimal tasa = (decimal)((tipoPrestamo != null && tipoPrestamo.TasaInteres > 0)
                    ? tipoPrestamo.TasaInteres
                    : 0.12m);


                decimal cuotaMensual = CalcularCuotaMensual(monto, tasa, plazo);


                lblMontoTotal.Text = monto.ToString("C2");
                lblCuotaMensual.Text = cuotaMensual.ToString("C2");
                lblPlazoTotal.Text = $"{plazo} meses";
                lblTasaInteres.Text = $"{(tasa * 100):F2}%";
            }
            catch (Exception)
            {
                lblMontoTotal.Text = "$0.00";
                lblCuotaMensual.Text = "$0.00";
                lblPlazoTotal.Text = "0 meses";
                lblTasaInteres.Text = "0.00%";
            }
        }

        private void txtMontoSolicitado_TextChanged(object sender, EventArgs e)
        {
            ActualizarResumen();
        }

        private void txtPlazoMeses_TextChanged(object sender, EventArgs e)
        {
            ActualizarResumen();
        }

        private void cmbTipoPrestamo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarResumen();
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frm = new Presentacion.Clientes.FrmBuscarCliente())
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (frm.ClienteSeleccionado != null)
                        {
                            txtClienteID.Text = frm.ClienteSeleccionado.ClienteID.ToString();
                            txtNombreCliente.Text = frm.ClienteSeleccionado.Nombre + " " +
                                                     frm.ClienteSeleccionado.Apellido;

                            errorProvider1.SetError(txtClienteID, "");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar cliente: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSolicitarPrestamo_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                int clienteID = Convert.ToInt32(txtClienteID.Text);
                int tipoPrestamoID = Convert.ToInt32(cmbTipoPrestamo.SelectedValue);
                decimal montoSolicitado = Convert.ToDecimal(txtMontoSolicitado.Text);
                int plazoMeses = Convert.ToInt32(txtPlazoMeses.Text);
                DateTime fechaSolicitud = dtpFechaSolicitud.Value;
                int sucursalID = Convert.ToInt32(cmbSucursal.SelectedValue);
                int empleadoID = Convert.ToInt32(cmbEjecutivo.SelectedValue);
                string observaciones = txtObservaciones.Text.Trim();

                var tipoPrestamo = _tipoPrestamoLN.ObtenerTipoPrestamosPorID(tipoPrestamoID);
                if (tipoPrestamo == null)
                {
                    MessageBox.Show("Error al obtener tipo de préstamo.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal tasaInteres = (decimal)(tipoPrestamo.TasaInteres > 0
                    ? tipoPrestamo.TasaInteres
                    : 0.12m);

                decimal cuotaMensual = CalcularCuotaMensual(montoSolicitado, tasaInteres, plazoMeses);

                string mensaje = $"¿Confirma la solicitud de préstamo?\n\n" +
                                 $"Cliente: {txtNombreCliente.Text}\n" +
                                 $"Monto: {montoSolicitado:C2}\n" +
                                 $"Plazo: {plazoMeses} meses\n" +
                                 $"Tasa: {(tasaInteres * 100):F2}%\n" +
                                 $"Cuota Mensual: {cuotaMensual:C2}";

                if (MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                    return;


                bool exito = _prestamoLN.SolicitarPrestamo(
                    clienteID, tipoPrestamoID, montoSolicitado, plazoMeses,
                    tasaInteres, cuotaMensual, fechaSolicitud,
                    sucursalID, empleadoID, observaciones
                );

                if (exito)
                {
                    MessageBox.Show("✅ Préstamo creado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("❌ Error al crear préstamo.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (LogicaExcepciones lex)
            {
                MessageBox.Show($"Error: {lex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal CalcularCuotaMensual(decimal monto, decimal tasaAnual, int plazoMeses)
        {
            decimal tasaMensual = tasaAnual / 12;

            if (tasaMensual == 0)
                return Math.Round(monto / plazoMeses, 2);

            decimal factor = (decimal)Math.Pow((double)(1 + tasaMensual), plazoMeses);
            return Math.Round(monto * (tasaMensual * factor) / (factor - 1), 2);
        }

        private bool ValidarCampos()
        {
            errorProvider1.Clear();
            bool valido = true;


            if (string.IsNullOrWhiteSpace(txtClienteID.Text) || !int.TryParse(txtClienteID.Text, out _))
            {
                errorProvider1.SetError(txtClienteID, "Ingrese un ID de cliente válido.");
                valido = false;
            }


            if (cmbTipoPrestamo.SelectedValue == null)
            {
                errorProvider1.SetError(cmbTipoPrestamo, "Seleccione un tipo de préstamo.");
                valido = false;
            }


            if (string.IsNullOrWhiteSpace(txtMontoSolicitado.Text) ||
                !decimal.TryParse(txtMontoSolicitado.Text, out decimal monto) || monto <= 0)
            {
                errorProvider1.SetError(txtMontoSolicitado, "Ingrese un monto solicitado válido.");
                valido = false;
            }


            if (string.IsNullOrWhiteSpace(txtPlazoMeses.Text) ||
                !int.TryParse(txtPlazoMeses.Text, out int plazo) || plazo <= 0)
            {
                errorProvider1.SetError(txtPlazoMeses, "Ingrese un plazo en meses válido.");
                valido = false;
            }


            if (cmbSucursal.SelectedValue == null)
            {
                errorProvider1.SetError(cmbSucursal, "Seleccione una sucursal.");
                valido = false;
            }


            if (cmbEjecutivo.SelectedValue == null)
            {
                errorProvider1.SetError(cmbEjecutivo, "Seleccione un ejecutivo.");
                valido = false;
            }

            return valido;
        }

        private void LimpiarCampos()
        {
            txtClienteID.Clear();
            txtNombreCliente.Clear();
            cmbTipoPrestamo.SelectedIndex = -1;
            txtMontoSolicitado.Clear();
            txtPlazoMeses.Clear();
            dtpFechaSolicitud.Value = DateTime.Now;
            cmbSucursal.SelectedIndex = -1;
            cmbEjecutivo.SelectedIndex = -1;
            txtObservaciones.Clear();
            errorProvider1.Clear();


            ActualizarResumen();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMontoSolicitado_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtPlazoMeses_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void FrmCrearPrestamo_Load(object sender, EventArgs e)
        {

        }
    }
}