using Entidades.Transacciones;
using Logica.Transacciones;
using Presentacion.Utilidades;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Presentacion.Reportes
{
    public partial class frmReporteTransaccionsDia : Form
    {
        DSReporteTransaccionesDia ds = new DSReporteTransaccionesDia();
        public frmReporteTransaccionsDia()
        {
            InitializeComponent();
        }

        private void frmReporteTransaccionsDia_Load(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Now;
            AplicarEstilos();
        }

        private void AplicarEstilos()
        {
            BankTheme.EstilarBotonPrimario(btnBuscar);
            BankTheme.EstilarBotonSuccess(btnExportarExcel);
           
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                // Limpiar DataSet
                ds.VW_TransaccionesDia.Clear();

                // Obtener datos
                TransaccionesLN opln = new TransaccionesLN();
                List<TransaccionesDia> lista = opln.ObtenerTransaccionesDia(dtpFecha.Value);

                // Llenar DataSet
                foreach (TransaccionesDia item in lista)
                {
                    ds.VW_TransaccionesDia.AddVW_TransaccionesDiaRow(
                        item.TransaccionID,
                        item.NumeroCuenta ?? "",
                        item.Cliente ?? "",
                        item.TipoTransaccion ?? "",
                        item.Monto,
                        item.Fecha,
                        item.Estado ?? "",
                        item.Sucursal ?? ""
                    );
                }

                // Configurar reporte
                CRTransaccionesDia rpt = new CRTransaccionesDia();
                rpt.SetDataSource(ds);
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();

                MessageBox.Show($"Se encontraron {lista.Count} transacciones", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
      

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (crystalReportViewer1.ReportSource == null)
                {
                    MessageBox.Show("Debe generar el reporte primero", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "Excel|*.xls";
                save.FileName = $"Transacciones_{dtpFecha.Value:yyyyMMdd}.xls";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    CRTransaccionesDia rpt = (CRTransaccionesDia)crystalReportViewer1.ReportSource;
                    rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, save.FileName);
                    MessageBox.Show("Excel exportado correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}