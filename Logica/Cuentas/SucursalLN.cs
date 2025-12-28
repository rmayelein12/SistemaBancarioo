using Datos;
using Datos.Cuentas;
using Entidades.Cuentas;
using Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica.Cuentas
{
    public class SucursalLN
    {
        public List<Entidades.Cuentas.Sucursal> ShowSucursalFiltro(string valor)
        {
            List<Entidades.Cuentas.Sucursal> lista = new List<Entidades.Cuentas.Sucursal>();
            Entidades.Cuentas.Sucursal suc;
            try
            {
                List<sp_ListarSucursalesFiltroResult> auxLista = SucursalCD.ListarSucursalesFiltro(valor, valor, null);

                foreach (sp_ListarSucursalesFiltroResult obj in auxLista)
                {
                    suc = new Entidades.Cuentas.Sucursal(
                        obj.SucursalID,
                        obj.Nombre,
                        obj.Direccion,
                        obj.Telefono,
                        obj.Codigo,
                        obj.Gerente,
                        obj.FechaApertura ?? DateTime.Now, // Manejar null
                        obj.Activa
                    );
                    lista.Add(suc);
                }
            }
            catch (DatosExcepciones ex)
            {
                throw new LogicaExcepciones("Error al mostrar Sucursal con procedimiento almacenado", ex);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Ocurrió un error inesperado al listar Sucursales", ex);
            }
            return lista;
        }

        public bool InsertSucursal(Entidades.Cuentas.Sucursal suc)
        {
            try
            {
                SucursalCD.InsertarSucursal(suc);
                return true;
            }
            catch (DatosExcepciones ex)
            {
                throw new LogicaExcepciones("Error al insertar Sucursal en la BD", ex);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Ocurrió un error inesperado al crear Sucursal", ex);
            }
        }

        public bool UpdateSucursal(Entidades.Cuentas.Sucursal suc)
        {
            try
            {
                SucursalCD.ModificarSucursal(suc);
                return true;
            }
            catch (DatosExcepciones ex)
            {
                throw new LogicaExcepciones("Error al actualizar Sucursal en la BD", ex);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Ocurrió un error inesperado al actualizar Sucursal", ex);
            }
        }

        public void DeleteSucursal(Entidades.Cuentas.Sucursal suc)
        {
            try
            {
                SucursalCD.EliminarSucursal(suc);
            }
            catch (DatosExcepciones ex)
            {
                throw new LogicaExcepciones("Error al eliminar Sucursal en la BD", ex);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Ocurrió un error inesperado al eliminar Sucursal", ex);
            }
        }

        public bool VerificarSucursal(int idSucursal)
        {
            string val = idSucursal.ToString();
            List<Entidades.Cuentas.Sucursal> sucursales = ShowSucursalFiltro(val);
            return sucursales.Any(s => s.SucursalID == idSucursal);
        }
    }
}