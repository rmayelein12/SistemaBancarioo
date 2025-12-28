using System;

namespace Entidades.Sistema
{
    public class ConfiguracionSistema
    {
        private int configID;
        private string parametro;
        private string valor;
        private string descripcion;
        private DateTime? fechaModificacion;
        private string modificadoPor;

        // Propiedades
        public int ConfigID { get => configID; set => configID = value; }
        public string Parametro { get => parametro; set => parametro = value; }
        public string Valor { get => valor; set => valor = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public DateTime? FechaModificacion { get => fechaModificacion; set => fechaModificacion = value; }
        public string ModificadoPor { get => modificadoPor; set => modificadoPor = value; }

        // Constructor vacío
        public ConfiguracionSistema() { }

        // Constructor completo
        public ConfiguracionSistema(int configID, string parametro, string valor, string descripcion,
            DateTime? fechaModificacion, string modificadoPor)
        {
            this.ConfigID = configID;
            this.Parametro = parametro;
            this.Valor = valor;
            this.Descripcion = descripcion;
            this.FechaModificacion = fechaModificacion;
            this.ModificadoPor = modificadoPor;
        }
    }
}