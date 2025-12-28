using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logica.Usuarios;
using Logica.Cuentas;
using Entidades.Usuarios;
using Entidades.Cuentas;
using Datos;
using Cuentas = Entidades.Cuentas.Cuenta;

namespace Presentacion.cuenta
{
    public partial class frmEditCuenta : Form
    {
        private bool esNuevo = true;

        public frmEditCuenta()
        {
            InitializeComponent();
            esNuevo = true;
        }

        private Entidades.Cuentas.Cuenta cuentaActual;

        public frmEditCuenta(Entidades.Cuentas.Cuenta cuenta) : this()
        {
            esNuevo = false;
            cuentaActual = cuenta;
        }

        ClienteLN oln = new ClienteLN();

        public Entidades.Cuentas.Cuenta CrearObjeto()
        {
            try
            {
                int id = int.Parse(txtCuentaID.Text);
                int cli = cboCliente.SelectedValue != null ?
                    Convert.ToInt32(cboCliente.SelectedValue) : 0;
                int tip = int.Parse(cboTipoCuenta.SelectedValue.ToString());
                string num = txtNumeroCuenta.Text;
                decimal sal = decimal.Parse(txtSaldo.Text);
                decimal saldis = decimal.Parse(txtSaldoDisponible.Text);
                DateTime fechaApe = dtpFechaApertura.Value;
                string est = cboEstado.SelectedValue?.ToString() ?? "";
                string pin = txtPIN.Text;
                int inte = int.Parse(txtIntentosBloqueo.Text);
                DateTime ultima = dtpUltimaTransaccion.Value;
                int idSucursal = cboSucursal.SelectedValue != null ?
                    Convert.ToInt32(cboSucursal.SelectedValue) : 1;

                Cuentas oc = new Cuentas(id, cli, tip, num, sal, saldis, fechaApe, est, pin, inte, ultima, idSucursal);
                return oc;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear objeto Cuenta: " + ex.Message);
            }
        }

        public void mostrarCliente()
        {
            try
            {
                var clientes = oln.ShowCliente("");
                cboCliente.DataSource = clientes;
                cboCliente.DisplayMember = "Nombre";
                cboCliente.ValueMember = "Id";

                if (cboCliente.Items.Count > 0)
                    cboCliente.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void mostrarSucursal()
        {
            try
            {
                SucursalLN sucursalLN = new SucursalLN();
                var sucursales = sucursalLN.ShowSucursalFiltro("");

                cboSucursal.DataSource = sucursales;
                cboSucursal.DisplayMember = "Nombre";
                cboSucursal.ValueMember = "SucursalID";

                if (cboSucursal.Items.Count > 0)
                    cboSucursal.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar sucursales: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void mostrarTipoCuenta()
        {
            try
            {
                TipoCuentaLN cuentaLN = new TipoCuentaLN();
                var tiposCuenta = cuentaLN.ShowTipoCuenta("");

                cboTipoCuenta.DataSource = tiposCuenta;
                cboTipoCuenta.DisplayMember = "Nombre";
                cboTipoCuenta.ValueMember = "id";

                if (cboTipoCuenta.Items.Count > 0)
                    cboTipoCuenta.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tipos de cuenta: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public void mostrarEstados()
        {
            try
            {
                Logica.Cuentas.CuentaLN cuentaLN = new Logica.Cuentas.CuentaLN();
                List<string> estadosDB = cuentaLN.ObtenerEstadosCuenta();

                var estados = new List<dynamic>();
                estados.Add(new { Id = "", Descripcion = "-- Todos --" });

                foreach (string estado in estadosDB)
                {
                    if (!string.IsNullOrEmpty(estado))
                    {
                        estados.Add(new { Id = estado, Descripcion = estado });
                    }
                }

                cboEstado.DataSource = estados;
                cboEstado.DisplayMember = "Descripcion";
                cboEstado.ValueMember = "Id";

                if (cboEstado.Items.Count > 0)
                    cboEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar estados desde la base de datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SetDatos(Entidades.Cuentas.Cuenta oc)
        {
            try
            {
                txtCuentaID.Text = oc.Id.ToString();

                if (cboCliente.Items.Count > 0)
                {
                    cboCliente.SelectedValue = oc.IdCliente;

                    if (cboCliente.SelectedIndex == -1 && cboCliente.Items.Count > 0)
                    {
                        cboCliente.SelectedIndex = 0;
                    }
                }

                cboTipoCuenta.SelectedValue = oc.TipoCuenta;
                txtNumeroCuenta.Text = oc.NumeroCuenta;
                txtSaldo.Text = oc.Saldo.ToString("F2");
                txtSaldoDisponible.Text = oc.SaldoDisponible.ToString("F2");
                dtpFechaApertura.Value = oc.FechaApertura;

                string estadoNormalizado = oc.Estado;
                if (estadoNormalizado.Equals("Activa", StringComparison.OrdinalIgnoreCase))
                    estadoNormalizado = "Activo";
                else if (estadoNormalizado.Equals("Inactiva", StringComparison.OrdinalIgnoreCase))
                    estadoNormalizado = "Inactivo";

                cboEstado.SelectedValue = estadoNormalizado;

                if (cboEstado.SelectedIndex == -1)
                {
                    for (int i = 0; i < cboEstado.Items.Count; i++)
                    {
                        var item = cboEstado.Items[i];
                        if (item.ToString().Contains(estadoNormalizado))
                        {
                            cboEstado.SelectedIndex = i;
                            break;
                        }
                    }
                }

                txtPIN.Text = oc.Pin;
                txtIntentosBloqueo.Text = oc.Intentosbloqueo.ToString();
                dtpUltimaTransaccion.Value = oc.Ultimatransaccin;

                if (cboSucursal.Items.Count > 0)
                {
                    cboSucursal.SelectedValue = oc.IdSucursal;

                    if (cboSucursal.SelectedIndex == -1 && cboSucursal.Items.Count > 0)
                    {
                        cboSucursal.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al establecer datos: " + ex.Message +
                               "\n\nVerifique que los ComboBox estén cargados correctamente.", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarFormulario()
        {
            if (esNuevo)
            {
                lblTitulo.Text = "Ingresar datos de la Nueva Cuenta";
                this.Text = "Nueva Cuenta";

                txtCuentaID.Enabled = true;
                txtCuentaID.ReadOnly = false;
                txtCuentaID.BackColor = Color.White;

                txtNumeroCuenta.Enabled = true;
                txtNumeroCuenta.ReadOnly = false;
                txtNumeroCuenta.BackColor = Color.White;

                txtSaldo.Enabled = true;
                txtSaldo.ReadOnly = false;
                txtSaldo.BackColor = Color.White;

                txtSaldoDisponible.Enabled = true;
                txtSaldoDisponible.ReadOnly = false;
                txtSaldoDisponible.BackColor = Color.White;

                txtPIN.Enabled = true;
                txtPIN.ReadOnly = false;
                txtPIN.BackColor = Color.White;

                txtIntentosBloqueo.Enabled = true;
                txtIntentosBloqueo.ReadOnly = false;
                txtIntentosBloqueo.BackColor = Color.White;

                LimpiarCampos();
            }
            else
            {
                lblTitulo.Text = "Editar Cuenta Existente";
                this.Text = "Editar Cuenta";

                txtCuentaID.Enabled = false;
                txtCuentaID.ReadOnly = true;
                txtCuentaID.BackColor = Color.FromArgb(240, 240, 240);

                txtNumeroCuenta.Enabled = true;
                txtNumeroCuenta.ReadOnly = false;
                txtNumeroCuenta.BackColor = Color.White;

                txtSaldo.Enabled = true;
                txtSaldo.ReadOnly = false;
                txtSaldo.BackColor = Color.White;

                txtSaldoDisponible.Enabled = true;
                txtSaldoDisponible.ReadOnly = false;
                txtSaldoDisponible.BackColor = Color.White;

                txtPIN.Enabled = true;
                txtPIN.ReadOnly = false;
                txtPIN.BackColor = Color.White;

                txtIntentosBloqueo.Enabled = true;
                txtIntentosBloqueo.ReadOnly = false;
                txtIntentosBloqueo.BackColor = Color.White;
            }

            AsignarEventos();
        }

        private void LimpiarCampos()
        {
            txtCuentaID.Clear();
            txtNumeroCuenta.Clear();
            txtSaldo.Text = "0.00";
            txtSaldoDisponible.Text = "0.00";
            txtPIN.Clear();
            txtIntentosBloqueo.Text = "0";

            dtpFechaApertura.Value = DateTime.Now;
            dtpUltimaTransaccion.Value = DateTime.Now;
        }

        private void AsignarEventos()
        {
            TextBox[] textBoxes = { txtCuentaID, txtNumeroCuenta, txtSaldo,
                                   txtSaldoDisponible, txtPIN, txtIntentosBloqueo };

            foreach (TextBox txt in textBoxes)
            {
                if (txt != null)
                {
                    txt.KeyPress += textBox_KeyPress;
                    txt.Enter += textBox_Enter;
                    txt.Leave += textBox_Leave;
                }
            }
        }

        public Boolean Validar()
        {
            Boolean val = false;
            if (!string.IsNullOrEmpty(txtCuentaID.Text) &&
                cboTipoCuenta.SelectedValue != null &&
                !string.IsNullOrEmpty(txtNumeroCuenta.Text) &&
                !string.IsNullOrEmpty(txtSaldo.Text) &&
                !string.IsNullOrEmpty(txtSaldoDisponible.Text) &&
                !string.IsNullOrEmpty(txtPIN.Text) &&
                !string.IsNullOrEmpty(txtIntentosBloqueo.Text) &&
                cboCliente.SelectedValue != null &&
                cboSucursal.SelectedValue != null &&
                cboEstado.SelectedValue != null)
            {
                val = true;
            }
            else
            {
                string camposFaltantes = "";
                if (string.IsNullOrEmpty(txtCuentaID.Text)) camposFaltantes += "ID, ";
                if (cboTipoCuenta.SelectedValue == null) camposFaltantes += "Tipo Cuenta, ";
                if (string.IsNullOrEmpty(txtNumeroCuenta.Text)) camposFaltantes += "Número Cuenta, ";
                if (string.IsNullOrEmpty(txtSaldo.Text)) camposFaltantes += "Saldo, ";
                if (string.IsNullOrEmpty(txtSaldoDisponible.Text)) camposFaltantes += "Saldo Disponible, ";
                if (string.IsNullOrEmpty(txtPIN.Text)) camposFaltantes += "PIN, ";
                if (string.IsNullOrEmpty(txtIntentosBloqueo.Text)) camposFaltantes += "Intentos, ";
                if (cboCliente.SelectedValue == null) camposFaltantes += "Cliente, ";
                if (cboSucursal.SelectedValue == null) camposFaltantes += "Sucursal, ";
                if (cboEstado.SelectedValue == null) camposFaltantes += "Estado, ";

                if (!string.IsNullOrEmpty(camposFaltantes))
                {
                    camposFaltantes = camposFaltantes.TrimEnd(',', ' ');
                    MessageBox.Show($"Los siguientes campos son obligatorios: {camposFaltantes}",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            return val;
        }

        public void Guardar()
        {
            try
            {
                if (Validar())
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmEditCuenta_Load(object sender, EventArgs e)
        {
            mostrarCliente();
            mostrarSucursal();
            mostrarEstados();
            mostrarTipoCuenta();
            ConfigurarFormulario();

            if (!esNuevo && cuentaActual != null)
            {
                SetDatos(cuentaActual);
            }
        }

        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Para campos de saldo (decimales)
            if (txt == txtSaldo || txt == txtSaldoDisponible)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                {
                    e.Handled = true;
                }

                if ((e.KeyChar == '.') && (txt.Text.IndexOf('.') > -1))
                {
                    e.Handled = true;
                }
            }
            // Para campos numéricos enteros
            else if (txt == txtCuentaID || txt == txtIntentosBloqueo)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            // Para el PIN (4 dígitos)
            else if (txt == txtPIN)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }

                if (txt.Text.Length >= 4 && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void textBox_Enter(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt.Enabled && !txt.ReadOnly)
            {
                txt.BackColor = Color.LightBlue;
            }
        }

        private void textBox_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt.Enabled && !txt.ReadOnly)
            {
                txt.BackColor = Color.White;
            }
            else
            {
                txt.BackColor = Color.FromArgb(240, 240, 240);
            }
        }

        private void txtPIN_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permite dígitos y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            // Limita a 4 caracteres
            if (txtPIN.Text.Length >= 4 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}