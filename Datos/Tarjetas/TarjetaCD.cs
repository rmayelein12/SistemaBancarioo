using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Tarjetas
{
    public class TarjetaCD
    {
        public List<Tarjeta> ListarTarjeta()
        {
            SistemaBancarioDataContext DB = new SistemaBancarioDataContext();
            return DB.Tarjeta.ToList();
        }

        public static List<CP_ListarTarjeta_FiltroResult> ListarTarjetaFiltro(string val)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.CP_ListarTarjeta_Filtro(val).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar el procedimiento Listar Tarjeta", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void InsertarTarjeta(Entidades.Tarjetas.Tarjeta tarjeta)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_InsertarTarjeta(
                        tarjeta.IdCuenta,
                        tarjeta.TipoTarjeta,
                        tarjeta.NumeroTarjeta,
                        tarjeta.Cvv,
                        tarjeta.Pin,
                        tarjeta.LimiteCredito,          // ✅ Cambiado
                        tarjeta.LimiteDisponible,       // ✅ Cambiado
                        tarjeta.Estado,
                        tarjeta.FechaEmision,           // ✅ Cambiado
                        tarjeta.FechaExpiracion,        // ✅ Cambiado
                        tarjeta.IntentosBloqueos        // ✅ Cambiado
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar Tarjeta en la BD", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void ModificarTarjeta(Entidades.Tarjetas.Tarjeta tarjeta)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_ModificarTarjeta(
                        tarjeta.Id,
                        tarjeta.IdCuenta,
                        tarjeta.TipoTarjeta,
                        tarjeta.NumeroTarjeta,
                        tarjeta.Cvv,
                        tarjeta.Pin,
                        tarjeta.LimiteCredito,          // ✅ Cambiado
                        tarjeta.LimiteDisponible,       // ✅ Cambiado
                        tarjeta.Estado,
                        tarjeta.FechaEmision,           // ✅ Cambiado
                        tarjeta.FechaExpiracion,        // ✅ Cambiado
                        tarjeta.IntentosBloqueos        // ✅ Cambiado
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al actualizar Tarjeta en la BD", ex);
            }
            finally
            {
                DB = null;
            }
        }
      
        public static void EliminarTarjeta(Entidades.Tarjetas.Tarjeta tarjeta)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_EliminarTarjeta(tarjeta.Id);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar tabla Tarjeta", ex);
            }
            finally
            {
                DB = null;
            }
        }
    }
}