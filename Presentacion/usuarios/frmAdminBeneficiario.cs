using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Entidades.Usuarios;
using Logica.Usuarios;
using Presentacion.Utilidades;

namespace Presentacion.usuarios
{
    public partial class frmAdminBeneficiario : Form
    {
        private BeneficiarioLN oln = new BeneficiarioLN();

        public frmAdminBeneficiario()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void frmAdminBeneficiario_Load(object sender, EventArgs e)
        {
            InicializarControles();
            ListarBeneficiario("");
            this.WindowState = FormWindowState.Maximized;
        }

        #region Configuración


        private void InicializarControles()
        {
            cmbTipo.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;
            cmbTipo.SelectedIndexChanged += (s, e) => ListarBeneficiario(textBox1.Text);
            cmbEstado.SelectedIndexChanged += (s, e) => ListarBeneficiario(textBox1.Text);
        }

        #endregion

        #region Datos y Filtros

        public void ListarBeneficiario(string val)
        {
            try
            {
                var todos = oln.ShowBeneficiario(val).ToList();
                var filtrados = AplicarFiltros(todos);
                dataGridView1.DataSource = filtrados;
                ActualizarContadores(todos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Beneficiario> AplicarFiltros(List<Beneficiario> lista)
        {
            var resultado = lista;

            if (cmbEstado.SelectedIndex == 1) resultado = resultado.Where(b => b.Activo).ToList();
            else if (cmbEstado.SelectedIndex == 2) resultado = resultado.Where(b => !b.Activo).ToList();

            return resultado;
        }

        private void ActualizarContadores(List<Beneficiario> lista)
        {
            int total = lista.Count;
            int activos = lista.Count(b => b.Activo);
            int inactivos = total - activos;

            lblTotalNumber.Text = total.ToString();
            lblActivosNumber.Text = activos.ToString();
            lblInactivosNumber.Text = inactivos.ToString();

            this.Text = $"Gestión de Beneficiarios - Total: {total} (Activos: {activos}, Inactivos: {inactivos})";
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Beneficiario beneficiario)
            {
                if (!beneficiario.Activo)
                {
                    e.CellStyle.BackColor = BankTheme.Gray100;
                    e.CellStyle.ForeColor = BankTheme.Gray600;
                }
            }
        }

        #endregion

        #region CRUD

        public void Nuevo()
        {
            try
            {
                frmEditBeneficiario frm = new frmEditBeneficiario
                {
                    StartPosition = FormStartPosition.CenterParent
                };
                frm.lblTitulo.Text = "Nuevo Beneficiario";
                frm.ConfigurarComoNuevo();

                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    Beneficiario op = frm.CrearObjeto();
                    if (oln.CreateBeneficiario(op))
                    {
                        MessageBox.Show("Beneficiario creado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ListarBeneficiario(textBox1.Text);
                    }
                    else
                        MessageBox.Show("No se pudo crear el beneficiario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Modificar()
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Beneficiario oax)
            {
                try
                {
                    frmEditBeneficiario frm = new frmEditBeneficiario
                    {
                        StartPosition = FormStartPosition.CenterParent
                    };
                    frm.lblTitulo.Text = "Actualizar Beneficiario";
                    frm.SetDatos(oax);

                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        Beneficiario objp = frm.CrearObjeto();
                        if (oln.Updatebeneficiario(objp))
                        {
                            MessageBox.Show("Beneficiario actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ListarBeneficiario(textBox1.Text);
                        }
                        else
                            MessageBox.Show("No se pudo actualizar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                MessageBox.Show("Seleccione un beneficiario.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public void Eliminar()
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Beneficiario obp)
            {
                string msg = $"¿Eliminar permanentemente '{obp.Nombre} {obp.Apellido}'?\n\nEsta acción NO se puede deshacer.";
                if (MessageBox.Show(msg, "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        if (oln.DeleteBeneficiario(obp))
                        {
                            MessageBox.Show("Beneficiario eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ListarBeneficiario(textBox1.Text);
                        }
                        else
                            MessageBox.Show("No se pudo eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
                MessageBox.Show("Seleccione un beneficiario.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion

        #region Eventos

        private void button1_Click_1(object sender, EventArgs e) => Nuevo();
        private void button3_Click_1(object sender, EventArgs e) => Eliminar();

        #endregion

        #region Utilidades

      

        #endregion

        private void button2_Click_1(object sender, EventArgs e)
        {
            Modificar();
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            ListarBeneficiario(textBox1.Text);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            

        }
    }
}