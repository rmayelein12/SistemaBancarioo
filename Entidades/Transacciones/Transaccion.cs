
using System;

namespace Entidades.Transacciones
{
    public class Transaccion
    {        private int transaccionID;
        private int tipoTransaccionID;
        private int cuentaID;
        private decimal monto;
        private decimal comision;
        private decimal montoTotal;
        private DateTime fechaTransaccion;
        private string descripcion;
        private string numeroReferencia;
        private string estado;
        private int? sucursalID;
        private int? empleadoID;
        private int? cuentaDestinoID;
        private string canal;
        private string tipoTransaccionNombre;
        private string numeroCuenta;
        private string cliente;
        private string nombreSucursal;
        private string nombreEmpleado;
        public int TransaccionID { get => transaccionID; set => transaccionID = value; }
        public int TipoTransaccionID { get => tipoTransaccionID; set => tipoTransaccionID = value; }
        public int CuentaID { get => cuentaID; set => cuentaID = value; }
        public decimal Monto { get => monto; set => monto = value; }
        public decimal Comision { get => comision; set => comision = value; }
        public decimal MontoTotal { get => montoTotal; set => montoTotal = value; }
        public DateTime FechaTransaccion { get => fechaTransaccion; set => fechaTransaccion = value; }
        public string Descripcion { get => descripcion ?? string.Empty; set => descripcion = value; }
        public string NumeroReferencia { get => numeroReferencia ?? string.Empty; set => numeroReferencia = value; }
        public string Estado { get => estado ?? "Pendiente"; set => estado = value; }
        public int? SucursalID { get => sucursalID; set => sucursalID = value; }
        public int? EmpleadoID { get => empleadoID; set => empleadoID = value; }
        public int? CuentaDestinoID { get => cuentaDestinoID; set => cuentaDestinoID = value; }
        public string Canal { get => canal ?? "Sistema"; set => canal = value; }
        public string TipoTransaccionNombre { get => tipoTransaccionNombre ?? string.Empty; set => tipoTransaccionNombre = value; }
        public string NumeroCuenta { get => numeroCuenta ?? string.Empty; set => numeroCuenta = value; }
        public string Cliente { get => cliente ?? string.Empty; set => cliente = value; }
        public string NombreSucursal { get => nombreSucursal ?? string.Empty; set => nombreSucursal = value; }
        public string NombreEmpleado { get => nombreEmpleado ?? string.Empty; set => nombreEmpleado = value; }

        public Transaccion()
        {
            this.descripcion = string.Empty;
            this.numeroReferencia = string.Empty;
            this.estado = "Pendiente";
            this.canal = "Sistema";
            this.tipoTransaccionNombre = string.Empty;
            this.numeroCuenta = string.Empty;
            this.cliente = string.Empty;
            this.nombreSucursal = string.Empty;
            this.nombreEmpleado = string.Empty;
            this.fechaTransaccion = DateTime.Now;
        }

        public Transaccion(int tipoTransaccionID, int cuentaID, decimal monto,
                          string descripcion = null, string numeroReferencia = null,
                          string estado = "Pendiente")
        {
            this.TipoTransaccionID = tipoTransaccionID;
            this.CuentaID = cuentaID;
            this.Monto = monto;
            this.Comision = 0;
            this.MontoTotal = monto;
            this.FechaTransaccion = DateTime.Now;
            this.Descripcion = descripcion ?? string.Empty;
            this.NumeroReferencia = numeroReferencia ?? string.Empty;
            this.Estado = estado ?? "Pendiente";
            this.Canal = "Sistema";
            this.TipoTransaccionNombre = string.Empty;
            this.NumeroCuenta = string.Empty;
            this.Cliente = string.Empty;
            this.NombreSucursal = string.Empty;
            this.NombreEmpleado = string.Empty;
        }

       
        public Transaccion(int transaccionID, int tipoTransaccionID, int cuentaID,
                          decimal monto, decimal comision, decimal montoTotal,
                          DateTime fechaTransaccion, string descripcion,
                          string numeroReferencia, string estado, int? sucursalID,
                          int? empleadoID = null, string canal = "Sistema")
        {
            this.TransaccionID = transaccionID;
            this.TipoTransaccionID = tipoTransaccionID;
            this.CuentaID = cuentaID;
            this.Monto = monto;
            this.Comision = comision;
            this.MontoTotal = montoTotal;
            this.FechaTransaccion = fechaTransaccion;
            this.Descripcion = descripcion ?? string.Empty;
            this.NumeroReferencia = numeroReferencia ?? string.Empty;
            this.Estado = estado ?? "Pendiente";
            this.SucursalID = sucursalID;
            this.EmpleadoID = empleadoID;
            this.Canal = canal ?? "Sistema";
            this.TipoTransaccionNombre = string.Empty;
            this.NumeroCuenta = string.Empty;
            this.Cliente = string.Empty;
            this.NombreSucursal = string.Empty;
            this.NombreEmpleado = string.Empty;
        }

       
        public bool EsValida()
        {
            return TipoTransaccionID > 0 &&
                   CuentaID > 0 &&
                   Monto > 0 &&
                   !string.IsNullOrEmpty(Estado);
        }
        public override string ToString()
        {
            return $"TransaccionID: {TransaccionID}, " +
                   $"Cuenta: {NumeroCuenta}, " +
                   $"Tipo: {TipoTransaccionNombre}, " +
                   $"Monto: {Monto:C2}, " +
                   $"Fecha: {FechaTransaccion:dd/MM/yyyy HH:mm}, " +
                   $"Estado: {Estado}";
        }
    }
}