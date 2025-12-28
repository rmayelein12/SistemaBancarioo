
using Datos;
using Datos.Usuarios;
using Entidades.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica.Usuarios
{
    public class EmpleadoLN
    {
        public List<Entidades.Usuarios.Empleado> ShowEmpleado(string valor)
        {
            List<Entidades.Usuarios.Empleado> lista = new List<Entidades.Usuarios.Empleado>();
            Entidades.Usuarios.Empleado oc;
            try
            {
                List<CP_ListarEmpleado_FiltroResult> auxLista = EmpleadoCD.ListarEmpleadoFiltro(valor);
                foreach (CP_ListarEmpleado_FiltroResult ox in auxLista)
                {
                    oc = new Entidades.Usuarios.Empleado(ox.EmpleadoID, ox.Nombre, ox.Apellido, ox.DNI, ox.Cargo, (int)ox.SucursalID, (decimal)ox.Salario, (DateTime)ox.FechaIngreso, ox.Telefono, ox.Email, (bool)ox.Activo);
                    lista.Add(oc);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar Empleado con procedimiento almacenado", ex);
            }
            finally
            {
            }
            return lista;
        }

        public bool CreateEmpleado(Entidades.Usuarios.Empleado oc)
        {
            try
            {
                EmpleadoCD.InsertarEmpleado(oc);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al insertar Empleado en la BD", ex);
            }
        }

        public bool UpdateEmpleado(Entidades.Usuarios.Empleado oc)
        {
            try
            {
                EmpleadoCD.ModificarEmpleado(oc);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al actualizar Empleado en la BD", ex);
            }
        }

        public bool DeleteEmpleado(Entidades.Usuarios.Empleado oc)
        {
            try
            {
                EmpleadoCD.EliminarEmpleado(oc);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al eliminar Empleado en la BD", ex);
            }
        }
    }
}