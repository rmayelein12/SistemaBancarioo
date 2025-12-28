using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Presentacion.Utilidades;
using Logica.Usuarios;
using Entidades.Usuarios;

namespace Presentacion.Reportes
{
    public partial class frmReportesBeneficiarios : Form
    {
        DSReportesBeneficiario ds = new DSReportesBeneficiario();
        BeneficiarioLN opln = new BeneficiarioLN();

        public frmReportesBeneficiarios()
        {
            InitializeComponent();
        }
        private void CargarReporte()
        {
            try
            {
                // Limpiar DataSet
                ds.Beneficiario.Clear();

                // Obtener lista de beneficiarios
                List<Beneficiario> lista = opln.ShowBeneficiario("");

                if (lista == null || lista.Count == 0)
                {
                    MessageBox.Show("No hay beneficiarios registrados",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Llenar DataSet
                foreach (Beneficiario ben in lista)
                {
                    ds.Beneficiario.AddBeneficiarioRow(
                        ben.Id,
                      //  ben.IdCliente,
                        ben.Nombre ?? "",
                        ben.Apellido ?? "",
                        ben.Cedula ?? "",
                        ben.CuentaBeneficiario ?? "",
                        ben.BancoDestino ?? "",
                        ben.Tipocuenta ?? "",
                        ben.Email ?? "",
                        ben.Telefono ?? "",
                        ben.Activo,
                        ben.Fecharegistro
                    );
                }

                // Configurar Crystal Report
                CRReporteBeneficiarios rpt = new CRReporteBeneficiarios();
                rpt.SetDataSource(ds);
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();

                MessageBox.Show($"Se cargaron {lista.Count} beneficiarios",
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

        private void frmReportesBeneficiarios_Load_1(object sender, EventArgs e)
        {
            CargarReporte();
        }
    }
}