using System;

namespace Entidades.Prestamos
{
    public class PagoPrestamo
    {
        private int pagoID;
        private int prestamoID;
        private int numeroCuota;
        private DateTime fechaVencimiento;
        private decimal montoCapital;
        private decimal montoInteres;
        private decimal montoTotal;
        private DateTime? fechaPago;
        private decimal montoPagado;
        private string estado;
        private int diasVencimiento;
        private decimal moraAcumulada;
        public int PagoID { get => pagoID; set => pagoID = value; }
        public int PrestamoID { get => prestamoID; set => prestamoID = value; }
        public int NumeroCuota { get => numeroCuota; set => numeroCuota = value; }
        public DateTime FechaVencimiento { get => fechaVencimiento; set => fechaVencimiento = value; }
        public decimal MontoCapital { get => montoCapital; set => montoCapital = value; }
        public decimal MontoInteres { get => montoInteres; set => montoInteres = value; }
        public decimal MontoTotal { get => montoTotal; set => montoTotal = value; }
        public DateTime? FechaPago { get => fechaPago; set => fechaPago = value; }
        public decimal MontoPagado { get => montoPagado; set => montoPagado = value; }
        public string Estado { get => estado; set => estado = value; }
        public int DiasVencimiento { get => diasVencimiento; set => diasVencimiento = value; }
        public decimal MoraAcumulada { get => moraAcumulada; set => moraAcumulada = value; }
        public PagoPrestamo() { }

        public PagoPrestamo(int pagoID, int prestamoID, int numeroCuota, DateTime fechaVencimiento,
            decimal montoCapital, decimal montoInteres, decimal montoTotal, DateTime? fechaPago,
            decimal montoPagado, string estado, int diasVencimiento, decimal moraAcumulada)
        {
            this.PagoID = pagoID;
            this.PrestamoID = prestamoID;
            this.NumeroCuota = numeroCuota;
            this.FechaVencimiento = fechaVencimiento;
            this.MontoCapital = montoCapital;
            this.MontoInteres = montoInteres;
            this.MontoTotal = montoTotal;
            this.FechaPago = fechaPago;
            this.MontoPagado = montoPagado;
            this.Estado = estado;
            this.DiasVencimiento = diasVencimiento;
            this.MoraAcumulada = moraAcumulada;
        }
    }
}