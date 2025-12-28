using System;
using System.Collections.Generic;
using System.Linq;
using Entidades.Tarjetas;

namespace Datos.Tarjetas
{
    public class TipoTarjetaCD
    {
        public List<TipoTarjeta> ListarTipoTarjeta()
        {
            using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
            {
                return DB.TipoTarjeta.ToList();
            }
        }

        public static List<CP_ListarTipoTarjeta_FiltroResult> ListarTipoTarjetaFiltro(string val)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    return DB.CP_ListarTipoTarjeta_Filtro(val).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar Tipo Tarjeta: " + ex.Message, ex);
            }
        }

        public static void InsertarTipoTarjeta(Entidades.Tarjetas.TipoTarjeta tipoTarjeta)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    // ⬅️ ELIMINAR el primer parámetro (tipoTarjeta.Id)
                    DB.CP_InsertarTipoTarjeta(
                        tipoTarjeta.Nombre,
                        tipoTarjeta.Descripcion,
                        tipoTarjeta.Limitecredito,
                        tipoTarjeta.TasaInteres,
                        tipoTarjeta.ComisionAnual,
                        tipoTarjeta.Activo
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar Tipo Tarjeta: " + ex.Message, ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void ModificarTipoTarjeta(Entidades.Tarjetas.TipoTarjeta tipoTarjeta)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    DB.CP_ModificarTipoTarjeta(
                        tipoTarjeta.Id,
                        tipoTarjeta.Nombre,
                        tipoTarjeta.Descripcion,
                        tipoTarjeta.Limitecredito,
                        tipoTarjeta.TasaInteres,
                        tipoTarjeta.ComisionAnual,
                        tipoTarjeta.Activo
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al actualizar Tipo Tarjeta: " + ex.Message, ex);
            }
        }

        public static void EliminarTipoTarjeta(Entidades.Tarjetas.TipoTarjeta tipoTarjeta)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    DB.CP_EliminarTipoTarjeta(tipoTarjeta.Id);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar Tipo Tarjeta: " + ex.Message, ex);
            }
        }
    }
}