using Entidades.Transacciones;
using Logica;
using Logica.Transacciones;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Transacciones
{
    public partial class FrmEditarTipoTransaccion : Form
    {
        private TipoTransaccionesLN tipoTransaccionLN;
        private TipoTransacciones tipoSeleccionado;
        private bool esNuevo;

        public FrmEditarTipoTransaccion()
        {
            InitializeComponent();
            tipoTransaccionLN = new TipoTransaccionesLN();
            esNuevo = true;
            ConfigurarFormulario();
        }

        public FrmEditarTipoTransaccion(TipoTransacciones tipo)
        {
            InitializeComponent();
            tipoTransaccionLN = new TipoTransaccionesLN();
            tipoSeleccionado = tipo;
            esNuevo = false;
            ConfigurarFormulario();
            CargarDatos();
        }

        private void ConfigurarFormulario()
        {
            this.Text = esNuevo ? "Nuevo Tipo de Transacción" : "Editar Tipo de Transacción";
            lblTitulo.Text = esNuevo ? "CREAR NUEVO TIPO DE TRANSACCIÓN" : "MODIFICAR TIPO DE TRANSACCIÓN";

            // ✅ VALORES INICIALES SEGUROS
            if (esNuevo)
            {
                txtComisionFija.Text = "0.00";
                txtComisionPorcentaje.Text = "0.00";
                txtMontoMaximo.Text = "0.00";
                chkActivo.Checked = true;
            }

            // Configurar validaciones numéricas
            txtComisionFija.KeyPress += ValidarDecimal;
            txtComisionPorcentaje.KeyPress += ValidarDecimal;
            txtMontoMaximo.KeyPress += ValidarDecimal;

            // Configurar colores y estilos
            AplicarEstilos();

            // Configurar tooltip
            ConfigurarTooltips();
        }

        private void ConfigurarTooltips()
        {
            ToolTip tooltip = new ToolTip();
            tooltip.SetToolTip(txtNombre, "Nombre descriptivo del tipo de transacción");
            tooltip.SetToolTip(txtDescripcion, "Descripción detallada del tipo de transacción");
            tooltip.SetToolTip(chkRequiereAutorizacion, "Marque si este tipo requiere autorización especial");
            tooltip.SetToolTip(txtComisionFija, "Comisión fija en moneda local");
            tooltip.SetToolTip(txtComisionPorcentaje, "Comisión como porcentaje del monto (0-100)");
            tooltip.SetToolTip(txtMontoMaximo, "Monto máximo permitido (0 = sin límite)");
            tooltip.SetToolTip(chkActivo, "Estado del tipo de transacción");
        }

        private void AplicarEstilos()
        {
            // Panel principal
            pnlPrincipal.BackColor = Color.White;

            // Panel de título
            pnlTitulo.BackColor = Color.FromArgb(52, 73, 94);
            lblTitulo.ForeColor = Color.White;

            // Botones
            btnGuardar.BackColor = Color.FromArgb(46, 204, 113);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;

            btnCancelar.BackColor = Color.FromArgb(231, 76, 60);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;

            btnLimpiar.BackColor = Color.FromArgb(52, 152, 219);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;

            // Grupos
            foreach (GroupBox gb in this.Controls.OfType<GroupBox>())
            {
                gb.ForeColor = Color.FromArgb(52, 73, 94);
                gb.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }

            // Labels
            foreach (Label lbl in this.Controls.OfType<Label>().Where(l => l != lblTitulo))
            {
                lbl.ForeColor = Color.FromArgb(44, 62, 80);
                lbl.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            }
        }

        private void CargarDatos()
        {
            if (tipoSeleccionado != null)
            {
                txtNombre.Text = tipoSeleccionado.Nombre;
                txtDescripcion.Text = tipoSeleccionado.Descripcion;
                chkRequiereAutorizacion.Checked = tipoSeleccionado.RequiereAutorizacion;
                txtComisionFija.Text = tipoSeleccionado.Comisionfija.ToString("F2");
                txtComisionPorcentaje.Text = tipoSeleccionado.Comisionporcentaje.ToString("F2");
                txtMontoMaximo.Text = tipoSeleccionado.Montomaximo.ToString("F2");
                chkActivo.Checked = tipoSeleccionado.Activo;
            }
        }

        private void ValidarDecimal(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            // Permitir dígitos, punto decimal, backspace y delete
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            // Solo permitir un punto decimal
            if (e.KeyChar == '.' && textBox.Text.Contains('.'))
            {
                e.Handled = true;
                return;
            }

            // ✅ LIMITAR LONGITUD SEGÚN EL CAMPO
            string nuevoTexto = textBox.Text;
            if (!char.IsControl(e.KeyChar))
            {
                nuevoTexto = textBox.Text.Insert(textBox.SelectionStart, e.KeyChar.ToString());
            }

            // Límites específicos por campo
            if (textBox == txtComisionFija && nuevoTexto.Length > 7) // 9999.99
            {
                e.Handled = true;
            }
            else if (textBox == txtComisionPorcentaje && nuevoTexto.Length > 5) // 99.99
            {
                e.Handled = true;
            }
            else if (textBox == txtMontoMaximo && nuevoTexto.Length > 9) // 999999.99
            {
                e.Handled = true;
            }
        }
        private bool ValidarCampos()
        {
            string errores = "";

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                errores += "• El nombre es obligatorio.\n";

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                errores += "• La descripción es obligatoria.\n";

            // ✅ VALIDACIÓN MEJORADA PARA COMISIÓN FIJA
            if (!decimal.TryParse(txtComisionFija.Text, out decimal comisionFija) || comisionFija < 0)
                errores += "• La comisión fija debe ser un número válido mayor o igual a 0.\n";
            else if (comisionFija > 9999.99m) // ✅ Limitar a 4 dígitos + 2 decimales
                errores += "• La comisión fija no puede exceder 9999.99.\n";

            // ✅ VALIDACIÓN MEJORADA PARA COMISIÓN PORCENTAJE  
            if (!decimal.TryParse(txtComisionPorcentaje.Text, out decimal comisionPorcentaje) ||
                comisionPorcentaje < 0 || comisionPorcentaje > 99.99m) // ✅ Limitar a 99.99%
                errores += "• La comisión porcentaje debe estar entre 0 y 99.99.\n";

            // ✅ VALIDACIÓN MEJORADA PARA MONTO MÁXIMO
            if (!decimal.TryParse(txtMontoMaximo.Text, out decimal montoMaximo) || montoMaximo < 0)
                errores += "• El monto máximo debe ser un número válido mayor o igual a 0.\n";
            else if (montoMaximo > 999999.99m) // ✅ Limitar a 6 dígitos + 2 decimales
                errores += "• El monto máximo no puede exceder 999999.99.\n";

            if (!string.IsNullOrEmpty(errores))
            {
                MessageBox.Show($"Se encontraron los siguientes errores:\n\n{errores}",
                               "Errores de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private TipoTransacciones CrearObjetoTipoTransaccion()
        {
            var tipo = new TipoTransacciones();

            // ✅ NO asignar ID para nuevos registros
            if (!esNuevo && tipoSeleccionado != null)
                tipo.Id = tipoSeleccionado.Id;

            tipo.Nombre = txtNombre.Text.Trim();
            tipo.Descripcion = txtDescripcion.Text.Trim();
            tipo.RequiereAutorizacion = chkRequiereAutorizacion.Checked;

            // ✅ Parsear con valores por defecto seguros
            if (decimal.TryParse(txtComisionFija.Text, out decimal comisionFija))
                tipo.Comisionfija = comisionFija;
            else
                tipo.Comisionfija = 0;

            if (decimal.TryParse(txtComisionPorcentaje.Text, out decimal comisionPorcentaje))
                tipo.Comisionporcentaje = comisionPorcentaje;
            else
                tipo.Comisionporcentaje = 0;

            if (decimal.TryParse(txtMontoMaximo.Text, out decimal montoMaximo))
                tipo.Montomaximo = montoMaximo;
            else
                tipo.Montomaximo = 0;

            tipo.Activo = chkActivo.Checked;

            return tipo;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (!ValidarCampos()) return;

            try
            {
                var tipo = CrearObjetoTipoTransaccion();
                bool exito;

                if (esNuevo)
                {
                    exito = tipoTransaccionLN.CrearTipoTransaccion(tipo);
                    if (exito)
                    {
                        MessageBox.Show("Tipo de transacción creado exitosamente.", "Éxito",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo crear el tipo de transacción.", "Error",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // ✅ AGREGAR DEBUGGING PARA VER QUÉ ESTÁ PASANDO
                    System.Diagnostics.Debug.WriteLine($"Actualizando tipo ID: {tipo.Id}");
                    System.Diagnostics.Debug.WriteLine($"Nombre: {tipo.Nombre}");

                    exito = tipoTransaccionLN.ActualizarTipoTransaccion(tipo);
                    if (exito)
                    {
                        MessageBox.Show("Tipo de transacción actualizado exitosamente.", "Éxito",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el tipo de transacción.", "Error",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (LogicaExcepciones lex)
            {
                MessageBox.Show($"Error de validación: {lex.Message}", "Error de Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"Error completo: {ex}");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            chkRequiereAutorizacion.Checked = false;
            txtComisionFija.Text = "0.00";      // ✅ Valor seguro
            txtComisionPorcentaje.Text = "0.00"; // ✅ Valor seguro
            txtMontoMaximo.Text = "0.00";       // ✅ Valor seguro
            chkActivo.Checked = true;
            txtNombre.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (CamposModificados())
            {
                DialogResult result = MessageBox.Show(
                    "¿Está seguro de que desea salir sin guardar los cambios?",
                    "Confirmar Salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                    return;
            }

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool CamposModificados()
        {
            if (esNuevo)
            {
                return !string.IsNullOrWhiteSpace(txtNombre.Text) ||
                       !string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
                       txtComisionFija.Text != "0.00" ||
                       txtComisionPorcentaje.Text != "0.00" ||
                       txtMontoMaximo.Text != "0.00";
            }
            else
            {
                return txtNombre.Text != tipoSeleccionado.Nombre ||
                       txtDescripcion.Text != tipoSeleccionado.Descripcion ||
                       chkRequiereAutorizacion.Checked != tipoSeleccionado.RequiereAutorizacion ||
                       txtComisionFija.Text != tipoSeleccionado.Comisionfija.ToString("F2") ||
                       txtComisionPorcentaje.Text != tipoSeleccionado.Comisionporcentaje.ToString("F2") ||
                       txtMontoMaximo.Text != tipoSeleccionado.Montomaximo.ToString("F2") ||
                       chkActivo.Checked != tipoSeleccionado.Activo;
            }
        }

        private void FrmEditarTipoTransaccion_Load(object sender, EventArgs e)
        {
            txtNombre.Focus();

            // Centrar el formulario
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void txtNombre_Enter(object sender, EventArgs e)
        {
            (sender as TextBox).BackColor = Color.FromArgb(230, 244, 255);
        }

        private void txtNombre_Leave(object sender, EventArgs e)
        {
            (sender as TextBox).BackColor = Color.White;
        }

        private void txtDescripcion_Enter(object sender, EventArgs e)
        {
            (sender as TextBox).BackColor = Color.FromArgb(230, 244, 255);
        }

        private void txtDescripcion_Leave(object sender, EventArgs e)
        {
            (sender as TextBox).BackColor = Color.White;
        }

        private void txtComisionFija_Enter(object sender, EventArgs e)
        {
            (sender as TextBox).BackColor = Color.FromArgb(230, 244, 255);
        }

        private void txtComisionFija_Leave(object sender, EventArgs e)
        {
            (sender as TextBox).BackColor = Color.White;
        }

        private void txtComisionPorcentaje_Enter(object sender, EventArgs e)
        {
            (sender as TextBox).BackColor = Color.FromArgb(230, 244, 255);
        }

        private void txtComisionPorcentaje_Leave(object sender, EventArgs e)
        {
            (sender as TextBox).BackColor = Color.White;
        }

        private void txtMontoMaximo_Enter(object sender, EventArgs e)
        {
            (sender as TextBox).BackColor = Color.FromArgb(230, 244, 255);
        }

        private void txtMontoMaximo_Leave(object sender, EventArgs e)
        {
            (sender as TextBox).BackColor = Color.White;
        }
    }
}