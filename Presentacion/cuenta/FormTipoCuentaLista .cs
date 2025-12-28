using Entidades.Cuentas;
using Logica.Cuentas;
using Presentacion.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.cuenta
{
    public partial class Frm_TipoCuenta : Form
    {
        private readonly TipoCuentaLN _tipoCuentaLogic;
        private BindingList<TipoCuenta> _filteredTipoCuentas;
        private List<TipoCuenta> _originalTipoCuentas;

        public Frm_TipoCuenta()
        {
            InitializeComponent();
            _tipoCuentaLogic = new TipoCuentaLN();
            _filteredTipoCuentas = new BindingList<TipoCuenta>();
            _originalTipoCuentas = new List<TipoCuenta>();
            WindowState = FormWindowState.Maximized;
            if (cmbEstado.Items.Count > 0) cmbEstado.SelectedIndex = 0;
            dgvTipoCuenta.AutoGenerateColumns = false;
        }

        private void Frm_TipoCuenta_Load(object sender, EventArgs e)
        {
            AplicarEstilos();
            LoadDataFromDatabase();
        }
        private void AplicarEstilos()
        {
            BankTheme.EstilarBotonSuccess(btnNuevoTipo);
            BankTheme.EstilarBotonPrimario(btnEditarTipo);
            BankTheme.EstilarBotonDanger(btnEliminarTipo);
            BankTheme.EstilarBotonOutline(btnRefrescar);

            btnCerrar.BackColor = BankTheme.Gray600;
            btnCerrar.ForeColor = Color.White;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Font = BankTheme.FontBold;
            btnCerrar.Cursor = Cursors.Hand;

            BankTheme.EstilarDataGridView(dgvTipoCuenta);
            BankTheme.EstilarTextBox(txtBuscar);
            BankTheme.EstilarComboBox(cmbEstado);
        }

        private void CardStat_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;
            using (SolidBrush brush = new SolidBrush(BankTheme.Primary))
            {
                e.Graphics.FillRectangle(brush, 0, 0, 4, panel.Height);
            }
        }
      
        private void TxtBuscar_Enter(object sender, EventArgs e)
        {
            if (txtBuscar.Text == "Nombre del tipo de cuenta...")
            {
                txtBuscar.Text = string.Empty;
                txtBuscar.ForeColor = Color.Black;
            }
        }

        private void TxtBuscar_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBuscar.Text))
            {
                txtBuscar.Text = "Nombre del tipo de cuenta...";
                txtBuscar.ForeColor = Color.Gray;
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e) => FilterTipoCuentas();
        private void CmbEstado_SelectedIndexChanged(object sender, EventArgs e) => FilterTipoCuentas();

        private void DgvTipoCuenta_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;

            string columnName = dgvTipoCuenta.Columns[e.ColumnIndex].Name;

            if (columnName == "Activo" && e.Value is bool activo)
            {
                e.CellStyle.ForeColor = activo ? Color.Green : Color.Red;
                e.CellStyle.Font = new Font(e.CellStyle.Font.FontFamily, 9, FontStyle.Bold);
            }
        }

        private void DgvTipoCuenta_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dgvTipoCuenta.SelectedRows.Count > 0;
            btnEditarTipo.Enabled = hasSelection;
            btnEliminarTipo.Enabled = hasSelection;
        }

        private void BtnNuevoTipo_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new FormTipoCuentaDetalle())
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        LoadDataFromDatabase();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditarTipo_Click(object sender, EventArgs e)
        {
            if (dgvTipoCuenta.SelectedRows.Count > 0)
            {
                try
                {
                    var tipoCuenta = (TipoCuenta)dgvTipoCuenta.SelectedRows[0].DataBoundItem;
                    using (var formEditar = new FormTipoCuentaDetalle(tipoCuenta))
                    {
                        if (formEditar.ShowDialog() == DialogResult.OK)
                            LoadDataFromDatabase();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEliminarTipo_Click(object sender, EventArgs e)
        {
            if (dgvTipoCuenta.SelectedRows.Count > 0)
            {
                try
                {
                    var tipoCuenta = (TipoCuenta)dgvTipoCuenta.SelectedRows[0].DataBoundItem;
                    var result = MessageBox.Show(
                        $"¿Eliminar '{tipoCuenta.Nombre}'?",
                        "Confirmar",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (result == DialogResult.Yes && _tipoCuentaLogic.DeleteTipoCuenta(tipoCuenta))
                    {
                        MessageBox.Show("Eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDataFromDatabase();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefrescar_Click(object sender, EventArgs e) => LoadDataFromDatabase();
        private void BtnCerrar_Click(object sender, EventArgs e) => Close();

        private void LoadDataFromDatabase()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _originalTipoCuentas = _tipoCuentaLogic.ShowTipoCuenta("") ?? new List<TipoCuenta>();
                FilterTipoCuentas();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _originalTipoCuentas = new List<TipoCuenta>();
                _filteredTipoCuentas = new BindingList<TipoCuenta>();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void LoadDataIntoGrid()
        {
            dgvTipoCuenta.DataSource = null;
            dgvTipoCuenta.DataSource = _filteredTipoCuentas;
        }

        private void UpdateStatistics()
        {
            lblTotalTipos.Text = _originalTipoCuentas?.Count.ToString() ?? "0";
            lblActivosTipos.Text = _originalTipoCuentas?.Count(t => t.Activo).ToString() ?? "0";
        }

        private void FilterTipoCuentas()
        {
            if (_originalTipoCuentas == null || _originalTipoCuentas.Count == 0)
            {
                _filteredTipoCuentas = new BindingList<TipoCuenta>();
                LoadDataIntoGrid();
                return;
            }

            string searchFilter = txtBuscar.Text.ToLower();
            if (searchFilter == "nombre del tipo de cuenta...") searchFilter = string.Empty;

            string statusFilter = cmbEstado.SelectedItem?.ToString();

            var filtered = _originalTipoCuentas.Where(tipo =>
            {
                bool nameMatches = string.IsNullOrEmpty(searchFilter) || tipo.Nombre.ToLower().Contains(searchFilter);
                if (!nameMatches) return false;
                if (statusFilter == "Todos") return true;
                return tipo.Activo == (statusFilter == "Activo");
            }).ToList();

            _filteredTipoCuentas = new BindingList<TipoCuenta>(filtered);
            LoadDataIntoGrid();
        }
    }
}