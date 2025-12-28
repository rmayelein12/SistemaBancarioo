// ===== CORRECCIONES PARA frmEditBeneficiario.cs =====
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entidades.Usuarios;
using Logica.Usuarios;

namespace Presentacion.usuarios
{
    public partial class frmEditBeneficiario : Form
    {
        public frmEditBeneficiario()
        {
            InitializeComponent();
        }

        ClienteLN oln = new ClienteLN();
        private bool esNuevo = true;

        public Beneficiario CrearObjeto()
        {
            int id = esNuevo ? 0 : int.Parse(textBox10.Text);
            int idcli = Convert.ToInt32(comboBox1.SelectedValue);
            string nom = textBox2.Text.Trim();
            string ape = textBox3.Text.Trim();
            string ced = textBox4.Text.Trim();
            string cuentb = textBox5.Text.Trim();
            string ban = textBox6.Text.Trim();
            string tip = Convert.ToString(comboBox2.SelectedValue);
            string ema = textBox8.Text.Trim();
            string tel = textBox9.Text.Trim();
            bool activo = checkBox1.Checked;
            DateTime fechaReg = dateTimePicker1.Value;

            Beneficiario oc = new Beneficiario(id, idcli, nom, ape, ced, cuentb, ban, tip, ema, tel, activo, fechaReg);
            return oc;
        }

        public void mostrarClientel()
        {
            try
            {
                var clientes = oln.ShowCliente("");
                comboBox1.DataSource = clientes;
                comboBox1.DisplayMember = "Nombre";
                comboBox1.ValueMember = "Id";

                if (comboBox1.Items.Count > 0)
                {
                    comboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }

        public void CargarTiposCuenta()
        {
            try
            {
                var tiposCuenta = new List<dynamic>
                {
                    new { Codigo = "AH", Descripcion = "Ahorro" },
                    new { Codigo = "CC", Descripcion = "Corriente" },
                    new { Codigo = "AV", Descripcion = "Ahorros Vista" },
                    new { Codigo = "CP", Descripcion = "Cuenta Plazo" }
                };

                comboBox2.DataSource = tiposCuenta;
                comboBox2.DisplayMember = "Descripcion";
                comboBox2.ValueMember = "Codigo";

                if (comboBox2.Items.Count > 0)
                {
                    comboBox2.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tipos de cuenta: " + ex.Message);
            }
        }

        public void SetDatos(Beneficiario oc)
        {
            try
            {
                esNuevo = false;
                textBox10.Text = oc.Id.ToString();

                // Buscar y seleccionar el cliente correcto
                for (int i = 0; i < comboBox1.Items.Count; i++)
                {
                    comboBox1.SelectedIndex = i;
                    if (Convert.ToInt32(comboBox1.SelectedValue) == oc.IdCliente)
                    {
                        break;
                    }
                }

                textBox2.Text = oc.Nombre ?? "";
                textBox3.Text = oc.Apellido ?? "";
                textBox4.Text = oc.Cedula ?? "";
                textBox5.Text = oc.CuentaBeneficiario ?? "";
                textBox6.Text = oc.BancoDestino ?? "";
                textBox8.Text = oc.Email ?? "";
                textBox9.Text = oc.Telefono ?? "";
                dateTimePicker1.Value = oc.Fecharegistro;
                checkBox1.Checked = oc.Activo;

                // Buscar y seleccionar el tipo de cuenta correcto
                if (!string.IsNullOrEmpty(oc.Tipocuenta))
                {
                    for (int i = 0; i < comboBox2.Items.Count; i++)
                    {
                        comboBox2.SelectedIndex = i;
                        if (comboBox2.SelectedValue?.ToString() == oc.Tipocuenta)
                        {
                            break;
                        }
                    }
                }

                // Cambiar el color del checkbox para indicar estado
                ActualizarEstadoVisual();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void ActualizarEstadoVisual()
        {
            if (checkBox1.Checked)
            {
                checkBox1.ForeColor = Color.Green;
                checkBox1.Text = "Activo";
            }
            else
            {
                checkBox1.ForeColor = Color.Red;
                checkBox1.Text = "Inactivo";
            }
        }

        public Boolean Validar()
        {
            bool val = true;
            string errores = "";

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                errores += "- El nombre es obligatorio\n";
                val = false;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                errores += "- El apellido es obligatorio\n";
                val = false;
            }

            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                errores += "- La cédula es obligatoria\n";
                val = false;
            }

            if (comboBox1.SelectedValue == null)
            {
                errores += "- Debe seleccionar un cliente\n";
                val = false;
            }

            if (comboBox2.SelectedValue == null)
            {
                errores += "- Debe seleccionar un tipo de cuenta\n";
                val = false;
            }

            if (!esNuevo && string.IsNullOrWhiteSpace(textBox10.Text))
            {
                errores += "- Error: ID de beneficiario no válido\n";
                val = false;
            }

            if (!val)
            {
                MessageBox.Show("Errores encontrados:\n" + errores, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return val;
        }

        public void Guardar()
        {
            try
            {
                if (Validar())
                {
                    string estadoTexto = checkBox1.Checked ? "activo" : "inactivo";
                    var confirmacion = MessageBox.Show($"¿Confirma guardar el beneficiario como {estadoTexto}?",
                                                     "Confirmar estado",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question);

                    if (confirmacion == DialogResult.Yes)
                    {
                        this.DialogResult = DialogResult.OK;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void frmEditBeneficiario_Load(object sender, EventArgs e)
        {
            mostrarClientel();
            CargarTiposCuenta();

            if (esNuevo)
            {
                textBox10.Text = "0";
                dateTimePicker1.Value = DateTime.Now;
                checkBox1.Checked = true; // Activo por defecto
            }

            ActualizarEstadoVisual();
        }

        public void ConfigurarComoNuevo()
        {
            esNuevo = true;
            textBox10.Text = "0";
            dateTimePicker1.Value = DateTime.Now;
            checkBox1.Checked = true;
            ActualizarEstadoVisual();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEstadoVisual();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lógica adicional si es necesario
        }
    }
}