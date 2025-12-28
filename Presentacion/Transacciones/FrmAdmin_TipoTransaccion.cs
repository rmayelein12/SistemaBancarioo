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
    public partial class FrmAdmin_TipoTransaccion : Form
    {
        private TipoTransaccionesLN tipoLN;
        private List<TipoTransacciones> listaTipos;

        public FrmAdmin_TipoTransaccion()
        {
            InitializeComponent();
            tipoLN = new TipoTransaccionesLN();
            this.DoubleBuffered = true;
            ConfigurarEstilos();
            ConfigurarEventos();
        }

        #region Configuración

        private void ConfigurarEstilos()
        {
            // Iconos
            pbTotalTiposIcon.Image = CrearIcono("📊", 36, Color.White);
            pbTiposActivosIcon.Image = CrearIcono("✅", 36, Color.White);
            pbTiposInactivosIcon.Image = CrearIcono("❌", 36, Color.White);
            pbPendientesIcon.Image = CrearIcono("⏳", 36, Color.White);

            // DataGridView
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            // Botones hover
            var botonesConHover = new[]
            {
                (btnNew, Color.FromArgb(13, 148, 103)),
                (btnEdit, Color.FromArgb(54, 71, 119)),
                (btnActivateDeactivate, Color.FromArgb(217, 119, 6)),
                (btnRefresh, Color.FromArgb(75, 85, 99))
            };

            foreach (var (btn, colorHover) in botonesConHover)
            {
                var colorOriginal = btn.BackColor;
                btn.MouseEnter += (s, e) => { btn.BackColor = colorHover; btn.Cursor = Cursors.Hand; };
                btn.MouseLeave += (s, e) => { btn.BackColor = colorOriginal; btn.Cursor = Cursors.Default; };
            }
        }

        private void ConfigurarEventos()
        {
            // Timer
            timerDateTime.Tick += (s, e) => this.Text = $"Sistema Bancario - {DateTime.Now:dddd, dd MMMM yyyy - HH:mm:ss}";
            timerDateTime.Start();

            // Búsqueda
            txtSearch.TextChanged += (s, e) => { if (txtSearch.Text.Length == 0 || txtSearch.Text.Length >= 3) AplicarFiltros(); };
            btnApplyFilter.Click += (s, e) => AplicarFiltros();
            btnClearFilter.Click += (s, e) => { txtSearch.Clear(); comboBox1.SelectedIndex = 0; AplicarFiltros(); };

            // Acciones
            btnNew.Click += BtnNew_Click;
            btnEdit.Click += BtnEdit_Click;
            btnActivateDeactivate.Click += BtnActivateDeactivate_Click;
            btnRefresh.Click += (s, e) => CargarDatos();

            // DataGridView
            dataGridView1.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnEdit_Click(s, e); };
            dataGridView1.SelectionChanged += (s, e) =>
            {
                var tipo = GetTipoSeleccionado();
                btnEdit.Enabled = btnActivateDeactivate.Enabled = tipo != null;
                if (tipo != null) btnActivateDeactivate.Text = tipo.Activo ? "   ⚡ Desactivar" : "   ⚡ Activar";
            };
        }

        #endregion

        #region Datos

        private void CargarDatos()
        {
            try
            {
                this.Text = "Cargando...";
                listaTipos = tipoLN.GetTiposTransacciones();
                comboBox1.Items.Clear();
                comboBox1.Items.AddRange(new[] { "Todos", "Activos", "Inactivos" });
                comboBox1.SelectedIndex = 0;
                dataGridView1.DataSource = listaTipos;
                ActualizarEstadisticas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarFiltros()
        {
            if (listaTipos == null) return;

            var filtrados = listaTipos.AsEnumerable();

            if (comboBox1.SelectedItem?.ToString() == "Activos") filtrados = filtrados.Where(t => t.Activo);
            else if (comboBox1.SelectedItem?.ToString() == "Inactivos") filtrados = filtrados.Where(t => !t.Activo);

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string b = txtSearch.Text.ToLower();
                filtrados = filtrados.Where(t => t.Nombre.ToLower().Contains(b) ||
                                               (t.Descripcion != null && t.Descripcion.ToLower().Contains(b)));
            }

            dataGridView1.DataSource = filtrados.ToList();
        }

        private void ActualizarEstadisticas()
        {
            if (listaTipos == null) return;

            int total = listaTipos.Count;
            int activos = listaTipos.Count(t => t.Activo);
            int inactivos = total - activos;
            int pendientes = listaTipos.Count(t => string.IsNullOrWhiteSpace(t.Descripcion) ||
                                                   (t.Comisionfija == 0 && t.Comisionporcentaje == 0) ||
                                                   t.Montomaximo == 0);

            lblTotalTiposCount.Text = total.ToString();
            lblTiposActivosCount.Text = activos.ToString();
            lblTiposInactivosCount.Text = inactivos.ToString();
            lblPendientesCount.Text = pendientes.ToString();

            lblTotalTiposSubtitle.Text = "Tipos Registrados";
            lblTiposActivosSubtitle.Text = total > 0 ? $"{(activos * 100.0 / total):F0}% del Total" : "0%";
            lblTiposInactivosSubtitle.Text = total > 0 ? $"{(inactivos * 100.0 / total):F0}% del Total" : "0%";
            lblPendientesSubtitle.Text = pendientes > 0 ? "Requieren Atención" : "Todos Completos";
        }

        #endregion

        #region Eventos Botones

        private void BtnNew_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmEditarTipoTransaccion frm = new FrmEditarTipoTransaccion())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        CargarDatos();
                        MessageBox.Show("Tipo creado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            var tipo = GetTipoSeleccionado();
            if (tipo == null)
            {
                MessageBox.Show("Seleccione un tipo para editar.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (FrmEditarTipoTransaccion frm = new FrmEditarTipoTransaccion(tipo))
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        CargarDatos();
                        MessageBox.Show("Tipo actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActivateDeactivate_Click(object sender, EventArgs e)
        {
            var tipo = GetTipoSeleccionado();
            if (tipo == null)
            {
                MessageBox.Show("Seleccione un tipo.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string accion = tipo.Activo ? "desactivar" : "activar";
            if (MessageBox.Show($"¿Desea {accion} '{tipo.Nombre}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    tipo.Activo = !tipo.Activo;
                    if (tipoLN.ActualizarTipoTransaccion(tipo))
                    {
                        CargarDatos();
                        MessageBox.Show($"Tipo {accion}do correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        tipo.Activo = !tipo.Activo;
                        MessageBox.Show($"No se pudo {accion}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    tipo.Activo = !tipo.Activo;
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Eventos Form

        private void FrmAdmin_TipoTransaccion_Load(object sender, EventArgs e)
        {
            CargarDatos();
            btnEdit.Enabled = btnActivateDeactivate.Enabled = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) => AplicarFiltros();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].DataBoundItem is TipoTransacciones tipo)
            {
                string msg = $"INFORMACIÓN\n\nNombre: {tipo.Nombre}\nDescripción: {tipo.Descripcion}\n" +
                           $"Comisión Fija: {tipo.Comisionfija:C2}\nComisión %: {tipo.Comisionporcentaje:P2}\n" +
                           $"Monto Máx: {tipo.Montomaximo:C2}\nRequiere Autorización: {(tipo.RequiereAutorizacion ? "Sí" : "No")}\n" +
                           $"Estado: {(tipo.Activo ? "Activo" : "Inactivo")}";
                MessageBox.Show(msg, "Detalles", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void lblPendientesCount_Click(object sender, EventArgs e) { }

        #endregion

        #region Auxiliares

        private Image CrearIcono(string texto, int tam, Color color)
        {
            var bmp = new Bitmap(tam, tam);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var font = new Font("Segoe UI Emoji", tam * 0.6f))
                using (var brush = new SolidBrush(color))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(texto, font, brush, new RectangleF(0, 0, tam, tam), sf);
                }
            }
            return bmp;
        }

        public TipoTransacciones GetTipoSeleccionado() => dataGridView1.CurrentRow?.DataBoundItem as TipoTransacciones;

        public void SeleccionarTipoPorId(int id)
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].DataBoundItem is TipoTransacciones tipo && tipo.Id == id)
                {
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[i].Selected = true;
                    dataGridView1.CurrentCell = dataGridView1.Rows[i].Cells[0];
                    break;
                }
            }
        }

        public void BuscarTipo(string termino) { txtSearch.Text = termino; AplicarFiltros(); }

        #endregion
    }
}