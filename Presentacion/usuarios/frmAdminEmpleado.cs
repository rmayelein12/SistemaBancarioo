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
    public partial class frmAdminEmpleado : Form
    {
        public frmAdminEmpleado()
        {
            InitializeComponent();
            ConfigurarComboBox();
        }

        EmpleadoLN oln = new EmpleadoLN();

        private void ConfigurarComboBox()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.Add("Activos");
            cmbEstado.Items.Add("Inactivos");
            cmbEstado.SelectedIndex = 0;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public void ListarEmpleado()
        {
            ListarEmpleado("");
        }

        private void ActualizarEstadisticas()
        {
            var todosEmpleados = oln.ShowEmpleado("").ToList();

            // Total empleados
            var totalCount = todosEmpleados.Count;
            if (Controls.Find("lblTotalEmpleados", true).Length > 0)
                ((Label)Controls.Find("lblTotalEmpleados", true)[0]).Text = totalCount.ToString();

            // Empleados activos
            var activosCount = todosEmpleados.Count(e => e.Activo);
            if (Controls.Find("lblEmpleadosActivos", true).Length > 0)
                ((Label)Controls.Find("lblEmpleadosActivos", true)[0]).Text = activosCount.ToString();

            // Sueldo total (solo empleados activos)
            var sueldoTotal = todosEmpleados.Where(e => e.Activo).Sum(e => Convert.ToDecimal(e.Salario));
            if (Controls.Find("lblSueldoTotal", true).Length > 0)
                ((Label)Controls.Find("lblSueldoTotal", true)[0]).Text = sueldoTotal.ToString("N2");
        }

        public void ListarEmpleado(string val)
        {
            var empleados = oln.ShowEmpleado(val).ToList();

            if (cmbEstado?.SelectedItem != null)
            {
                switch (cmbEstado.SelectedItem.ToString())
                {
                    case "Activos":
                        empleados = empleados.Where(e => e.Activo).ToList();
                        break;
                    case "Inactivos":
                        empleados = empleados.Where(e => !e.Activo).ToList();
                        break;
                }
            }

            dataGridView1.DataSource = empleados;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.DataBoundItem is Empleado emp)
                {
                    if (!emp.Activo)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                        row.DefaultCellStyle.ForeColor = Color.DarkGray;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }

            ActualizarEstadisticas();
        }

        private void frmAdminEmpleado_Load(object sender, EventArgs e)
        {
            ListarEmpleado();
            this.WindowState = FormWindowState.Maximized; // Cambiar a maximizado
        }
       

        public void Nuevo()
        {
            try
            {
                frmEditEmpleado frm = new frmEditEmpleado();
                frm.lblTitle.Text = "Ingresar datos del Nuevo Empleado";

                // Configurar explícitamente el modo inserción
                frm.ConfigurarModoInsercion();

                frm.ShowDialog();
                if (frm.DialogResult == DialogResult.OK)
                {
                    Empleado op = frm.CrearObjeto();
                    oln.CreateEmpleado(op);
                    frm.Close();
                    MessageBox.Show("Se ha ingresado el Empleado...", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    frm.Close();
                    MessageBox.Show("Ingreso cancelado...", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                ListarEmpleado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar Empleado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void Modificar()
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    frmEditEmpleado frm = new frmEditEmpleado();
                    frm.lblTitle.Text = "Actualizar Empleado";

                    Empleado oax = dataGridView1.CurrentRow.DataBoundItem as Empleado;
                    frm.SetDatos(oax);
                    frm.ShowDialog();
                    if (frm.DialogResult == DialogResult.OK)
                    {
                        Empleado objp = frm.CrearObjeto();
                        oln.UpdateEmpleado(objp);
                        frm.Close();
                        MessageBox.Show("Se ha actualizado el Empleado...", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        frm.Close();
                        MessageBox.Show("Actualizacion cancelada...", "Información",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione un empleado para modificar.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                ListarEmpleado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el Empleado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Eliminar()
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    Empleado obp = dataGridView1.CurrentRow.DataBoundItem as Empleado;

                    if (!obp.Activo)
                    {
                        MessageBox.Show("Este empleado ya está inactivo.", "Información",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var res = MessageBox.Show($"¿Está seguro de desactivar al empleado {obp.Nombre} {obp.Apellido}?",
                        "Desactivar Empleado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (res == DialogResult.Yes)
                    {
                        oln.DeleteEmpleado(obp);
                        MessageBox.Show("Empleado desactivado exitosamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione un empleado para desactivar.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                ListarEmpleado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desactivar Empleado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ListarEmpleado(textBox1.Text);
        }

        private void lblEstado_Click(object sender, EventArgs e) { }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListarEmpleado();
        }

        private void panelStats_Paint(object sender, PaintEventArgs e) { }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Nuevo();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Modificar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Eliminar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            ListarEmpleado();
            MessageBox.Show("Datos actualizados", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}