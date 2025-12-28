using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades.Usuarios;

namespace Datos.Usuarios
{
    public class EmpleadoCD
    {
        public static List<CP_ListarEmpleado_FiltroResult> ListarEmpleadoFiltro(string val)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.CP_ListarEmpleado_Filtro(val).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar el procedimiento Listar Empleado", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void InsertarEmpleado(Entidades.Usuarios.Empleado ol)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_InsertarEmpleado(ol.Nombre, ol.Apellido, ol.DNI, ol.Cargo, ol.SucursalID, ol.Salario, ol.FechaIngreso, ol.Telefono, ol.Email, ol.Activo);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar tabla Empleado", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void ModificarEmpleado(Entidades.Usuarios.Empleado ol)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_ActualizarEmpleado(ol.EmpleadoID, ol.Nombre, ol.Apellido, ol.DNI, ol.Cargo, ol.SucursalID, ol.Salario, ol.FechaIngreso, ol.Telefono, ol.Email, ol.Activo);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al actualizar tabla Empleado", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void EliminarEmpleado(Entidades.Usuarios.Empleado oc)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_EliminarEmpleado(oc.EmpleadoID);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar tabla Empleado", ex);
            }
            finally
            {
                DB = null;
            }
        }
    }
}