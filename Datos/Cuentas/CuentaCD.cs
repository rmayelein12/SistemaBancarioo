using System;
using System.Collections.Generic;
using System.Linq;

namespace Datos.Cuentas
{
    public class CuentaCD
    {
        #region Métodos de Consulta y Listado

        public static List<CP_ListarCuenta_FiltroResult> ListarCuentaFiltro(string val)
        {
            return ListarCuentaFiltro(val, "");
        }
         public static dynamic ObtenerCuentaCompleta(int cuentaID)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.SP_ObtenerCuentaCompleta(cuentaID).FirstOrDefault();
                    return resultado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener cuenta completa: " + ex.Message, ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static List<CP_ListarCuenta_FiltroResult> ListarCuentaFiltro(string val, string estado)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    if (string.IsNullOrEmpty(val))
                        val = "";

                    if (string.IsNullOrEmpty(estado))
                        estado = "";

                    return DB.CP_ListarCuenta_Filtro(val, estado).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar el procedimiento Listar Cuenta: " + ex.Message, ex);
            }
        }

        public static List<string> ObtenerEstadosCuenta()
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    return DB.CP_ObtenerEstadosCuenta().Select(x => x.Estado).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener estados de cuenta: " + ex.Message, ex);
            }
        }

        public static Cuenta ObtenerCuentaPorID(int cuentaID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    return DB.Cuenta.FirstOrDefault(c => c.CuentaID == cuentaID);
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener cuenta por ID en datos: " + ex.Message, ex);
            }
        }

        public static Cuenta ObtenerCuentaPorNumero(string numeroCuenta)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    return DB.Cuenta.FirstOrDefault(c => c.NumeroCuenta == numeroCuenta);
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener cuenta por número: " + ex.Message, ex);
            }
        }

        public static List<Cuenta> GetCuentasByClienteID(int clienteID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    var cuentas = from c in DB.Cuenta
                                  where c.ClienteID == clienteID
                                  select c;
                    return cuentas.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener cuentas por ClienteID: " + ex.Message, ex);
            }
        }

        #endregion

        #region Métodos de Saldo
        public static dynamic ConsultarSaldo(int cuentaID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.SP_ConsultarSaldo(cuentaID).FirstOrDefault();

                    if (resultado == null)
                    {
                        throw new DatosExcepciones($"No se encontró la cuenta con ID: {cuentaID}");
                    }

                    return resultado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al consultar saldo: " + ex.Message, ex);
            }
        }
        public static SaldoInfo ConsultarSaldoTipado(int cuentaID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.SP_ConsultarSaldo(cuentaID).FirstOrDefault();

                    if (resultado == null)
                    {
                        return null;
                    }

                    return new SaldoInfo
                    {
                        CuentaID = resultado.CuentaID,
                        NumeroCuenta = resultado.NumeroCuenta ?? "",
                        Saldo = resultado.Saldo ?? 0,
                        SaldoDisponible = resultado.SaldoActualDisponible ?? 0,
                        TipoCuenta = resultado.TipoCuenta ?? "",
                        Propietario = resultado.Propietario ?? "",
                        EstadoCuenta = resultado.EstadoCuenta ?? "",
                        UltimasTransacciones = resultado.UltimasTransacciones ?? ""
                    };
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al consultar saldo tipado: " + ex.Message, ex);
            }
        }

        public static decimal ObtenerSaldoSimple(int cuentaID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    var cuenta = DB.Cuenta.FirstOrDefault(c => c.CuentaID == cuentaID);
                    return cuenta?.Saldo ?? 0;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener saldo simple: " + ex.Message, ex);
            }
        }
        public static bool ActualizarSaldoCuenta(int cuentaID, decimal monto, string tipoOperacion)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    var cuenta = DB.Cuenta.FirstOrDefault(c => c.CuentaID == cuentaID);
                    if (cuenta == null)
                    {
                        throw new DatosExcepciones($"Cuenta con ID {cuentaID} no encontrada.");
                    }

                    if (tipoOperacion.ToUpper() == "DEBITO")
                    {
                        if (cuenta.Saldo < monto)
                        {
                            throw new DatosExcepciones("Saldo insuficiente en la cuenta.");
                        }
                        cuenta.Saldo -= monto;
                    }
                    else if (tipoOperacion.ToUpper() == "CREDITO")
                    {
                        cuenta.Saldo += monto;
                    }
                    else
                    {
                        throw new ArgumentException("Tipo de operación no válido. Use 'DEBITO' o 'CREDITO'.");
                    }

                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al actualizar saldo de cuenta en datos: " + ex.Message, ex);
            }
        }

        #endregion

        #region Métodos de Validación y Límites

        public static dynamic ValidarLimitesDiarios(int cuentaID, decimal montoTransaccion, int tipoTransaccionID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.SP_ValidarLimitesDiarios(cuentaID, montoTransaccion, tipoTransaccionID).FirstOrDefault();
                    return resultado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al validar límites: " + ex.Message, ex);
            }
        }
        public static dynamic ObtenerLimitesCuenta(int cuentaID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.SP_ObtenerLimitesCuenta(cuentaID).FirstOrDefault();
                    return resultado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener límites de cuenta: " + ex.Message, ex);
            }
        }

        #endregion

        #region Métodos CRUD

        public static bool InsertarCuenta(Cuenta ol)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    if (ol == null)
                        throw new ArgumentNullException("El objeto Cuenta no puede ser null");

                    DB.CP_InsertarCuenta(
                        ol.ClienteID,
                        ol.TipoCuentaID,
                        ol.NumeroCuenta,
                        ol.Saldo,
                        ol.SaldoDisponible,
                        ol.FechaApertura,
                        ol.Estado,
                        ol.PIN,
                        ol.IntentosBloqueo,
                        ol.UltimaTransaccion,
                        ol.SucursalID
                    );
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar en tabla Cuenta: " + ex.Message, ex);
            }
        }
        public static void ModificarCuenta(Cuenta ol)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    if (ol == null)
                        throw new ArgumentNullException("El objeto Cuenta no puede ser null");

                    if (ol.CuentaID <= 0)
                        throw new ArgumentException("El ID de la cuenta a modificar debe ser mayor que 0");

                    DB.CP_ActualizarCuenta(
                        ol.CuentaID,
                        ol.ClienteID,
                        ol.TipoCuentaID,
                        ol.NumeroCuenta,
                        ol.Saldo,
                        ol.SaldoDisponible,
                        ol.FechaApertura,
                        ol.Estado,
                        ol.PIN,
                        ol.IntentosBloqueo,
                        ol.UltimaTransaccion,
                        ol.SucursalID
                    );
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al actualizar tabla Cuenta: " + ex.Message, ex);
            }
        }
        public static string EliminarCuenta(Cuenta oc)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    if (oc == null)
                        throw new ArgumentNullException("El objeto Cuenta no puede ser null");

                    if (oc.CuentaID <= 0)
                        throw new ArgumentException("El ID de la cuenta a eliminar debe ser mayor que 0");

                    var resultado = DB.CP_EliminarCuenta(oc.CuentaID).FirstOrDefault();

                    if (resultado != null)
                    {
                        return resultado.Mensaje ?? "Operación de eliminación completada por SP";
                    }

                    return "Cuenta procesada correctamente por SP (sin mensaje de retorno específico)";
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar tabla Cuenta: " + ex.Message, ex);
            }
        }

        #endregion
    }

    #region Clases Auxiliares

    public class SaldoInfo
    {
        public int CuentaID { get; set; }
        public string NumeroCuenta { get; set; }
        public decimal Saldo { get; set; }
        public decimal SaldoDisponible { get; set; }
        public string TipoCuenta { get; set; }
        public string Propietario { get; set; }
        public string EstadoCuenta { get; set; }
        public string UltimasTransacciones { get; set; }
    }

    #endregion
}