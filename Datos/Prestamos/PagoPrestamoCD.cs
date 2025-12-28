using System;
using System.Collections.Generic;
using System.Linq;
using Entidades.Prestamos;

namespace Datos.Prestamos
{
    public class PagoPrestamoCD
    {
      
        public static List<Entidades.Prestamos.PagoPrestamo> ListarCuotasPorPrestamo(int prestamoID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var result = DB.sp_ListarCuotasPorPrestamo(prestamoID).ToList();
                    var lista = new List<Entidades.Prestamos.PagoPrestamo>();

                    foreach (var item in result)
                    {
                        lista.Add(new Entidades.Prestamos.PagoPrestamo
                        {
                            PagoID = item.PagoID,
                            PrestamoID = item.PrestamoID,
                            NumeroCuota = item.NumeroCuota,
                            FechaVencimiento = item.FechaVencimiento,
                            MontoCapital = item.MontoCapital,
                            MontoInteres = item.MontoInteres,
                            MontoTotal = item.MontoTotal ?? 0,
                            FechaPago = item.FechaPago,
                            MontoPagado = item.MontoPagado ?? 0,
                            Estado = item.Estado ?? "Pendiente",
                            DiasVencimiento = item.DiasVencimiento ?? 0,
                            MoraAcumulada = item.MoraAcumulada ?? 0
                        });
                    }

                    return lista;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar cuotas del préstamo", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static Entidades.Prestamos.PagoPrestamo ObtenerCuotaPorID(int pagoID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var cuota = DB.PagoPrestamo.FirstOrDefault(p => p.PagoID == pagoID);
                    if (cuota == null) return null;

                    return new Entidades.Prestamos.PagoPrestamo
                    {
                        PagoID = cuota.PagoID,
                        PrestamoID = cuota.PrestamoID,
                        NumeroCuota = cuota.NumeroCuota,
                        FechaVencimiento = cuota.FechaVencimiento, // ✅ Sin ??
                        MontoCapital = cuota.MontoCapital ,
                        MontoInteres = cuota.MontoInteres,
                        MontoTotal = (cuota.MontoCapital) + (cuota.MontoInteres),
                        FechaPago = cuota.FechaPago, // ✅ Nullable, no necesita ??
                        MontoPagado = cuota.MontoPagado ?? 0,
                        Estado = cuota.Estado ?? "Pendiente",
                        DiasVencimiento = cuota.DiasVencimiento ?? 0,
                        MoraAcumulada = cuota.MoraAcumulada ?? 0
                    };
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener cuota por ID: " + ex.Message, ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static void InsertarCuota(Entidades.Prestamos.PagoPrestamo cuota)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.sp_InsertarCuotaPrestamo(
                        cuota.PrestamoID,
                        cuota.NumeroCuota,
                        cuota.FechaVencimiento,
                        cuota.MontoCapital,
                        cuota.MontoInteres,
                        cuota.MontoTotal,
                        cuota.Estado ?? "Pendiente"
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar cuota de préstamo", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void PagarCuota(int pagoID, int cuentaOrigenID, decimal montoPagado, DateTime fechaPago)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.sp_PagarCuotaPrestamo(pagoID, cuentaOrigenID,montoPagado, fechaPago);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al pagar cuota de préstamo", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static void ActualizarCuota(Entidades.Prestamos.PagoPrestamo cuota)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.sp_ActualizarCuotaPrestamo(
                        cuota.PagoID,
                        cuota.FechaVencimiento,
                        cuota.MontoCapital,
                        cuota.MontoInteres,
                        cuota.MontoTotal,
                        cuota.FechaPago,
                        cuota.MontoPagado,
                        cuota.Estado
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al actualizar cuota de préstamo", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void EliminarCuota(int pagoID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.sp_EliminarCuotaPrestamo(pagoID);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar cuota de préstamo", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static List<Entidades.Prestamos.PagoPrestamo> ListarCuotasVencidas(int? prestamoID = null)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var result = DB.sp_ListarCuotasVencidas(prestamoID).ToList();
                    var lista = new List<Entidades.Prestamos.PagoPrestamo>();

                    foreach (var item in result)
                    {
                        lista.Add(new Entidades.Prestamos.PagoPrestamo
                        {
                            PagoID = item.PagoID,
                            PrestamoID = item.PrestamoID,
                            NumeroCuota = item.NumeroCuota,
                            FechaVencimiento = item.FechaVencimiento,
                            MontoCapital = item.MontoCapital,
                            MontoInteres = item.MontoInteres,
                            MontoTotal = item.MontoTotal ?? 0,
                            Estado = item.Estado ?? "Vencida",
                            DiasVencimiento = item.DiasVencimiento ?? 0,
                            MoraAcumulada = item.MoraAcumulada ?? 0
                        });
                    }

                    return lista;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar cuotas vencidas", ex);
            }
            finally
            {
                DB = null;
            }
        }
    }
}