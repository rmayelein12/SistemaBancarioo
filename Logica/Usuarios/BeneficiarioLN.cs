
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Datos.Usuarios;
using Beneficiario = Entidades.Usuarios.Beneficiario;

namespace Logica.Usuarios
{
    public class BeneficiarioLN
    {
        public List<Beneficiario> ShowBeneficiario(string valor)
        {
            List<Beneficiario> lista = new List<Beneficiario>();
            Beneficiario oc;
            try
            {
                List<CP_ListarBenificiario_FiltroResult> auxLista = BeneficiarioCD.ListarBeneficiarioFiltro(valor);
                foreach (CP_ListarBenificiario_FiltroResult ox in auxLista)
                {
                    oc = new Beneficiario(ox.BeneficiarioID, ox.ClienteID, ox.Nombre, ox.Apellido, ox.DNI, ox.CuentaBeneficiario, ox.BancoDestino, ox.TipoCuentaDestino, ox.Email,
                        ox.Telefono, (bool)ox.Activo, (DateTime)ox.FechaRegistro);
                    lista.Add(oc);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar Beneficiario con procedimiento almacenado", ex);
            }
            finally
            {
            }
            return lista;
        }

        public bool CreateBeneficiario(Beneficiario oc)
        {
            try
            {
                Datos.Beneficiario dataBeneficiario = new Datos.Beneficiario
                {
                    ClienteID = oc.IdCliente,
                    Nombre = oc.Nombre,
                    Apellido = oc.Apellido,
                    DNI = oc.Cedula,
                    CuentaBeneficiario = oc.CuentaBeneficiario,
                    BancoDestino = oc.BancoDestino,
                    TipoCuentaDestino = oc.Tipocuenta,
                    Email = oc.Email,
                    Telefono = oc.Telefono,
                    Activo = oc.Activo,
                    FechaRegistro = oc.Fecharegistro
                };

                BeneficiarioCD.InsertarBeneficiario(dataBeneficiario);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al insertar beneficiario en la BD", ex);
            }
        }

        public bool Updatebeneficiario(Beneficiario oc)
        {
            try
            {
                Datos.Beneficiario dataBeneficiario = new Datos.Beneficiario
                {
                    BeneficiarioID = oc.Id,
                    ClienteID = oc.IdCliente,
                    Nombre = oc.Nombre,
                    Apellido = oc.Apellido,
                    DNI = oc.Cedula,
                    CuentaBeneficiario = oc.CuentaBeneficiario,
                    BancoDestino = oc.BancoDestino,
                    TipoCuentaDestino = oc.Tipocuenta,
                    Email = oc.Email,
                    Telefono = oc.Telefono,
                    Activo = oc.Activo
                };

                BeneficiarioCD.ModificarBeneficiario(dataBeneficiario);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al actualizar Beneficiario en la BD", ex);
            }
        }

        public bool DeleteBeneficiario(Beneficiario oc)
        {
            try
            {
                Datos.Beneficiario dataBeneficiario = new Datos.Beneficiario
                {
                    BeneficiarioID = oc.Id
                };

                BeneficiarioCD.EliminarBeneficiario(dataBeneficiario);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al eliminar Beneficiario en la BD", ex);
            }
        }
    }
}