using Entidades.Usuarios;
using Logica.Cuentas;
using Logica.Usuarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.usuarios
{
    public partial class Frm_EditCliente : Form
    {
        private Cliente editar;
        ClienteLN oln = new ClienteLN();

        public Frm_EditCliente()
        {
            InitializeComponent();
        }

        // Propiedad para establecer el cliente a editar
        public Cliente ClienteEditar
        {
            get { return editar; }
            set { editar = value; }
        }

        public Cliente CrearObjeto()
        {
            try
            {
                // Parsear ID
                int id = 0;
                if (!string.IsNullOrEmpty(txtClienteID.Text))
                {
                    if (!int.TryParse(txtClienteID.Text, out id))
                    {
                        throw new Exception("El ID del cliente debe ser un número válido");
                    }
                }

                // Validar campos obligatorios
                string nom = txtNombre.Text?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(nom))
                {
                    throw new Exception("El nombre es obligatorio");
                }

                string ape = txtApellido.Text?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(ape))
                {
                    throw new Exception("El apellido es obligatorio");
                }

                string ced = txtDNI.Text?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(ced))
                {
                    throw new Exception("La cédula es obligatoria");
                }

                string dir = txtDireccion.Text?.Trim() ?? "";
                string tel = txtTelefono.Text?.Trim() ?? "";

                string email = txtEmail.Text?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(email))
                {
                    throw new Exception("El email es obligatorio");
                }

                // Validar y obtener fecha de nacimiento
                DateTime fechaNac = dtpFechaNacimiento.Value;

                string ocup = txtOcupacion.Text?.Trim() ?? "";

                // Parsear ingresos
                decimal ing = 0;
                string ingresosTexto = txtIngresos.Text?.Trim() ?? "0";
                if (!decimal.TryParse(ingresosTexto, out ing))
                {
                    throw new Exception("Los ingresos deben ser un número válido");
                }

                DateTime fechaReg = DateTime.Now; // Fecha de registro actual

                // Validar Sucursal
                int idSucursal = 1; // Valor por defecto
                if (cboSucursal.SelectedValue != null)
                {
                    if (!int.TryParse(cboSucursal.SelectedValue.ToString(), out idSucursal))
                    {
                        throw new Exception("Debe seleccionar una sucursal válida");
                    }
                }

                // Validar Ejecutivo
                int idEje = 1; // Valor por defecto
                if (cboEjecutivo.SelectedValue != null)
                {
                    if (!int.TryParse(cboEjecutivo.SelectedValue.ToString(), out idEje))
                    {
                        throw new Exception("Debe seleccionar un ejecutivo válido");
                    }
                }

                // Determinar estado
                string est = "Activo"; // Valor por defecto
                if (radioButton1.Checked)
                {
                    est = "Activo";
                }
                else if (radioButton2.Checked)
                {
                    est = "Inactivo";
                }

                Cliente oc = new Cliente(id, nom, ape, ced, dir, tel, email, fechaNac, ocup, ing, fechaReg, idSucursal, est, idEje);
                return oc;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear objeto Cliente: " + ex.Message);
            }
        }

        public void CargarSucursales()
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

        public void CargarEmpleados()
        {
            try
            {
                EmpleadoLN empleadoLN = new EmpleadoLN();
                var empleados = empleadoLN.ShowEmpleado("");

                cboEjecutivo.DataSource = empleados;
                cboEjecutivo.DisplayMember = "Nombre";
                cboEjecutivo.ValueMember = "EmpleadoID";

                if (cboEjecutivo.Items.Count > 0)
                    cboEjecutivo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SetDatos(Cliente oc)
        {
            try
            {
                if (oc != null)
                {
                    txtClienteID.Text = oc.Id.ToString();
                    txtNombre.Text = oc.Nombre ?? "";
                    txtApellido.Text = oc.Apellido ?? "";
                    txtDNI.Text = oc.Cedula ?? "";
                    txtDireccion.Text = oc.Direccion ?? "";
                    txtTelefono.Text = oc.Telefono ?? "";
                    txtEmail.Text = oc.Email ?? "";
                    dtpFechaNacimiento.Value = oc.Fechanacimiento;
                    txtOcupacion.Text = oc.Ocupacion ?? "";
                    txtIngresos.Text = oc.Ingresos.ToString("F2");

                    // Seleccionar sucursal por valor
                    if (cboSucursal.Items.Count > 0)
                    {
                        cboSucursal.SelectedValue = oc.IdSucursal;
                        if (cboSucursal.SelectedIndex == -1)
                        {
                            MessageBox.Show($"No se encontró la sucursal con ID {oc.IdSucursal}. Se seleccionará la primera de la lista.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            cboSucursal.SelectedIndex = 0;
                        }
                    }

                    // Seleccionar ejecutivo por valor
                    if (cboEjecutivo.Items.Count > 0)
                    {
                        cboEjecutivo.SelectedValue = oc.Idejecutivo;
                        if (cboEjecutivo.SelectedIndex == -1)
                        {
                            MessageBox.Show($"No se encontró el ejecutivo con ID {oc.Idejecutivo}. Se seleccionará el primero de la lista.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            cboEjecutivo.SelectedIndex = 0;
                        }
                    }

                    // Establecer estado
                    if (oc.Activo?.Equals("Activo", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        radioButton1.Checked = true;
                    }
                    else if (oc.Activo?.Equals("Inactivo", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        radioButton2.Checked = true;
                    }
                    else
                    {
                        radioButton1.Checked = true; // Por defecto Activo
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
            if (editar == null)
            {
                // Modo NUEVO
                lblTitle.Text = "Registrar Nuevo Cliente";
                this.Text = "Nuevo Cliente";

                txtClienteID.Enabled = false;
                txtClienteID.ReadOnly = true;
                txtClienteID.BackColor = Color.WhiteSmoke;

                LimpiarCampos();
            }
            else
            {
                // Modo EDITAR
                lblTitle.Text = "Modificar Cliente";
                this.Text = "Editar Cliente";

                txtClienteID.Enabled = false;
                txtClienteID.ReadOnly = true;
                txtClienteID.BackColor = Color.WhiteSmoke;
            }

            AsignarEventos();
        }

        private void LimpiarCampos()
        {
            txtClienteID.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtDNI.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtOcupacion.Clear();
            txtIngresos.Text = "0.00";

            dtpFechaNacimiento.Value = DateTime.Now.AddYears(-18); // 18 años atrás por defecto

            radioButton1.Checked = true; // Activo por defecto

            if (cboSucursal.Items.Count > 0)
                cboSucursal.SelectedIndex = 0;
            if (cboEjecutivo.Items.Count > 0)
                cboEjecutivo.SelectedIndex = 0;
        }

        private void AsignarEventos()
        {
            TextBox[] textBoxes = { txtNombre, txtApellido, txtDNI, txtDireccion,
                                   txtTelefono, txtEmail, txtOcupacion, txtIngresos };

            foreach (TextBox txt in textBoxes)
            {
                if (txt != null)
                {
                    txt.Enter += TextBox_Enter;
                    txt.Leave += TextBox_Leave;
                }
            }

            // Evento específico para ingresos (solo números decimales)
            if (txtIngresos != null)
                txtIngresos.KeyPress += TxtIngresos_KeyPress;

            // Evento específico para teléfono (solo números)
            if (txtTelefono != null)
                txtTelefono.KeyPress += TxtNumerico_KeyPress;
        }

        private void TxtIngresos_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Permite números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // Solo permite un punto decimal
            if ((e.KeyChar == '.') && (txt.Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void TxtNumerico_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permite números y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null && txt.Enabled && !txt.ReadOnly)
            {
                txt.BackColor = Color.LightYellow;
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null)
            {
                if (txt.Enabled && !txt.ReadOnly)
                {
                    txt.BackColor = Color.White;
                }
                else
                {
                    txt.BackColor = Color.WhiteSmoke;
                }
            }
        }

        public Boolean Validar()
        {
            errorProvider1.Clear();
            Boolean val = true;
            string camposFaltantes = "";

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "El nombre es obligatorio");
                camposFaltantes += "Nombre, ";
                val = false;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                errorProvider1.SetError(txtApellido, "El apellido es obligatorio");
                camposFaltantes += "Apellido, ";
                val = false;
            }

            if (string.IsNullOrWhiteSpace(txtDNI.Text))
            {
                errorProvider1.SetError(txtDNI, "La cédula es obligatoria");
                camposFaltantes += "Cédula, ";
                val = false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "El email es obligatorio");
                camposFaltantes += "Email, ";
                val = false;
            }
            else if (!txtEmail.Text.Contains("@"))
            {
                errorProvider1.SetError(txtEmail, "El email debe tener un formato válido");
                camposFaltantes += "Email válido, ";
                val = false;
            }

            if (cboSucursal.SelectedValue == null)
            {
                errorProvider1.SetError(cboSucursal, "La sucursal es obligatoria");
                camposFaltantes += "Sucursal, ";
                val = false;
            }

            if (cboEjecutivo.SelectedValue == null)
            {
                errorProvider1.SetError(cboEjecutivo, "El ejecutivo es obligatorio");
                camposFaltantes += "Ejecutivo, ";
                val = false;
            }

            if (!val && !string.IsNullOrEmpty(camposFaltantes))
            {
                camposFaltantes = camposFaltantes.TrimEnd(',', ' ');
                MessageBox.Show($"Los siguientes campos son obligatorios o inválidos:\n{camposFaltantes}",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void Frm_EditCliente_Load(object sender, EventArgs e)
        {
            // Cargar combos primero
            CargarSucursales();
            CargarEmpleados();

            // Configurar formulario
            ConfigurarFormulario();

            // Luego asignar datos si es edición
            if (editar != null)
            {
                SetDatos(editar);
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
    }
}