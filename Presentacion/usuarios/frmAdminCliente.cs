using Datos;
using Datos.Usuarios;
using Entidades.Usuarios;
using Logica.Usuarios;
using Presentacion.usuarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cliente = Entidades.Usuarios.Cliente;

namespace Presentacion.Usuarios
{
    public partial class frmAdminCliente : Form
    {
        private ClienteLN oln = new ClienteLN();
        private List<Cliente> listaClientes = new List<Cliente>();

        public frmAdminCliente()
        {
            InitializeComponent();
            ConfigurarFormulario();

        }


        private void ConfigurarFormulario()
        {
            this.WindowState = FormWindowState.Maximized; // Cambiar a maximizado
            this.BackColor = Color.FromArgb(240, 242, 247);

            // Configurar DataGridView para mejor visualización
            dataGridView1.ScrollBars = ScrollBars.Both;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

        }
        public void ListarCliente(string val)
        {
            try
            {
                listaClientes = oln.ShowCliente(val).ToList();
                dataGridView1.DataSource = listaClientes;
                ActualizarEstadisticas();
                ConfigurarColumnas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar clientes: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadisticas()
        {
            try
            {
                // Total de clientes
                int totalClientes = listaClientes.Count;
                lblTotalClientesNum.Text = totalClientes.ToString();

                // Clientes activos
                int clientesActivos = listaClientes.Count(c => c.Estado == "Activo");
                lblClientesActivosNum.Text = clientesActivos.ToString();

                // Total de ingresos mensuales de todos los clientes
                decimal totalIngresos = 0;
                try
                {
                    // CORREGIDO: Usar la propiedad Ingresos en lugar de Saldo
                    totalIngresos = listaClientes.Sum(c => c.Ingresos);
                }
                catch (Exception ex)
                {
                    // En caso de error, mantener en 0
                    totalIngresos = 0;
                    // Opcional: Log del error para debugging
                    System.Diagnostics.Debug.WriteLine($"Error calculando ingresos: {ex.Message}");
                }

                // Mostrar el total de ingresos formateado como moneda
                lblSaldoTotalNum.Text = totalIngresos.ToString("C");
            }
            catch (Exception ex)
            {
                // En caso de error, mostrar valores por defecto
                lblTotalClientesNum.Text = "0";
                lblClientesActivosNum.Text = "0";
                lblSaldoTotalNum.Text = "$0.00";

                MessageBox.Show($"Error al actualizar estadísticas: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // ===== AGREGAR AL FINAL DEL MÉTODO ConfigurarColumnas() =====
        private void ConfigurarColumnas()
        {
            if (dataGridView1.Columns.Count == 0) return;

            // ... todo tu código anterior de configuración ...

            // ===== OCULTAR COLUMNAS DUPLICADAS/INNECESARIAS =====
            var columnasOcultar = new[]
            {
        "activo",           // Duplicado de Estado
        "idejecutivo",      // Campo interno
        "ejecutivoid",      // Campo interno  
        "clienteid",        // Es el mismo ID
        "fecharegistro",    // Si ya tienes otra fecha
        "cedula"            // Si usas DNI en su lugar
        // Agrega más según tus necesidades
    };

            foreach (string columna in columnasOcultar)
            {
                if (dataGridView1.Columns.Contains(columna) ||
                    dataGridView1.Columns[columna] != null)
                {
                    try
                    {
                        dataGridView1.Columns[columna].Visible = false;
                    }
                    catch { } // Ignora si no existe
                }
            }

            // ===== O MEJOR AÚN: MOSTRAR SOLO LAS COLUMNAS QUE QUIERES =====
            var columnasMostrar = new[]
            {
        "id", "nombre", "apellido", "dni", "direccion",
        "telefono", "email", "fechanacimiento", "ocupacion",
        "ingresos", "estado", "sucursalid","ejecutivoid"
    };

            // Ocultar todas primero
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.Visible = false;
            }

            // Mostrar solo las deseadas
            foreach (string columna in columnasMostrar)
            {
                var col = dataGridView1.Columns.Cast<DataGridViewColumn>()
                            .FirstOrDefault(c => c.Name.ToLower() == columna.ToLower());
                if (col != null)
                {
                    col.Visible = true;
                }
            }

            dataGridView1.ClearSelection();
        }
        private void frmAdminCliente_Load(object sender, EventArgs e)
        {
            ListarCliente("");
           
        }
     

        public void Nuevo()
        {
            try
            {
                Frm_EditCliente frm = new Frm_EditCliente();
                frm.lblTitle.Text = "Ingresar datos del Nuevo Cliente";
                frm.ShowDialog();

                if (frm.DialogResult == DialogResult.OK)
                {
                    Cliente op = frm.CrearObjeto();
                    bool resultado = oln.CreateCliente(op);

                    if (resultado)
                    {
                        MessageBox.Show("Cliente ingresado exitosamente", "Éxito",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ListarCliente(textBox1.Text);
                    }
                    else
                    {
                        MessageBox.Show("Error al ingresar el cliente", "Error",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar Cliente: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Modificar()
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    Frm_EditCliente frm = new Frm_EditCliente();
                    frm.lblTitle.Text = "Actualizar Cliente";

                    Cliente oax = dataGridView1.CurrentRow.DataBoundItem as Cliente;
                    frm.ClienteEditar = oax;

                    // ✅ AGREGAR ESTAS LÍNEAS
                    frm.CargarSucursales();
                    frm.CargarEmpleados();
                    frm.SetDatos(oax);

                    frm.ShowDialog();

                    if (frm.DialogResult == DialogResult.OK)
                    {
                        Cliente objp = frm.CrearObjeto();
                        bool resultado = oln.UpdateCliente(objp);

                        if (resultado)
                        {
                            MessageBox.Show("Cliente actualizado exitosamente", "Éxito",
                                           MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ListarCliente(textBox1.Text);
                        }
                        else
                        {
                            MessageBox.Show("Error al actualizar el cliente", "Error",
                                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione un cliente para modificar", "Advertencia",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el Cliente: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void Eliminar()
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un cliente", "Advertencia",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Cliente cliente = dataGridView1.CurrentRow.DataBoundItem as Cliente;

                if (cliente.Estado == "Activo")
                {
                    MessageBox.Show("Cliente activo, no se puede eliminar", "Advertencia",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show($"¿Está seguro de eliminar el cliente {cliente.Nombre} {cliente.Apellido}?",
                                           "Confirmar Eliminación",
                                           MessageBoxButtons.YesNo,
                                           MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (oln.DeleteCliente(cliente))
                    {
                        MessageBox.Show("Cliente eliminado exitosamente", "Éxito",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ListarCliente(textBox1.Text);
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar cliente", "Error",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ListarCliente(textBox1.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Nuevo();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Modificar();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Eliminar();
        }

        // Método para refrescar los datos
        public void RefrescarDatos()
        {
            ListarCliente(textBox1.Text);
        }

        // Evento para doble clic en el DataGridView (opcional)
        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Modificar();
            }
        }
    }
}