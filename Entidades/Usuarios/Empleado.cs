
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Usuarios
{
    public class Empleado
    {
        private int empleadoID;
        private string nombre;
        private string apellido;
        private string dni;
        private string cargo;
        private int sucursalID;
        private decimal salario;
        private DateTime fechaIngreso;
        private string telefono;
        private string email;
        private bool activo;

        // Propiedades con nombres consistentes
        public int EmpleadoID { get => empleadoID; set => empleadoID = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public string DNI { get => dni; set => dni = value; }
        public string Cargo { get => cargo; set => cargo = value; }
        public int SucursalID { get => sucursalID; set => sucursalID = value; }
        public decimal Salario { get => salario; set => salario = value; }
        public DateTime FechaIngreso { get => fechaIngreso; set => fechaIngreso = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        public string Email { get => email; set => email = value; }
        public bool Activo { get => activo; set => activo = value; }

        public Empleado(int empleadoID, string nombre, string apellido, string dni, string cargo, int sucursalID, decimal salario,
            DateTime fechaIngreso, string telefono, string email, bool activo)
        {
            this.EmpleadoID = empleadoID;
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.DNI = dni;
            this.Cargo = cargo;
            this.SucursalID = sucursalID;
            this.Salario = salario;
            this.FechaIngreso = fechaIngreso;
            this.Telefono = telefono;
            this.Email = email;
            this.Activo = activo;
        }

        public Empleado()
        {
        }
    }
}
