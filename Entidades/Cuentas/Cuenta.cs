using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Cuentas
{
    public class Cuenta
    {
        private int id;
        private int idCliente;
        private int tipoCuenta;
        private string numeroCuenta;
        private decimal saldo;
        private decimal saldoDisponible;
        private DateTime fechaApertura;
        private string estado;
        private string pin;
        private int intentosbloqueo;
        private DateTime ultimatransaccin;
        private int idSucursal;

        public int Id { get => id; set => id = value; }
        public int IdCliente { get => idCliente; set => idCliente = value; }
        public int TipoCuenta { get => tipoCuenta; set => tipoCuenta = value; }
        public string NumeroCuenta { get => numeroCuenta; set => numeroCuenta = value; }
        public decimal Saldo { get => saldo; set => saldo = value; }
        public decimal SaldoDisponible { get => saldoDisponible; set => saldoDisponible = value; }
        public DateTime FechaApertura { get => fechaApertura; set => fechaApertura = value; }
        public string  Estado { get => estado; set => estado = value; }
        public string Pin { get => pin; set => pin = value; }
        public int Intentosbloqueo { get => intentosbloqueo; set => intentosbloqueo = value; }
        public DateTime Ultimatransaccin { get => ultimatransaccin; set => ultimatransaccin = value; }
        public int IdSucursal { get => idSucursal; set => idSucursal = value; }

        public Cuenta(int id, int idCliente, int tipoCuenta, string numeroCuenta, decimal saldo, decimal saldoDisponible, DateTime fechaApertura, string estado, string pin,
            int intentosbloqueo, DateTime ultimatransaccin, int idSucursal)
        {
            this.Id = id;
            this.IdCliente = idCliente;
            this.TipoCuenta = tipoCuenta;
            this.NumeroCuenta = numeroCuenta;
            this.Saldo = saldo;
            this.SaldoDisponible = saldoDisponible;
            this.FechaApertura = fechaApertura;
            this.Estado = estado;
            this.Pin = pin;
            this.Intentosbloqueo = intentosbloqueo;
            this.Ultimatransaccin = ultimatransaccin;
            this.IdSucursal = idSucursal;
        }
        public Cuenta()
        {
        }
    }
}
