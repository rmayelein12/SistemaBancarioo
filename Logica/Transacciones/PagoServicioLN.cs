using Datos.Transacciones;
using Entidades.Transacciones;
using System;
using System.Collections.Generic;

namespace Logica.Transacciones
{
    public class PagoServicioLN
    {
        public int RealizarPagoServicio(int cuentaID, int servicioID, string numeroReferencia,
                                       decimal monto, decimal comision, string comprobantePago = null)
        {
            try
            {
                if (cuentaID <= 0) throw new LogicaExcepciones("ID de cuenta inválido");
                if (servicioID <= 0) throw new LogicaExcepciones("ID de servicio inválido");
                if (monto <= 0) throw new LogicaExcepciones("El monto debe ser mayor a 0");
                if (string.IsNullOrEmpty(numeroReferencia))
                    throw new LogicaExcepciones("Número de referencia requerido");

                return PagoServicioCD.InsertarPagoServicio(cuentaID, servicioID, numeroReferencia,
                                                          monto, comision, comprobantePago);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones($"Error al realizar pago: {ex.Message}", ex);
            }
        }

        public List<dynamic> ObtenerTodosLosPagos()
        {
            try
            {
                return PagoServicioCD.ObtenerTodosLosPagos();
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones($"Error al obtener pagos: {ex.Message}", ex);
            }
        }

        public List<dynamic> ObtenerPagosPorCuenta(int cuentaID)
        {
            try
            {
                if (cuentaID <= 0) throw new LogicaExcepciones("ID de cuenta inválido");
                return PagoServicioCD.ObtenerPagosPorCuenta(cuentaID);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones($"Error al obtener pagos por cuenta: {ex.Message}", ex);
            }
        }

        public dynamic ObtenerPagoPorID(int pagoServicioID)
        {
            try
            {
                if (pagoServicioID <= 0) throw new LogicaExcepciones("ID de pago inválido");
                return PagoServicioCD.ObtenerPagoPorID(pagoServicioID);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones($"Error al obtener pago: {ex.Message}", ex);
            }
        }
    }
}