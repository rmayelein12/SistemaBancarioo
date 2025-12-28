using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Datos.Cuentas
{
    public class TipoCuentaCD
    {
        public static List<CP_ListarTipoCuenta_FiltroResult> ListarTipoCuentaFiltro(string valor)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    if (string.IsNullOrEmpty(valor))
                        valor = "";
                    System.Diagnostics.Debug.WriteLine($"Ejecutando procedimiento con filtro: '{valor}'");

                    var resultado = DB.CP_ListarTipoCuenta_Filtro(valor).ToList();
                    System.Diagnostics.Debug.WriteLine($"Registros obtenidos: {resultado.Count}");

                    return resultado;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ListarTipoCuentaFiltro: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                throw new DatosExcepciones($"Error al listar TipoCuenta con procedimiento almacenado: {ex.Message}", ex);
            }
            finally
            {
                if (DB != null)
                {
                    DB.Dispose();
                }
                DB = null;
            }
        }

        public static void InsertarTipoCuenta(Entidades.Cuentas.TipoCuenta oc)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_InsertarTipoCuenta(
                        oc.Nombre,
                        oc.Descripcion,
                        oc.MontoMinimoApertura,
                        oc.Saldominimo,
                        oc.Comisionmantenimiento,
                        oc.TasaInteres,
                        oc.Activo
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar TipoCuenta: " + ex.Message, ex);
            }
            finally
            {
                if (DB != null)
                {
                    DB.Dispose();
                }
                DB = null;
            }
        }

        public static void ModificarTipoCuenta(Entidades.Cuentas.TipoCuenta oc)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_ActualizarTipoCuenta(
                        oc.Id,
                        oc.Nombre,
                        oc.Descripcion,
                        oc.MontoMinimoApertura,
                        oc.Saldominimo,
                        oc.Comisionmantenimiento,
                        oc.TasaInteres,
                        oc.Activo
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al modificar TipoCuenta: " + ex.Message, ex);
            }
            finally
            {
                if (DB != null)
                {
                    DB.Dispose();
                }
                DB = null;
            }
        }

        public static void EliminarTipoCuenta(Entidades.Cuentas.TipoCuenta oc)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_EliminarTipoCuenta(oc.Id);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar TipoCuenta: " + ex.Message, ex);
            }
            finally
            {
                if (DB != null)
                {
                    DB.Dispose();
                }
                DB = null;
            }
        }
    }
}