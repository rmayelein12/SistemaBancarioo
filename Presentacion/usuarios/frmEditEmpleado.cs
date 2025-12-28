using Entidades.Usuarios;
using Logica.Cuentas;
using Logica.Usuarios; // Para acceder a SucursalLN
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Presentacion.usuarios
{
    public partial class frmEditEmpleado : Form
    {
        // Propiedad para determinar si es modo edición o inserción
        public bool EsModoEdicion { get; set; } = false;

        // Instancia para manejar sucursales
        SucursalLN sucursalLN = new SucursalLN();

        public frmEditEmpleado()
        {
            InitializeComponent();
            CargarSucursales();
        }

        public Empleado CrearObjeto()
        {
            // Para inserción, si el ID está vacío o es 0, dejamos que la base de datos genere el ID
            int id = 0;
            if (!string.IsNullOrEmpty(textBox10.Text) && textBox10.Text != "0")
            {
                id = int.Parse(textBox10.Text);
            }

            string nom = textBox1.Text;
            string ape = textBox2.Text;
            string dni = textBox3.Text;
            string car = textBox4.Text;

            // Obtener ID de sucursal del ComboBox
            int idsuc = 0;
            if (comboBoxSucursal.SelectedValue != null)
            {
                idsuc = (int)comboBoxSucursal.SelectedValue;
            }

            decimal sal = decimal.Parse(textBox6.Text);
            DateTime fechaIng = dateTimePicker1.Value;
            string tel = textBox7.Text;
            string email = textBox8.Text;
            bool est = checkBox1.Checked;

            Empleado oc = new Empleado(id, nom, ape, dni, car, idsuc, sal, fechaIng, tel, email, est);
            return oc;
        }

        public void SetDatos(Empleado oc)
        {
            // Cuando se establecen datos, significa que es modo edición
            EsModoEdicion = true;

            textBox10.Text = oc.EmpleadoID.ToString();
            textBox1.Text = oc.Nombre;
            textBox2.Text = oc.Apellido;
            textBox3.Text = oc.DNI;
            textBox4.Text = oc.Cargo;

            // Establecer sucursal en el ComboBox
            comboBoxSucursal.SelectedValue = oc.SucursalID;

            textBox6.Text = oc.Salario.ToString();
            dateTimePicker1.Value = oc.FechaIngreso;
            textBox7.Text = oc.Telefono;
            textBox8.Text = oc.Email;
            checkBox1.Checked = oc.Activo;

            // Configurar el estado del TextBox ID después de establecer los datos
            ConfigurarTextBoxID();
        }

        // Método para cargar sucursales en el ComboBox
        private void CargarSucursales()
        {
            try
            {
                var sucursales = sucursalLN.ShowSucursalFiltro("").ToList();

                comboBoxSucursal.DataSource = sucursales;
                comboBoxSucursal.DisplayMember = "Nombre"; // Cambia por el campo que quieras mostrar
                comboBoxSucursal.ValueMember = "SucursalID";
                comboBoxSucursal.DropDownStyle = ComboBoxStyle.DropDownList;

                // Seleccionar el primer elemento por defecto si hay sucursales
                if (sucursales.Count > 0)
                {
                    comboBoxSucursal.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar sucursales: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para configurar si el TextBox ID es editable o no
        private void ConfigurarTextBoxID()
        {
            if (EsModoEdicion)
            {
                // Modo edición: deshabilitar el TextBox ID
                textBox10.Enabled = false;
                textBox10.BackColor = Color.LightGray;
                textBox10.ForeColor = Color.DarkGray;
            }
            else
            {
                // Modo inserción: habilitar el TextBox ID
                textBox10.Enabled = true;
                textBox10.BackColor = Color.White;
                textBox10.ForeColor = Color.Black;
                textBox10.Text = ""; // Vacío para que se genere automáticamente
            }
        }

        // Método público para configurar modo inserción
        public void ConfigurarModoInsercion()
        {
            EsModoEdicion = false;
            ConfigurarTextBoxID();
        }

        public Boolean Validar()
        {
            Boolean val = false;
            if (!textBox1.Text.Equals("") && !textBox2.Text.Equals("") && !textBox3.Text.Equals("") && comboBoxSucursal.SelectedValue != null)
            {
                val = true;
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
                else
                    MessageBox.Show("Los campos con (*) son obligatorios");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void frmEditEmpleado_Load(object sender, EventArgs e)
        {
            // Si no se han establecido datos al cargar, es modo inserción
            if (!EsModoEdicion)
            {
                ConfigurarModoInsercion();
            }
        }

        // Métodos para efectos visuales de botones
        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.FromArgb(46, 204, 113);
            button1.Cursor = Cursors.Hand;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.FromArgb(39, 174, 96);
            button1.Cursor = Cursors.Default;
        }

        private void buttonCancel_MouseEnter(object sender, EventArgs e)
        {
            buttonCancel.BackColor = Color.FromArgb(244, 67, 54);
            buttonCancel.Cursor = Cursors.Hand;
        }

        private void buttonCancel_MouseLeave(object sender, EventArgs e)
        {
            buttonCancel.BackColor = Color.FromArgb(231, 76, 60);
            buttonCancel.Cursor = Cursors.Default;
        }
    }
}