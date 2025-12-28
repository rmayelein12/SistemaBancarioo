using System;
using System.Collections.Generic;
using Datos;

namespace Logica.TipoPrestamos
{
    public class TipoPrestamoLN
    {
        public List<TipoPrestamo> GetTiposPrestamoActivos()
        {
            try
            {
                return TipoPrestamoCD.GetTiposPrestamoActivos();
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener tipos de préstamo activos: " + ex.Message, ex);
            }
        }

        public List<TipoPrestamo> ObtenerTodosLosTiposPrestamo()
        {
            try
            {
                return TipoPrestamoCD.ObtenerTodosLosTiposPrestamo();
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener tipos de préstamo: " + ex.Message, ex);
            }
        }

        public TipoPrestamo ObtenerTipoPrestamosPorID(int tipoPrestamoID)
        {
            try
            {
                if (tipoPrestamoID <= 0)
                    throw new ArgumentException("ID de tipo de préstamo inválido");

                return TipoPrestamoCD.ObtenerTipoPrestamosPorID(tipoPrestamoID);
            }
            catch (ArgumentException) { throw; }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener tipo de préstamo por ID: " + ex.Message, ex);
            }
        }

        public bool InsertarTipoPrestamo(TipoPrestamo nuevoTipo)
        {
            try
            {
                ValidarTipoPrestamo(nuevoTipo);
                return TipoPrestamoCD.InsertarTipoPrestamo(nuevoTipo);
            }
            catch (ArgumentException) { throw; }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al insertar tipo de préstamo: " + ex.Message, ex);
            }
        }

        public bool ActualizarTipoPrestamo(TipoPrestamo tipoActualizado)
        {
            try
            {
                ValidarTipoPrestamo(tipoActualizado);

                if (tipoActualizado.TipoPrestamoID <= 0)
                    throw new ArgumentException("ID de tipo de préstamo inválido");

                return TipoPrestamoCD.ActualizarTipoPrestamo(tipoActualizado);
            }
            catch (ArgumentException) { throw; }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al actualizar tipo de préstamo: " + ex.Message, ex);
            }
        }

        public bool EliminarTipoPrestamo(int tipoPrestamoID)
        {
            try
            {
                if (tipoPrestamoID <= 0)
                    throw new ArgumentException("ID de tipo de préstamo inválido");


                return TipoPrestamoCD.EliminarTipoPrestamo(tipoPrestamoID);
            }
            catch (ArgumentException) { throw; }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al eliminar tipo de préstamo: " + ex.Message, ex);
            }
        }

        private void ValidarTipoPrestamo(TipoPrestamo tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo.Nombre))
                throw new ArgumentException("El nombre del tipo de préstamo es requerido");

            if (tipo.TasaInteres == null || tipo.TasaInteres <= 0)
                throw new ArgumentException("La tasa de interés debe ser mayor a cero");

            if (tipo.PlazoMinimoMeses == null || tipo.PlazoMinimoMeses <= 0)
                throw new ArgumentException("El plazo mínimo debe ser mayor a cero");

            if (tipo.PlazoMaximoMeses == null || tipo.PlazoMaximoMeses <= tipo.PlazoMinimoMeses)
                throw new ArgumentException("El plazo máximo debe ser mayor al plazo mínimo");

            if (tipo.MontoMinimo == null || tipo.MontoMinimo <= 0)
                throw new ArgumentException("El monto mínimo debe ser mayor a cero");

            if (tipo.MontoMaximo == null || tipo.MontoMaximo <= tipo.MontoMinimo)
                throw new ArgumentException("El monto máximo debe ser mayor al monto mínimo");
        }
    }
}