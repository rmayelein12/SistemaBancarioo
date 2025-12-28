using Datos;
using Datos.Tarjetas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica.Tarjetas
{
    public class TarjetaLN
    {
        public List<Entidades.Tarjetas.Tarjeta> ShowTarjetaFiltro(string valor)
        {
            List<Entidades.Tarjetas.Tarjeta> lista = new List<Entidades.Tarjetas.Tarjeta>();
            try
            {
                List<CP_ListarTarjeta_FiltroResult> auxLista = TarjetaCD.ListarTarjetaFiltro(valor);
                foreach (CP_ListarTarjeta_FiltroResult obj in auxLista)
                {
                    Entidades.Tarjetas.Tarjeta tarjeta = new Entidades.Tarjetas.Tarjeta(
                        obj.TarjetaID,
                        obj.CuentaID,
                        obj.TipoTarjetaID,
                        obj.NumeroTarjeta,
                        obj.FechaExpiracion,        // ✅ Cambiado
                        obj.CVV ?? "",
                        obj.PIN ?? "",
                        obj.LimiteCredito ?? 0,                     // ✅ Cambiado
                        obj.LimiteDisponible ?? 0,                  // ✅ Cambiado
                        obj.Estado ?? "Activo",
                        obj.FechaEmision ?? DateTime.Now,           // ✅ Cambiado
                        obj.IntentosBloqueo ?? 0                    // ✅ Cambiado
                    );
                    lista.Add(tarjeta);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al mostrar Tarjeta: " + ex.Message, ex);
            }
            return lista;
        }
        public bool CreateTarjeta(Entidades.Tarjetas.Tarjeta tarjeta)
        {
            try
            {
                TarjetaCD.InsertarTarjeta(tarjeta);
                return true;
            }
            catch (Exception)
            {
                throw new LogicaExcepciones("Error al insertar Tarjeta en la BD");
            }
        }

        public bool UpdateTarjeta(Entidades.Tarjetas.Tarjeta tarjeta)
        {
            try
            {
                TarjetaCD.ModificarTarjeta(tarjeta);
                return true;
            }
            catch (Exception)
            {
                throw new LogicaExcepciones("Error al actualizar Tarjeta en la BD");
            }
        }

        public bool DeleteTarjeta(Entidades.Tarjetas.Tarjeta tarjeta)
        {
            try
            {
                TarjetaCD.EliminarTarjeta(tarjeta);
                return true;
            }
            catch (Exception)
            {
                throw new LogicaExcepciones("Error al eliminar Tarjeta en la BD");
            }
        }

        public bool VerificarTarjeta(int idTarjeta)
        {
            string val = idTarjeta.ToString();

            // ✅ Usa Entidades.Tarjetas.Tarjeta (tu clase personalizada)
            List<Entidades.Tarjetas.Tarjeta> tarjetas = ShowTarjetaFiltro(val);

            // ✅ Accede a la propiedad correcta según tu clase
            return tarjetas.Any(t => t.Id == idTarjeta);  // Nota: es "Id", no "TarjetaID"
        }
            public bool GenerarCargoTarjeta(int tarjetaID, decimal montoCargo,
                                           string concepto = "Cargo mensual",
                                           DateTime? fechaVencimiento = null)
            {
                SistemaBancarioDataContext DB = null;
                try
                {
                    using (DB = new SistemaBancarioDataContext())
                    {
                        var result = DB.sp_GenerarCargosTarjeta(
                            tarjetaID,
                            montoCargo,
                            concepto,
                            fechaVencimiento
                        ).FirstOrDefault();

                        return result != null;
                    }
                }
                catch (Exception ex)
                {
                    throw new LogicaExcepciones("Error al generar cargo de tarjeta: " + ex.Message, ex);
                }
                finally
                {
                    DB = null;
                }
            }

            /// <summary>
            /// Lista todos los cargos de una tarjeta específica
            /// </summary>
            public List<Entidades.Tarjetas.CargoTarjeta> ListarCargosTarjeta(int? tarjetaID = null,
                                                                             string estado = null)
            {
                SistemaBancarioDataContext DB = null;
                try
                {
                    using (DB = new SistemaBancarioDataContext())
                    {
                        var resultado = DB.sp_ListarCargosTarjeta(tarjetaID, estado);

                        List<Entidades.Tarjetas.CargoTarjeta> listaCargos =
                            new List<Entidades.Tarjetas.CargoTarjeta>();

                        foreach (var item in resultado)
                        {
                            var cargo = new Entidades.Tarjetas.CargoTarjeta
                            {
                                CargoID = item.CargoID,
                                TarjetaID = item.TarjetaID,
                                MontoCargo = item.MontoCargo,
                                Concepto = item.Concepto ?? "Cargo mensual",
                                FechaGeneracion = item.FechaGeneracion,
                                FechaVencimiento = item.FechaVencimiento,
                                FechaPago = item.FechaPago,
                                MontoPagado = item.MontoPagado ?? 0,
                                Estado = item.Estado ?? "Pendiente",
                                CuentaPagoID = int.TryParse(item.CuentaPago, out var cuentaPagoId) ? (int?)cuentaPagoId : null,
                                NumeroTarjeta = item.NumeroTarjeta ?? "",
                                NombreCliente = item.NombreCliente ?? "",
                                DiasVencimiento = item.DiasVencimiento ?? 0,
                                LimiteDisponible = item.LimiteDisponible ?? 0
                            };

                            listaCargos.Add(cargo);
                        }

                        return listaCargos;
                    }
                }
                catch (Exception ex)
                {
                    throw new LogicaExcepciones("Error al listar cargos de tarjeta: " + ex.Message, ex);
                }
                finally
                {
                    DB = null;
                }
            }

            /// <summary>
            /// Obtiene los cargos pendientes de una tarjeta
            /// </summary>
            public List<Entidades.Tarjetas.CargoTarjeta> ObtenerCargosPendientes(int tarjetaID)
            {
                SistemaBancarioDataContext DB = null;
                try
                {
                    using (DB = new SistemaBancarioDataContext())
                    {
                        var resultado = DB.sp_ObtenerCargosPendientesTarjeta(tarjetaID);

                        List<Entidades.Tarjetas.CargoTarjeta> listaCargos =
                            new List<Entidades.Tarjetas.CargoTarjeta>();

                        foreach (var item in resultado)
                        {
                            var cargo = new Entidades.Tarjetas.CargoTarjeta
                            {
                                CargoID = item.CargoID,
                                TarjetaID = item.TarjetaID,
                                MontoCargo = item.MontoCargo,
                                Concepto = item.Concepto ?? "Cargo mensual",
                                FechaGeneracion = item.FechaGeneracion,
                                FechaVencimiento = item.FechaVencimiento,
                                Estado = item.Estado ?? "Pendiente",
                                DiasVencimiento = item.DiasVencimiento ?? 0
                            };

                            listaCargos.Add(cargo);
                        }

                        return listaCargos;
                    }
                }
                catch (Exception ex)
                {
                    throw new LogicaExcepciones("Error al obtener cargos pendientes: " + ex.Message, ex);
                }
                finally
                {
                    DB = null;
                }
            }

            /// <summary>
            /// Procesa el pago de un cargo de tarjeta
            /// </summary>
            public bool PagarCargoTarjeta(int cargoID, int cuentaPagoID, decimal montoPagado,
                                         int? empleadoID = null, int? sucursalID = null,
                                         string canal = "Sucursal")
            {
                SistemaBancarioDataContext DB = null;
                try
                {
                    using (DB = new SistemaBancarioDataContext())
                    {
                        var resultado = DB.sp_PagarCargoTarjeta(
                            cargoID,
                            cuentaPagoID,
                            montoPagado,
                            empleadoID,
                            sucursalID,
                            canal
                        ).FirstOrDefault();

                        return resultado != null;
                    }
                }
                catch (Exception ex)
                {
                    throw new LogicaExcepciones("Error al pagar cargo de tarjeta: " + ex.Message, ex);
                }
                finally
                {
                    DB = null;
                }
            }

            /// <summary>
            /// Obtiene una tarjeta por su ID
            /// </summary>
            public Entidades.Tarjetas.Tarjeta ObtenerTarjetaPorID(int tarjetaID)
            {
                try
                {
                    var tarjetas = ShowTarjetaFiltro(tarjetaID.ToString());
                    return tarjetas.FirstOrDefault(t => t.Id == tarjetaID);
                }
                catch (Exception ex)
                {
                    throw new LogicaExcepciones("Error al obtener tarjeta: " + ex.Message, ex);
                }
            }

            /// <summary>
            /// Obtiene el total de cargos pendientes de una tarjeta
            /// </summary>
            public decimal ObtenerTotalCargosPendientes(int tarjetaID)
            {
                try
                {
                    var cargosPendientes = ObtenerCargosPendientes(tarjetaID);
                    return cargosPendientes.Sum(c => c.MontoCargo);
                }
                catch (Exception ex)
                {
                    throw new LogicaExcepciones("Error al calcular total de cargos: " + ex.Message, ex);
                }
            }

            /// <summary>
            /// Actualiza los estados de cargos vencidos
            /// </summary>
            public int ActualizarCargosVencidos()
            {
                SistemaBancarioDataContext DB = null;
                try
                {
                    using (DB = new SistemaBancarioDataContext())
                    {
                        var resultado = DB.sp_ActualizarCargosVencidos().FirstOrDefault();
                        return resultado?.CargosActualizados ?? 0;
                    }
                }
                catch (Exception ex)
                {
                    throw new LogicaExcepciones("Error al actualizar cargos vencidos: " + ex.Message, ex);
                }
                finally
                {
                    DB = null;
                }
            }

            /// <summary>
            /// Genera cargo mensual automático basado en el tipo de tarjeta
            /// </summary>
            public bool GenerarCargoMensualAutomatico(int tarjetaID)
            {
                try
                {
                    // Obtener información de la tarjeta
                    var tarjeta = ObtenerTarjetaPorID(tarjetaID);
                    if (tarjeta == null)
                        throw new Exception("Tarjeta no encontrada");

                    // Obtener tipo de tarjeta para calcular cargo
                    using (var DB = new SistemaBancarioDataContext())
                    {
                        var tipoTarjeta = DB.TipoTarjeta
                            .FirstOrDefault(tt => tt.TipoTarjetaID == tarjeta.TipoTarjeta);

                        if (tipoTarjeta == null)
                            throw new Exception("Tipo de tarjeta no encontrado");

                        // Calcular cargo mensual (comisión anual / 12)
                        decimal cargoMensual = (decimal)(tipoTarjeta.ComisionAnual / 12);

                        // Generar cargo
                        return GenerarCargoTarjeta(
                            tarjetaID,
                            cargoMensual,
                            $"Cargo mensual - {tipoTarjeta.Nombre}",
                            DateTime.Now.AddDays(30)
                        );
                    }
                }
                catch (Exception ex)
                {
                    throw new LogicaExcepciones("Error al generar cargo automático: " + ex.Message, ex);
                }
            }
        }
    }