using Datos.Cuentas;
using Datos.Transacciones;
using Entidades.Transacciones;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq; 

namespace Logica.Transacciones
{
    public class TransaccionesLN
    {
        public List<Transaccion> ListarTodasLasTransacciones(DateTime? fechaDesde = null,
                                                              DateTime? fechaHasta = null,
                                                              int? tipoTransaccionID = null,
                                                              string estado = null,
                                                              string numeroCuenta = null,
                                                              int limite = 1000)
        {
            try
            {
              
                var datosRaw = TransaccionesCD.ListarTodasLasTransacciones(fechaDesde, fechaHasta,
                                                                             tipoTransaccionID, estado,
                                                                             numeroCuenta, limite);

                if (datosRaw == null)
                {
                    return new List<Transaccion>();
                }

                var transacciones = new List<Transaccion>();
                foreach (var item in datosRaw)
                {
                    if (item != null)
                    {
                        var transaccion = new Transaccion();
                        MapearPropiedadesSeguro(item, transaccion);
                        transacciones.Add(transaccion);
                    }
                }
                return transacciones;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones($"Error en la lógica de negocio al listar todas las transacciones: {ex.Message}", ex);
            }
        }
        public List<Transaccion> ObtenerTodasLasTransacciones()
        {
            return ListarTodasLasTransacciones();
        }

        public bool InsertarTransaccion(
      int tipoTransaccionID, int cuentaID, decimal monto,
      string descripcion, string numeroReferencia,
      string estado = "Completada",
      int? empleadoID = null,   
      int? sucursalID = null,    
      string canal = "Sistema")  
        {
            try
            {
                if (tipoTransaccionID <= 0)
                    throw new ArgumentException($"Tipo de transacción inválido: {tipoTransaccionID}");

                if (cuentaID <= 0)
                    throw new ArgumentException($"Cuenta ID inválida: {cuentaID}");

                if (monto <= 0)
                    throw new ArgumentException($"El monto debe ser mayor a cero: {monto}");

                if (string.IsNullOrWhiteSpace(numeroReferencia))
                {
                    numeroReferencia = $"TRX-{DateTime.Now:yyyyMMddHHmmssfff}";
                }

                if (string.IsNullOrWhiteSpace(estado))
                {
                    estado = "Completada";
                }

                var resultado = TransaccionesCD.InsertarTransaccion(
                    tipoTransaccionID, cuentaID, monto, descripcion, numeroReferencia,
                    estado, empleadoID, sucursalID, canal);

                return resultado > 0;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones($"Error al insertar transacción: {ex.Message}", ex);
            }
        }
        public List<TransaccionesDia> ObtenerTransaccionesDia(DateTime fecha)
        {
            try
            {
                return TransaccionesCD.ObtenerTransaccionesDia(fecha);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener transacciones del día: " + ex.Message, ex);
            }
        }
        private void MapearPropiedadesSeguro(dynamic origen, Transaccion destino)
        {
            if (origen == null || destino == null) return;

            try
            {
                Type tipoOrigen = origen.GetType();
                PropertyInfo[] propiedadesOrigen = tipoOrigen.GetProperties();

                foreach (PropertyInfo propOrigen in propiedadesOrigen)
                {
                    try
                    {
                        string nombrePropiedad = propOrigen.Name;
                        PropertyInfo propDestino = typeof(Transaccion).GetProperty(nombrePropiedad);

                        if (propDestino != null && propDestino.CanWrite)
                        {
                            object valor = propOrigen.GetValue(origen);
                            if (valor != null)
                            {
                                object valorConvertido = ConvertirValorSeguro(valor, propDestino.PropertyType);
                                propDestino.SetValue(destino, valorConvertido);
                            }
                        }
                        else
                        {
                            MapearPropiedadesEspeciales(nombrePropiedad, propOrigen.GetValue(origen), destino);
                        }
                    }
                    catch (Exception)
                    {
                      
                        continue; 
                    }
                }
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones($"Error al mapear propiedades generales en TransaccionesLN: {ex.Message}", ex);
            }
        }

       
        private void MapearPropiedadesEspeciales(string nombreOrigen, object valor, Transaccion destino)
        {
            if (valor == null || valor == DBNull.Value) return; 

            try
            {
                switch (nombreOrigen.ToLower())
                {
                    case "tipotransaccion":
                    case "tipoperacion": 
                        destino.TipoTransaccionNombre = valor.ToString();
                        break;
                    case "fechatransaccion":
                    case "fecha":
                        if (DateTime.TryParse(valor.ToString(), out DateTime fecha))
                            destino.FechaTransaccion = fecha;
                        break;
                    case "fechalog":
                        if (DateTime.TryParse(valor.ToString(), out DateTime fechaLog))
                            destino.FechaTransaccion = fechaLog;
                        break;
                    case "nombrepropietario": 
                    case "cliente": 
                    case "propietario":
                        destino.Cliente = valor.ToString();
                        break;
                    case "numerocuenta":
                        destino.NumeroCuenta = valor.ToString();
                        break;
                    case "monto":
                        if (decimal.TryParse(valor.ToString(), out decimal montoParsed))
                            destino.MontoTotal = montoParsed; 
                        break;
                    case "comision":
                        if (decimal.TryParse(valor.ToString(), out decimal comisionParsed))
                            destino.Comision = comisionParsed;
                        break;
                    case "monto_total": 
                    case "montototal":
                        if (decimal.TryParse(valor.ToString(), out decimal montoTotalParsed))
                            destino.MontoTotal = montoTotalParsed;
                        break;
                    case "estado":
                        destino.Estado = valor.ToString();
                        break;
                    case "descripcion":
                        destino.Descripcion = valor.ToString();
                        break;
                    case "id":
                        if (int.TryParse(valor.ToString(), out int idParsed))
                            destino.CuentaDestinoID = idParsed;
                        break;
                    case "transaccionid": 
                        if (int.TryParse(valor.ToString(), out int transaccionIdParsed))
                            destino.TransaccionID = transaccionIdParsed;
                        break;
                    case "cuentadestinoid": 
                        if (int.TryParse(valor.ToString(), out int cuentaDestinoIdParsed))
                            destino.CuentaDestinoID = cuentaDestinoIdParsed;
                        break;
                    case "numeroreferencia": 
                        destino.NumeroReferencia = valor.ToString();
                        break;
                    case "empleadoid": 
                        if (int.TryParse(valor.ToString(), out int empleadoIdParsed))
                            destino.EmpleadoID = empleadoIdParsed;
                        break;
                    case "sucursalid": 
                        if (int.TryParse(valor.ToString(), out int sucursalIdParsed))
                            destino.SucursalID = sucursalIdParsed;
                        break;
                       
                }
            }
            catch (Exception)
            {
              
            }
        }

        private object GetDefaultValue(Type tipo)
        {
            if (tipo.IsValueType)
                return Activator.CreateInstance(tipo);
            return null;
        }

        private object ConvertirValorSeguro(object valor, Type tipoDestino)
        {
            if (valor == null || valor == DBNull.Value) return GetDefaultValue(tipoDestino);

            try
            {
                Type tipoRealDestino = Nullable.GetUnderlyingType(tipoDestino) ?? tipoDestino;

                if (valor.GetType() == tipoRealDestino)
                {
                    return valor;
                }

                return Convert.ChangeType(valor, tipoRealDestino);
            }
            catch (InvalidCastException)
            {
                return GetDefaultValue(tipoDestino);
            }
            catch (FormatException)
            {
                return GetDefaultValue(tipoDestino);
            }
            catch (Exception)
            {
                return GetDefaultValue(tipoDestino);
            }
        }

        public decimal ConsultarSaldoCuenta(int cuentaID)
        {
            try
            {
                if (cuentaID <= 0)
                    throw new ArgumentException("El ID de cuenta debe ser mayor que 0");

                var resultadoSP = CuentaCD.ConsultarSaldo(cuentaID);

                if (resultadoSP != null)
                {
                    decimal saldo = ObtenerSaldoDesdeResultado(resultadoSP);
                    return saldo;
                }
                return 0m;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al consultar saldo de la cuenta: " + ex.Message, ex);
            }
        }

        private decimal ObtenerSaldoDesdeResultado(dynamic resultado)
        {
            try
            {
                Type tipo = resultado.GetType();
                var propiedades = tipo.GetProperties();

                string[] nombresPosibles = {
            "SaldoDisponible", "Saldo", "SaldoActual", "Balance",
            "SaldoCuenta", "MontoDisponible", "SaldoTotal"
        };

                foreach (string nombre in nombresPosibles)
                {
                    var propiedad = propiedades.FirstOrDefault(p =>
                        p.Name.Equals(nombre, StringComparison.OrdinalIgnoreCase));

                    if (propiedad != null)
                    {
                        var valor = propiedad.GetValue(resultado);
                        if (valor != null && valor != DBNull.Value)
                        {
                            if (decimal.TryParse(valor.ToString(), out decimal saldo))
                            {
                                return saldo;
                            }
                        }
                    }
                }

                var propiedadDecimal = propiedades.FirstOrDefault(p =>
                    p.PropertyType == typeof(decimal) ||
                    p.PropertyType == typeof(decimal?) ||
                    p.PropertyType == typeof(double) ||
                    p.PropertyType == typeof(float));

                if (propiedadDecimal != null)
                {
                    var valor = propiedadDecimal.GetValue(resultado);
                    if (valor != null && valor != DBNull.Value)
                    {
                        if (decimal.TryParse(valor.ToString(), out decimal saldo))
                        {
                            return saldo;
                        }
                    }
                }

                return 0m;
            }
            catch (Exception)
            {
                return 0m;
            }
        }

        public dynamic GenerarComprobanteTransaccion(int transaccionID)
        {
            try
            {
                if (transaccionID <= 0)
                    throw new ArgumentException("El ID de transacción debe ser mayor que 0");

                return TransaccionesCD.GenerarComprobante(transaccionID);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al generar comprobante: " + ex.Message, ex);
            }
        }

        public dynamic RealizarPagoServicios(int cuentaID, string tipoServicio, decimal monto,
                                             decimal comision, string descripcion, string numeroReferencia,
                                             int empleadoID, int sucursalID)
        {
            try
            {
                if (cuentaID <= 0) throw new ArgumentException("ID de cuenta inválido");
                if (string.IsNullOrEmpty(tipoServicio)) throw new ArgumentException("Tipo de servicio requerido");
                if (monto <= 0) throw new ArgumentException("Monto debe ser mayor que 0");
                if (empleadoID <= 0) throw new ArgumentException("ID de empleado inválido");
                if (sucursalID <= 0) throw new ArgumentException("ID de sucursal inválido");

                var validacionLimites = CuentaCD.ValidarLimitesDiarios(cuentaID, monto + comision, 4); 

                if (validacionLimites != null) 
                {
                  
                    var esValidoProperty = validacionLimites.GetType().GetProperty("EsValido"); 
                    if (esValidoProperty != null) //
                    {
                        bool esValido = (bool)esValidoProperty.GetValue(validacionLimites); 
                        if (!esValido) //
                        {
                            var mensajeProperty = validacionLimites.GetType().GetProperty("Mensaje"); 
                            string mensaje = mensajeProperty?.GetValue(validacionLimites)?.ToString() ?? "Límite excedido para el pago de servicios."; 
                            throw new InvalidOperationException(mensaje); 
                        }
                    }
                }
                return TransaccionesCD.PagoServicios(cuentaID, tipoServicio, monto, comision,
                                                     descripcion, numeroReferencia, empleadoID, sucursalID);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al procesar pago de servicios: " + ex.Message, ex);
            }
        }

        public dynamic ValidarLimitesTransaccion(int cuentaID, decimal montoTransaccion, int tipoTransaccionID)
        {
            try
            {
                if (cuentaID <= 0) throw new ArgumentException("ID de cuenta inválido");
                if (montoTransaccion <= 0) throw new ArgumentException("Monto debe ser mayor que 0");
                if (tipoTransaccionID <= 0) throw new ArgumentException("Tipo de transacción inválido");

               
                return CuentaCD.ValidarLimitesDiarios(cuentaID, montoTransaccion, tipoTransaccionID);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al validar límites de transacción: " + ex.Message, ex);
            }
        }

        public List<Transaccion> ConsultarHistorialTransacciones(int cuentaID, DateTime? fechaDesde = null,
                                                                 DateTime? fechaHasta = null, int limite = 100)
        {
            try
            {
                if (cuentaID <= 0)
                    throw new ArgumentException("El ID de cuenta debe ser mayor que 0 para consultar el historial.");

                var datosRaw = TransaccionesCD.ConsultarHistorialTransacciones(cuentaID, fechaDesde, fechaHasta, limite);

                if (datosRaw == null)
                {
                    return new List<Transaccion>();
                }

                var transacciones = new List<Transaccion>();
                foreach (var item in datosRaw)
                {
                    if (item != null)
                    {
                        var transaccion = new Transaccion();
                        MapearPropiedadesSeguro(item, transaccion);
                        transacciones.Add(transaccion);
                    }
                }
                return transacciones;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al consultar el historial de transacciones: " + ex.Message, ex);
            }
        }
        public List<dynamic> ObtenerEmpleados()
        {
            using (var DB = new Datos.SistemaBancarioDataContext())
            {
                return DB.Empleado
                    .Where(e => e.Activo == true)
                    .Select(e => new {
                        e.EmpleadoID,
                        Nombre = e.Nombre + " " + e.Apellido
                    })
                    .ToList<dynamic>();
            }
        }

        public List<dynamic> ObtenerSucursales()
        {
            using (var DB = new Datos.SistemaBancarioDataContext())
            {
                return DB.Sucursal
                    .Where(s => s.Activa == true)
                    .Select(s => new { s.SucursalID, s.Nombre })
                    .ToList<dynamic>();
            }
        }
        public List<dynamic> ObtenerCuentas()
        {
            {
                try
                {
                  
                    var cuentasRaw = CuentaCD.ListarCuentaFiltro(""); 

                    if (cuentasRaw == null)
                        return new List<dynamic>();

                    var cuentas = new List<dynamic>();
                    foreach (var cuenta in cuentasRaw)
                    {
                        if (cuenta != null)
                        {
                            var cuentaInfo = new
                            {
                                CuentaID = (int)cuenta.CuentaID, 
                                NumeroCuenta = cuenta.NumeroCuenta?.ToString(), 
                                Cliente = cuenta.ClienteID, 
                                Saldo = (decimal)cuenta.Saldo,
                                SaldoDisponible = (decimal)cuenta.SaldoDisponible,
                                Estado = cuenta.Estado?.ToString()
                            };
                            cuentas.Add(cuentaInfo);
                        }
                    }
                    return cuentas;
                }
                catch (Exception ex)
                {
                    throw new LogicaExcepciones("Error al obtener las cuentas: " + ex.Message, ex);
                }
            }
        }

        public dynamic ObtenerCuentaPorNumero(string numeroCuenta)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numeroCuenta))
                    throw new ArgumentException("El número de cuenta no puede estar vacío");

                return CuentaCD.ObtenerCuentaPorNumero(numeroCuenta);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al buscar la cuenta: " + ex.Message, ex);
            }
        }
    }
}