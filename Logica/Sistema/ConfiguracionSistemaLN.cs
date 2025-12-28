using Datos;
using Datos.Sistema;
using Entidades.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using ConfiguracionSistema = Entidades.Sistema.ConfiguracionSistema;

namespace Logica.Sistema
{
    public class ConfiguracionSistemaLN
    {
        // Listar todas las configuraciones
        public List<ConfiguracionSistema> ListarTodasLasConfiguraciones()
        {
            List<ConfiguracionSistema> lista = new List<ConfiguracionSistema>();
            try
            {
                var auxLista = ConfiguracionSistemaCD.ListarConfiguracionSistema();
                foreach (var obj in auxLista)
                {
                    ConfiguracionSistema config = new ConfiguracionSistema(
                        obj.ConfigID,
                        obj.Parametro,
                        obj.Valor,
                        obj.Descripcion,
                        obj.FechaModificacion,
                        obj.ModificadoPor
                    );
                    lista.Add(config);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar configuraciones del sistema", ex);
            }
            return lista;
        }

        // Buscar configuración por parámetro
        public ConfiguracionSistema BuscarPorParametro(string parametro)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(parametro))
                    throw new LogicaExcepciones("El parámetro no puede estar vacío");

                var datosConfig = ConfiguracionSistemaCD.BuscarPorParametro(parametro);
                if (datosConfig == null)
                    return null;

                // Mapear 'Datos.ConfiguracionSistema' a 'Entidades.Sistema.ConfiguracionSistema'
                return new ConfiguracionSistema(
                    datosConfig.ConfigID,
                    datosConfig.Parametro,
                    datosConfig.Valor,
                    datosConfig.Descripcion,
                    datosConfig.FechaModificacion,
                    datosConfig.ModificadoPor
                );
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al buscar configuración: " + ex.Message, ex);
            }
        }

        // Crear configuración
        public bool CrearConfiguracion(ConfiguracionSistema config)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(config.Parametro))
                    throw new LogicaExcepciones("El parámetro es obligatorio");

                if (string.IsNullOrWhiteSpace(config.Valor))
                    throw new LogicaExcepciones("El valor es obligatorio");

                // Verificar que no exista el parámetro
                var existe = BuscarPorParametro(config.Parametro);
                if (existe != null)
                    throw new LogicaExcepciones("Ya existe una configuración con ese parámetro");

                var datosConfig = new Datos.ConfiguracionSistema
                {
                    ConfigID = config.ConfigID,
                    Parametro = config.Parametro,
                    Valor = config.Valor,
                    Descripcion = config.Descripcion,
                    FechaModificacion = config.FechaModificacion,
                    ModificadoPor = config.ModificadoPor
                };

                ConfiguracionSistemaCD.ModificarConfiguracion(datosConfig);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al crear configuración: " + ex.Message, ex);
            }
        }

        // Actualizar configuración
        public bool ActualizarConfiguracion(ConfiguracionSistema config)
        {
            try
            {
                // Validaciones
                if (config.ConfigID <= 0)
                    throw new LogicaExcepciones("ID de configuración inválido");

                if (string.IsNullOrWhiteSpace(config.Parametro))
                    throw new LogicaExcepciones("El parámetro es obligatorio");

                if (string.IsNullOrWhiteSpace(config.Valor))
                    throw new LogicaExcepciones("El valor es obligatorio");
                var datosConfig = new Datos.ConfiguracionSistema
                {
                    ConfigID = config.ConfigID,
                    Parametro = config.Parametro,
                    Valor = config.Valor,
                    Descripcion = config.Descripcion,
                    FechaModificacion = config.FechaModificacion,
                    ModificadoPor = config.ModificadoPor
                };

                ConfiguracionSistemaCD.ModificarConfiguracion(datosConfig);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al actualizar configuración: " + ex.Message, ex);
            }
        }

        // Eliminar configuración
        public bool EliminarConfiguracion(int configID)
        {
            try
            {
                if (configID <= 0)
                    throw new LogicaExcepciones("ID de configuración inválido");

                ConfiguracionSistemaCD.EliminarConfiguracion(configID);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al eliminar configuración: " + ex.Message, ex);
            }
        }

        // Obtener valor de configuración
        public string ObtenerValor(string parametro)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(parametro))
                    return null;

                return ConfiguracionSistemaCD.ObtenerValorConfiguracion(parametro);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener valor de configuración: " + ex.Message, ex);
            }
        }

        // Método de utilidad para configuraciones comunes
        public T ObtenerValorTipado<T>(string parametro, T valorPorDefecto)
        {
            try
            {
                string valor = ObtenerValor(parametro);
                if (string.IsNullOrWhiteSpace(valor))
                    return valorPorDefecto;

                return (T)Convert.ChangeType(valor, typeof(T));
            }
            catch
            {
                return valorPorDefecto;
            }
        }
    }
}