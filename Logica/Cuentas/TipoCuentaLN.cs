using Datos;
using Datos.Cuentas;
using Datos.Usuarios;
using Entidades.Cuentas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TipoCuenta = Entidades.Cuentas.TipoCuenta;

namespace Logica.Cuentas
{
    public class TipoCuentaLN
    {
        public List<TipoCuenta> ShowTipoCuenta(string valor)
        {
            List<TipoCuenta> lista = new List<TipoCuenta>();
            TipoCuenta oc;
            try
            {
                if (string.IsNullOrEmpty(valor))
                    valor = "";

                List<CP_ListarTipoCuenta_FiltroResult> auxLista = TipoCuentaCD.ListarTipoCuentaFiltro(valor);

                foreach (CP_ListarTipoCuenta_FiltroResult ox in auxLista)
                {
                    oc = new TipoCuenta(
                        ox.TipoCuentaID,
                        ox.Nombre ?? "",
                        ox.Descripcion ?? "",
                        ox.MontoMinimoApertura , 
                        ox.SaldoMinimo , 
                        ox.ComisionMantenimiento, 
                        ox.TasaInteres , 
                        ox.Activo  
                    );
                    lista.Add(oc);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar TipoCuenta con procedimiento almacenado", ex);
            }
            return lista;
        }

        public bool CreateTipoCuenta(Entidades.Cuentas.TipoCuenta oc)
        {
            try
            {
                if (oc == null)
                    throw new ArgumentNullException("El objeto TipoCuenta no puede ser null");

                if (string.IsNullOrEmpty(oc.Nombre))
                    throw new ArgumentException("El nombre del tipo de cuenta es obligatorio");

                if (oc.MontoMinimoApertura < 0)
                    throw new ArgumentException("El monto mínimo de apertura no puede ser negativo");

                if (oc.Saldominimo < 0)
                    throw new ArgumentException("El saldo mínimo no puede ser negativo");

                if (oc.TasaInteres < 0)
                    throw new ArgumentException("La tasa de interés no puede ser negativa");

                TipoCuentaCD.InsertarTipoCuenta(oc);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al insertar TipoCuenta en la BD", ex);
            }
        }

        public bool UpdateTipoCuenta(Entidades.Cuentas.TipoCuenta oc)
        {
            try
            {
                if (oc == null)
                    throw new ArgumentNullException("El objeto TipoCuenta no puede ser null");

                if (string.IsNullOrEmpty(oc.Nombre))
                    throw new ArgumentException("El nombre del tipo de cuenta es obligatorio");

                if (oc.MontoMinimoApertura < 0)
                    throw new ArgumentException("El monto mínimo de apertura no puede ser negativo");

                if (oc.Saldominimo < 0)
                    throw new ArgumentException("El saldo mínimo no puede ser negativo");

                if (oc.TasaInteres < 0)
                    throw new ArgumentException("La tasa de interés no puede ser negativa");

                TipoCuentaCD.ModificarTipoCuenta(oc);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al actualizar TipoCuenta en la BD", ex);
            }
        }

        public bool DeleteTipoCuenta(Entidades.Cuentas.TipoCuenta oc)
        {
            try
            {
                if (oc == null)
                    throw new ArgumentNullException("El objeto TipoCuenta no puede ser null");

                TipoCuentaCD.EliminarTipoCuenta(oc);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al eliminar TipoCuenta en la BD", ex);
            }
        }
    }
}