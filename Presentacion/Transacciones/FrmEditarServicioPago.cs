using Entidades.Transacciones;
using Logica.Transacciones;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Transacciones
{
    public partial class FrmEditarServicioPago : Form
    {
        private readonly ServicioPagoLN servicioLN;
        private ServicioPago servicioSeleccionado;
        private readonly bool esNuevo;

        public FrmEditarServicioPago()
        {
            InitializeComponent();
            servicioLN = new ServicioPagoLN();
            esNuevo = true;
        }

        public FrmEditarServicioPago(ServicioPago servicio) : this()
        {
            servicioSeleccionado = servicio;
            esNuevo = false;
        }

        private void FrmEditarServicioPago_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            CrearIcono();
            CargarCategorias();
            if (!esNuevo) CargarDatos();
            AplicarEstilos();
            txtNombre.Focus();
        }

        private void ConfigurarFormulario()
        {
            this.Text = esNuevo ? "Nuevo Servicio de Pago" : "Editar Servicio de Pago";
            lblTitulo.Text = esNuevo ? "CREAR NUEVO SERVICIO" : "MODIFICAR SERVICIO";
            txtComision.KeyPress += (s, e) => ValidarDecimal(s, e);

            // Tooltips
            var tt = new ToolTip();
            tt.SetToolTip(txtNombre, "Nombre del servicio (ej: Energía Eléctrica)");
            tt.SetToolTip(cmbCategoria, "Categoría del servicio");
            tt.SetToolTip(txtEmpresa, "Empresa proveedora");
            tt.SetToolTip(txtCodigoServicio, "Código único del servicio");
            tt.SetToolTip(txtComision, "Comisión por pago");

            // Focus effects
            foreach (Control c in grpDatosBasicos.Controls)
                if (c is TextBox txt) ConfigurarFocus(txt);
            foreach (Control c in grpConfiguracion.Controls)
                if (c is TextBox txt) ConfigurarFocus(txt);
        }

        private void ConfigurarFocus(TextBox txt)
        {
            txt.Enter += (s, e) => txt.BackColor = Color.FromArgb(232, 240, 254);
            txt.Leave += (s, e) => txt.BackColor = Color.White;
        }

        private void CrearIcono()
        {
            var bmp = new Bitmap(50, 50);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(0, 0, 50, 50);
                    using (var brush = new LinearGradientBrush(
                        new Rectangle(0, 0, 50, 50),
                        Color.FromArgb(67, 88, 165),
                        Color.FromArgb(50, 70, 145), 45f))
                    {
                        g.FillPath(brush, path);
                    }
                }
                using (var pen = new Pen(Color.White, 2.5f))
                {
                    // Icono de configuración/engranaje simplificado
                    g.DrawEllipse(pen, 18, 18, 14, 14);
                    for (int i = 0; i < 8; i++)
                    {
                        float angle = i * 45f;
                        float rad = (float)(angle * Math.PI / 180);
                        float x1 = 25 + (float)Math.Cos(rad) * 10;
                        float y1 = 25 + (float)Math.Sin(rad) * 10;
                        float x2 = 25 + (float)Math.Cos(rad) * 16;
                        float y2 = 25 + (float)Math.Sin(rad) * 16;
                        g.DrawLine(pen, x1, y1, x2, y2);
                    }
                }
            }
            picIcono.Image = bmp;
        }

        private void CargarCategorias()
        {
            try
            {
                var categorias = servicioLN.GetCategorias();
                cmbCategoria.Items.Clear();
                cmbCategoria.Items.Add("-- Seleccione Categoría --");
                foreach (var cat in categorias) cmbCategoria.Items.Add(cat);
                cmbCategoria.Items.Add("+ Nueva Categoría...");
                cmbCategoria.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar categorías: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos()
        {
            if (servicioSeleccionado == null) return;

            txtNombre.Text = servicioSeleccionado.NombreServicio;
            txtEmpresa.Text = servicioSeleccionado.Empresa;
            txtCodigoServicio.Text = servicioSeleccionado.Codigoservicio;
            txtComision.Text = servicioSeleccionado.Comisin.ToString("F2");
            chkActivo.Checked = servicioSeleccionado.Activo;

            int index = cmbCategoria.FindStringExact(servicioSeleccionado.Categoria);
            if (index >= 0)
                cmbCategoria.SelectedIndex = index;
            else
            {
                cmbCategoria.Items.Insert(1, servicioSeleccionado.Categoria);
                cmbCategoria.SelectedIndex = 1;
            }
        }

        private void ValidarDecimal(object sender, KeyPressEventArgs e)
        {
            var txt = sender as TextBox;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;
            if (e.KeyChar == '.' && txt.Text.Contains('.'))
                e.Handled = true;
        }

        private bool ValidarCampos()
        {
            string err = "";

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                err += "• Nombre del servicio requerido\n";
            if (cmbCategoria.SelectedIndex <= 0)
                err += "• Seleccione una categoría\n";
            if (string.IsNullOrWhiteSpace(txtEmpresa.Text))
                err += "• Empresa requerida\n";
            if (string.IsNullOrWhiteSpace(txtCodigoServicio.Text))
                err += "• Código de servicio requerido\n";
            if (!decimal.TryParse(txtComision.Text, out decimal com) || com < 0)
                err += "• Comisión debe ser ≥ 0\n";
            else if (com > 999.99m)
                err += "• Comisión máxima: 999.99\n";

            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show($"Errores de validación:\n\n{err}", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            // Manejar nueva categoría
            if (cmbCategoria.SelectedItem.ToString() == "+ Nueva Categoría...")
            {
                string nueva = Microsoft.VisualBasic.Interaction.InputBox( "Ingrese el nombre de la nueva categoría:", "Nueva Categoría");

                if (string.IsNullOrWhiteSpace(nueva))
                {
                    MessageBox.Show("Debe ingresar un nombre para la categoría.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                cmbCategoria.Items.Insert(cmbCategoria.Items.Count - 1, nueva);
                cmbCategoria.SelectedItem = nueva;
            }

            try
            {
                var servicio = new ServicioPago
                {
                    Id = esNuevo ? 0 : servicioSeleccionado.Id,
                    NombreServicio = txtNombre.Text.Trim(),
                    Categoria = cmbCategoria.SelectedItem.ToString(),
                    Empresa = txtEmpresa.Text.Trim(),
                    Codigoservicio = txtCodigoServicio.Text.Trim(),
                    Comisin = decimal.Parse(txtComision.Text),
                    Activo = chkActivo.Checked
                };

                bool exito = esNuevo
                    ? servicioLN.CrearServicioPago(servicio)
                    : servicioLN.ActualizarServicioPago(servicio);

                if (exito)
                {
                    MessageBox.Show($"Servicio {(esNuevo ? "creado" : "actualizado")} exitosamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo guardar el servicio.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            cmbCategoria.SelectedIndex = 0;
            txtEmpresa.Clear();
            txtCodigoServicio.Clear();
            txtComision.Text = "0.00";
            chkActivo.Checked = true;
            txtNombre.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (CamposModificados())
            {
                var result = MessageBox.Show(
                    "¿Salir sin guardar los cambios?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No) return;
            }

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool CamposModificados()
        {
            if (esNuevo)
            {
                return !string.IsNullOrWhiteSpace(txtNombre.Text) ||
                       cmbCategoria.SelectedIndex > 0 ||
                       !string.IsNullOrWhiteSpace(txtEmpresa.Text) ||
                       !string.IsNullOrWhiteSpace(txtCodigoServicio.Text) ||
                       txtComision.Text != "0.00";
            }

            if (servicioSeleccionado == null) return false;

            return txtNombre.Text != servicioSeleccionado.NombreServicio ||
                   cmbCategoria.SelectedItem?.ToString() != servicioSeleccionado.Categoria ||
                   txtEmpresa.Text != servicioSeleccionado.Empresa ||
                   txtCodigoServicio.Text != servicioSeleccionado.Codigoservicio ||
                   txtComision.Text != servicioSeleccionado.Comisin.ToString("F2") ||
                   chkActivo.Checked != servicioSeleccionado.Activo;
        }

        private void AplicarEstilos()
        {
            ConfigurarHover(btnGuardar, Color.FromArgb(67, 88, 165), Color.FromArgb(50, 70, 145));
            ConfigurarHover(btnLimpiar, Color.FromArgb(245, 247, 250), Color.FromArgb(220, 220, 220));
            ConfigurarHover(btnCancelar, Color.FromArgb(245, 247, 250), Color.FromArgb(220, 220, 220));
        }

        private void ConfigurarHover(Button btn, Color normal, Color hover)
        {
            btn.MouseEnter += (s, e) => { btn.BackColor = hover; btn.Cursor = Cursors.Hand; };
            btn.MouseLeave += (s, e) => { btn.BackColor = normal; btn.Cursor = Cursors.Default; };
        }
    }
}