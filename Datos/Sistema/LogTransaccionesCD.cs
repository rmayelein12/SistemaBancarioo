using System;
using System.Collections.Generic;
using System.Linq;
using Entidades.Sistema;

namespace Datos.Sistema
{
    public class LogTransaccionesCD
    {
        // Listar todos los logs
        public static List<CP_ListarLogTransaccionesResult> ListarLogTransacciones()
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    return DB.CP_ListarLogTransacciones().ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar logs de transacciones: " + ex.Message, ex);
            }
        }

        // Listar logs con filtro
        public static List<CP_ListarLogTransacciones_FiltroResult> ListarLogTransaccionesFiltro(
            DateTime? fechaInicio, DateTime? fechaFin, string usuario, string tipoOperacion)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    return DB.CP_ListarLogTransacciones_Filtro(fechaInicio, fechaFin, usuario, tipoOperacion).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar logs filtrados: " + ex.Message, ex);
            }
        }

        // Insertar log de transacción
        public static void InsertarLogTransaccion(LogTransacciones log)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    DB.CP_InsertarLogTransaccion(
                        log.TransaccionID,
                        log.CuentaID,
                        log.TipoOperacion,
                        log.SaldoAnterior,
                        log.SaldoNuevo,
                        log.FechaLog,
                        log.Usuario,
                        log.Canal,
                        log.DireccionIP
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar log de transacción: " + ex.Message, ex);
            }
        }

        // Obtener logs por cuenta
        public static List<CP_ObtenerLogsPorCuentaResult> ObtenerLogsPorCuenta(int cuentaID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    return DB.CP_ObtenerLogsPorCuenta(cuentaID).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener logs por cuenta: " + ex.Message, ex);
            }
        }

        // Obtener logs por transacción
        public static List<CP_ObtenerLogsPorTransaccionResult> ObtenerLogsPorTransaccion(int transaccionID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    return DB.CP_ObtenerLogsPorTransaccion(transaccionID).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener logs por transacción: " + ex.Message, ex);
            }
        }
    }
}