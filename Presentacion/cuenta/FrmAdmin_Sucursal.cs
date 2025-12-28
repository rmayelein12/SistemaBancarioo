using Datos.Cuentas;
using Entidades.Cuentas;
using Logica;
using Logica.Cuentas;
using Presentacion.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FrmAdmin_Sucursal : Form
    {
        private SucursalLN sucursalLN;

        public FrmAdmin_Sucursal()
        {
            InitializeComponent();
            sucursalLN = new SucursalLN();
        }

        private void FrmAdmin_Sucursal_Load(object sender, EventArgs e)
        {
            ConfigurarEventos();
            ConfigurarDataGridView();
            AplicarEstilos(); // ← AGREGAR ESTA LÍNEA
            ListarSucursal("");
            ActualizarStatusStrip();
            ActualizarFecha();
        }

        private void ConfigurarEventos()
        {
            textBox1.TextChanged += textBox1_TextChanged;
            btnRefrescar.Click += btnRefrescar_Click;
            btnLimpiarFiltro.Click += btnLimpiar_Click;
        }

        private void ConfigurarDataGridView()
        {
            // Configurar para que siempre haya una fila seleccionada
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void ListarSucursal(string filtro)
        {
            try
            {
                var sucursales = sucursalLN.ShowSucursalFiltro(filtro);
                dataGridView1.DataSource = sucursales;
                ActualizarStatusStrip();
                ActualizarEstadisticasSucursales(); // ← AGREGAR
            }
            catch (LogicaExcepciones ex)
            {
                MessageBox.Show($"Error al cargar sucursales: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AplicarEstilos()
        {
            // Aplicar estilos a los botones
            BankTheme.EstilarBotonSuccess(btnInsertar);
            BankTheme.EstilarBotonPrimario(btnModificar);
            BankTheme.EstilarBotonDanger(btnEliminar);
            BankTheme.EstilarBotonOutline(btnRefrescar);

            // Aplicar estilo al DataGridView
            BankTheme.EstilarDataGridView(dataGridView1);
        }

        // Agregar este método para pintar el borde de las cards:
        private void CardStat_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;
            using (SolidBrush brush = new SolidBrush(BankTheme.Primary))
            {
                e.Graphics.FillRectangle(brush, 0, 0, 4, panel.Height);
            }
        }
        private Entidades.Cuentas.Sucursal ObtenerSucursalSeleccionada()
        {
            try
            {
                if (dataGridView1.CurrentRow != null &&
                    dataGridView1.CurrentRow.Index >= 0 &&
                    dataGridView1.DataSource != null)
                {
                    // Obtener la lista completa del DataSource
                    var lista = dataGridView1.DataSource as List<Entidades.Cuentas.Sucursal>;

                    if (lista != null && dataGridView1.CurrentRow.Index < lista.Count)
                    {
                        // Obtener directamente por índice
                        return lista[dataGridView1.CurrentRow.Index];
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener sucursal seleccionada: {ex.Message}", ex);
            }
            return null;
        }

        private void ActualizarStatusStrip()
        {
            try
            {
                int totalRegistros = dataGridView1.Rows.Count;
                toolStripStatusLabelTotal.Text = totalRegistros.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar status strip: {ex.Message}");
            }
        }

        private void ActualizarFecha()
        {
            toolStripStatusLabelFecha.Text = $"Fecha: {DateTime.Now:dd/MM/yyyy}";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ListarSucursal(textBox1.Text);
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            // Ya no necesitamos almacenar la selección
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            ListarSucursal("");
            MessageBox.Show("Datos actualizados correctamente", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox1.Focus();
        }

        private void btnInsertar_Click_1(object sender, EventArgs e)
        {
            try
            {
                FrmEditSucursal frmEdit = new FrmEditSucursal();

                if (frmEdit.ShowDialog() == DialogResult.OK)
                {
                    ListarSucursal(textBox1.Text);
                    MessageBox.Show("Sucursal insertada correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al insertar sucursal: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Verificar que hay filas
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("No hay sucursales disponibles para modificar", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verificar que hay una fila seleccionada
                if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
                {
                    MessageBox.Show("Debe posicionarse en una sucursal para modificar", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtener la sucursal
                Entidades.Cuentas.Sucursal sucursalSeleccionada = ObtenerSucursalSeleccionada();

                if (sucursalSeleccionada == null)
                {
                    MessageBox.Show("Error al obtener los datos de la sucursal", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                FrmEditSucursal frmEdit = new FrmEditSucursal(sucursalSeleccionada);

                if (frmEdit.ShowDialog() == DialogResult.OK)
                {
                    ListarSucursal(textBox1.Text);
                    MessageBox.Show("Sucursal modificada correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar sucursal: {ex.Message}\n\n{ex.StackTrace}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que hay filas
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("No hay sucursales disponibles para eliminar", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verificar que hay una fila seleccionada
                if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
                {
                    MessageBox.Show("Debe posicionarse en una sucursal para eliminar", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtener la sucursal
                Entidades.Cuentas.Sucursal sucursalSeleccionada = ObtenerSucursalSeleccionada();

                if (sucursalSeleccionada == null)
                {
                    MessageBox.Show("Error al obtener los datos de la sucursal", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"¿Está seguro de eliminar la sucursal '{sucursalSeleccionada.Nombre}'?\n\nEsta acción no se puede deshacer.",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    sucursalLN.DeleteSucursal(sucursalSeleccionada);
                    ListarSucursal(textBox1.Text);
                    MessageBox.Show("Sucursal eliminada correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (LogicaExcepciones ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al eliminar: {ex.Message}\n\n{ex.StackTrace}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Agregar este método a FrmAdmin_Sucursal

        private void ActualizarEstadisticasSucursales()
        {
            try
            {
                var sucursales = sucursalLN.ShowSucursalFiltro("");

                if (sucursales == null || sucursales.Count == 0)
                {
                    lblStat1Valor.Text = "0";
                    lblStat2Valor.Text = "0";
                    lblStat3Valor.Text = "N/A";
                    lblStat4Valor.Text = "$0.00";
                    return;
                }

                // Total Sucursales
                lblStat1Valor.Text = sucursales.Count.ToString();

                // Sucursales Activas (si no tienes campo Activa, muestra el total)
                lblStat2Valor.Text = sucursales.Count(s => s.Activa).ToString();

                // Sucursal Más Activa
                lblStat3Valor.Text = sucursales.FirstOrDefault()?.Nombre ?? "N/A";

                // Promedio Transacciones (por ahora $0.00)
                lblStat4Valor.Text = "$0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en estadísticas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReporteTransacciones_Click(object sender, EventArgs e)
        {

        }

        private void btnReporteGeneral_Click(object sender, EventArgs e)
        {

        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {

        }
    }
}