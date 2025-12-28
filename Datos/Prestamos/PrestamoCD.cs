using Entidades;
using Entidades.Prestamos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Datos.Prestamos
{
    public class PrestamoCD
    {
        public static bool InsertarPrestamo(Entidades.Prestamos.Prestamo nuevoPrestamo)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var prestamoData = new Datos.Prestamo
                    {
                        ClienteID = nuevoPrestamo.ClienteID, 
                        TipoPrestamoID = nuevoPrestamo.TipoPrestamo,
                        MontoSolicitado = nuevoPrestamo.Montosolicitado,
                        FechaSolicitud = nuevoPrestamo.FechaSolicitud,
                        Estado = nuevoPrestamo.Estado ?? "Pendiente",
                        PlazoMeses = nuevoPrestamo.PlazoMeses,
                        TasaInteres = nuevoPrestamo.Tasainteres,
                        CuotaMensual = nuevoPrestamo.CuotaMensual,
                        SucursalID = nuevoPrestamo.IdSucursal,
                        EmpleadoID = nuevoPrestamo.EmpleadoID, 
                        Observaciones = nuevoPrestamo.Observaciones
                    };

                    DB.Prestamo.InsertOnSubmit(prestamoData);
                    DB.SubmitChanges();
                    nuevoPrestamo.Id = prestamoData.PrestamoID;
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar préstamo: " + ex.Message, ex);
            }
        }
        public static List<PrestamosPendientes> ObtenerPrestamosPendientes()
        {
            try
            {
                using (var db = new SistemaBancarioDataContext())
                {
                    var query = from vp in db.GetTable<VW_PrestamosPendientes>()
                                select new PrestamosPendientes
                                {
                                    PrestamoID = vp.PrestamoID,
                                    Cliente = vp.Cliente ?? "",
                                    TipoPrestamo = vp.TipoPrestamo ?? "",
                                    MontoAprobado = vp.MontoAprobado ?? 0,
                                    CuotaMensual = vp.CuotaMensual ?? 0,
                                    FechaSolicitud = vp.FechaSolicitud ?? DateTime.Now,
                                    Estado = vp.Estado ?? "",
                                    CuotasPendientes = vp.CuotasPendientes ?? 0,
                                    Monto = vp.MontoTotalPendiente ?? 0
                                };

                    return query.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener préstamos pendientes: " + ex.Message, ex);
            }
        }
        public static List<Prestamo> ListarTodosPrestamos()
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    return DB.Prestamo
                             .OrderByDescending(p => p.PrestamoID)
                             .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar todos los préstamos: " + ex.Message, ex);
            }
        }
        public static bool InsertarCuotaPrestamo(Entidades.Prestamos.PagoPrestamo cuota)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var cuotaData = new PagoPrestamo
                    {
                        PrestamoID = cuota.PrestamoID,
                        NumeroCuota = cuota.NumeroCuota,
                        MontoPagado = cuota.MontoPagado,
                        MontoCapital = cuota.MontoCapital,
                        MontoInteres = cuota.MontoInteres,
                        FechaVencimiento = cuota.FechaVencimiento,

                      
                        FechaPago = cuota.FechaPago == DateTime.MinValue ? (DateTime?)null : cuota.FechaPago,

                        Estado = string.IsNullOrEmpty(cuota.Estado) ? "Pendiente" : cuota.Estado
                    };

                    DB.PagoPrestamo.InsertOnSubmit(cuotaData);
                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar cuota: " + ex.Message, ex);
            }
        }
        public static bool GenerarCuotasPrestamo(int prestamoID)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    DB.sp_GenerarCuotasPrestamo(prestamoID);
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al generar cuotas: " + ex.Message, ex);
            }
        }

        public static List<dynamic> ListarPrestamosFiltro(int? clienteID, int? tipoPrestamoID, string estado, DateTime? fechaDesde, DateTime? fechaHasta)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.sp_ListarPrestamosFiltro(clienteID, tipoPrestamoID, estado, fechaDesde, fechaHasta);

                    return resultado.Select(r => new {
                        PrestamoID = r.PrestamoID,
                        Cliente = r.Cliente,
                        TipoPrestamoID = r.TipoPrestamoID,
                        TipoPrestamo = r.TipoPrestamo,
                        MontoSolicitado = r.MontoSolicitado,
                        MontoAprobado = r.MontoAprobado,
                        TasaInteres = r.TasaInteres,
                        PlazoMeses = r.PlazoMeses,
                        CuotaMensual = r.CuotaMensual,
                        FechaSolicitud = r.FechaSolicitud,
                        FechaAprobacion = r.FechaAprobacion,
                        FechaDesembolso = r.FechaDesembolso,
                        Estado = r.Estado ?? "Pendiente",
                     
                        NombreSucursal = r.NombreSucursal ?? "Sin Sucursal", 
                    
                        NombreEmpleado = r.NombreEmpleado ?? "Sin Asignar",  
                        Observaciones = r.Observaciones
                    }).Cast<dynamic>().ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar préstamos: " + ex.Message, ex);
            }
        }
        public static Prestamo ObtenerPrestamoPorID(int prestamoID)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    return DB.Prestamo.FirstOrDefault(p => p.PrestamoID == prestamoID);
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener préstamo: " + ex.Message, ex);
            }
        }

        public static bool AprobarPrestamo(int prestamoID, DateTime fechaAprobacion, DateTime fechaVencimiento, decimal tasaInteres, decimal montoAprobado)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var prestamo = DB.Prestamo.FirstOrDefault(p => p.PrestamoID == prestamoID);
                    if (prestamo == null) return false;

                    prestamo.Estado = "Aprobado";
                    prestamo.FechaAprobacion = fechaAprobacion;
                    prestamo.TasaInteres = tasaInteres;
                    prestamo.MontoAprobado = montoAprobado;
                    prestamo.FechaDesembolso = fechaVencimiento;

                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al aprobar préstamo: " + ex.Message, ex);
            }
        }

        public static bool RechazarPrestamo(int prestamoID)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var prestamo = DB.Prestamo.FirstOrDefault(p => p.PrestamoID == prestamoID);
                    if (prestamo == null) return false;

                    prestamo.Estado = "Rechazado";
                    prestamo.FechaDesembolso = DateTime.Now;
                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al rechazar préstamo: " + ex.Message, ex);
            }
        }
        public static Entidades.Prestamos.EstadisticasPrestamo ObtenerEstadisticas()
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.sp_ObtenerEstadisticasPrestamos().FirstOrDefault();

                    if (resultado != null)
                    {
                        return new Entidades.Prestamos.EstadisticasPrestamo
                        {
                            TotalPrestamos = resultado.TotalPrestamos ?? 0,
                            Pendientes = resultado.Pendientes ?? 0,
                            Aprobados = resultado.Aprobados ?? 0,
                            MontoTotal = resultado.MontoTotal 
                        };
                    }

                    return new Entidades.Prestamos.EstadisticasPrestamo();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener estadísticas: " + ex.Message, ex);
            }
        }
        public static List<TipoPrestamo> GetTiposPrestamoActivos()
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    return DB.TipoPrestamo
                             .Where(tp => tp.Activo == true)
                             .OrderBy(tp => tp.Nombre)
                             .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener tipos de préstamo activos: " + ex.Message, ex);
            }
        }
        public static List<string> ObtenerEstadosPrestamos()
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var estados = DB.sp_ObtenerEstadosPrestamos()
                                   .Select(e => e.Estado)
                                   .Where(e => !string.IsNullOrEmpty(e))
                                   .ToList();

                    return estados;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener estados: " + ex.Message, ex);
            }
        }
     
        public static bool PagarCuotaPrestamo(int prestamoID, int numeroCuota, decimal montoPagado, DateTime fechaPago, int cuentaOrigenID)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var cuota = DB.PagoPrestamo.FirstOrDefault(p => p.PrestamoID == prestamoID && p.NumeroCuota == numeroCuota);
                    if (cuota == null) throw new DatosExcepciones("Cuota no encontrada");

                    var cuenta = DB.Cuenta.FirstOrDefault(c => c.CuentaID == cuentaOrigenID);
                    if (cuenta == null) throw new DatosExcepciones("Cuenta no encontrada");

                    if (cuenta.Saldo < montoPagado)
                        throw new DatosExcepciones("Saldo insuficiente");

                    cuota.MontoPagado = montoPagado;
                    cuota.FechaPago = fechaPago;
                    cuota.Estado = "Pagada";
                    cuenta.Saldo -= montoPagado;

                  
                    var todasLasCuotas = DB.PagoPrestamo.Where(p => p.PrestamoID == prestamoID).ToList();
                    if (todasLasCuotas.All(c => c.Estado == "Pagada"))
                    {
                        var prestamo = DB.Prestamo.FirstOrDefault(p => p.PrestamoID == prestamoID);
                        if (prestamo != null) prestamo.Estado = "Pagado";
                    }

                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al pagar cuota: " + ex.Message, ex);
            }
        }
        public static List<PagoPrestamo> GetCuotasPrestamo(int prestamoID)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    return DB.PagoPrestamo.Where(p => p.PrestamoID == prestamoID)
                                        .OrderBy(p => p.NumeroCuota)
                                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener cuotas: " + ex.Message, ex);
            }
        }
    }
}