using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Tarjetas
{
    public class TipoTarjeta
    {
        private int id;
        private string nombre;
        private string descripcion;
        private decimal limitecredito;
        private decimal tasaInteres;
        private decimal comisionAnual;
        private bool activo;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public decimal Limitecredito { get => limitecredito; set => limitecredito = value; }
        public decimal TasaInteres { get => tasaInteres; set => tasaInteres = value; }
        public decimal ComisionAnual { get => comisionAnual; set => comisionAnual = value; }
        public bool Activo { get => activo; set => activo = value; }

        public TipoTarjeta(int id, string nombre, string descripcion, decimal limitecredito, decimal tasaInteres, decimal comisionAnual, bool activo)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Descripcion = descripcion;
            this.Limitecredito = limitecredito;
            this.TasaInteres = tasaInteres;
            this.ComisionAnual = comisionAnual;
            this.Activo = activo;
        }
    }
}
