using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Presentacion.Utilidades;
using Logica.Prestamos;
using Entidades.Prestamos;

namespace Presentacion.Reportes
{
    public partial class frm_PrestamosPendientes : Form
    {
        DSPrestamosPendientes ds = new DSPrestamosPendientes();
        PrestamoLN prestamoLN = new PrestamoLN();

        public frm_PrestamosPendientes()
        {
            InitializeComponent();
        }

        private void frm_PrestamosPendientes_Load(object sender, EventArgs e)
        {
            AplicarEstilos();
            CargarReporte();
        }

        private void AplicarEstilos()
        {
            // Si tienes botones para exportar, aplícales estilo
            

        }

        private void CargarReporte()
        {
            try
            {
                // Limpiar DataSet
                ds.VW_PrestamosPendientes.Clear();

                // Obtener datos
                List<PrestamosPendientes> lista = prestamoLN.ObtenerPrestamosPendientes();

                // Llenar DataSet
                foreach (PrestamosPendientes item in lista)
                {
                    ds.VW_PrestamosPendientes.AddVW_PrestamosPendientesRow(
                        item.PrestamoID,
                        item.Cliente ?? "",
                        item.TipoPrestamo ?? "",
                        item.MontoAprobado,
                        item.CuotaMensual,
                        item.FechaSolicitud,
                        item.Estado ?? "",
                        item.CuotasPendientes,
                        item.Monto
                    );
                }

                // Configurar reporte
                CRPrestamosPendientes rpt = new CRPrestamosPendientes();
                rpt.SetDataSource(ds);
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();

                MessageBox.Show($"Se encontraron {lista.Count} préstamos pendientes",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                save.FileName = $"PrestamosPendientes_{DateTime.Now:yyyyMMdd}.xls";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    CRPrestamosPendientes rpt = (CRPrestamosPendientes)crystalReportViewer1.ReportSource;
                    rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel,
                        save.FileName);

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