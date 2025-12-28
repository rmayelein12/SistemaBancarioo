using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Transacciones
{
    public class ServicioPagoCD
    {
       
        public static List<ServiciosPago> ObtenerServiciosPago()
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.ServiciosPago.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener servicios de pago", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static List<ServiciosPago> ObtenerServiciosPagoActivos()
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.ServiciosPago.Where(s => s.Activo == true).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener servicios de pago activos", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static List<ServiciosPago> ObtenerServiciosPagoPorCategoria(string categoria)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.ServiciosPago.Where(s => s.Categoria.ToLower() == categoria.ToLower() && s.Activo == true).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener servicios de pago por categoría", ex);
            }
            finally
            {
                DB = null;
            }
        }

   
        public static List<ServiciosPago> ObtenerServiciosPagoPorEmpresa(string empresa)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.ServiciosPago.Where(s => s.Empresa.ToLower() == empresa.ToLower() && s.Activo == true).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener servicios de pago por empresa", ex);
            }
            finally
            {
                DB = null;
            }
        }


        public static ServiciosPago ObtenerServicioPagoPorId(int id)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.ServiciosPago.FirstOrDefault(s => s.ServicioID == id);
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener servicio de pago por ID", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static ServiciosPago ObtenerServicioPagoPorCodigo(string codigoServicio)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.ServiciosPago.FirstOrDefault(s => s.CodigoServicio == codigoServicio);
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener servicio de pago por código", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static bool CrearServicioPago(ServiciosPago nuevoServicio)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    DB.ServiciosPago.InsertOnSubmit(nuevoServicio);
                    DB.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al crear servicio de pago", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static bool ActualizarServicioPago(ServiciosPago servicioActualizado)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var servicioExistente = DB.ServiciosPago.FirstOrDefault(s => s.ServicioID == servicioActualizado.ServicioID);
                    if (servicioExistente != null)
                    {
                        servicioExistente.Nombre = servicioActualizado.Nombre;
                        servicioExistente.Categoria = servicioActualizado.Categoria;
                        servicioExistente.Empresa = servicioActualizado.Empresa;
                        servicioExistente.CodigoServicio = servicioActualizado.CodigoServicio;
                        servicioExistente.Comision = servicioActualizado.Comision;
                        servicioExistente.Activo = servicioActualizado.Activo;

                        DB.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al actualizar servicio de pago", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static bool EliminarServicioPago(int id)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var servicio = DB.ServiciosPago.FirstOrDefault(s => s.ServicioID == id);
                    if (servicio != null)
                    {
                        servicio.Activo = false;
                        DB.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar servicio de pago", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static bool ExisteServicioPago(string codigoServicio, int? excluirId = null)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    var query = DB.ServiciosPago.Where(s => s.CodigoServicio == codigoServicio);

                    if (excluirId.HasValue)
                    {
                        query = query.Where(s => s.ServicioID != excluirId.Value);
                    }

                    return query.Any();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al verificar existencia de servicio de pago", ex);
            }
            finally
            {
                DB = null;
            }
        }

        public static List<ServiciosPago> BuscarServiciosPago(string filtro)
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    if (string.IsNullOrEmpty(filtro))
                    {
                        return DB.ServiciosPago.Where(s => s.Activo == true).ToList();
                    }

                    filtro = filtro.ToLower();
                    return DB.ServiciosPago.Where(s =>
                        s.Activo == true &&
                        (s.Nombre.ToLower().Contains(filtro) ||
                         s.Categoria.ToLower().Contains(filtro) ||
                         s.Empresa.ToLower().Contains(filtro) ||
                         s.CodigoServicio.ToLower().Contains(filtro))
                    ).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al buscar servicios de pago", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static List<string> ObtenerCategorias()
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.ServiciosPago
                        .Where(s => s.Activo == true)
                        .Select(s => s.Categoria)
                        .Distinct()
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener categorías", ex);
            }
            finally
            {
                DB = null;
            }
        }
        public static List<string> ObtenerEmpresas()
        {
            SistemaBancarioDataContext DB = null;
            try
            {
                using (DB = new SistemaBancarioDataContext())
                {
                    return DB.ServiciosPago
                        .Where(s => s.Activo == true)
                        .Select(s => s.Empresa)
                        .Distinct()
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al obtener empresas", ex);
            }
            finally
            {
                DB = null;
            }
        }
    }
}