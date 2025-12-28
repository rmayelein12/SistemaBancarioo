using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Tarjetas
{
    public class Tarjeta
    {
        // Campos privados (camelCase)
        private int id;
        private int idCuenta;
        private int tipoTarjeta;
        private string numeroTarjeta;
        private DateTime fechaExpiracion;      // ✅ Cambiado
        private string cvv;
        private string pin;
        private decimal limiteCredito;         // ✅ Cambiado
        private decimal limiteDisponible;      // ✅ Cambiado
        private string estado;
        private DateTime fechaEmision;         // ✅ Cambiado
        private int intentosBloqueos;          // ✅ Cambiado

        // Propiedades públicas (PascalCase)
        public int Id { get => id; set => id = value; }
        public int IdCuenta { get => idCuenta; set => idCuenta = value; }
        public int TipoTarjeta { get => tipoTarjeta; set => tipoTarjeta = value; }
        public string NumeroTarjeta { get => numeroTarjeta; set => numeroTarjeta = value; }
        public DateTime FechaExpiracion { get => fechaExpiracion; set => fechaExpiracion = value; }  // ✅
        public string Cvv { get => cvv; set => cvv = value; }
        public string Pin { get => pin; set => pin = value; }
        public decimal LimiteCredito { get => limiteCredito; set => limiteCredito = value; }          // ✅
        public decimal LimiteDisponible { get => limiteDisponible; set => limiteDisponible = value; } // ✅
        public string Estado { get => estado; set => estado = value; }
        public DateTime FechaEmision { get => fechaEmision; set => fechaEmision = value; }            // ✅
        public int IntentosBloqueos { get => intentosBloqueos; set => intentosBloqueos = value; }     // ✅

        // Constructor completo
        public Tarjeta(int id, int idCuenta, int tipoTarjeta, string numeroTarjeta,
                       DateTime fechaExpiracion, string cvv, string pin,
                       decimal limiteCredito, decimal limiteDisponible, string estado,
                       DateTime fechaEmision, int intentosBloqueos)
        {
            this.Id = id;
            this.IdCuenta = idCuenta;
            this.TipoTarjeta = tipoTarjeta;
            this.NumeroTarjeta = numeroTarjeta;
            this.FechaExpiracion = fechaExpiracion;
            this.Cvv = cvv;
            this.Pin = pin;
            this.LimiteCredito = limiteCredito;
            this.LimiteDisponible = limiteDisponible;
            this.Estado = estado;
            this.FechaEmision = fechaEmision;
            this.IntentosBloqueos = intentosBloqueos;
        }

        // Constructor vacío
        public Tarjeta() { }
    }
}