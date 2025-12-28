using Datos;
using Datos.Sistema;
using Entidades.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using LogTransacciones = Entidades.Sistema.LogTransacciones;

namespace Logica.Sistema
{
    public class LogTransaccionesLN
    {
        // Listar todos los logs
        public List<LogTransacciones> ListarTodosLosLogs()
        {
            List<LogTransacciones> lista = new List<LogTransacciones>();
            try
            {
                var auxLista = LogTransaccionesCD.ListarLogTransacciones();
                foreach (var obj in auxLista)
                {
                    LogTransacciones log = new LogTransacciones(
                        obj.LogID,
                        obj.TransaccionID,
                        obj.CuentaID,
                        obj.TipoOperacion,
                        obj.SaldoAnterior,
                        obj.SaldoNuevo,
                        obj.FechaLog,
                        obj.Usuario,
                        obj.Canal,
                        obj.DireccionIP
                    );
                    lista.Add(log);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar logs de transacciones", ex);
            }
            return lista;
        }

        // Listar logs con filtro
        public List<LogTransacciones> ListarLogsConFiltro(DateTime? fechaInicio, DateTime? fechaFin,
            string usuario, string tipoOperacion)
        {
            List<LogTransacciones> lista = new List<LogTransacciones>();
            try
            {
                var auxLista = LogTransaccionesCD.ListarLogTransaccionesFiltro(
                    fechaInicio, fechaFin, usuario, tipoOperacion);

                foreach (var obj in auxLista)
                {
                    LogTransacciones log = new LogTransacciones(
                        obj.LogID,
                        obj.TransaccionID,
                        obj.CuentaID,
                        obj.TipoOperacion,
                        obj.SaldoAnterior,
                        obj.SaldoNuevo,
                        obj.FechaLog,
                        obj.Usuario,
                        obj.Canal,
                        obj.DireccionIP
                    );
                    lista.Add(log);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al filtrar logs", ex);
            }
            return lista;
        }

        // Registrar log de transacción
        public bool RegistrarLog(LogTransacciones log)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(log.TipoOperacion))
                    throw new LogicaExcepciones("El tipo de operación es obligatorio");

                if (string.IsNullOrWhiteSpace(log.Usuario))
                    throw new LogicaExcepciones("El usuario es obligatorio");

                // Establecer fecha actual si no se proporcionó
                if (!log.FechaLog.HasValue)
                    log.FechaLog = DateTime.Now;

                var logDatos = new Datos.LogTransacciones
                {
                    LogID = log.LogID,
                    TransaccionID = log.TransaccionID,
                    CuentaID = log.CuentaID,
                    TipoOperacion = log.TipoOperacion,
                    SaldoAnterior = log.SaldoAnterior,
                    SaldoNuevo = log.SaldoNuevo,
                    FechaLog = log.FechaLog,
                    Usuario = log.Usuario,
                    Canal = log.Canal,
                    DireccionIP = log.DireccionIP
                };

                LogTransaccionesCD.InsertarLogTransaccion(logDatos);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al registrar log de transacción: " + ex.Message, ex);
            }
        }

        // Obtener logs por cuenta
        public List<LogTransacciones> ObtenerLogsPorCuenta(int cuentaID)
        {
            List<LogTransacciones> lista = new List<LogTransacciones>();
            try
            {
                var auxLista = LogTransaccionesCD.ObtenerLogsPorCuenta(cuentaID);
                foreach (var obj in auxLista)
                {
                    LogTransacciones log = new LogTransacciones(
                        obj.LogID,
                        obj.TransaccionID,
                        obj.CuentaID,
                        obj.TipoOperacion,
                        obj.SaldoAnterior,
                        obj.SaldoNuevo,
                        obj.FechaLog,
                        obj.Usuario,
                        obj.Canal,
                        obj.DireccionIP
                    );
                    lista.Add(log);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener logs por cuenta", ex);
            }
            return lista;
        }

        // Obtener logs por transacción
        public List<LogTransacciones> ObtenerLogsPorTransaccion(int transaccionID)
        {
            List<LogTransacciones> lista = new List<LogTransacciones>();
            try
            {
                var auxLista = LogTransaccionesCD.ObtenerLogsPorTransaccion(transaccionID);
                foreach (var obj in auxLista)
                {
                    LogTransacciones log = new LogTransacciones(
                        obj.LogID,
                        obj.TransaccionID,
                        obj.CuentaID,
                        obj.TipoOperacion,
                        obj.SaldoAnterior,
                        obj.SaldoNuevo,
                        obj.FechaLog,
                        obj.Usuario,
                        obj.Canal,
                        obj.DireccionIP
                    );
                    lista.Add(log);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener logs por transacción", ex);
            }
            return lista;
        }
    }
}