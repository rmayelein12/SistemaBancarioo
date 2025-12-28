using Datos;
using Logica.Prestamos;
using Logica.TipoPrestamos;
using Logica.Usuarios;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Presentacion.Prestamos
{
    public partial class FrmDetallesPrestamo : Form
    {
        private readonly int _prestamoID;
        private readonly PrestamoLN _prestamoLN = new PrestamoLN();
        private readonly TipoPrestamoLN _tipoPrestamoLN = new TipoPrestamoLN();
        private readonly ClienteLN _clienteLN = new ClienteLN();

        public FrmDetallesPrestamo(int prestamoID)
        {
            InitializeComponent();
            _prestamoID = prestamoID;
        }

        private void FrmDetallesPrestamo_Load(object sender, EventArgs e)
        {
            CargarDetallesPrestamo();
            CargarCuotasPrestamo();
        }

        private void CargarDetallesPrestamo()
        {
            try
            {
                var prestamo = _prestamoLN.ObtenerPrestamoPorID(_prestamoID);
                if (prestamo == null)
                {
                    MessageBox.Show("No se encontró el préstamo.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                var cliente = _clienteLN.ObtenerClientePorID(prestamo.ClienteID);
                var tipoPrestamo = _tipoPrestamoLN.ObtenerTipoPrestamosPorID(prestamo.TipoPrestamo);

                // Información básica
                lblPrestamoID.Text = prestamo.Id.ToString();
                lblClienteNombre.Text = cliente != null ? $"{cliente.Nombre} {cliente.Apellido}" : "N/A";
                lblClienteDNI.Text = cliente?.DNI ?? "N/A";
                lblTipoPrestamo.Text = tipoPrestamo?.Nombre ?? "N/A";

                // Montos
                lblMontoSolicitado.Text = prestamo.Montosolicitado.ToString("C2");
                lblMontoAprobado.Text = prestamo.Montoaprobado.ToString("C2");
                lblTasaInteres.Text = $"{(prestamo.Tasainteres * 100):F2}%";
                lblCuotaMensual.Text = prestamo.CuotaMensual.ToString("C2");

                // Plazos y fechas
                lblPlazoMeses.Text = $"{prestamo.PlazoMeses} meses";
                lblFechaSolicitud.Text = prestamo.FechaSolicitud.ToString("dd/MM/yyyy");
                lblFechaAprobacion.Text = prestamo.Fechaaprobacion != DateTime.MinValue
                    ? prestamo.Fechaaprobacion.ToString("dd/MM/yyyy") : "N/A";

                // Estado
                lblEstado.Text = prestamo.Estado;
                lblEstado.BackColor = ObtenerColorEstado(prestamo.Estado);

                // Observaciones
                txtObservaciones.Text = prestamo.Observaciones ?? "Sin observaciones";

                // Calcular progreso
                CalcularProgresoPago();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar detalles: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCuotasPrestamo()
        {
            try
            {
                var cuotas = _prestamoLN.GetCuotasPrestamo(_prestamoID);

                if (cuotas == null || !cuotas.Any())
                {
                    lblSinCuotas.Visible = true;
                    dgvCuotas.Visible = false;
                    return;
                }

                dgvCuotas.DataSource = cuotas.Select(c => new
                {
                    Cuota = c.NumeroCuota,
                    Capital = c.MontoCapital,
                    Interes = c.MontoInteres,
                    Total = c.MontoCapital + c.MontoInteres,
                    FechaVencimiento = c.FechaVencimiento,
                    FechaPago = c.FechaPago?.ToString("dd/MM/yyyy") ?? "-",
                    Estado = c.Estado ?? "Pendiente"
                }).ToList();

                EstilizarGridCuotas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar cuotas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalcularProgresoPago()
        {
            try
            {
                var cuotas = _prestamoLN.GetCuotasPrestamo(_prestamoID);
                if (cuotas == null || !cuotas.Any()) return;

                int totalCuotas = cuotas.Count;
                int cuotasPagadas = cuotas.Count(c => c.Estado.Equals("Pagada", StringComparison.OrdinalIgnoreCase));
                decimal porcentaje = (decimal)cuotasPagadas / totalCuotas * 100;

                lblCuotasPagadas.Text = $"{cuotasPagadas} de {totalCuotas}";
                progressBar.Value = (int)porcentaje;
                lblPorcentaje.Text = $"{porcentaje:F0}%";

                // Calcular monto pendiente
                decimal montoPendiente = cuotas
                    .Where(c => !c.Estado.Equals("Pagada", StringComparison.OrdinalIgnoreCase))
                    .Sum(c => c.MontoCapital + c.MontoInteres);

                lblMontoPendiente.Text = montoPendiente.ToString("C2");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calculando progreso: {ex.Message}");
            }
        }

        private void EstilizarGridCuotas()
        {
            dgvCuotas.EnableHeadersVisualStyles = false;
            dgvCuotas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvCuotas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCuotas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvCuotas.ColumnHeadersHeight = 40;
            dgvCuotas.RowTemplate.Height = 35;

            // Formatear columnas
            if (dgvCuotas.Columns["Capital"] != null)
                dgvCuotas.Columns["Capital"].DefaultCellStyle.Format = "C2";
            if (dgvCuotas.Columns["Interes"] != null)
                dgvCuotas.Columns["Interes"].DefaultCellStyle.Format = "C2";
            if (dgvCuotas.Columns["Total"] != null)
                dgvCuotas.Columns["Total"].DefaultCellStyle.Format = "C2";
            if (dgvCuotas.Columns["FechaVencimiento"] != null)
                dgvCuotas.Columns["FechaVencimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";

            dgvCuotas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 242, 245);
        }

        private Color ObtenerColorEstado(string estado)
        {
            switch (estado)
            {
                case "Pendiente":
                    return Color.FromArgb(241, 196, 15);
                case "Aprobado":
                    return Color.FromArgb(46, 204, 113);
                case "Rechazado":
                    return Color.FromArgb(231, 76, 60);
                case "Activo":
                    return Color.FromArgb(52, 152, 219);
                case "Pagado":
                    return Color.FromArgb(39, 174, 96);
                case "Vencido":
                    return Color.FromArgb(192, 57, 43);
                default:
                    return Color.Gray;
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidad de impresión en desarrollo", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidad de exportación en desarrollo", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}