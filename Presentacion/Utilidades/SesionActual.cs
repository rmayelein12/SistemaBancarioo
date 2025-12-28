using System;

namespace Presentacion.Utilidades
{
    public static class SesionActual
    {
        // Propiedades de la sesión
        public static int EmpleadoID { get; set; }
        public static string NombreEmpleado { get; set; }
        public static int SucursalID { get; set; }
        public static string NombreSucursal { get; set; }
        public static string Canal { get; set; }
        public static int? ClienteID { get; set; } = null;
        public static bool EsSesionActiva { get; private set; } = false;

        // Método para iniciar sesión
        public static void IniciarSesion(int empleadoID, string nombreEmpleado,
                                        int sucursalID, string nombreSucursal,
                                        string canal = "Aplicacion")
        {
            EmpleadoID = empleadoID;
            NombreEmpleado = nombreEmpleado;
            SucursalID = sucursalID;
            NombreSucursal = nombreSucursal;
            Canal = canal;
            EsSesionActiva = true;
        }

        // Método para cerrar sesión
        public static void CerrarSesion()
        {
            EmpleadoID = 0;
            NombreEmpleado = string.Empty;
            SucursalID = 0;
            NombreSucursal = string.Empty;
            ClienteID = null;
            EsSesionActiva = false;
        }

        // Método para obtener información de sesión
        public static string ObtenerInfoSesion()
        {
            if (!EsSesionActiva)
                return "Sin sesión activa";

            return $"Empleado: {NombreEmpleado} | Sucursal: {NombreSucursal} | Canal: {Canal}";
        }
    }
}