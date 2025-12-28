using System;

namespace Entidades.Tarjetas
{
    public class CargoTarjeta
    {
        // Campos privados
        private int cargoID;
        private int tarjetaID;
        private decimal montoCargo;
        private string concepto;
        private DateTime fechaGeneracion;
        private DateTime fechaVencimiento;
        private DateTime? fechaPago;
        private decimal montoPagado;
        private string estado;
        private int? cuentaPagoID;
        private int? empleadoID;
        private int? sucursalID;

        // Propiedades adicionales para visualización
        private string numeroTarjeta;
        private string nombreCliente;
        private int diasVencimiento;
        private decimal limiteDisponible;

        // Propiedades públicas
        public int CargoID { get => cargoID; set => cargoID = value; }
        public int TarjetaID { get => tarjetaID; set => tarjetaID = value; }
        public decimal MontoCargo { get => montoCargo; set => montoCargo = value; }
        public string Concepto { get => concepto ?? "Cargo mensual"; set => concepto = value; }
        public DateTime FechaGeneracion { get => fechaGeneracion; set => fechaGeneracion = value; }
        public DateTime FechaVencimiento { get => fechaVencimiento; set => fechaVencimiento = value; }
        public DateTime? FechaPago { get => fechaPago; set => fechaPago = value; }
        public decimal MontoPagado { get => montoPagado; set => montoPagado = value; }
        public string Estado { get => estado ?? "Pendiente"; set => estado = value; }
        public int? CuentaPagoID { get => cuentaPagoID; set => cuentaPagoID = value; }
        public int? EmpleadoID { get => empleadoID; set => empleadoID = value; }
        public int? SucursalID { get => sucursalID; set => sucursalID = value; }

        // Propiedades adicionales
        public string NumeroTarjeta { get => numeroTarjeta ?? string.Empty; set => numeroTarjeta = value; }
        public string NombreCliente { get => nombreCliente ?? string.Empty; set => nombreCliente = value; }
        public int DiasVencimiento { get => diasVencimiento; set => diasVencimiento = value; }
        public decimal LimiteDisponible { get => limiteDisponible; set => limiteDisponible = value; }

        // Constructor vacío
        public CargoTarjeta()
        {
            this.concepto = "Cargo mensual";
            this.estado = "Pendiente";
            this.montoPagado = 0;
            this.fechaGeneracion = DateTime.Now;
            this.numeroTarjeta = string.Empty;
            this.nombreCliente = string.Empty;
        }

        // Constructor completo
        public CargoTarjeta(int cargoID, int tarjetaID, decimal montoCargo,
                           string concepto, DateTime fechaGeneracion,
                           DateTime fechaVencimiento, string estado)
        {
            this.CargoID = cargoID;
            this.TarjetaID = tarjetaID;
            this.MontoCargo = montoCargo;
            this.Concepto = concepto;
            this.FechaGeneracion = fechaGeneracion;
            this.FechaVencimiento = fechaVencimiento;
            this.Estado = estado;
            this.MontoPagado = 0;
            this.numeroTarjeta = string.Empty;
            this.nombreCliente = string.Empty;
        }

        // Constructor con datos adicionales
        public CargoTarjeta(int cargoID, int tarjetaID, decimal montoCargo,
                           string concepto, DateTime fechaGeneracion,
                           DateTime fechaVencimiento, DateTime? fechaPago,
                           decimal montoPagado, string estado, int? cuentaPagoID,
                           string numeroTarjeta, string nombreCliente)
        {
            this.CargoID = cargoID;
            this.TarjetaID = tarjetaID;
            this.MontoCargo = montoCargo;
            this.Concepto = concepto;
            this.FechaGeneracion = fechaGeneracion;
            this.FechaVencimiento = fechaVencimiento;
            this.FechaPago = fechaPago;
            this.MontoPagado = montoPagado;
            this.Estado = estado;
            this.CuentaPagoID = cuentaPagoID;
            this.NumeroTarjeta = numeroTarjeta;
            this.NombreCliente = nombreCliente;
        }

        // Método para validar si el cargo es válido
        public bool EsValido()
        {
            return TarjetaID > 0 &&
                   MontoCargo > 0 &&
                   !string.IsNullOrEmpty(Concepto) &&
                   FechaVencimiento > FechaGeneracion;
        }

        // Método para verificar si está vencido
        public bool EstaVencido()
        {
            return Estado == "Pendiente" && FechaVencimiento < DateTime.Now;
        }

        // Método para calcular días de vencimiento
        public int CalcularDiasVencimiento()
        {
            if (Estado != "Pendiente")
                return 0;

            TimeSpan diferencia = DateTime.Now - FechaVencimiento;
            return diferencia.Days > 0 ? diferencia.Days : 0;
        }

        public override string ToString()
        {
            return $"Cargo #{CargoID} - Tarjeta: {NumeroTarjeta} - " +
                   $"Monto: {MontoCargo:C2} - Estado: {Estado} - " +
                   $"Vencimiento: {FechaVencimiento:dd/MM/yyyy}";
        }
    }
}