// ===== ENTIDADES/USUARIOS/BENEFICIARIO.CS =====
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Usuarios
{
    public class Beneficiario
    {
        private int id;
        private int idCliente;
        private string nombre;
        private string apellido;
        private string cedula;
        private string cuentaBeneficiario;
        private string bancoDestino;
        private string tipocuenta;
        private string email;
        private string telefono;
        private bool activo;
        private DateTime fecharegistro;

        public Beneficiario()
        {
        }

        public Beneficiario(int id, int idCliente, string nombre, string apellido, string cedula, string cuentaBeneficiario, string bancoDestino,
            string tipocuenta, string email, string telefono, bool activo, DateTime fecharegistro)
        {
            this.Id = id;
            this.IdCliente = idCliente;
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Cedula = cedula;
            this.CuentaBeneficiario = cuentaBeneficiario;
            this.BancoDestino = bancoDestino;
            this.Tipocuenta = tipocuenta;
            this.Email = email;
            this.Telefono = telefono;
            this.Activo = activo;
            this.Fecharegistro = fecharegistro;
        }

        public int Id { get => id; set => id = value; }
        public int IdCliente { get => idCliente; set => idCliente = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public string Cedula { get => cedula; set => cedula = value; }
        public string CuentaBeneficiario { get => cuentaBeneficiario; set => cuentaBeneficiario = value; }
        public string BancoDestino { get => bancoDestino; set => bancoDestino = value; }
        public string Tipocuenta { get => tipocuenta; set => tipocuenta = value; }
        public string Email { get => email; set => email = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        public bool Activo { get => activo; set => activo = value; }
        public DateTime Fecharegistro { get => fecharegistro; set => fecharegistro = value; }
    }
}
