

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Usuarios
{
    public class BeneficiarioCD
    {
        public static List<CP_ListarBenificiario_FiltroResult> ListarBeneficiarioFiltro(string val)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.CP_ListarBenificiario_Filtro(val).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar el procedimiento Listar Beneficiario", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void InsertarBeneficiario(Beneficiario ol)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_InsertarBeneficiario(ol.ClienteID, ol.Nombre, ol.Apellido, ol.DNI, ol.CuentaBeneficiario, ol.BancoDestino, ol.TipoCuentaDestino, ol.Email, ol.Telefono, ol.Activo, ol.FechaRegistro);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar tabla Beneficiario", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void ModificarBeneficiario(Beneficiario ol)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_ActualizarBeneficiario(ol.BeneficiarioID, ol.ClienteID, ol.Nombre, ol.Apellido, ol.DNI, ol.CuentaBeneficiario, ol.BancoDestino, ol.TipoCuentaDestino, ol.Email, ol.Telefono, ol.Activo);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al actualizar tabla Beneficiario", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static void EliminarBeneficiario(Beneficiario oc)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.CP_EliminarBeneficiario(oc.BeneficiarioID);
                    DB.SubmitChanges();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar tabla Beneficiario", ex);
            }
            finally
            {
                DB = null;
            }
        }
    }
}
