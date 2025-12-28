using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using Datos;
using Entidades.Transacciones;

namespace Datos.Transacciones
{
    public class TransaccionesCD
    {
        public static int InsertarTransaccion(
     int tipoTransaccionID,
     int cuentaID,
     decimal monto,
     string descripcion,
     string numeroReferencia,
     string estado,
     int? empleadoID = null,     
     int? sucursalID = null,     
     string canal = "Sistema")   
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                if (tipoTransaccionID <= 0)
                    throw new ArgumentException($"Tipo de transacción inválido: {tipoTransaccionID}");

                if (cuentaID <= 0)
                    throw new ArgumentException($"Cuenta ID inválida: {cuentaID}");

                if (monto <= 0)
                    throw new ArgumentException($"El monto debe ser mayor a cero: {monto}");

                if (string.IsNullOrWhiteSpace(numeroReferencia))
                {
                    numeroReferencia = $"TRX-{DateTime.Now:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}".Substring(0, 50);
                }

                if (string.IsNullOrWhiteSpace(estado))
                {
                    estado = "Completada";
                }

                using (DB = new SistemaBancarioDataContext())
                {
                    int? transaccionID = 0;
                    DB.sp_InsertarTransaccion(
                        tipoTransaccionID,
                        cuentaID,
                        monto,
                        descripcion ?? "",
                        numeroReferencia,
                        estado,
                        empleadoID,    
                        sucursalID,    
                        canal ?? "Sistema", 
                        ref transaccionID
                    );

                    if (!transaccionID.HasValue || transaccionID.Value == 0)
                        throw new Exception("No se obtuvo el ID de la transacción creada");

                    return transaccionID.Value;
                }
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones(
                    $"Error al insertar transacción: {ex.Message}", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static List<TransaccionesDia> ObtenerTransaccionesDia(DateTime fecha)
        {
            using (var db = new SistemaBancarioDataContext())
            {
                var resultado = db.ExecuteQuery<TransaccionesDia>(
                    @"SELECT TransaccionID, NumeroCuenta, Cliente, TipoTransaccion, 
                     Monto, Fecha, Estado, Sucursal
              FROM VW_TransaccionesDia 
              WHERE CAST(Fecha AS DATE) = {0}
              ORDER BY Fecha DESC",
                    fecha.Date
                ).ToList();

                return resultado;
            }
        }
        public static (int transaccionOrigenID, int transaccionDestinoID) RealizarTransferencia(
            int cuentaOrigenID,
            int cuentaDestinoID,
            decimal monto,
            string descripcion = null,
            string numeroReferencia = null,
            int? empleadoID = null,     
            int? sucursalID = null,      
            string canal = "Sistema")    
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                if (cuentaOrigenID <= 0)
                    throw new ArgumentException("Cuenta origen inválida");

                if (cuentaDestinoID <= 0)
                    throw new ArgumentException("Cuenta destino inválida");

                if (cuentaOrigenID == cuentaDestinoID)
                    throw new ArgumentException("No puede transferir a la misma cuenta");

                if (monto <= 0)
                    throw new ArgumentException("El monto debe ser mayor a cero");

                if (string.IsNullOrWhiteSpace(descripcion))
                {
                    descripcion = "Transferencia entre cuentas";
                }

                if (string.IsNullOrWhiteSpace(numeroReferencia))
                {
                    numeroReferencia = null;
                }

                using (DB = new SistemaBancarioDataContext())
                {
                    int? origenID = null;
                    int? destinoID = null;

                    DB.sp_RealizarTransferencia(
                        cuentaOrigenID,
                        cuentaDestinoID,
                        monto,
                        descripcion,
                        numeroReferencia,
                        empleadoID,     
                        sucursalID,     
                        canal,           
                        ref origenID,
                        ref destinoID
                    );

                    if (!origenID.HasValue || origenID.Value == 0)
                        throw new Exception("No se creó la transacción de origen (débito)");

                    if (!destinoID.HasValue || destinoID.Value == 0)
                        throw new Exception("No se creó la transacción de destino (crédito)");

                    return (origenID.Value, destinoID.Value);
                }
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones(
                    $"Error al realizar transferencia: {ex.Message}", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static bool ActualizarEstadoTransaccion(
            int transaccionID,
            string nuevoEstado,
            string observaciones = null)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.sp_ActualizarEstadoTransaccion(transaccionID, nuevoEstado, observaciones);
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al actualizar estado de transacción", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static dynamic ConsultarSaldo(int cuentaID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.SP_ConsultarSaldo(cuentaID).FirstOrDefault();
                    return resultado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al consultar saldo: " + ex.Message, ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static dynamic GenerarComprobante(int transaccionID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.SP_GenerarComprobante(transaccionID).FirstOrDefault();
                    return resultado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al generar comprobante: " + ex.Message, ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static dynamic PagoServicios(
            int cuentaID,
            string tipoServicio,
            decimal monto,
            decimal comision,
            string descripcion,
            string numeroReferencia,
            int empleadoID,
            int sucursalID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.SP_PagoServicios(
                        cuentaID, tipoServicio, monto, comision,
                        descripcion, numeroReferencia, empleadoID, sucursalID
                    ).FirstOrDefault();

                    DB.SubmitChanges();
                    return resultado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error en pago de servicios: " + ex.Message, ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static dynamic ValidarLimitesDiarios(
            int cuentaID,
            decimal montoTransaccion,
            int tipoTransaccionID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.SP_ValidarLimitesDiarios(
                        cuentaID, montoTransaccion, tipoTransaccionID
                    ).FirstOrDefault();

                    return resultado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al validar límites: " + ex.Message, ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static List<dynamic> ListarTodasLasTransacciones(
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null,
            int? tipoTransaccionID = null,
            string estado = null,
            string numeroCuenta = null,
            int limite = 1000)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    int? cuentaID = null;

                    if (!string.IsNullOrEmpty(numeroCuenta) && numeroCuenta != "Todas")
                    {
                        var cuenta = (from c in DB.Cuenta
                                      where c.NumeroCuenta == numeroCuenta
                                      select c.CuentaID).FirstOrDefault();

                        if (cuenta > 0)
                            cuentaID = cuenta;
                    }

                    var result = DB.sp_ListarTodasLasTransacciones(
                        fechaDesde, fechaHasta, tipoTransaccionID,
                        estado, cuentaID, limite
                    );

                    return result.Cast<dynamic>().ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar todas las transacciones", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static dynamic ObtenerTransaccionPorID(int transaccionID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var result = DB.sp_ObtenerTransaccionPorID(transaccionID);
                    return result.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener transacción por ID", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static List<dynamic> ConsultarHistorialTransacciones(
            int cuentaID,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null,
            int limite = 100)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var result = DB.sp_ConsultarHistorialTransacciones(
                        cuentaID, fechaDesde, fechaHasta, limite
                    );

                    return result.Cast<dynamic>().ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al consultar historial de transacciones", ex);
            }
            finally
            {
                DB = null;
            }
        }


        public static List<dynamic> ObtenerTiposTransaccion()
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var result = from tt in DB.TipoTransaccion
                                 select new
                                 {
                                     TipoTransaccionID = tt.TipoTransaccionID,
                                     Nombre = tt.Nombre,
                                     Descripcion = tt.Descripcion
                                 };

                    return result.Cast<dynamic>().ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener tipos de transacción", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static List<dynamic> ObtenerCuentas()
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var result = from c in DB.Cuenta
                                 join cl in DB.Cliente on c.ClienteID equals cl.ClienteID
                                 select new
                                 {
                                     CuentaID = c.CuentaID,
                                     NumeroCuenta = c.NumeroCuenta,
                                     Cliente = cl.Nombre + " " + cl.Apellido,
                                     TipoCuenta = c.TipoCuenta,
                                     Estado = c.Estado
                                 };

                    return result.Cast<dynamic>().ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener cuentas", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static bool ValidarCredenciales(
            string usuario,
            string password,
            string tipoUsuario = "Cliente")
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var result = DB.sp_ValidarCredenciales(usuario, password, tipoUsuario);
                    return result.Any();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al validar credenciales", ex);
            }
            finally
            {
                DB = null;
            }
        }
    }
}