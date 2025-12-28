using Datos.Cuentas;
using Datos.Prestamos;
using Datos.Transacciones;
using Entidades;
using Entidades.Prestamos;
using System;
using System.Collections.Generic;
using System.Linq;
using EntidadesPrestamo = Entidades.Prestamos.Prestamo;

namespace Logica.Prestamos
{
    public class PrestamoLN
    {
        public bool SolicitarPrestamo(
     int clienteID,
     int tipoPrestamoID,
     decimal montoSolicitado,
     int plazoMeses,
     decimal tasaInteres,
     decimal cuotaMensual,
     DateTime fechaSolicitud,
     int sucursalID,
     int empleadoID, 
     string observaciones)
        {
            try
            {
                ValidarPrestamo(montoSolicitado, plazoMeses, tasaInteres);

                var nuevoPrestamo = new EntidadesPrestamo
                {
                    ClienteID = clienteID,
                    TipoPrestamo = tipoPrestamoID,
                    Montosolicitado = montoSolicitado,
                    PlazoMeses = plazoMeses,
                    Tasainteres = tasaInteres,
                    CuotaMensual = CalcularCuotaMensual(montoSolicitado, tasaInteres, plazoMeses),
                    FechaSolicitud = fechaSolicitud,
                    IdSucursal = sucursalID,
                    EmpleadoID = empleadoID,  
                    Observaciones = observaciones,
                    Estado = "Pendiente"
                };

                bool exitoPrestamo = PrestamoCD.InsertarPrestamo(nuevoPrestamo);

                if (exitoPrestamo && nuevoPrestamo.Id > 0)
                {
                    Console.WriteLine($"🔵 Generando plan de pagos para préstamo {nuevoPrestamo.Id}");
                    GenerarPlanPagos(nuevoPrestamo.Id, nuevoPrestamo.Montosolicitado, nuevoPrestamo.Tasainteres, nuevoPrestamo.PlazoMeses);
                    Console.WriteLine($"✅ Plan de pagos generado exitosamente");
                }

                return exitoPrestamo;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al solicitar préstamo: " + ex.Message, ex);
            }
        }

        public List<EntidadesPrestamo> ListarTodos()
        {
            try
            {
                return PrestamoCD.ListarTodosPrestamos().Select(p => new EntidadesPrestamo
                {
                    Id = p.PrestamoID,
                    ClienteID = p.ClienteID,
                    TipoPrestamo = p.TipoPrestamoID,
                    Montosolicitado = p.MontoSolicitado,
                    Estado = p.Estado
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar préstamos: " + ex.Message, ex);
            }
        }
        public bool AprobarPrestamo(int prestamoID, DateTime fechaAprobacion, DateTime fechaVencimiento, decimal tasaInteres, decimal montoAprobado)
        {
            try
            {
                ValidarAprobacion(prestamoID, tasaInteres, montoAprobado);
                return PrestamoCD.AprobarPrestamo(prestamoID, fechaAprobacion, fechaVencimiento, tasaInteres, montoAprobado);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al aprobar préstamo: " + ex.Message, ex);
            }
        }

        public bool RechazarPrestamo(int prestamoID)
        {
            try
            {
                var prestamo = PrestamoCD.ObtenerPrestamoPorID(prestamoID);
                if (prestamo == null)
                    throw new LogicaExcepciones($"Préstamo con ID {prestamoID} no encontrado");

                if (prestamo.Estado != "Pendiente")
                    throw new LogicaExcepciones($"El préstamo no se puede rechazar, estado actual: {prestamo.Estado}");

                return PrestamoCD.RechazarPrestamo(prestamoID);
            }
            catch (LogicaExcepciones) { throw; }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al rechazar préstamo: " + ex.Message, ex);
            }
        }

        public bool PagarCuotaPrestamo(
     int prestamoID,
     int numeroCuota,
     decimal montoPagado,
     DateTime fechaPago,
     int cuentaOrigenID,
     int empleadoID,
     int sucursalID,
     string v)
        {
            try
            {
                ValidarPago(montoPagado, cuentaOrigenID);

                var prestamo = ObtenerPrestamoPorID(prestamoID);
                if (prestamo == null)
                {
                    throw new LogicaExcepciones($"No se encontró el préstamo con ID {prestamoID}");
                }

                int empleadoIDLocal = prestamo.EmpleadoID > 0 ? prestamo.EmpleadoID : 1;
                int sucursalIDLocal = prestamo.IdSucursal > 0 ? prestamo.IdSucursal : 1;
                string canal = "Sucursal";
              

                Console.WriteLine($"🔵 Procesando pago de cuota:");
                Console.WriteLine($"   Préstamo: {prestamoID}");
                Console.WriteLine($"   Empleado: {empleadoID}");
                Console.WriteLine($"   Sucursal: {sucursalID}");

                var cuotas = GetCuotasPrestamo(prestamoID);
                if (cuotas == null || !cuotas.Any())
                {
                    throw new LogicaExcepciones($"El préstamo {prestamoID} no tiene cuotas generadas.");
                }

                bool exitoPago = PrestamoCD.PagarCuotaPrestamo(
                    prestamoID,
                    numeroCuota,
                    montoPagado,
                    fechaPago,
                    cuentaOrigenID
                );

                if (exitoPago)
                {
                    int transaccionID = TransaccionesCD.InsertarTransaccion(
                        tipoTransaccionID: 6,  
                        cuentaID: cuentaOrigenID,
                        monto: montoPagado,
                        descripcion: $"Pago cuota #{numeroCuota} - Préstamo ID: {prestamoID}",
                        numeroReferencia: $"PAGO-{prestamoID}-{numeroCuota}-{DateTime.Now:yyyyMMddHHmmss}",
                        estado: "Completada",
                        empleadoID: empleadoID,    
                        sucursalID: sucursalID,    
                        canal: canal
                    );

                    Console.WriteLine($"✅ Transacción registrada con ID: {transaccionID}");
                    Console.WriteLine($"   Empleado guardado: {empleadoID}");
                    Console.WriteLine($"   Sucursal guardada: {sucursalID}");
                }

                return exitoPago;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                throw new LogicaExcepciones("Error al procesar pago: " + ex.Message, ex);
            }
        }
        public List<string> ObtenerEstadosPrestamos()
        {
            try
            {
                return PrestamoCD.ObtenerEstadosPrestamos();
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener estados: " + ex.Message, ex);
            }
        }

        public List<dynamic> ListarPrestamosFiltro(int? clienteID, int? tipoPrestamoID, string estado, DateTime? fechaDesde, DateTime? fechaHasta)
        {
            try
            {
                return PrestamoCD.ListarPrestamosFiltro(clienteID, tipoPrestamoID, estado, fechaDesde, fechaHasta);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar préstamos: " + ex.Message, ex);
            }
        }

        public EntidadesPrestamo ObtenerPrestamoPorID(int prestamoID)
        {
            try
            {
                var prestamoCD = PrestamoCD.ObtenerPrestamoPorID(prestamoID);
                if (prestamoCD == null) return null;

                return new EntidadesPrestamo
                {
                    Id = prestamoCD.PrestamoID,
                    ClienteID = prestamoCD.ClienteID,  
                    TipoPrestamo = prestamoCD.TipoPrestamoID,
                    Montosolicitado = prestamoCD.MontoSolicitado,
                    FechaSolicitud = prestamoCD.FechaSolicitud ?? DateTime.Now,
                    Estado = prestamoCD.Estado,
                    Fechaaprobacion = prestamoCD.FechaAprobacion ?? DateTime.MinValue,
                    PlazoMeses = prestamoCD.PlazoMeses,
                    Tasainteres = (decimal)prestamoCD.TasaInteres,
                    CuotaMensual = prestamoCD.CuotaMensual ?? 0,
                    Montoaprobado = prestamoCD.MontoAprobado ?? 0,
                    IdSucursal = prestamoCD.SucursalID ?? 0,
                    EmpleadoID = prestamoCD.EmpleadoID ?? 0, 
                    Observaciones = prestamoCD.Observaciones
                };
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener préstamo: " + ex.Message, ex);
            }
        }
        public List<Entidades.Prestamos.PagoPrestamo> GetCuotasPrestamo(int prestamoID)
        {
            try
            {
                var listaDatos = PrestamoCD.GetCuotasPrestamo(prestamoID);
                var listaEntidades = new List<Entidades.Prestamos.PagoPrestamo>();

                if (listaDatos == null || !listaDatos.Any())
                {
                    Console.WriteLine($"⚠️ No se encontraron cuotas para préstamo {prestamoID}");
                    return listaEntidades;
                }

                foreach (var item in listaDatos)
                {
                    var cuota = new Entidades.Prestamos.PagoPrestamo
                    {
                        PagoID = item.PagoID, 
                        PrestamoID = item.PrestamoID,
                        NumeroCuota = item.NumeroCuota,
                        MontoCapital = item.MontoCapital,
                        MontoInteres = item.MontoInteres,
                        MontoTotal = (item.MontoCapital) + (item.MontoInteres),
                        MontoPagado = item.MontoPagado ?? 0,
                        FechaVencimiento = item.FechaVencimiento,
                        FechaPago = item.FechaPago ?? DateTime.MinValue, 
                        Estado = item.Estado ?? "Pendiente"
                    };

                    listaEntidades.Add(cuota);
                }

                Console.WriteLine($"✅ {listaEntidades.Count} cuotas cargadas para préstamo {prestamoID}");
                return listaEntidades;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al obtener cuotas: {ex.Message}");
                throw new LogicaExcepciones("Error al obtener cuotas: " + ex.Message, ex);
            }
        }

        private void ValidarPrestamo(decimal monto, int plazo, decimal tasa)
        {
            if (monto <= 0) throw new ArgumentException("El monto debe ser mayor a cero");
            if (plazo <= 0) throw new ArgumentException("El plazo debe ser mayor a cero");
            if (tasa <= 0) throw new ArgumentException("La tasa debe ser mayor a cero");
        }

        private void ValidarAprobacion(int prestamoID, decimal tasa, decimal monto)
        {
            if (prestamoID <= 0) throw new ArgumentException("ID de préstamo inválido");
            if (tasa <= 0) throw new ArgumentException("Tasa de interés inválida");
            if (monto <= 0) throw new ArgumentException("Monto aprobado inválido");
        }

        private void ValidarPago(decimal monto, int cuentaID)
        {
            if (monto <= 0) throw new ArgumentException("El monto debe ser mayor a cero");

            var cuenta = CuentaCD.ObtenerCuentaPorID(cuentaID);
            if (cuenta == null) throw new LogicaExcepciones("Cuenta no encontrada");
            if (cuenta.Saldo < monto) throw new LogicaExcepciones("Saldo insuficiente");
        }
        public bool GenerarCuotasPrestamo(int prestamoID)
        {
            try
            {
                if (prestamoID <= 0)
                    throw new ArgumentException("ID de préstamo inválido");

                var prestamo = ObtenerPrestamoPorID(prestamoID);
                if (prestamo == null)
                    throw new LogicaExcepciones("Préstamo no encontrado");

                if (prestamo.Estado != "Aprobado" && prestamo.Estado != "Activo" && prestamo.Estado != "Desembolsado")
                {
                    throw new LogicaExcepciones($"Solo se pueden generar cuotas para préstamos Aprobados, Activos o Desembolsados. Estado actual: {prestamo.Estado}");
                }

                bool exito = PrestamoCD.GenerarCuotasPrestamo(prestamoID);

                if (exito)
                {
                    Console.WriteLine($"✅ Cuotas generadas para préstamo {prestamoID}");
                }

                return exito;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al generar cuotas: " + ex.Message, ex);
            }
        }
        private decimal CalcularCuotaMensual(decimal monto, decimal tasaAnual, int plazoMeses)
        {
            decimal tasaMensual = tasaAnual / 12;

            if (tasaMensual == 0)
                return Math.Round(monto / plazoMeses, 2);

            decimal factor = (decimal)Math.Pow((double)(1 + tasaMensual), plazoMeses);
            return Math.Round(monto * (tasaMensual * factor) / (factor - 1), 2);
        }
        private void GenerarPlanPagos(int prestamoID, decimal monto, decimal tasaAnual, int plazoMeses)
        {
            try
            {
                decimal tasaMensual = tasaAnual / 12;
                decimal cuotaMensual = CalcularCuotaMensual(monto, tasaAnual, plazoMeses);
                decimal saldoPendiente = monto;

                Console.WriteLine($"🔵 Generando {plazoMeses} cuotas para préstamo {prestamoID}");
                Console.WriteLine($"   Monto: {monto:C2}, Tasa: {(tasaAnual * 100):F2}%, Cuota: {cuotaMensual:C2}");

                for (int i = 1; i <= plazoMeses; i++)
                {
                    decimal interes = Math.Round(saldoPendiente * tasaMensual, 2);
                    decimal capital = Math.Round(cuotaMensual - interes, 2);

                    if (i == plazoMeses)
                    {
                        capital = saldoPendiente;
                        cuotaMensual = capital + interes;
                    }

                    saldoPendiente -= capital;

                    var cuota = new PagoPrestamo
                    {
                        PrestamoID = prestamoID,
                        NumeroCuota = i,
                        MontoPagado = 0,
                        MontoCapital = capital,
                        MontoInteres = interes,
                        FechaVencimiento = DateTime.Now.AddMonths(i),
                        FechaPago = DateTime.MinValue, 
                        Estado = "Pendiente"
                    };

                    bool insertado = PrestamoCD.InsertarCuotaPrestamo(cuota);

                    if (insertado)
                    {
                        Console.WriteLine($"   ✅ Cuota {i}/{plazoMeses}: Capital={capital:C2}, Interés={interes:C2}");
                    }
                    else
                    {
                        Console.WriteLine($"   ❌ Error insertando cuota {i}");
                        throw new LogicaExcepciones($"Error al insertar cuota {i}");
                    }
                }

                Console.WriteLine($"✅ Plan de pagos completado: {plazoMeses} cuotas generadas");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error generando plan de pagos: {ex.Message}");
                throw new LogicaExcepciones($"Error al generar plan de pagos: {ex.Message}", ex);
            }
        }
        public List<PrestamosPendientes> ObtenerPrestamosPendientes()
        {
            try
            {
                return PrestamoCD.ObtenerPrestamosPendientes();
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener préstamos pendientes: " + ex.Message, ex);
            }
        }
        public int ObtenerCantidadPrestamosAprobados()
        {
            try
            {
                // Usar la capa de datos que ya existe
                var todosPrestamos = PrestamoCD.ListarTodosPrestamos();

                if (todosPrestamos == null) return 0;

                int contador = todosPrestamos.Count(p =>
                    p.Estado == "Aprobado" ||
                    p.Estado == "Activo" ||
                    p.Estado == "Desembolsado");

                return contador;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                return 0;
            }
        }
    }
}