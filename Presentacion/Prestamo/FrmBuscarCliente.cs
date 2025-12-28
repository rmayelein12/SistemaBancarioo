using Datos;
using Entidades;
using Logica.Usuarios;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Clientes
{
    public partial class FrmBuscarCliente : Form
    {
        private ClienteLN _clienteLN;

        public Cliente ClienteSeleccionado { get; private set; }

        public FrmBuscarCliente()
        {
            InitializeComponent();
            _clienteLN = new ClienteLN();
        }

        private void FrmBuscarCliente_Load(object sender, EventArgs e)
        {

            CargarClientes("");

        }



        private void CargarClientes(string filtro)
        {
            try
            {
                var clientes = _clienteLN.ShowCliente(filtro);

                if (clientes != null && clientes.Any())
                {
                    dgvClientes.DataSource = clientes;
                    ConfigurarDataGridView();
                }
                else
                {
                    dgvClientes.DataSource = null;
                    if (!string.IsNullOrEmpty(filtro))
                    {
                        MessageBox.Show("No se encontraron clientes con ese criterio de búsqueda.",
                                         "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ConfigurarDataGridView()
        {
            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.Columns.Clear();

            var columnas = new[]
            {
        ("ClienteID", "ID", 50, null, false),
        ("Nombre", "Nombre", 120, null, true),
        ("Apellido", "Apellido", 120, null, true),
        ("DNI", "DNI", 100, null, true),
        ("Direccion", "Dirección", 180, null, true),
        ("Telefono", "Teléfono", 100, null, true),
        ("Email", "Email", 160, null, true),
        ("FechaNacimiento", "F. Nacimiento", 100, "dd/MM/yyyy", true),
        ("Ocupacion", "Ocupación", 120, null, true),
        ("Ingresos", "Ingresos", 100, "C2", true),
        ("FechaRegistro", "F. Registro", 100, "dd/MM/yyyy", true),
        ("SucursalID", "Sucursal", 70, null, true),
        ("Estado", "Estado", 80, null, true)
    };

            foreach (var (prop, header, width, format, visible) in columnas)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = prop,
                    HeaderText = header,
                    DataPropertyName = prop,
                    Width = width,
                    Visible = visible
                };
                if (format != null) col.DefaultCellStyle.Format = format;
                dgvClientes.Columns.Add(col);
            }

            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.RowHeadersVisible = false;
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            CargarClientes(filtro);
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                btnBuscar_Click(sender, e);
            }
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione un cliente de la lista.", "Aviso",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {

                var filaSeleccionada = dgvClientes.SelectedRows[0];
                int clienteID = Convert.ToInt32(filaSeleccionada.Cells["ClienteID"].Value);


                ClienteSeleccionado = _clienteLN.ObtenerClientePorID(clienteID);

                if (ClienteSeleccionado != null)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al obtener los datos del cliente.", "Error",
                                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar el cliente: " + ex.Message, "Error",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                btnSeleccionar_Click(sender, e);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}