using Entidades.Cuentas;
using Logica;
using Logica.Cuentas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Datos.Cuentas
{
    public partial class FrmEditSucursal : Form
    {
        private SucursalLN sucursalLN;
        private Entidades.Cuentas.Sucursal sucursal;
        private bool esEdicion;
        public FrmEditSucursal()
        {
            InitializeComponent();
            sucursalLN = new SucursalLN();
            sucursal = new Entidades.Cuentas.Sucursal(); // Crear nueva instancia
            esEdicion = false;
            this.Text = "Nueva Sucursal";
        }
        public FrmEditSucursal(Entidades.Cuentas.Sucursal sucursalAEditar)
        {
            InitializeComponent();
            sucursalLN = new SucursalLN();
            sucursal = sucursalAEditar; // Usar la sucursal recibida
            esEdicion = true;
            this.Text = "Editar Sucursal";
        }

        private void FrmEditSucursal_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();

            if (esEdicion)
            {
                CargarDatosSucursal();
            }
            else
            {
                // Valores por defecto para nueva sucursal
                chkActiva.Checked = true;
                dtpFechaApertura.Value = DateTime.Now;
            }
        }

        private void ConfigurarFormulario()
        {
            // Configurar límites de texto
            txtNombre.MaxLength = 100;
            txtDireccion.MaxLength = 200;
            txtTelefono.MaxLength = 20;
            txtCodigo.MaxLength = 10;
            txtGerente.MaxLength = 100;
        }

        private void CargarDatosSucursal()
        {
            if (sucursal != null)
            {
                txtNombre.Text = sucursal.Nombre ?? "";
                txtDireccion.Text = sucursal.Direccion ?? "";
                txtTelefono.Text = sucursal.Telefono ?? "";
                txtCodigo.Text = sucursal.Codigo ?? "";
                txtGerente.Text = sucursal.Gerente ?? "";
                chkActiva.Checked = sucursal.Activa;
                dtpFechaApertura.Value = sucursal.FechaApertura;
            }
        }

        private bool ValidarDatos()
        {
            // Validar nombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre de la sucursal es obligatorio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            // Validar dirección
            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                MessageBox.Show("La dirección es obligatoria", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDireccion.Focus();
                return false;
            }

            // Validar código
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("El código de la sucursal es obligatorio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return false;
            }

            // Validar gerente
            if (string.IsNullOrWhiteSpace(txtGerente.Text))
            {
                MessageBox.Show("El nombre del gerente es obligatorio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGerente.Focus();
                return false;
            }

            // Validar teléfono (opcional pero si se ingresa debe ser válido)
            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                if (txtTelefono.Text.Length < 7)
                {
                    MessageBox.Show("El teléfono debe tener al menos 7 dígitos", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefono.Focus();
                    return false;
                }
            }

            return true;
        }

        private void AsignarDatosASucursal()
        {
            sucursal.Nombre = txtNombre.Text.Trim();
            sucursal.Direccion = txtDireccion.Text.Trim();
            sucursal.Telefono = txtTelefono.Text.Trim();
            sucursal.Codigo = txtCodigo.Text.Trim().ToUpper();
            sucursal.Gerente = txtGerente.Text.Trim();
            sucursal.Activa = chkActiva.Checked;
            sucursal.FechaApertura = dtpFechaApertura.Value;
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            try
            {
                // Asignar datos del formulario al objeto sucursal
                AsignarDatosASucursal();

                bool resultado;

                if (esEdicion)
                {
                    // Actualizar sucursal existente
                    resultado = sucursalLN.UpdateSucursal(sucursal);
                }
                else
                {
                    // Insertar nueva sucursal - CORREGIDO: InsertSucursal en lugar de CreateSucursal
                    resultado = sucursalLN.InsertSucursal(sucursal);
                }

                if (resultado)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo guardar la sucursal", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (LogicaExcepciones ex)
            {
                MessageBox.Show($"Error de lógica: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}\n\nDetalles: {ex.StackTrace}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtCodigo_Leave(object sender, EventArgs e)
        {
            // Convertir código a mayúsculas automáticamente
            txtCodigo.Text = txtCodigo.Text.ToUpper();
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números, guiones, paréntesis y espacios
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '-' && e.KeyChar != '(' && e.KeyChar != ')' && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            txtDireccion.Text = "";
            txtTelefono.Text = "";
            txtCodigo.Text = "";
            txtGerente.Text = "";
            chkActiva.Checked = true;
            dtpFechaApertura.Value = DateTime.Now;
            txtNombre.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }
    }
}