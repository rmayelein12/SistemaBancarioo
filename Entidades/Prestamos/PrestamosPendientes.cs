using System;

namespace Entidades.Prestamos
{
    public class PrestamosPendientes
    {
        public int PrestamoID { get; set; }
        public string Cliente { get; set; }
        public string TipoPrestamo { get; set; }
        public decimal MontoAprobado { get; set; }
        public decimal CuotaMensual { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; }
        public int CuotasPendientes { get; set; }
        public decimal Monto { get; set; }
    }
}