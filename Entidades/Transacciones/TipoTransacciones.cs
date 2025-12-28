using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Transacciones
{
    public class TipoTransacciones
    {
        private int id;
        private string nombre;
        private string descripcion;
        private bool requiereAutorizacion;
        private decimal comisionfija;
        private decimal comisionporcentaje;
        private decimal montomaximo;
        private bool activo;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public bool RequiereAutorizacion { get => requiereAutorizacion; set => requiereAutorizacion = value; }
        public decimal Comisionfija { get => comisionfija; set => comisionfija = value; }
        public decimal Comisionporcentaje { get => comisionporcentaje; set => comisionporcentaje = value; }
        public decimal Montomaximo { get => montomaximo; set => montomaximo = value; }
        public bool Activo { get => activo; set => activo = value; }

        public TipoTransacciones(int id, string nombre, string descripcion, bool requiereAutorizacion, decimal comisionfija, decimal comisionporcentaje, decimal montomaximo, bool activo)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Descripcion = descripcion;
            this.RequiereAutorizacion = requiereAutorizacion;
            this.Comisionfija = comisionfija;
            this.Comisionporcentaje = comisionporcentaje;
            this.Montomaximo = montomaximo;
            this.Activo = activo;
        }
        public TipoTransacciones()
        {
        }
    }
}
