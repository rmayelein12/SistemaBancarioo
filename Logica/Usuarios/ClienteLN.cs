
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Datos.Usuarios;
using ClienteEntidad = Entidades.Usuarios.Cliente;

namespace Logica.Usuarios
{
    public class ClienteLN
    {
        public List<ClienteEntidad> ShowCliente(string valor)
        {
            List<ClienteEntidad> lista = new List<ClienteEntidad>();
            try
            {
                List<CP_ListarCliente_FiltroResult> auxLista = ClienteCD.ListarClienteFiltro(valor);
                foreach (CP_ListarCliente_FiltroResult ox in auxLista)
                {
                    ClienteEntidad oc = new ClienteEntidad(
                        ox.ClienteID,
                        ox.Nombre,
                        ox.Apellido,
                        ox.DNI,
                        ox.Direccion,
                        ox.Telefono,
                        ox.Email,
                        ox.FechaNacimiento.Value,
                        ox.Ocupacion,
                        (decimal)ox.IngresosMensuales,
                        (DateTime)ox.FechaRegistro,
                        (int)ox.SucursalID,
                        ox.Estado,
                        (int)ox.EmpleadoID
                    );
                    lista.Add(oc);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar Cliente con procedimiento almacenado", ex);
            }
            return lista;
        }

        public bool CreateCliente(ClienteEntidad oc)
        {
            try
            {
                Datos.Cliente datosCliente = new Datos.Cliente();

                datosCliente.Nombre = oc.Nombre;
                datosCliente.Apellido = oc.Apellido;
                datosCliente.DNI = !string.IsNullOrEmpty(oc.DNI) ? oc.DNI : oc.Cedula;
                datosCliente.Direccion = oc.Direccion;
                datosCliente.Telefono = oc.Telefono;
                datosCliente.Email = oc.Email;
                datosCliente.FechaNacimiento = oc.FechaNacimiento != DateTime.MinValue ? oc.FechaNacimiento : oc.Fechanacimiento;
                datosCliente.Ocupacion = oc.Ocupacion;
                datosCliente.IngresosMensuales = oc.IngresosMensuales != 0 ? oc.IngresosMensuales : oc.Ingresos;
                datosCliente.SucursalID = oc.SucursalID != 0 ? oc.SucursalID : oc.IdSucursal;
                datosCliente.Estado = !string.IsNullOrEmpty(oc.Estado) ? oc.Estado : oc.Activo;
                datosCliente.EmpleadoID = oc.EjecutivoID != 0 ? oc.EjecutivoID : oc.Idejecutivo;

                ClienteCD.InsertarCliente(datosCliente);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al insertar Cliente en la BD", ex);
            }
        }
        public Cliente ObtenerClientePorID(int clienteID)
        {
            try
            {
                using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
                {
                    return DB.Cliente.FirstOrDefault(c => c.ClienteID == clienteID);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener cliente por ID: " + ex.Message, ex);
            }
        }
        public bool UpdateCliente(ClienteEntidad oc) 
        {
            try
            {
                Datos.Cliente datosCliente = new Datos.Cliente();

                datosCliente.ClienteID = oc.ClienteID != 0 ? oc.ClienteID : oc.Id;
                datosCliente.Nombre = oc.Nombre;
                datosCliente.Apellido = oc.Apellido;
                datosCliente.DNI = !string.IsNullOrEmpty(oc.DNI) ? oc.DNI : oc.Cedula;
                datosCliente.Direccion = oc.Direccion;
                datosCliente.Telefono = oc.Telefono;
                datosCliente.Email = oc.Email;
                datosCliente.FechaNacimiento = oc.FechaNacimiento != DateTime.MinValue ? oc.FechaNacimiento : oc.Fechanacimiento;
                datosCliente.Ocupacion = oc.Ocupacion;
                datosCliente.IngresosMensuales = oc.IngresosMensuales != 0 ? oc.IngresosMensuales : oc.Ingresos;
                datosCliente.SucursalID = oc.SucursalID != 0 ? oc.SucursalID : oc.IdSucursal;
                datosCliente.Estado = !string.IsNullOrEmpty(oc.Estado) ? oc.Estado : oc.Activo;
                datosCliente.EmpleadoID = oc.EjecutivoID != 0 ? oc.EjecutivoID : oc.Idejecutivo;

                ClienteCD.ModificarCliente(datosCliente);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al actualizar Cliente en la BD", ex);
            }
        }

        public bool DeleteCliente(ClienteEntidad oc)
        {
            try
            {
                if (oc == null)
                    throw new ArgumentException("El cliente no puede ser nulo");

                int clienteId = oc.ClienteID != 0 ? oc.ClienteID : oc.Id;
                if (clienteId <= 0)
                    throw new ArgumentException("ID de cliente inválido");

                var datosCliente = new Datos.Cliente { ClienteID = clienteId };

                return ClienteCD.EliminarCliente(datosCliente);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones($"Error al eliminar Cliente ID: {oc?.ClienteID ?? oc?.Id ?? 0} - {ex.Message}", ex);
            }
        }
    }
}