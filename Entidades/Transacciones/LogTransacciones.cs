using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Transacciones
{
    public class LogTransacciones
    {
        private int logID;
        private int transaccionID;
        private int cuentaID;
        private string tipoOperacion;
        private decimal saldoAnterior;
        private decimal saldoNuevo;
        private DateTime fechaLog;
        private string usuario;
        private string canal;
        private string direccionIP;

        public int LogID { get => logID; set => logID = value; }
        public int TransaccionID { get => transaccionID; set => transaccionID = value; }
        public int CuentaID { get => cuentaID; set => cuentaID = value; }
        public string TipoOperacion { get => tipoOperacion; set => tipoOperacion = value; }
        public decimal SaldoAnterior { get => saldoAnterior; set => saldoAnterior = value; }
        public decimal SaldoNuevo { get => saldoNuevo; set => saldoNuevo = value; }
        public DateTime FechaLog { get => fechaLog; set => fechaLog = value; }
        public string Usuario { get => usuario; set => usuario = value; }
        public string Canal { get => canal; set => canal = value; }
        public string DireccionIP { get => direccionIP; set => direccionIP = value; }

        public LogTransacciones()
        {
        }

        public LogTransacciones(int logID, int transaccionID, int cuentaID, string tipoOperacion,
                              decimal saldoAnterior, decimal saldoNuevo, DateTime fechaLog,
                              string usuario, string canal, string direccionIP)
        {
            this.LogID = logID;
            this.TransaccionID = transaccionID;
            this.CuentaID = cuentaID;
            this.TipoOperacion = tipoOperacion;
            this.SaldoAnterior = saldoAnterior;
            this.SaldoNuevo = saldoNuevo;
            this.FechaLog = fechaLog;
            this.Usuario = usuario;
            this.Canal = canal;
            this.DireccionIP = direccionIP;
        }
    }
}