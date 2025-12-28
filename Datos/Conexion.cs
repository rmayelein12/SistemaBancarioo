// Crea esta clase en tu proyecto Datos (capa de datos)
// Archivo: Conexion.cs

using System;
using System.Data.SqlClient;

namespace Datos
{
    public static class Conexion
    {
        // Tu cadena de conexión
        private static string cadenaConexion = "Data Source=SUANNYCONDOY;Initial Catalog=SistemaBancario_MariaF;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection ObtenerConexion()
        {
            try
            {
                SqlConnection con = new SqlConnection(cadenaConexion);
                con.Open();
                return con;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al conectar con la base de datos: " + ex.Message);
            }
        }

        public static string CadenaConexion
        {
            get { return cadenaConexion; }
        }
    }
}