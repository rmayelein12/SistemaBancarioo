using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Logica.Transacciones;
using Entidades.Transacciones;

namespace Presentacion.Transacciones
{
    public partial class FrmAdminServiciosPago : Form
    {
        private ServicioPagoLN servicioLN;
        private List<ServicioPago> listaServicios;

        public FrmAdminServiciosPago()
        {
            InitializeComponent();
            servicioLN = new ServicioPagoLN();
            ConfigurarFormulario();
            CargarDatos();
        }

        private void ConfigurarFormulario()
        {
            this.DoubleBuffered = true;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnEdit_Click(s, e); };

            timerDateTime.Tick += (s, e) => toolStripStatusLabelTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy - HH:mm:ss");
            timerDateTime.Start();

            ConfigurarBotones();
        }

        private void ConfigurarBotones()
        {
            var botones = new[] {
                (btnNew, Color.FromArgb(32, 134, 55)),
                (btnEdit, Color.FromArgb(0, 98, 204)),
                (btnActivateDeactivate, Color.FromArgb(204, 154, 6)),
                (btnRefresh, Color.FromArgb(86, 94, 100)),
               
            };

            foreach (var (btn, hover) in botones)
            {
                var orig = btn.BackColor;
                btn.MouseEnter += (s, e) => { btn.BackColor = hover; btn.Cursor = Cursors.Hand; };
                btn.MouseLeave += (s, e) => { btn.BackColor = orig; btn.Cursor = Cursors.Default; };
            }

            btnNew.Click += BtnNew_Click;
            btnEdit.Click += BtnEdit_Click;
            btnActivateDeactivate.Click += BtnActivateDeactivate_Click;
            btnRefresh.Click += (s, e) => CargarDatos();
          
            btnApplyFilter.Click += (s, e) => AplicarFiltros();
            btnClearFilter.Click += (s, e) => { txtSearch.Clear(); cmbCategoria.SelectedIndex = 0; CargarDatos(); };
            txtSearch.TextChanged += (s, e) => { if (txtSearch.Text.Length == 0 || txtSearch.Text.Length >= 3) AplicarFiltros(); };
        }

        private void CargarDatos()
        {
            try
            {
                toolStripStatusLabel1.Text = "Cargando...";
                listaServicios = servicioLN.GetServiciosPago();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = listaServicios;
                //ConfigurarColumnas();
                CargarCategorias();
                ActualizarEstadisticas();
                toolStripStatusLabel1.Text = "Datos cargados correctamente.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                toolStripStatusLabel1.Text = "Error al cargar datos.";
            }
        }

        private void CargarCategorias()
        {
            try
            {
                cmbCategoria.Items.Clear();
                cmbCategoria.Items.Add("Todas las Categorías");
                foreach (var cat in servicioLN.GetCategorias())
                    cmbCategoria.Items.Add(cat);
                cmbCategoria.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar categorías: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarFiltros()
        {
            if (listaServicios == null) return;

            var filtrados = listaServicios.AsEnumerable();

            if (cmbCategoria.SelectedIndex > 0)
                filtrados = filtrados.Where(s => s.Categoria == cmbCategoria.SelectedItem.ToString());

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string busq = txtSearch.Text.ToLower();
                filtrados = filtrados.Where(s =>
                    s.NombreServicio.ToLower().Contains(busq) ||
                    s.Empresa.ToLower().Contains(busq) ||
                    s.Codigoservicio.ToLower().Contains(busq));
            }

            var resultado = filtrados.ToList();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = resultado;
            toolStripStatusLabel1.Text = $"Mostrando {resultado.Count} de {listaServicios.Count} servicios.";
        }

        private void ActualizarEstadisticas()
        {
            if (listaServicios == null) return;

            int total = listaServicios.Count;
            int activos = listaServicios.Count(s => s.Activo);
            int categorias = servicioLN.GetCategorias().Count;

            lblTotalServiciosCount.Text = total.ToString();
            lblServiciosActivosCount.Text = activos.ToString();
            lblCategoriasCount.Text = categorias.ToString();

            lblTotalServiciosSubtitle.Text = "Servicios Registrados";
            lblServiciosActivosSubtitle.Text = $"{(total > 0 ? (activos * 100.0 / total) : 0):F0}% del Total";
            lblCategoriasSubtitle.Text = "Categorías Disponibles";
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frm = new FrmEditarServicioPago())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        CargarDatos();
                        MessageBox.Show("Servicio creado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear servicio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                var servicio = GetServicioSeleccionado();
                if (servicio == null)
                {
                    MessageBox.Show("Seleccione un servicio para editar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var frm = new FrmEditarServicioPago(servicio))
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        CargarDatos();
                        MessageBox.Show("Servicio actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar servicio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActivateDeactivate_Click(object sender, EventArgs e)
        {
            try
            {
                var servicio = GetServicioSeleccionado();
                if (servicio == null)
                {
                    MessageBox.Show("Seleccione un servicio para cambiar su estado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string accion = servicio.Activo ? "desactivar" : "activar";
                string mensaje = $"¿Está seguro de que desea {accion} el servicio '{servicio.NombreServicio}'?";

                if (MessageBox.Show(mensaje, "Confirmar Acción", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    servicio.Activo = !servicio.Activo;

                    if (servicioLN.ActualizarServicioPago(servicio))
                    {
                        string estadoTexto = servicio.Activo ? "activado" : "desactivado";
                        toolStripStatusLabel1.Text = $"Servicio '{servicio.NombreServicio}' {estadoTexto}.";
                        CargarDatos();
                        MessageBox.Show($"Servicio {estadoTexto} correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        servicio.Activo = !servicio.Activo;
                        MessageBox.Show($"No se pudo {accion} el servicio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar estado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmAdminServiciosPago_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            pbTotalServiciosIcon.Image = CrearIcono("📋", 36, Color.White);
            pbServiciosActivosIcon.Image = CrearIcono("✅", 36, Color.White);
            pbCategoriasIcon.Image = CrearIcono("🏷️", 36, Color.White);
            toolStripStatusLabel1.Text = "Sistema de gestión de servicios de pago cargado.";
        }

        private Image CrearIcono(string texto, int tam, Color color)
        {
            var bmp = new Bitmap(tam, tam);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var f = new Font("Segoe UI Emoji", tam * 0.6f))
                using (var b = new SolidBrush(color))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(texto, f, b, new RectangleF(0, 0, tam, tam), sf);
                }
            }
            return bmp;
        }

        public ServicioPago GetServicioSeleccionado()
        {
            return dataGridView1.CurrentRow?.DataBoundItem as ServicioPago;
        }

        private void pnlInfoBar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}