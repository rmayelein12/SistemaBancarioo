using Datos;
using Datos.Transacciones;
using Entidades.Transacciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica.Transacciones
{
    public class ServicioPagoLN
    {
        public List<ServicioPago> GetServiciosPago()
        {
            List<ServicioPago> lista = new List<ServicioPago>();

            try
            {
                List<ServiciosPago> auxLista = ServicioPagoCD.ObtenerServiciosPago();

                foreach (ServiciosPago item in auxLista)
                {
                    ServicioPago servicio = new ServicioPago(
                        item.ServicioID,
                        item.Nombre ?? string.Empty,
                        item.Categoria ?? string.Empty,
                        item.Empresa ?? string.Empty,
                        item.CodigoServicio ?? string.Empty,
                        item.Comision ?? 0,
                        item.Activo ?? true
                    );
                    lista.Add(servicio);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener servicios de pago", ex);
            }

            return lista;
        }

        public List<ServicioPago> GetServiciosPagoActivos()
        {
            List<ServicioPago> lista = new List<ServicioPago>();

            try
            {
                List<ServiciosPago> auxLista = ServicioPagoCD.ObtenerServiciosPagoActivos();

                foreach (ServiciosPago item in auxLista)
                {
                    ServicioPago servicio = new ServicioPago(
                        item.ServicioID,
                        item.Nombre ?? string.Empty,
                        item.Categoria ?? string.Empty,
                        item.Empresa ?? string.Empty,
                        item.CodigoServicio ?? string.Empty,
                        item.Comision ?? 0,
                        item.Activo ?? true
                    );
                    lista.Add(servicio);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener servicios de pago activos", ex);
            }

            return lista;
        }

        public List<ServicioPago> GetServiciosPagoPorCategoria(string categoria)
        {
            List<ServicioPago> lista = new List<ServicioPago>();

            try
            {
                if (string.IsNullOrEmpty(categoria))
                    throw new LogicaExcepciones("La categoría es requerida");

                List<ServiciosPago> auxLista = ServicioPagoCD.ObtenerServiciosPagoPorCategoria(categoria);

                foreach (ServiciosPago item in auxLista)
                {
                    ServicioPago servicio = new ServicioPago(
                        item.ServicioID,
                        item.Nombre ?? string.Empty,
                        item.Categoria ?? string.Empty,
                        item.Empresa ?? string.Empty,
                        item.CodigoServicio ?? string.Empty,
                        item.Comision ?? 0,
                        item.Activo ?? true
                    );
                    lista.Add(servicio);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener servicios de pago por categoría", ex);
            }

            return lista;
        }

        public List<ServicioPago> GetServiciosPagoPorEmpresa(string empresa)
        {
            List<ServicioPago> lista = new List<ServicioPago>();

            try
            {
                if (string.IsNullOrEmpty(empresa))
                    throw new LogicaExcepciones("La empresa es requerida");

                List<ServiciosPago> auxLista = ServicioPagoCD.ObtenerServiciosPagoPorEmpresa(empresa);

                foreach (ServiciosPago item in auxLista)
                {
                    ServicioPago servicio = new ServicioPago(
                        item.ServicioID,
                        item.Nombre ?? string.Empty,
                        item.Categoria ?? string.Empty,
                        item.Empresa ?? string.Empty,
                        item.CodigoServicio ?? string.Empty,
                        item.Comision ?? 0,
                        item.Activo ?? true
                    );
                    lista.Add(servicio);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener servicios de pago por empresa", ex);
            }

            return lista;
        }

        public ServicioPago GetServicioPagoPorId(int id)
        {
            try
            {
                if (id <= 0)
                    throw new LogicaExcepciones("El ID debe ser mayor a cero");

                ServiciosPago item = ServicioPagoCD.ObtenerServicioPagoPorId(id);

                if (item == null)
                    throw new LogicaExcepciones("No se encontró el servicio de pago");

                return new ServicioPago(
                    item.ServicioID,
                    item.Nombre ?? string.Empty,
                    item.Categoria ?? string.Empty,
                    item.Empresa ?? string.Empty,
                    item.CodigoServicio ?? string.Empty,
                    item.Comision ?? 0,
                    item.Activo ?? true
                );
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener servicio de pago por ID", ex);
            }
        }

        public ServicioPago GetServicioPagoPorCodigo(string codigoServicio)
        {
            try
            {
                if (string.IsNullOrEmpty(codigoServicio))
                    throw new LogicaExcepciones("El código de servicio es requerido");

                ServiciosPago item = ServicioPagoCD.ObtenerServicioPagoPorCodigo(codigoServicio);

                if (item == null)
                    throw new LogicaExcepciones("No se encontró el servicio de pago");

                return new ServicioPago(
                    item.ServicioID,
                    item.Nombre ?? string.Empty,
                    item.Categoria ?? string.Empty,
                    item.Empresa ?? string.Empty,
                    item.CodigoServicio ?? string.Empty,
                    item.Comision ?? 0,
                    item.Activo ?? true
                );
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener servicio de pago por código", ex);
            }
        }

        public bool CrearServicioPago(ServicioPago nuevoServicio)
        {
            try
            {
                if (string.IsNullOrEmpty(nuevoServicio.NombreServicio))
                    throw new LogicaExcepciones("El nombre del servicio es requerido");

                if (string.IsNullOrEmpty(nuevoServicio.Categoria))
                    throw new LogicaExcepciones("La categoría es requerida");

                if (string.IsNullOrEmpty(nuevoServicio.Empresa))
                    throw new LogicaExcepciones("La empresa es requerida");

                if (string.IsNullOrEmpty(nuevoServicio.Codigoservicio))
                    throw new LogicaExcepciones("El código de servicio es requerido");

                if (nuevoServicio.Comisin < 0)
                    throw new LogicaExcepciones("La comisión no puede ser negativa");

                if (ServicioPagoCD.ExisteServicioPago(nuevoServicio.Codigoservicio))
                    throw new LogicaExcepciones("Ya existe un servicio de pago con ese código");

                ServiciosPago servicioCD = new ServiciosPago
                {
                    Nombre = nuevoServicio.NombreServicio,
                    Categoria = nuevoServicio.Categoria,
                    Empresa = nuevoServicio.Empresa,
                    CodigoServicio = nuevoServicio.Codigoservicio,
                    Comision = nuevoServicio.Comisin,
                    Activo = nuevoServicio.Activo
                };

                return ServicioPagoCD.CrearServicioPago(servicioCD);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al crear servicio de pago", ex);
            }
        }

        public bool ActualizarServicioPago(ServicioPago servicioActualizado)
        {
            try
            {
                if (servicioActualizado.Id <= 0)
                    throw new LogicaExcepciones("El ID debe ser mayor a cero");

                if (string.IsNullOrEmpty(servicioActualizado.NombreServicio))
                    throw new LogicaExcepciones("El nombre del servicio es requerido");

                if (string.IsNullOrEmpty(servicioActualizado.Categoria))
                    throw new LogicaExcepciones("La categoría es requerida");

                if (string.IsNullOrEmpty(servicioActualizado.Empresa))
                    throw new LogicaExcepciones("La empresa es requerida");

                if (string.IsNullOrEmpty(servicioActualizado.Codigoservicio))
                    throw new LogicaExcepciones("El código de servicio es requerido");

                if (servicioActualizado.Comisin < 0)
                    throw new LogicaExcepciones("La comisión no puede ser negativa");

                if (ServicioPagoCD.ExisteServicioPago(servicioActualizado.Codigoservicio, servicioActualizado.Id))
                    throw new LogicaExcepciones("Ya existe otro servicio de pago con ese código");

                ServiciosPago servicioCD = new ServiciosPago
                {
                    ServicioID = servicioActualizado.Id,
                    Nombre = servicioActualizado.NombreServicio,
                    Categoria = servicioActualizado.Categoria,
                    Empresa = servicioActualizado.Empresa,
                    CodigoServicio = servicioActualizado.Codigoservicio,
                    Comision = servicioActualizado.Comisin,
                    Activo = servicioActualizado.Activo
                };

                return ServicioPagoCD.ActualizarServicioPago(servicioCD);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al actualizar servicio de pago", ex);
            }
        }

        public bool EliminarServicioPago(int id)
        {
            try
            {
                if (id <= 0)
                    throw new LogicaExcepciones("El ID debe ser mayor a cero");

                return ServicioPagoCD.EliminarServicioPago(id);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al eliminar servicio de pago", ex);
            }
        }

        public List<ServicioPago> BuscarServiciosPago(string filtro)
        {
            List<ServicioPago> lista = new List<ServicioPago>();

            try
            {
                List<ServiciosPago> auxLista = ServicioPagoCD.BuscarServiciosPago(filtro);

                foreach (ServiciosPago item in auxLista)
                {
                    ServicioPago servicio = new ServicioPago(
                        item.ServicioID,
                        item.Nombre ?? string.Empty,
                        item.Categoria ?? string.Empty,
                        item.Empresa ?? string.Empty,
                        item.CodigoServicio ?? string.Empty,
                        item.Comision ?? 0,
                        item.Activo ?? true
                    );
                    lista.Add(servicio);
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al buscar servicios de pago", ex);
            }

            return lista;
        }

        public List<string> GetCategorias()
        {
            try
            {
                return ServicioPagoCD.ObtenerCategorias();
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener categorías", ex);
            }
        }

        public List<string> GetEmpresas()
        {
            try
            {
                return ServicioPagoCD.ObtenerEmpresas();
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener empresas", ex);
            }
        }

        public decimal CalcularComisionPago(int servicioId, decimal monto)
        {
            try
            {
                ServicioPago servicio = GetServicioPagoPorId(servicioId);

                if (servicio == null)
                    throw new LogicaExcepciones("Servicio de pago no encontrado");

                if (!servicio.Activo)
                    throw new LogicaExcepciones("El servicio de pago no está activo");

                return servicio.Comisin;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al calcular comisión de pago", ex);
            }
        }

        public bool ValidarServicioDisponible(int servicioId)
        {
            try
            {
                ServicioPago servicio = GetServicioPagoPorId(servicioId);

                if (servicio == null)
                    return false;

                return servicio.Activo;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al validar disponibilidad del servicio", ex);
            }
        }
    }
}