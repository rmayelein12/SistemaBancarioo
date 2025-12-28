using System;

namespace Entidades.Transacciones
{
    public class PagoServicio
    {
        public int PagoServicioID { get; set; }
        public int CuentaID { get; set; }
        public int ServicioID { get; set; }
        public string NumeroReferencia { get; set; }
        public decimal Monto { get; set; }
        public decimal Comision { get; set; }
        public DateTime FechaPago { get; set; }
        public string Estado { get; set; }
        public string ComprobantePago { get; set; }
        public string NombreServicio { get; set; }
        public string CategoriaServicio { get; set; }
        public string NumeroCuenta { get; set; }

        public PagoServicio()
        {
            Estado = "Completado";
            FechaPago = DateTime.Now;
        }

        public PagoServicio(int pagoServicioID, int cuentaID, int servicioID,
                           string numeroReferencia, decimal monto, decimal comision,
                           DateTime fechaPago, string estado, string comprobantePago)
        {
            PagoServicioID = pagoServicioID;
            CuentaID = cuentaID;
            ServicioID = servicioID;
            NumeroReferencia = numeroReferencia;
            Monto = monto;
            Comision = comision;
            FechaPago = fechaPago;
            Estado = estado;
            ComprobantePago = comprobantePago;
        }
    }
}