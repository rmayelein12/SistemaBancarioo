using System;
using System.Collections.Generic;
using System.Linq;

namespace Datos.Transacciones
{
    public class PagoServicioCD
    {
        
        public static int InsertarPagoServicio(int cuentaID, int servicioID, string numeroReferencia,
                                               decimal monto, decimal comision, string comprobantePago = null)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var nuevoPago = new PagoServicios
                    {
                        CuentaID = cuentaID,
                        ServicioID = servicioID,
                        NumeroReferencia = numeroReferencia,
                        Monto = monto,
                        Comision = comision,
                        FechaPago = DateTime.Now,
                        Estado = "Completado",
                        ComprobantePago = comprobantePago
                    };

                    DB.PagoServicios.InsertOnSubmit(nuevoPago);
                    DB.SubmitChanges();

                    return nuevoPago.PagoServicioID;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones($"Error al insertar pago de servicio: {ex.Message}", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static List<dynamic> ObtenerTodosLosPagos()
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var result = from ps in DB.PagoServicios
                                 join s in DB.ServiciosPago on ps.ServicioID equals s.ServicioID
                                 join c in DB.Cuenta on ps.CuentaID equals c.CuentaID
                                 select new
                                 {
                                     PagoServicioID = ps.PagoServicioID,
                                     CuentaID = ps.CuentaID,
                                     NumeroCuenta = c.NumeroCuenta,
                                     ServicioID = ps.ServicioID,
                                     NombreServicio = s.Nombre,
                                     Categoria = s.Categoria,
                                     Empresa = s.Empresa,
                                     NumeroReferencia = ps.NumeroReferencia,
                                     Monto = ps.Monto,
                                     Comision = ps.Comision,
                                     FechaPago = ps.FechaPago,
                                     Estado = ps.Estado,
                                     ComprobantePago = ps.ComprobantePago
                                 };
                    return result.Cast<dynamic>().ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener pagos de servicios", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static List<dynamic> ObtenerPagosPorCuenta(int cuentaID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var result = from ps in DB.PagoServicios
                                 join s in DB.ServiciosPago on ps.ServicioID equals s.ServicioID
                                 where ps.CuentaID == cuentaID
                                 orderby ps.FechaPago descending
                                 select new
                                 {
                                     PagoServicioID = ps.PagoServicioID,
                                     ServicioID = ps.ServicioID,
                                     NombreServicio = s.Nombre,
                                     Categoria = s.Categoria,
                                     NumeroReferencia = ps.NumeroReferencia,
                                     Monto = ps.Monto,
                                     Comision = ps.Comision,
                                     FechaPago = ps.FechaPago,
                                     Estado = ps.Estado
                                 };
                    return result.Cast<dynamic>().ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener pagos por cuenta", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static dynamic ObtenerPagoPorID(int pagoServicioID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var result = (from ps in DB.PagoServicios
                                  join s in DB.ServiciosPago on ps.ServicioID equals s.ServicioID
                                  join c in DB.Cuenta on ps.CuentaID equals c.CuentaID
                                  where ps.PagoServicioID == pagoServicioID
                                  select new
                                  {
                                      PagoServicioID = ps.PagoServicioID,
                                      CuentaID = ps.CuentaID,
                                      NumeroCuenta = c.NumeroCuenta,
                                      ServicioID = ps.ServicioID,
                                      NombreServicio = s.Nombre,
                                      Categoria = s.Categoria,
                                      NumeroReferencia = ps.NumeroReferencia,
                                      Monto = ps.Monto,
                                      Comision = ps.Comision,
                                      FechaPago = ps.FechaPago,
                                      Estado = ps.Estado,
                                      ComprobantePago = ps.ComprobantePago
                                  }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener pago por ID", ex);
            }
            finally
            {
                DB = null;
            }
        }
    }
}