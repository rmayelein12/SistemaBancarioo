using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Transacciones
{
    public class TipoTransaccionesCD
    {
        public static List<TipoTransaccion> ObtenerTiposTransacciones()
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.TipoTransaccion.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener tipos de transacciones", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static List<TipoTransaccion> ObtenerTiposTransaccionesActivos()
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.TipoTransaccion.Where(t => t.Activo == true).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener tipos de transacciones activos", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static TipoTransaccion ObtenerTipoTransaccionPorId(int id)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.TipoTransaccion.FirstOrDefault(t => t.TipoTransaccionID == id);
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener tipo de transacción por ID", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static TipoTransaccion ObtenerTipoTransaccionPorNombre(string nombre)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.TipoTransaccion.FirstOrDefault(t => t.Nombre.ToLower() == nombre.ToLower());
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener tipo de transacción por nombre", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static bool CrearTipoTransaccion(TipoTransaccion nuevoTipo)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var tipo = new TipoTransaccion
                    {
                        Nombre = nuevoTipo.Nombre ?? "",
                        Descripcion = nuevoTipo.Descripcion ?? "",
                        RequiereAutorizacion = nuevoTipo.RequiereAutorizacion ?? false,
                        ComisionFija = nuevoTipo.ComisionFija ?? 0,
                        ComisionPorcentaje = nuevoTipo.ComisionPorcentaje ?? 0,
                        MontoMaximo = nuevoTipo.MontoMaximo ?? 0,
                        Activo = nuevoTipo.Activo ?? true
                    };

                    DB.TipoTransaccion.InsertOnSubmit(tipo);
                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al crear tipo: {ex.Message}");
                throw new DatosExcepciones($"Error al crear tipo de transacción: {ex.Message}", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static bool ActualizarTipoTransaccion(TipoTransaccion tipoActualizado)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var tipoExistente = DB.TipoTransaccion.FirstOrDefault(t => t.TipoTransaccionID == tipoActualizado.TipoTransaccionID);
                    if (tipoExistente != null)
                    {
                        tipoExistente.Nombre = tipoActualizado.Nombre ?? "";
                        tipoExistente.Descripcion = tipoActualizado.Descripcion ?? "";
                        tipoExistente.RequiereAutorizacion = tipoActualizado.RequiereAutorizacion ?? false;
                        tipoExistente.ComisionFija = tipoActualizado.ComisionFija ?? 0;
                        tipoExistente.ComisionPorcentaje = tipoActualizado.ComisionPorcentaje ?? 0;
                        tipoExistente.MontoMaximo = tipoActualizado.MontoMaximo ?? 0;
                        tipoExistente.Activo = tipoActualizado.Activo ?? true;

                        DB.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al actualizar: {ex.Message}");
                throw new DatosExcepciones($"Error al actualizar tipo de transacción: {ex.Message}", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static bool EliminarTipoTransaccion(int id)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var tipo = DB.TipoTransaccion.FirstOrDefault(t => t.TipoTransaccionID == id);
                    if (tipo != null)
                    {
                        tipo.Activo = false;
                        DB.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar tipo de transacción", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static bool ExisteTipoTransaccion(string nombre, int? excluirId = null)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var query = DB.TipoTransaccion.Where(t => t.Nombre.ToLower() == nombre.ToLower());

                    if (excluirId.HasValue)
                    {
                        query = query.Where(t => t.TipoTransaccionID != excluirId.Value);
                    }

                    return query.Any();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al verificar existencia de tipo de transacción", ex);
            }
            finally
            {
                DB = null;
            }
        }
    }
}