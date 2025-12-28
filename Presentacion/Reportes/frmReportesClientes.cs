using Logica.Usuarios;
using System;
using Entidades.Usuarios;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.Reportes
{
    public partial class frmReportesClientes : Form
    {
        public frmReportesClientes()
        {
            InitializeComponent();
        }
        DSReporteCliente ds = new DSReporteCliente();

        ClienteLN opln = new ClienteLN();

        private void FrmReporteCliente_Load(object sender, EventArgs e)
        {
            try
            {
                // Limpiar DataSet
                ds.Cliente.Clear();

                // Obtener lista de clientes
                List<Cliente> lista = opln.ShowCliente("");

                if (lista == null || lista.Count == 0)
                {
                    MessageBox.Show("No hay clientes registrados",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Llenar DataSet manualmente
                foreach (Cliente p in lista)
                {
                    var row = ds.Cliente.NewClienteRow();

                    row.ClienteID = p.Id;
                    row.Nombre = p.Nombre ?? "";
                    row.Apellido = p.Apellido ?? "";
                    row.DNI = p.Cedula ?? "";
                    row.Direccion = p.Direccion ?? "";
                    row.Telefono = p.Telefono ?? "";
                    row.Email = p.Email ?? "";
                    row.FechaNacimiento = p.Fechanacimiento;
                    row.Ocupacion = p.Ocupacion ?? "";
                    row.IngresosMensuales = p.Ingresos;
                    row.FechaRegistro = p.FechaRegistro;
                    row.SucursalID = p.IdSucursal;
                    row.Estado = p.Activo ?? "Activo";
                    row.EmpleadoID = p.Idejecutivo;

                    ds.Cliente.AddClienteRow(row);
                }

                // Configurar Crystal Report
                CRReportesClientes rpt = new CRReportesClientes();
                rpt.SetDataSource(ds);
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();

                MessageBox.Show($"Se cargaron {lista.Count} clientes",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
