using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Presentacion.Utilidades;
using Logica.Usuarios;
using Entidades.Usuarios;

namespace Presentacion.Reportes
{
    public partial class frmReportesEmpleados : Form
    {
        DSReporteEmpleado ds = new DSReporteEmpleado();
        EmpleadoLN opln = new EmpleadoLN();

        public frmReportesEmpleados()
        {
            InitializeComponent();
        }

        private void frmReportesEmpleados_Load(object sender, EventArgs e)
        {
           
            CargarReporte();
        }

        private void CargarReporte()
        {
            try
            {
                ds.Empleado.Clear();
                List<Empleado> lista = opln.ShowEmpleado("");

                if (lista == null || lista.Count == 0)
                {
                    MessageBox.Show("No hay empleados registrados",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (Empleado emp in lista)
                {
                    var row = ds.Empleado.NewEmpleadoRow();
                    row.EmpleadoID = emp.EmpleadoID;
                    row.Nombre = emp.Nombre ?? "";
                    row.Apellido = emp.Apellido ?? "";
                    row.DNI = emp.DNI ?? "";
                    row.Cargo = emp.Cargo ?? "";
                    row.SucursalID = emp.SucursalID;
                    row.Salario = emp.Salario;
                    row.FechaIngreso = emp.FechaIngreso;
                    row.Telefono = emp.Telefono ?? "";
                    row.Email = emp.Email ?? "";
                    row.Activo = emp.Activo;
                    ds.Empleado.AddEmpleadoRow(row);

                }
                ;
            CRReporteEmpleado rpt = new CRReporteEmpleado();
                rpt.SetDataSource(ds);
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();

                MessageBox.Show($"Se cargaron {lista.Count} empleados",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}