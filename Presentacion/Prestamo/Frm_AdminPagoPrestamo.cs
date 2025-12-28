using Entidades.Prestamos;
using Logica.Prestamos;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Prestamos
{
    public partial class Frm_AdminPagoPrestamo : Form
    {
        private PagoPrestamoLN olnc = new PagoPrestamoLN();

        public Frm_AdminPagoPrestamo()
        {
            InitializeComponent();
        }

        private void Frm_AdminPagoPrestamo_Load(object sender, EventArgs e)
        {
            ListarPagosPrestamo(textBox1.Text);
            this.WindowState = FormWindowState.Maximized;
        }

        public void ListarPagosPrestamo(string val)
        {
            try
            {
                var todasCuotas = olnc.ListarTodasLasCuotas();

                if (!string.IsNullOrEmpty(val))
                    todasCuotas = todasCuotas.FindAll(c =>
                        c.NumeroCuota.ToString().Contains(val) ||
                        c.Estado.Contains(val) ||
                        c.PrestamoID.ToString().Contains(val));

                dataGridView1.DataSource = todasCuotas;
                ActualizarEstadisticas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadisticas()
        {
            try
            {
                var todas = olnc.ListarTodasLasCuotas();
                lblTotalCuotasNum.Text = todas.Count.ToString();
                lblPendientesNum.Text = todas.Count(c => c.Estado == "Pendiente").ToString();
                lblVencidasNum.Text = todas.Count(c => c.FechaPago < DateTime.Now && c.Estado == "Pendiente").ToString();
            }
            catch { }
        }

        private void textBox1_TextChanged(object sender, EventArgs e) => ListarPagosPrestamo(textBox1.Text);

        public void Nuevo()
        {
            try
            {
                var frm = new Frm_EditPagoPrestamo { Text = "Insertar Cuota" };
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    olnc.InsertarCuota(frm.CrearObjeto());
                    MessageBox.Show("Cuota registrada", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListarPagosPrestamo(textBox1.Text);
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        public void Actualizar()
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("Seleccione una fila", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            try
            {
                var frm = new Frm_EditPagoPrestamo { Text = "Modificar Cuota" };
                frm.setDatos(dataGridView1.CurrentRow.DataBoundItem as PagoPrestamo);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    olnc.ActualizarCuota(frm.CrearObjeto());
                    MessageBox.Show("Actualizado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListarPagosPrestamo(textBox1.Text);
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        public void Eliminar()
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("Seleccione una fila", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("¿Eliminar cuota?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    olnc.EliminarCuota((dataGridView1.CurrentRow.DataBoundItem as PagoPrestamo).PagoID);
                    MessageBox.Show("Eliminado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListarPagosPrestamo(textBox1.Text);
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        public void RealizarPago()
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("Seleccione una cuota", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            try
            {
                var obj = dataGridView1.CurrentRow.DataBoundItem as PagoPrestamo;
                if (obj.Estado == "Pagado") { MessageBox.Show("Ya está pagada", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

                var frm = new FrmPagarCuotaPrestamo();
                frm.CargarDatosPrestamo(obj.PrestamoID);
                if (frm.ShowDialog() == DialogResult.OK) ListarPagosPrestamo(textBox1.Text);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void toolStripButton1_Click(object sender, EventArgs e) => Nuevo();
        private void toolStripButton2_Click(object sender, EventArgs e) => Actualizar();
        private void toolStripButton3_Click(object sender, EventArgs e) => Eliminar();
        private void toolStripButton4_Click(object sender, EventArgs e) => RealizarPago();

        private void btnVerCuotasVencidas_Click(object sender, EventArgs e)
        {
            try
            {
                var vencidas = olnc.ListarCuotasVencidas();
                dataGridView1.DataSource = vencidas;
                MessageBox.Show($"{vencidas.Count} cuotas vencidas", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}