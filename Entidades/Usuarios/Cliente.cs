using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Usuarios
{
    public class Cliente
    {
        private int id;
        private string nombre;
        private string apellido;
        private string cedula;
        private string direccion;
        private string telefono;
        private string email;
        private DateTime fechanacimiento;
        private string ocupacion;
        private decimal ingresos;
        private DateTime fecharegistro;
        private int idSucursal;
        private string activo;
        private int idejecutivo;
        private int clienteID;
        private string dNI;
        private DateTime fechaNacimiento;
        private decimal ingresosMensuales;
        private int sucursalID;
        private string estado;
        private DateTime fechaRegistro;
        private int ejecutivoID;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public string Cedula { get => cedula; set => cedula = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        public string Email { get => email; set => email = value; }
        public DateTime Fechanacimiento { get => fechanacimiento; set => fechanacimiento = value; }
        public string Ocupacion { get => ocupacion; set => ocupacion = value; }
        public decimal Ingresos { get => ingresos; set => ingresos = value; }
        public DateTime Fecharegistro { get => fecharegistro; set => fecharegistro = value; }
        public int IdSucursal { get => idSucursal; set => idSucursal = value; }
        public string Activo { get => activo; set => activo = value; }
        public int Idejecutivo { get => idejecutivo; set => idejecutivo = value; }

        public int ClienteID { get => clienteID; set => clienteID = value; }
        public string DNI { get => dNI; set => dNI = value; }
        public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }
        public decimal IngresosMensuales { get => ingresosMensuales; set => ingresosMensuales = value; }
        public int SucursalID { get => sucursalID; set => sucursalID = value; }
        public string Estado { get => estado; set => estado = value; }
        public DateTime FechaRegistro { get => fechaRegistro; set => fechaRegistro = value; }
        public int EjecutivoID { get => ejecutivoID; set => ejecutivoID = value; }

        public Cliente(int id, string nombre, string apellido, string cedula, string direccion,
                      string telefono, string email, DateTime fechanacimiento, string ocupacion,
                      decimal ingresos, DateTime fecharegistro, int idSucursal, string activo, int idejecutivo)
        {
            this.Id = id;
            this.ClienteID = id;
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Cedula = cedula;
            this.DNI = cedula;
            this.Direccion = direccion;
            this.Telefono = telefono;
            this.Email = email;
            this.Fechanacimiento = fechanacimiento;
            this.FechaNacimiento = fechanacimiento;
            this.Ocupacion = ocupacion;
            this.Ingresos = ingresos;
            this.IngresosMensuales = ingresos;
            this.Fecharegistro = fecharegistro;
            this.FechaRegistro = fecharegistro;
            this.IdSucursal = idSucursal;
            this.SucursalID = idSucursal;
            this.Activo = activo;
            this.Estado = activo;
            this.Idejecutivo = idejecutivo;
            this.EjecutivoID = idejecutivo;
        }

        public Cliente()
        {
            this.Fechanacimiento = DateTime.Now;
            this.FechaNacimiento = DateTime.Now;
            this.Fecharegistro = DateTime.Now;
            this.FechaRegistro = DateTime.Now;
            this.Activo = "Activo";
            this.Estado = "Activo";
        }

        public Cliente(int clienteID, string nombre, string apellido, string dni, string direccion,
                      string telefono, string email, DateTime fechaNacimiento, string ocupacion,
                      decimal ingresosMensuales, DateTime fechaRegistro, int sucursalID, string estado)
        {
            this.Id = clienteID;
            this.ClienteID = clienteID;
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Cedula = dni;
            this.DNI = dni;
            this.Direccion = direccion;
            this.Telefono = telefono;
            this.Email = email;
            this.Fechanacimiento = fechaNacimiento;
            this.FechaNacimiento = fechaNacimiento;
            this.Ocupacion = ocupacion;
            this.Ingresos = ingresosMensuales;
            this.IngresosMensuales = ingresosMensuales;
            this.Fecharegistro = fechaRegistro;
            this.FechaRegistro = fechaRegistro;
            this.IdSucursal = sucursalID;
            this.SucursalID = sucursalID;
            this.Activo = estado;
            this.Estado = estado;
        }
    }
}