using Logica;
using Logica.Cuentas;
using Presentacion.cuenta;
using Presentacion.Transacciones;
using Presentacion.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.cuenta
{
    public partial class Frm_GestionCuentas : Form
    {
        #region Variables de Negocio
        private readonly CuentaLN cuentaLogica = new CuentaLN();
        private readonly TipoCuentaLN tipoCuentaLogica = new TipoCuentaLN();
        private List<Entidades.Cuentas.Cuenta> listaCuentas = new List<Entidades.Cuentas.Cuenta>();
        private List<Entidades.Cuentas.Cuenta> listaCuentasOriginal = new List<Entidades.Cuentas.Cuenta>();
        private List<Entidades.Cuentas.TipoCuenta> listaTiposCuenta = new List<Entidades.Cuentas.TipoCuenta>();
        private bool eventosConfigurados = false;

        #endregion

        public Frm_GestionCuentas()
        {

            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            ConfigurarEventos();
        }
        private void Frm_GestionCuentas_Load(object sender, EventArgs e)
        {
            AplicarEstilos();
            CargarDatosDesdeDB();
           
        }
        private void CardStat_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;
            using (SolidBrush brush = new SolidBrush(BankTheme.Primary))
            {
                e.Graphics.FillRectangle(brush, 0, 0, 4, panel.Height);
            }
        }
        private void AplicarEstilos()
        {
            BankTheme.EstilarBotonSuccess(btnNuevaCuenta);
            BankTheme.EstilarBotonPrimario(btnEditarCuenta);
            BankTheme.EstilarBotonDanger(btnEliminarCuenta);
            BankTheme.EstilarBotonOutline(btnRefrescar);

            btnGestionTipo.BackColor = BankTheme.Secondary;
            btnGestionTipo.ForeColor = Color.White;
            btnGestionTipo.FlatStyle = FlatStyle.Flat;
            btnGestionTipo.FlatAppearance.BorderSize = 0;
            btnGestionTipo.Font = BankTheme.FontBold;
            btnGestionTipo.Cursor = Cursors.Hand;

            BankTheme.EstilarDataGridView(dgvCuentas);
            BankTheme.EstilarTextBox(txtBuscar);
            BankTheme.EstilarComboBox(cmbTipoCuenta);
            BankTheme.EstilarComboBox(cmbEstado);
        }
        private void ConfigurarEventos()
        {

            txtBuscar.Enter += TxtBuscar_Enter;
            txtBuscar.Leave += TxtBuscar_Leave;

            txtBuscar.TextChanged += (s, e) => FiltrarCuentas();
            cmbTipoCuenta.SelectedIndexChanged += (s, e) => FiltrarCuentas();
            cmbEstado.SelectedIndexChanged += (s, e) => FiltrarCuentas();

            dgvCuentas.CellFormatting += DgvCuentas_CellFormatting;
            dgvCuentas.SelectionChanged += DgvCuentas_SelectionChanged;

            btnNuevaCuenta.Click += BtnNuevaCuenta_Click;
            btnEditarCuenta.Click += BtnEditarCuenta_Click;
            btnEliminarCuenta.Click += BtnEliminarCuenta_Click;
            btnRefrescar.Click += btnRefrescar_Click_1;
        }

        private void TxtBuscar_Enter(object sender, EventArgs e)
        {
            if (txtBuscar.Text == "Ingrese número de cuenta...")
            {
                txtBuscar.Text = "";
                txtBuscar.ForeColor = Color.Black;
            }
        }

        private void TxtBuscar_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBuscar.Text))
            {
                txtBuscar.Text = "Ingrese número de cuenta...";
                txtBuscar.ForeColor = Color.Gray;
            }
        }

        private void DgvCuentas_SelectionChanged(object sender, EventArgs e)
        {
            bool haySeleccion = dgvCuentas.SelectedRows.Count > 0;
            btnEditarCuenta.Enabled = haySeleccion;
            btnEliminarCuenta.Enabled = haySeleccion;
        }

        private void DgvCuentas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var columnName = dgvCuentas.Columns[e.ColumnIndex].Name;
            var value = e.Value?.ToString();

            switch (columnName)
            {
                case "Estado":
                    if (value == "Activo" || value == "Activa")
                    {
                        e.Value = "Activo";
                        e.CellStyle.ForeColor = Color.Green;
                    }
                    else if (value == "Inactivo" || value == "Inactiva")
                    {
                        e.Value = "Inactivo";
                        e.CellStyle.ForeColor = Color.Red;
                    }
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    e.FormattingApplied = true;
                    break;

                case "Saldo":
                case "SaldoDisponible":
                    if (decimal.TryParse(value, out decimal saldo))
                    {
                        e.Value = saldo.ToString("C");
                        e.CellStyle.ForeColor = saldo < 0 ? Color.Red : saldo > 0 ? Color.Green : Color.Black;
                        e.FormattingApplied = true;
                    }
                    break;

                case "FechaApertura":
                case "UltimaTransaccion":
                    if (DateTime.TryParse(value, out DateTime fecha))
                    {
                        e.Value = fecha.ToString("dd/MM/yyyy");
                        e.FormattingApplied = true;
                    }
                    break;

                case "TipoCuenta":
                    if (int.TryParse(value, out int tipoId))
                    {
                        var tipoCuenta = listaTiposCuenta.FirstOrDefault(t => t.Id == tipoId);
                        e.Value = tipoCuenta?.Nombre ?? "Desconocido";
                        e.FormattingApplied = true;
                    }
                    break;
            }
        }
       

        public class ComboBoxItem
        {
            public int Value { get; set; }
            public string Text { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        private void CargarDatosDesdeDB()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                CargarTiposCuentaComboBox();
                CargarComboBoxEstado();

                listaCuentasOriginal = cuentaLogica.ShowCuenta("");
                listaCuentas = new List<Entidades.Cuentas.Cuenta>(listaCuentasOriginal);

                CargarDatosEnGrid();
                ActualizarEstadisticas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void CargarComboBoxEstado()
        {
            try
            {
                cmbEstado.Items.Clear();

                cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbEstado.FlatStyle = FlatStyle.Flat;

                var items = new List<ComboBoxItem>
                {
                    new ComboBoxItem { Value = 0, Text = "Todos" },
                    new ComboBoxItem { Value = 1, Text = "Activo" },
                    new ComboBoxItem { Value = 2, Text = "Inactivo" }
                };

                foreach (var item in items)
                {
                    cmbEstado.Items.Add(item);
                }

                cmbEstado.DisplayMember = "Text";
                cmbEstado.ValueMember = "Value";
                cmbEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ComboBox de estado: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CargarTiposCuentaComboBox()
        {
            cmbTipoCuenta.Items.Clear();
            listaTiposCuenta = new TipoCuentaLN().ShowTipoCuenta("");

            cmbTipoCuenta.Items.Add(new ComboBoxItem { Value = 0, Text = "-- Todos --" });

            var idsAgregados = new HashSet<int>();
            foreach (var tipo in listaTiposCuenta)
            {
                if (idsAgregados.Add(tipo.Id))
                    cmbTipoCuenta.Items.Add(new ComboBoxItem { Value = tipo.Id, Text = tipo.Nombre });
            }

            cmbTipoCuenta.DisplayMember = "Text";
            cmbTipoCuenta.SelectedIndex = 0;
        }
        private void CargarDatosEnGrid()
        {
            try
            {
                dgvCuentas.Rows.Clear();

                foreach (var cuenta in listaCuentas)
                {
                    dgvCuentas.Rows.Add(
                        cuenta.Id,
                        cuenta.IdCliente,   
                        cuenta.TipoCuenta,        
                        cuenta.NumeroCuenta,      
                        cuenta.Saldo,              
                        cuenta.SaldoDisponible,    
                        cuenta.FechaApertura,     
                        cuenta.Estado,             
                        cuenta.Ultimatransaccin,   
                        cuenta.IdSucursal,         
                        cuenta.Pin,                
                        cuenta.Intentosbloqueo     
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos en la grilla: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadisticas()
        {
            try
            {
                if (listaCuentas?.Count > 0)
                {
                    lblTotalCuentas.Text = listaCuentas.Count.ToString();
                    lblSaldoTotal.Text = listaCuentas.Sum(c => c.Saldo).ToString("C");

                    lblCuentasActivas.Text = listaCuentas.Count(c =>
                        c.Estado.Equals("Activo", StringComparison.OrdinalIgnoreCase) ||
                        c.Estado.Equals("Activa", StringComparison.OrdinalIgnoreCase)).ToString();
                }
                else
                {
                    lblTotalCuentas.Text = lblCuentasActivas.Text = "0";
                    lblSaldoTotal.Text = "$0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar estadísticas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarCuentas()
        {
            try
            {
                if (listaCuentasOriginal?.Count == 0) return;

                var filtro = txtBuscar.Text == "Ingrese número de cuenta..." ? "" : txtBuscar.Text.ToLower();
                var tipoSeleccionado = cmbTipoCuenta.SelectedItem as ComboBoxItem;
                var estadoSeleccionado = cmbEstado.SelectedItem as ComboBoxItem;

                listaCuentas = listaCuentasOriginal.Where(cuenta =>
                {
                    bool cumpleFiltroTexto = string.IsNullOrEmpty(filtro) ||
                        cuenta.NumeroCuenta.ToLower().Contains(filtro);

                    bool cumpleFiltroTipo = tipoSeleccionado == null ||
                        tipoSeleccionado.Value == 0 ||
                        cuenta.TipoCuenta == tipoSeleccionado.Value;

                    bool cumpleFiltroEstado = true;
                    if (estadoSeleccionado != null && estadoSeleccionado.Value != 0)
                    {
                        if (estadoSeleccionado.Text == "Activo")
                        {
                            cumpleFiltroEstado = cuenta.Estado.Equals("Activo", StringComparison.OrdinalIgnoreCase) ||
                                               cuenta.Estado.Equals("Activa", StringComparison.OrdinalIgnoreCase);
                        }
                        else if (estadoSeleccionado.Text == "Inactivo")
                        {
                            cumpleFiltroEstado = cuenta.Estado.Equals("Inactivo", StringComparison.OrdinalIgnoreCase) ||
                                               cuenta.Estado.Equals("Inactiva", StringComparison.OrdinalIgnoreCase);
                        }
                    }

                    return cumpleFiltroTexto && cumpleFiltroTipo && cumpleFiltroEstado;
                }).ToList();

                CargarDatosEnGrid();
                ActualizarEstadisticas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar cuentas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Eventos de Botones

        private void BtnNuevaCuenta_Click(object sender, EventArgs e)
        {
            try
            {
                frmEditCuenta frm = new frmEditCuenta();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    var nuevaCuenta = frm.CrearObjeto();

                    if (cuentaLogica.CreateCuenta(nuevaCuenta))
                    {
                        MessageBox.Show("Cuenta creada exitosamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarDatosDesdeDB();
                    }
                    else
                    {
                        MessageBox.Show("Error al crear la cuenta.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                frm.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir formulario de nueva cuenta: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnEditarCuenta_Click(object sender, EventArgs e)
        {
            if (dgvCuentas.SelectedRows.Count > 0)
            {
                try
                {
                    var filaSeleccionada = dgvCuentas.SelectedRows[0];

                    // Crear el objeto cuenta con los datos de la fila seleccionada
                    var cuentaSeleccionada = new Entidades.Cuentas.Cuenta
                    {
                        Id = Convert.ToInt32(filaSeleccionada.Cells[0].Value),
                        IdCliente = Convert.ToInt32(filaSeleccionada.Cells[1].Value),
                        TipoCuenta = Convert.ToInt32(filaSeleccionada.Cells[2].Value),
                        NumeroCuenta = filaSeleccionada.Cells[3].Value?.ToString() ?? "",
                        Saldo = Convert.ToDecimal(filaSeleccionada.Cells[4].Value),
                        SaldoDisponible = Convert.ToDecimal(filaSeleccionada.Cells[5].Value),
                        FechaApertura = Convert.ToDateTime(filaSeleccionada.Cells[6].Value),
                        Estado = filaSeleccionada.Cells[7].Value?.ToString() ?? "Activo",
                        Ultimatransaccin = filaSeleccionada.Cells[8].Value != null ?
                                           Convert.ToDateTime(filaSeleccionada.Cells[8].Value) : DateTime.Now,
                        IdSucursal = Convert.ToInt32(filaSeleccionada.Cells[9].Value),
                        Pin = filaSeleccionada.Cells[10].Value?.ToString() ?? "",
                        Intentosbloqueo = Convert.ToInt32(filaSeleccionada.Cells[11].Value)
                    };

                    // ✅ IMPORTANTE: Pasar la cuenta al constructor
                    frmEditCuenta frm = new frmEditCuenta(cuentaSeleccionada);

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        var cuentaModificada = frm.CrearObjeto();

                        if (cuentaLogica.UpdateCuenta(cuentaModificada))
                        {
                            MessageBox.Show("Cuenta actualizada exitosamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            CargarDatosDesdeDB();
                        }
                        else
                        {
                            MessageBox.Show("Error al actualizar la cuenta.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    frm.Dispose();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al editar cuenta: {ex.Message}\n\nDetalles: {ex.StackTrace}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una cuenta para editar.", "Selección requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void BtnEliminarCuenta_Click(object sender, EventArgs e)
        {
            if (dgvCuentas.SelectedRows.Count > 0)
            {
                try
                {
                    int cuentaId = Convert.ToInt32(dgvCuentas.SelectedRows[0].Cells[0].Value);     
                    string numeroCuenta = dgvCuentas.SelectedRows[0].Cells[3].Value?.ToString();   

                    if (MessageBox.Show($"¿Está seguro que desea eliminar la cuenta {numeroCuenta}?\n\nEsta acción no se puede deshacer.",
                        "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        var cuentaEliminar = new Entidades.Cuentas.Cuenta { Id = cuentaId };

                        string resultado = cuentaLogica.DeleteCuenta(cuentaEliminar);

                        if (!string.IsNullOrEmpty(resultado))
                        {
                            MessageBox.Show(resultado, "Resultado",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            CargarDatosDesdeDB();
                        }
                        else
                        {
                            MessageBox.Show("No se recibió respuesta del servidor.", "Advertencia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (LogicaExcepciones ex)
                {
                    MessageBox.Show($"Error de lógica de negocio: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar cuenta: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una cuenta para eliminar.", "Selección requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    

        private void btnGestionTipo_Click(object sender, EventArgs e)
        {
            Frm_TipoCuenta frm = new Frm_TipoCuenta();
            frm.Visible = true;

        }
        #endregion

        private void btnRefrescar_Click_1(object sender, EventArgs e)
        {
            CargarDatosDesdeDB();
        }
    }
}