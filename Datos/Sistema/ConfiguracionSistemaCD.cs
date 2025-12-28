using System;
using System.Collections.Generic;
using System.Linq;
using Entidades.Sistema;

namespace Datos.Sistema
{
    public class ConfiguracionSistemaCD
    {
        // Listar todas las configuraciones
        public static List<CP_ListarConfiguracionSistemaResult> ListarConfiguracionSistema()
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    return DB.CP_ListarConfiguracionSistema().ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar configuración del sistema: " + ex.Message, ex);
            }
        }

        // Buscar configuración por parámetro
        public static ConfiguracionSistema BuscarPorParametro(string parametro)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.CP_BuscarConfiguracionPorParametro(parametro).FirstOrDefault();
                    if (resultado != null)
                    {
                        return new ConfiguracionSistema(
                            resultado.ConfigID,
                            resultado.Parametro,
                            resultado.Valor,
                            resultado.Descripcion,
                            resultado.FechaModificacion,
                            resultado.ModificadoPor
                        );
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al buscar configuración: " + ex.Message, ex);
            }
        }

        // Insertar configuración
        public static void InsertarConfiguracion(ConfiguracionSistema config)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    DB.CP_InsertarConfiguracion(
                        config.Parametro,
                        config.Valor,
                        config.Descripcion,
                        config.ModificadoPor
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar configuración: " + ex.Message, ex);
            }
        }

        // Modificar configuración
        public static void ModificarConfiguracion(ConfiguracionSistema config)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    DB.CP_ModificarConfiguracion(
                        config.ConfigID,
                        config.Parametro,
                        config.Valor,
                        config.Descripcion,
                        config.ModificadoPor
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al modificar configuración: " + ex.Message, ex);
            }
        }

        // Eliminar configuración
        public static void EliminarConfiguracion(int configID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    DB.CP_EliminarConfiguracion(configID);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar configuración: " + ex.Message, ex);
            }
        }

        // Obtener valor de configuración
        public static string ObtenerValorConfiguracion(string parametro)
        {
            try
            {
                var config = BuscarPorParametro(parametro);
                return config?.Valor;
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener valor de configuración: " + ex.Message, ex);
            }
        }
    }
}