using Datos;
using Datos.Transacciones;
using Entidades.Transacciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica.Transacciones
{
    public class TipoTransaccionesLN
    {
        public List<TipoTransacciones> GetTiposTransacciones()
        {
            List<TipoTransacciones> lista = new List<TipoTransacciones>();

            try
            {
                List<TipoTransaccion> auxLista = TipoTransaccionesCD.ObtenerTiposTransacciones();

                foreach (TipoTransaccion item in auxLista)
                {
                    TipoTransacciones tipo = new TipoTransacciones(
                        item.TipoTransaccionID,
                        item.Nombre ?? string.Empty,
                        item.Descripcion ?? string.Empty,
                        item.RequiereAutorizacion ?? false,
                        item.ComisionFija ?? 0,
                        item.ComisionPorcentaje ?? 0,
                        item.MontoMaximo ?? 0,
                        item.Activo ?? true
                    );
                    lista.Add(tipo);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener tipos de transacciones", ex);
            }

            return lista;
        }

        public List<TipoTransacciones> GetTiposTransaccionesActivos()
        {
            List<TipoTransacciones> lista = new List<TipoTransacciones>();

            try
            {
                List<TipoTransaccion> auxLista = TipoTransaccionesCD.ObtenerTiposTransaccionesActivos();

                foreach (TipoTransaccion item in auxLista)
                {
                    TipoTransacciones tipo = new TipoTransacciones(
                        item.TipoTransaccionID,
                        item.Nombre ?? string.Empty,
                        item.Descripcion ?? string.Empty,
                        item.RequiereAutorizacion ?? false,
                        item.ComisionFija ?? 0,
                        item.ComisionPorcentaje ?? 0,
                        item.MontoMaximo ?? 0,
                        item.Activo ?? true
                    );
                    lista.Add(tipo);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener tipos de transacciones activos", ex);
            }

            return lista;
        }

        public TipoTransacciones GetTipoTransaccionPorId(int id)
        {
            try
            {
                if (id <= 0)
                    throw new LogicaExcepciones("El ID debe ser mayor a cero");

                TipoTransaccion item = TipoTransaccionesCD.ObtenerTipoTransaccionPorId(id);

                if (item == null)
                    throw new LogicaExcepciones("No se encontró el tipo de transacción");

                return new TipoTransacciones(
                    item.TipoTransaccionID,
                    item.Nombre ?? string.Empty,
                    item.Descripcion ?? string.Empty,
                    item.RequiereAutorizacion ?? false,
                    item.ComisionFija ?? 0,
                    item.ComisionPorcentaje ?? 0,
                    item.MontoMaximo ?? 0,
                    item.Activo ?? true
                );
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener tipo de transacción por ID", ex);
            }
        }

        public TipoTransacciones GetTipoTransaccionPorNombre(string nombre)
        {
            try
            {
                if (string.IsNullOrEmpty(nombre))
                    throw new LogicaExcepciones("El nombre es requerido");

                TipoTransaccion item = TipoTransaccionesCD.ObtenerTipoTransaccionPorNombre(nombre);

                if (item == null)
                    throw new LogicaExcepciones("No se encontró el tipo de transacción");

                return new TipoTransacciones(
                    item.TipoTransaccionID,
                    item.Nombre ?? string.Empty,
                    item.Descripcion ?? string.Empty,
                    item.RequiereAutorizacion ?? false,
                    item.ComisionFija ?? 0,
                    item.ComisionPorcentaje ?? 0,
                    item.MontoMaximo ?? 0,
                    item.Activo ?? true
                );
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener tipo de transacción por nombre", ex);
            }
        }

        public bool CrearTipoTransaccion(TipoTransacciones nuevoTipo)
        {
            try
            {
                if (string.IsNullOrEmpty(nuevoTipo.Nombre))
                    throw new LogicaExcepciones("El nombre del tipo de transacción es requerido");

                TipoTransaccion tipoCD = new TipoTransaccion
                {
                    Nombre = nuevoTipo.Nombre.Trim(),
                    Descripcion = nuevoTipo.Descripcion?.Trim() ?? "",
                    RequiereAutorizacion = nuevoTipo.RequiereAutorizacion,
                    ComisionFija = nuevoTipo.Comisionfija,
                    ComisionPorcentaje = nuevoTipo.Comisionporcentaje,
                    MontoMaximo = nuevoTipo.Montomaximo,
                    Activo = nuevoTipo.Activo
                };

                return TipoTransaccionesCD.CrearTipoTransaccion(tipoCD);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al crear tipo de transacción: " + ex.Message, ex);
            }
        }
        public bool ActualizarTipoTransaccion(TipoTransacciones tipoActualizado)
        {
            try
            {
                if (tipoActualizado.Id <= 0)
                    throw new LogicaExcepciones("El ID debe ser mayor a cero");

                if (string.IsNullOrEmpty(tipoActualizado.Nombre))
                    throw new LogicaExcepciones("El nombre es requerido");

                if (string.IsNullOrEmpty(tipoActualizado.Descripcion))
                    throw new LogicaExcepciones("La descripción es requerida");

                if (tipoActualizado.Comisionfija < 0)
                    throw new LogicaExcepciones("La comisión fija no puede ser negativa");

                if (tipoActualizado.Comisionporcentaje < 0 || tipoActualizado.Comisionporcentaje > 100)
                    throw new LogicaExcepciones("La comisión porcentaje debe estar entre 0 y 100");

                if (tipoActualizado.Montomaximo < 0)
                    throw new LogicaExcepciones("El monto máximo no puede ser negativo");

                TipoTransaccion tipoCD = new TipoTransaccion
                {
                    TipoTransaccionID = tipoActualizado.Id,
                    Nombre = tipoActualizado.Nombre,
                    Descripcion = tipoActualizado.Descripcion,
                    RequiereAutorizacion = tipoActualizado.RequiereAutorizacion,
                    ComisionFija = tipoActualizado.Comisionfija,
                    ComisionPorcentaje = tipoActualizado.Comisionporcentaje,
                    MontoMaximo = tipoActualizado.Montomaximo,
                    Activo = tipoActualizado.Activo
                };

                return TipoTransaccionesCD.ActualizarTipoTransaccion(tipoCD);
            }
            catch (LogicaExcepciones)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones($"Error interno al actualizar tipo de transacción: {ex.Message}", ex);
            }
        }

        public bool EliminarTipoTransaccion(int id)
        {
            try
            {
                if (id <= 0)
                    throw new LogicaExcepciones("El ID debe ser mayor a cero");

                return TipoTransaccionesCD.EliminarTipoTransaccion(id);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al eliminar tipo de transacción", ex);
            }
        }

        public decimal CalcularComision(int tipoTransaccionId, decimal monto)
        {
            try
            {
                TipoTransacciones tipo = GetTipoTransaccionPorId(tipoTransaccionId);

                if (tipo == null)
                    throw new LogicaExcepciones("Tipo de transacción no encontrado");

                decimal comisionFija = tipo.Comisionfija;
                decimal comisionPorcentaje = (monto * tipo.Comisionporcentaje) / 100;

                return comisionFija + comisionPorcentaje;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al calcular comisión", ex);
            }
        }

        public bool ValidarMontoMaximo(int tipoTransaccionId, decimal monto)
        {
            try
            {
                TipoTransacciones tipo = GetTipoTransaccionPorId(tipoTransaccionId);

                if (tipo == null)
                    throw new LogicaExcepciones("Tipo de transacción no encontrado");

                if (tipo.Montomaximo == 0)
                    return true;

                return monto <= tipo.Montomaximo;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al validar monto máximo", ex);
            }
        }
    }
}