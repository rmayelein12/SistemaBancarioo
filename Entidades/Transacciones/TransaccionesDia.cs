using System;

namespace Entidades.Transacciones
{
    public class TransaccionesDia
    {
        public int TransaccionID { get; set; }
        public string NumeroCuenta { get; set; }
        public string Cliente { get; set; }
        public string TipoTransaccion { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
        public string Sucursal { get; set; }
    }
}