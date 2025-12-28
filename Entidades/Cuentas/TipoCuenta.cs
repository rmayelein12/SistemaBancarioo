using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Cuentas
{
    public class TipoCuenta
    {
        private int id;
        private string nombre;
        private string descripcion;
        private decimal montoMinimoApertura;
        private decimal saldominimo;
        private decimal comisionmantenimiento;
        private decimal tasaInteres;
        private bool activo;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public decimal MontoMinimoApertura { get => montoMinimoApertura; set => montoMinimoApertura = value; }
        public decimal Saldominimo { get => saldominimo; set => saldominimo = value; }
        public decimal Comisionmantenimiento { get => comisionmantenimiento; set => comisionmantenimiento = value; }
        public decimal TasaInteres { get => tasaInteres; set => tasaInteres = value; }
        public bool Activo { get => activo; set => activo = value; }

        public TipoCuenta()
        {
        }

        public TipoCuenta(int id, string nombre, string descripcion, decimal montoMinimoApertura, decimal saldominimo, decimal comisionmantenimiento,
            decimal tasaInteres, bool activo)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Descripcion = descripcion;
            this.MontoMinimoApertura = montoMinimoApertura;
            this.Saldominimo = saldominimo;
            this.Comisionmantenimiento = comisionmantenimiento;
            this.TasaInteres = tasaInteres;
            this.Activo = activo;
        }
    }
}
