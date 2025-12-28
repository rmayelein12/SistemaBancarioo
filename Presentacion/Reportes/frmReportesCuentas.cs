using Datos;
using Logica.Cuentas;
using Logica.Usuarios;
using Entidades.Cuentas;  // ← AGREGAR ESTE USING
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Reportes
{
    public partial class frmReportesCuentas : Form
    {
        public frmReportesCuentas()
        {
            InitializeComponent();
        }

        DSReporteCuentas ds = new DSReporteCuentas();
        CuentaLN opln = new CuentaLN();

        private void frmReportesCuentas_Load(object sender, EventArgs e)
        {
            try
            {
                // Limpiar DataSet
                ds.Cuenta.Clear();

                // Obtener lista de cuentas - CAMBIAR AQUÍ el tipo
                List<Entidades.Cuentas.Cuenta> lista = opln.ShowCuenta("");

                if (lista == null || lista.Count == 0)
                {
                    MessageBox.Show("No hay cuentas registradas",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Llenar DataSet
                foreach (Entidades.Cuentas.Cuenta p in lista)
                {
                    ds.Cuenta.AddCuentaRow(
                        p.Id,
                        p.IdCliente,
                        p.NumeroCuenta ?? "",
                        p.Saldo,
                        p.SaldoDisponible,
                        p.FechaApertura,
                        p.Estado ?? "",
                        p.Pin ?? "",
                        p.Intentosbloqueo,
                        p.Ultimatransaccin,
                        p.IdSucursal
                    );
                }

                // Configurar Crystal Report
                CRReporteCuentas rpt = new CRReporteCuentas();
                rpt.SetDataSource(ds);
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();

                MessageBox.Show($"Se cargaron {lista.Count} cuentas",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}