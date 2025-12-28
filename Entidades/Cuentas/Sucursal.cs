using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Cuentas
{
    public class Sucursal
    {
        // Campos privados
        private int sucursalID;
        private string nombre;
        private string direccion;
        private string telefono;
        private string codigo;
        private string gerente;
        private DateTime fechaApertura;
        private bool activa;

        // Propiedades públicas
        public int SucursalID { get => sucursalID; set => sucursalID = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        public string Codigo { get => codigo; set => codigo = value; }
        public string Gerente { get => gerente; set => gerente = value; }
        public DateTime FechaApertura { get => fechaApertura; set => fechaApertura = value; }
        public bool Activa { get => activa; set => activa = value; }

        // Constructor completo
        public Sucursal(int sucursalID, string nombre, string direccion, string telefono,
                       string codigo, string gerente, DateTime fechaApertura, bool activa)
        {
            this.sucursalID = sucursalID;
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = telefono;
            this.codigo = codigo;
            this.gerente = gerente;
            this.fechaApertura = fechaApertura;
            this.activa = activa;
        }

        // Constructor con bool nullable (para compatibilidad con SP)
        public Sucursal(int sucursalID, string nombre, string direccion, string telefono,
                       string codigo, string gerente, DateTime fechaApertura, bool? activa)
        {
            this.sucursalID = sucursalID;
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = telefono;
            this.codigo = codigo;
            this.gerente = gerente;
            this.fechaApertura = fechaApertura;
            this.activa = activa ?? false; // Si es null, asignar false
        }

        // Constructor vacío
        public Sucursal()
        {
            this.sucursalID = 0;
            this.nombre = string.Empty;
            this.direccion = string.Empty;
            this.telefono = string.Empty;
            this.codigo = string.Empty;
            this.gerente = string.Empty;
            this.fechaApertura = DateTime.Now;
            this.activa = true;
        }

        // Override ToString para debugging
        public override string ToString()
        {
            return $"Sucursal: {Nombre} - Código: {Codigo}";
        }
    }
}