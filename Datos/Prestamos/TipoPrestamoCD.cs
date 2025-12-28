using System;
using System.Collections.Generic;
using System.Linq;

namespace Datos
{
    public class TipoPrestamoCD
    {
        public static List<TipoPrestamo> GetTiposPrestamoActivos()
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    return DB.TipoPrestamo.Where(tp => tp.Activo == true).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener tipos de préstamo activos: " + ex.Message, ex);
            }
        }

        public static List<TipoPrestamo> ObtenerTodosLosTiposPrestamo()
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    return DB.TipoPrestamo.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener tipos de préstamo: " + ex.Message, ex);
            }
        }

        public static TipoPrestamo ObtenerTipoPrestamosPorID(int tipoPrestamoID)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    return DB.TipoPrestamo.FirstOrDefault(tp => tp.TipoPrestamoID == tipoPrestamoID);
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener tipo de préstamo por ID: " + ex.Message, ex);
            }
        }

        public static bool InsertarTipoPrestamo(TipoPrestamo nuevoTipo)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    DB.TipoPrestamo.InsertOnSubmit(nuevoTipo);
                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar tipo de préstamo: " + ex.Message, ex);
            }
        }

        public static bool ActualizarTipoPrestamo(TipoPrestamo tipoActualizado)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var tipoExistente = DB.TipoPrestamo.FirstOrDefault(tp => tp.TipoPrestamoID == tipoActualizado.TipoPrestamoID);
                    if (tipoExistente == null) return false;

                    tipoExistente.Nombre = tipoActualizado.Nombre;
                    tipoExistente.Descripcion = tipoActualizado.Descripcion;
                    tipoExistente.TasaInteres = tipoActualizado.TasaInteres;
                    tipoExistente.PlazoMinimoMeses = tipoActualizado.PlazoMinimoMeses;
                    tipoExistente.PlazoMaximoMeses = tipoActualizado.PlazoMaximoMeses;
                    tipoExistente.MontoMinimo = tipoActualizado.MontoMinimo;
                    tipoExistente.MontoMaximo = tipoActualizado.MontoMaximo;
                    tipoExistente.RequiereGarantia = tipoActualizado.RequiereGarantia;
                    tipoExistente.Activo = tipoActualizado.Activo;

                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al actualizar tipo de préstamo: " + ex.Message, ex);
            }
        }

        public static bool EliminarTipoPrestamo(int tipoPrestamoID)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var tipo = DB.TipoPrestamo.FirstOrDefault(tp => tp.TipoPrestamoID == tipoPrestamoID);
                    if (tipo == null) return false;

                  
                    tipo.Activo = false;
                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar tipo de préstamo: " + ex.Message, ex);
            }
        }
    }
}