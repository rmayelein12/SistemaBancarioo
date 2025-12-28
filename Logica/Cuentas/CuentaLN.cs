using Datos;
using Datos.Cuentas;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Logica.Cuentas
{
    public class CuentaLN
    {
        public CuentaLN()
        {
        }

        public List<Entidades.Cuentas.Cuenta> ShowCuenta(string valor)
        {
            return ShowCuenta(valor, "");
        }

        public List<Entidades.Cuentas.Cuenta> ShowCuenta(string valor, string estado)
        {
            List<Entidades.Cuentas.Cuenta> lista = new List<Entidades.Cuentas.Cuenta>();
            Entidades.Cuentas.Cuenta oc;

            try
            {
                if (string.IsNullOrEmpty(valor))
                    valor = "";
                if (string.IsNullOrEmpty(estado))
                    estado = "";

                List<CP_ListarCuenta_FiltroResult> auxLista = CuentaCD.ListarCuentaFiltro(valor, estado);

                foreach (CP_ListarCuenta_FiltroResult ox in auxLista)
                {
                    oc = new Entidades.Cuentas.Cuenta(
                        ox.CuentaID,
                        ox.ClienteID,
                        ox.TipoCuentaID,
                        ox.NumeroCuenta ?? "",
                        ox.Saldo ?? 0,
                        ox.SaldoDisponible ?? 0,
                        ox.FechaApertura ?? DateTime.Now,
                        ox.Estado ?? "",
                        ox.PIN ?? "",
                        ox.IntentosBloqueo ?? 0,
                        ox.UltimaTransaccion ?? DateTime.Now,
                        ox.SucursalID ?? 0
                    );
                    lista.Add(oc);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar Cuenta con procedimiento almacenado: " + ex.Message, ex);
            }
            return lista;
        }

        public List<string> ObtenerEstadosCuenta()
        {
            try
            {
                return CuentaCD.ObtenerEstadosCuenta();
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener estados de cuenta: " + ex.Message, ex);
            }
        }

        public bool CreateCuenta(Entidades.Cuentas.Cuenta entidadCuenta)
        {
            try
            {
                if (entidadCuenta == null)
                    throw new ArgumentNullException("El objeto Cuenta no puede ser null");

                var cuentaDatos = new Cuenta
                {
                    ClienteID = entidadCuenta.IdCliente,
                    TipoCuentaID = entidadCuenta.TipoCuenta,
                    NumeroCuenta = entidadCuenta.NumeroCuenta,
                    Saldo = entidadCuenta.Saldo,
                    SaldoDisponible = entidadCuenta.SaldoDisponible,
                    FechaApertura = entidadCuenta.FechaApertura,
                    Estado = entidadCuenta.Estado,
                    PIN = entidadCuenta.Pin,
                    IntentosBloqueo = entidadCuenta.Intentosbloqueo,
                    UltimaTransaccion = entidadCuenta.Ultimatransaccin,
                    SucursalID = entidadCuenta.IdSucursal
                };

                CuentaCD.InsertarCuenta(cuentaDatos);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al insertar Cuenta en la BD: " + ex.Message, ex);
            }
        }

        public bool UpdateCuenta(Entidades.Cuentas.Cuenta entidadCuenta)
        {
            try
            {
                if (entidadCuenta == null)
                    throw new ArgumentNullException("El objeto Cuenta no puede ser null");

                var cuentaDatos = new Cuenta
                {
                    CuentaID = entidadCuenta.Id,
                    ClienteID = entidadCuenta.IdCliente,
                    TipoCuentaID = entidadCuenta.TipoCuenta,
                    NumeroCuenta = entidadCuenta.NumeroCuenta,
                    Saldo = entidadCuenta.Saldo,
                    SaldoDisponible = entidadCuenta.SaldoDisponible,
                    FechaApertura = entidadCuenta.FechaApertura,
                    Estado = entidadCuenta.Estado,
                    PIN = entidadCuenta.Pin,
                    IntentosBloqueo = entidadCuenta.Intentosbloqueo,
                    UltimaTransaccion = entidadCuenta.Ultimatransaccin,
                    SucursalID = entidadCuenta.IdSucursal
                };

                CuentaCD.ModificarCuenta(cuentaDatos);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al actualizar Cuenta en la BD: " + ex.Message, ex);
            }
        }

        public string DeleteCuenta(Entidades.Cuentas.Cuenta entidadCuenta)
        {
            try
            {
                if (entidadCuenta == null)
                    throw new ArgumentNullException("El objeto Cuenta no puede ser null");

                if (entidadCuenta.Id <= 0)
                    throw new ArgumentException("El ID de la cuenta debe ser mayor que 0");

                var cuentaDatos = new Cuenta
                {
                    CuentaID = entidadCuenta.Id
                };

                string resultado = CuentaCD.EliminarCuenta(cuentaDatos);
                return resultado;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al eliminar Cuenta en la BD: " + ex.Message, ex);
            }
        }

        public Entidades.Cuentas.Cuenta ObtenerCuentaPorID(int cuentaID)
        {
            try
            {
                var cuentaDatos = CuentaCD.ObtenerCuentaPorID(cuentaID);

                if (cuentaDatos == null)
                    return null;

                return new Entidades.Cuentas.Cuenta(
                    cuentaDatos.CuentaID,
                    cuentaDatos.ClienteID,
                    cuentaDatos.TipoCuentaID,
                    cuentaDatos.NumeroCuenta ?? "",
                    cuentaDatos.Saldo ?? 0,
                    cuentaDatos.SaldoDisponible ?? 0,
                    cuentaDatos.FechaApertura ?? DateTime.Now,
                    cuentaDatos.Estado ?? "",
                    cuentaDatos.PIN ?? "",
                    cuentaDatos.IntentosBloqueo ?? 0,
                    cuentaDatos.UltimaTransaccion ?? DateTime.Now,
                    cuentaDatos.SucursalID ?? 0
                );
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener cuenta por ID en la capa de lógica: " + ex.Message, ex);
            }
        }

        public List<Entidades.Cuentas.Cuenta> GetCuentasByClienteID(int clienteID)
        {
            try
            {
                var cuentasDatos = CuentaCD.GetCuentasByClienteID(clienteID);
                var cuentasEntidades = new List<Entidades.Cuentas.Cuenta>();

                foreach (var cuentaDatos in cuentasDatos)
                {
                    var cuentaEntidad = new Entidades.Cuentas.Cuenta(
                        cuentaDatos.CuentaID,
                        cuentaDatos.ClienteID,
                        cuentaDatos.TipoCuentaID,
                        cuentaDatos.NumeroCuenta ?? "",
                        cuentaDatos.Saldo ?? 0,
                        cuentaDatos.SaldoDisponible ?? 0,
                        cuentaDatos.FechaApertura ?? DateTime.Now,
                        cuentaDatos.Estado ?? "",
                        cuentaDatos.PIN ?? "",
                        cuentaDatos.IntentosBloqueo ?? 0,
                        cuentaDatos.UltimaTransaccion ?? DateTime.Now,
                        cuentaDatos.SucursalID ?? 0
                    );
                    cuentasEntidades.Add(cuentaEntidad);
                }

                return cuentasEntidades;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener cuentas por ClienteID en Lógica: " + ex.Message, ex);
            }
        }

        public decimal ConsultarSaldoCuentaSimple(int cuentaID)
        {
            try
            {
                var resultado = CuentaCD.ConsultarSaldo(cuentaID);

                if (resultado != null)
                {
                    return resultado.SaldoActualDisponible ?? 0;
                }
                return 0m;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al consultar saldo: " + ex.Message, ex);
            }
        }
        public object ConsultarSaldo(int cuentaID)
        {
            try
            {
                var resultado = CuentaCD.ConsultarSaldo(cuentaID);

                if (resultado == null)
                {
                    throw new LogicaExcepciones("No se encontró información para la cuenta especificada.");
                }

             
                return resultado;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al consultar saldo de la cuenta: " + ex.Message, ex);
            }
        }

        public decimal ConsultarSaldoCuenta(int cuentaID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    var cuenta = DB.Cuenta.FirstOrDefault(c => c.CuentaID == cuentaID);
                    if (cuenta != null)
                    {
                        return cuenta.Saldo ?? 0;
                    }
                    return 0;
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al consultar saldo de cuenta: " + ex.Message, ex);
            }
        }
        public object ConsultarSaldoCompleto(int cuentaID)
        {
            try
            {
                var resultado = CuentaCD.ConsultarSaldo(cuentaID);

                if (resultado == null)
                    throw new LogicaExcepciones("No se encontró la cuenta especificada.");

                return new
                {
                    CuentaID = resultado.CuentaID,
                    NumeroCuenta = resultado.NumeroCuenta ?? "",
                    Saldo = resultado.Saldo ?? 0,
                    SaldoDisponible = resultado.SaldoActualDisponible ?? 0, 
                    TipoCuenta = resultado.TipoCuenta ?? "",
                    Propietario = resultado.Propietario ?? "",
                    EstadoCuenta = resultado.EstadoCuenta ?? ""
                };
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al consultar saldo completo: " + ex.Message, ex);
            }
        }
        public object ObtenerInformacionSaldo(int cuentaID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    var cuenta = DB.Cuenta.FirstOrDefault(c => c.CuentaID == cuentaID);
                    if (cuenta != null)
                    {
                        return new
                        {
                            CuentaID = cuenta.CuentaID,
                            NumeroCuenta = cuenta.NumeroCuenta ?? "",
                            Saldo = cuenta.Saldo ?? 0,
                            SaldoDisponible = cuenta.SaldoDisponible ?? 0,
                            Estado = cuenta.Estado ?? ""
                        };
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener información de saldo: " + ex.Message, ex);
            }
        }

        public SaldoConsultaResult ConsultarSaldoConSP(int cuentaID)
        {
            try
            {
                var resultado = CuentaCD.ConsultarSaldo(cuentaID);

                if (resultado == null)
                {
                    return null;
                }

                return new SaldoConsultaResult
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
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al consultar saldo con SP: " + ex.Message, ex);
            }
        }
    }

    public class SaldoConsultaResult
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
}