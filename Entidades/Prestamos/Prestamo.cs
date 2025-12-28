using System;

namespace Entidades.Prestamos
{
    public class Prestamo
    {
        private int id;
        private int clienteID;  
        private int tipoPrestamo;
        private decimal montosolicitado;
        private decimal montoaprobado;
        private decimal tasainteres;
        private int plazoMeses;
        private decimal cuotaMensual;
        private DateTime fechaSolicitud;
        private DateTime fechaaprobacion;
        private DateTime fechadesembolso;
        private string estado;
        private int idSucursal;
        private int empleadoID; 
        private string observaciones;

        public int Id { get => id; set => id = value; }
        public int ClienteID { get => clienteID; set => clienteID = value; }  // ✅ CAMBIO
        public int TipoPrestamo { get => tipoPrestamo; set => tipoPrestamo = value; }
        public decimal Montosolicitado { get => montosolicitado; set => montosolicitado = value; }
        public decimal Montoaprobado { get => montoaprobado; set => montoaprobado = value; }
        public decimal Tasainteres { get => tasainteres; set => tasainteres = value; }
        public int PlazoMeses { get => plazoMeses; set => plazoMeses = value; }
        public decimal CuotaMensual { get => cuotaMensual; set => cuotaMensual = value; }
        public DateTime FechaSolicitud { get => fechaSolicitud; set => fechaSolicitud = value; }
        public DateTime Fechaaprobacion { get => fechaaprobacion; set => fechaaprobacion = value; }
        public DateTime Fechadesembolso { get => fechadesembolso; set => fechadesembolso = value; }
        public string Estado { get => estado; set => estado = value; }
        public int IdSucursal { get => idSucursal; set => idSucursal = value; }
        public int EmpleadoID { get => empleadoID; set => empleadoID = value; }  
        public string Observaciones { get => observaciones; set => observaciones = value; }
        public Prestamo(int id, int clienteID, int tipoPrestamo, decimal montosolicitado,
            decimal montoaprobado, decimal tasainteres, int plazoMeses, decimal cuotaMensual,
            DateTime fechaSolicitud, DateTime fechaaprobacion, DateTime fechadesembolso,
            string estado, int idSucursal, int empleadoID, string observaciones)
        {
            this.Id = id;
            this.ClienteID = clienteID; 
            this.TipoPrestamo = tipoPrestamo;
            this.Montosolicitado = montosolicitado;
            this.Montoaprobado = montoaprobado;
            this.Tasainteres = tasainteres;
            this.PlazoMeses = plazoMeses;
            this.CuotaMensual = cuotaMensual;
            this.FechaSolicitud = fechaSolicitud;
            this.Fechaaprobacion = fechaaprobacion;
            this.Fechadesembolso = fechadesembolso;
            this.Estado = estado;
            this.IdSucursal = idSucursal;
            this.EmpleadoID = empleadoID;  
            this.Observaciones = observaciones;
        }

        public Prestamo()
        {
        }
    }
}