using Datos;
using Datos.Tarjetas;
using Entidades.Tarjetas; // ⬅️ AGREGAR ESTE USING
using System;
using System.Collections.Generic;
using System.Linq;
using TipoTarjeta = Entidades.Tarjetas.TipoTarjeta;

namespace Logica.Facturacion
{
    public class TipoTarjetaLN
    {
        public List<TipoTarjeta> ShowTipoTarjetaFiltro(string valor)
        {
            List<TipoTarjeta> lista = new List<TipoTarjeta>();
            try
            {
                List<CP_ListarTipoTarjeta_FiltroResult> auxLista = TipoTarjetaCD.ListarTipoTarjetaFiltro(valor);
                foreach (CP_ListarTipoTarjeta_FiltroResult obj in auxLista)
                {
                    TipoTarjeta tipoTarjeta = new TipoTarjeta(
                        obj.TipoTarjetaID,
                        obj.Nombre,
                        obj.Descripcion,
                        (decimal)obj.LimiteCredito,
                        (decimal)obj.TasaInteres,
                        (decimal)obj.ComisionAnual,
                        (bool)obj.Activo
                    );
                    lista.Add(tipoTarjeta);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al mostrar Tipo Tarjeta con procedimiento almacenado", ex);
            }
            return lista;
        }

        public bool CreateTipoTarjeta(TipoTarjeta tipoTarjeta)
        {
            try
            {
                TipoTarjetaCD.InsertarTipoTarjeta(tipoTarjeta);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al insertar Tipo Tarjeta en la BD: " + ex.Message, ex);
            }
        }

        public bool UpdateTipoTarjeta(TipoTarjeta tipoTarjeta)
        {
            try
            {
                TipoTarjetaCD.ModificarTipoTarjeta(tipoTarjeta);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al actualizar Tipo Tarjeta en la BD: " + ex.Message, ex);
            }
        }

        public bool DeleteTipoTarjeta(TipoTarjeta tipoTarjeta)
        {
            try
            {
                TipoTarjetaCD.EliminarTipoTarjeta(tipoTarjeta);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al eliminar Tipo Tarjeta en la BD: " + ex.Message, ex);
            }
        }

        public bool VerificarTipoTarjeta(int idTipoTarjeta)
        {
            string val = idTipoTarjeta.ToString();
            List<TipoTarjeta> tiposTarjeta = ShowTipoTarjetaFiltro(val);
            return tiposTarjeta.Any(t => t.Id == idTipoTarjeta); // ⬅️ CORREGIDO: era TipoTarjetaID
        }
    }
}