using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Usuarios
{
    public class ClienteCD
    {
        public static List<CP_ListarCliente_FiltroResult> ListarClienteFiltro(string val)
        {
            using (var DB = new SistemaBancarioDataContext())
            {
                return DB.CP_ListarCliente_Filtro(val).ToList();
            }
        }

        public static void InsertarCliente(Cliente ol)
        {
            using (var DB = new SistemaBancarioDataContext())
            {
                DB.CP_InsertarCliente(ol.Nombre, ol.Apellido, ol.DNI, ol.Direccion, ol.Telefono,
                    ol.Email, ol.FechaNacimiento, ol.Ocupacion, ol.IngresosMensuales,
                    ol.SucursalID, ol.Estado, ol.EmpleadoID);
                DB.SubmitChanges();
            }
        }

        public static void ModificarCliente(Cliente ol)
        {
            using (var DB = new SistemaBancarioDataContext())
            {
                DB.CP_ActualizarCliente(ol.ClienteID, ol.Nombre, ol.Apellido, ol.Direccion,
                    ol.Telefono, ol.Email, ol.FechaNacimiento, ol.Ocupacion,
                    ol.IngresosMensuales, ol.Estado, ol.EmpleadoID);
                DB.SubmitChanges();
            }
        }

        public static bool EliminarCliente(Cliente oc)
        {
            try
            {
                using (var DB = new SistemaBancarioDataContext())
                {
                    var resultado = DB.CP_EliminarCliente(oc.ClienteID);
                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones($"Error al eliminar Cliente ID: {oc.ClienteID} - {ex.Message}", ex);
            }
        }
    }
}