using Entidades.Sistema;
using Logica;
using Logica.Sistema;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Sistema
{
    public partial class FormAuditoria : Form
    {
        private AuditoriaLN auditoriaLN = new AuditoriaLN();

        public FormAuditoria()
        {
            InitializeComponent();
        }

        private void FormAuditoria_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            CargarAuditoria();
        }

        private void ConfigurarFormulario()
        {
            // Configurar DateTimePickers para que inicien desmarcados
            dtpFechaInicio.Checked = false;
            dtpFechaFin.Checked = false;

            // Configurar el DataGridView
            dgvAuditoria.AutoGenerateColumns = true;
            dgvAuditoria.AllowUserToAddRows = false;
            dgvAuditoria.AllowUserToDeleteRows = false;
            dgvAuditoria.ReadOnly = true;
            dgvAuditoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuditoria.MultiSelect = false;
        }
        private void CargarAuditoria()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                string valorBusqueda = txtBuscar.Text.Trim();
                DateTime? fechaInicio = dtpFechaInicio.Checked ? dtpFechaInicio.Value.Date : (DateTime?)null;
                DateTime? fechaFin = dtpFechaFin.Checked ? dtpFechaFin.Value.Date.AddDays(1).AddSeconds(-1) : (DateTime?)null;

                if (fechaInicio.HasValue && fechaFin.HasValue && fechaFin < fechaInicio)
                {
                    MessageBox.Show("La fecha fin no puede ser menor a la fecha inicio.",
                                    "Validación de Fechas",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                List<Auditoria> lista = auditoriaLN.ShowAuditoria(valorBusqueda, fechaInicio, fechaFin);
                dgvAuditoria.DataSource = lista;

                // ACTUALIZAR ESTADÍSTICAS
                ActualizarEstadisticasAuditoria(lista);

                if (lista.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros con los criterios especificados.",
                                    "Sin Resultados",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }

                this.Text = $"📋 Auditoría del Sistema - {lista.Count} registro(s) encontrado(s)";
            }
            catch (LogicaExcepciones ex)
            {
                MessageBox.Show("Error en la lógica de negocio:\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado:\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarAuditoria();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

            txtBuscar.Clear();
            dtpFechaInicio.Checked = false;
            dtpFechaFin.Checked = false;
            CargarAuditoria();
        }

        /// <summary>
        /// Método estático para registrar una auditoría desde cualquier parte de la aplicación
        /// </summary>
        public static void RegistrarAccionAuditoria(string tablaAfectada, string operacion, string usuarioSistema,
                                                     int? empleadoID, string valoresAnteriores, string valoresNuevos,
                                                     string direccionIP, string observaciones)
        {
            try
            {
                AuditoriaLN logicaAuditoria = new AuditoriaLN();
                Auditoria nuevaAuditoria = new Auditoria
                {
                    TablaAfectada = tablaAfectada,
                    Operacion = operacion,
                    UsuarioSistema = usuarioSistema,
                    EmpleadoID = empleadoID,
                    FechaOperacion = DateTime.Now,
                    ValoresAnteriores = valoresAnteriores,
                    ValoresNuevos = valoresNuevos,
                    DireccionIP = direccionIP,
                    Observaciones = observaciones
                };
                logicaAuditoria.RegistrarAuditoria(nuevaAuditoria);
            }
            catch (Exception ex)
            {
                // En un entorno de producción, loguear este error de manera silenciosa
                Console.WriteLine("Error al registrar auditoría: " + ex.Message);
                // Opcional: Guardar en archivo de log
                System.Diagnostics.Debug.WriteLine($"[AUDITORIA ERROR] {DateTime.Now}: {ex.Message}");
            }
        }
        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            using (Graphics g = e.Graphics)
            {
                g.FillRectangle(new SolidBrush(Utilidades.BankTheme.Primary), 0, 0, 4, pnl.Height);
            }
        }
        private void ActualizarEstadisticasAuditoria(List<Auditoria> lista)
        {
            if (lista == null || lista.Count == 0)
            {
                lblStatTotalValor.Text = "0";
                lblStatHoyValor.Text = "0";
                lblStatSemanaValor.Text = "0";
                lblStatCriticasValor.Text = "0";
                return;
            }

            // TOTAL DE REGISTROS
            int totalRegistros = lista.Count;
            lblStatTotalValor.Text = totalRegistros.ToString();

            // REGISTROS DE HOY
            DateTime hoy = DateTime.Now.Date;
            int registrosHoy = lista.Count(a => a.FechaOperacion.HasValue && a.FechaOperacion.Value.Date == hoy);
            lblStatHoyValor.Text = registrosHoy.ToString();

            // REGISTROS DE ESTA SEMANA
            DateTime inicioSemana = hoy.AddDays(-(int)hoy.DayOfWeek + (hoy.DayOfWeek == DayOfWeek.Sunday ? -6 : 1));
            DateTime finSemana = inicioSemana.AddDays(7);
            int registrosSemana = lista.Count(a => a.FechaOperacion.HasValue && a.FechaOperacion.Value.Date >= inicioSemana && a.FechaOperacion.Value.Date < finSemana);
            lblStatSemanaValor.Text = registrosSemana.ToString();

            // OPERACIONES CRÍTICAS (DELETE y algunas UPDATE importantes)
            // Define qué operaciones consideras críticas según tu lógica de negocio
            int operacionesCriticas = lista.Count(a =>
                a.Operacion.ToUpper() == "DELETE" ||
                a.Operacion.ToUpper() == "ELIMINAR" ||
                (a.Operacion.ToUpper() == "UPDATE" && a.TablaAfectada == "Cuenta") ||
                (a.Operacion.ToUpper() == "ACTUALIZAR" && a.TablaAfectada == "Cuenta")
            );
            lblStatCriticasValor.Text = operacionesCriticas.ToString();
        }
        private void Card_Paint_Info(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            using (Graphics g = e.Graphics)
            {
                g.FillRectangle(new SolidBrush(Utilidades.BankTheme.Info), 0, 0, 4, pnl.Height);
            }
        }

        private void Card_Paint_Success(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            using (Graphics g = e.Graphics)
            {
                g.FillRectangle(new SolidBrush(Utilidades.BankTheme.Success), 0, 0, 4, pnl.Height);
            }
        }

        private void Card_Paint_Warning(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            using (Graphics g = e.Graphics)
            {
                g.FillRectangle(new SolidBrush(Utilidades.BankTheme.Warning), 0, 0, 4, pnl.Height);
            }
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}