using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Prestamos
{
    public class TipoPrestamo
    {
        private int id;
        private string nombre;
        private string descripcion;
        private decimal tasainteres ;
        private int plazominimomeses;
        private int plazomaximomeses;
        private decimal montominimo;
        private decimal montomaximo;
        private bool requiereGarantia;
        private bool activo;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public decimal Tasainteres { get => tasainteres; set => tasainteres = value; }
        public int Plazominimomeses { get => plazominimomeses; set => plazominimomeses = value; }
        public int Plazomaximomeses { get => plazomaximomeses; set => plazomaximomeses = value; }
        public decimal Montominimo { get => montominimo; set => montominimo = value; }
        public decimal Montomaximo { get => montomaximo; set => montomaximo = value; }
        public bool RequiereGarantia { get => requiereGarantia; set => requiereGarantia = value; }
        public bool Activo { get => activo; set => activo = value; }

        public TipoPrestamo(int id, string nombre, string descripcion, decimal tasainteres, int plazominimomeses, int plazomaximomeses, decimal montominimo, decimal montomaximo,
            bool requiereGarantia, bool activo)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Descripcion = descripcion;
            this.Tasainteres = tasainteres;
            this.Plazominimomeses = plazominimomeses;
            this.Plazomaximomeses = plazomaximomeses;
            this.Montominimo = montominimo;
            this.Montomaximo = montomaximo;
            this.RequiereGarantia = requiereGarantia;
            this.Activo = activo;
        }
        public TipoPrestamo()
        {
        }
    }
}
