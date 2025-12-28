using System;

namespace Entidades.Sistema
{
    public class Auditoria
    {
        
        public int AuditoriaID { get; set; } 
        public string TablaAfectada { get; set; } 
        public string Operacion { get; set; } 
        public string UsuarioSistema { get; set; }
        public int? EmpleadoID { get; set; } 
        public DateTime? FechaOperacion { get; set; }
        public string ValoresAnteriores { get; set; } 
        public string ValoresNuevos { get; set; } 
        public string DireccionIP { get; set; } 
        public string Observaciones { get; set; }

        public Auditoria() { }
        public Auditoria(int auditoriaID, string tablaAfectada, string operacion, string usuarioSistema,
                         int? empleadoID, DateTime? fechaOperacion, string valoresAnteriores,
                         string valoresNuevos, string direccionIP, string observaciones)
        {
            AuditoriaID = auditoriaID;
            TablaAfectada = tablaAfectada;
            Operacion = operacion;
            UsuarioSistema = usuarioSistema;
            EmpleadoID = empleadoID;
            FechaOperacion = fechaOperacion;
            ValoresAnteriores = valoresAnteriores;
            ValoresNuevos = valoresNuevos;
            DireccionIP = direccionIP;
            Observaciones = observaciones;
        }

        public Auditoria(string tablaAfectada, string operacion, string usuarioSistema,
                         int? empleadoID, DateTime? fechaOperacion, string valoresAnteriores,
                         string valoresNuevos, string direccionIP, string observaciones)
        {
            TablaAfectada = tablaAfectada;
            Operacion = operacion;
            UsuarioSistema = usuarioSistema;
            EmpleadoID = empleadoID;
            FechaOperacion = fechaOperacion;
            ValoresAnteriores = valoresAnteriores;
            ValoresNuevos = valoresNuevos;
            DireccionIP = direccionIP;
            Observaciones = observaciones;
        }
    }
}