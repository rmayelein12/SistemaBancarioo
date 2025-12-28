using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades.Cuentas; // IMPORTANTE: Usar Sucursal de Entidades
using Datos;

namespace Datos.Cuentas
{
    public class SucursalCD
    {
        // NOTA: Si tienes una tabla Sucursal en el DBML, puede causar conflicto
        // Asegúrate de usar Entidades.Cuentas.Sucursal

        public static List<Entidades.Cuentas.Sucursal> ListarLocal()
        {
            using (SistemaBancarioDataContext DB = new SistemaBancarioDataContext())
            {
                // Convertir de Datos.Sucursal a Entidades.Cuentas.Sucursal
                var sucursalesDB = DB.Sucursal.ToList();
                var resultado = new List<Entidades.Cuentas.Sucursal>();

                foreach (var s in sucursalesDB)
                {
                    resultado.Add(new Entidades.Cuentas.Sucursal(
                        s.SucursalID,
                        s.Nombre,
                        s.Direccion,
                        s.Telefono,
                        s.Codigo,
                        s.Gerente,
                        s.FechaApertura ?? DateTime.Now,
                        s.Activa ?? false
                    ));
                }
                return resultado;
            }
        }

        public static List<sp_ListarSucursalesFiltroResult> ListarSucursalesFiltro(string nombre, string direccion, bool? activa)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.sp_ListarSucursalesFiltro(nombre, direccion, activa).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar sucursales por filtro", ex);
            }
        }

        public static void InsertarSucursal(Entidades.Cuentas.Sucursal sucursal)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.sp_InsertarSucursal(
                        sucursal.Nombre,
                        sucursal.Direccion,
                        sucursal.Telefono,
                        sucursal.Codigo,
                        sucursal.Gerente
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar sucursal", ex);
            }
        }

        public static void ModificarSucursal(Entidades.Cuentas.Sucursal sucursal)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.sp_ModificarSucursal(
                        sucursal.SucursalID,
                        sucursal.Nombre,
                        sucursal.Direccion,
                        sucursal.Telefono,
                        sucursal.Gerente,
                        sucursal.Activa
                    );
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al modificar sucursal", ex);
            }
        }

        public static void EliminarSucursal(Entidades.Cuentas.Sucursal sucursal)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.sp_EliminarSucursal(sucursal.SucursalID);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar sucursal", ex);
            }
        }
    }
}