using Datos;
using Datos.Prestamos;
using Entidades.Prestamos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using PagoPrestamo = Entidades.Prestamos.PagoPrestamo;

namespace Logica.Prestamos
{
    public class PagoPrestamoLN
    {
        public List<PagoPrestamo> ListarCuotasPorPrestamo(int prestamoID)
        {
            try
            {
                if (prestamoID <= 0)
                    throw new ArgumentException("ID de préstamo inválido");

                return PagoPrestamoCD.ListarCuotasPorPrestamo(prestamoID);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar cuotas del préstamo: " + ex.Message, ex);
            }
        }

        public List<PagoPrestamo> ListarTodasLasCuotas()
        {
            List<PagoPrestamo> lista = new List<PagoPrestamo>();

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string query = @"SELECT PagoID, PrestamoID, NumeroCuota, FechaVencimiento, 
                                    MontoCapital, MontoInteres, MontoTotal, FechaPago, 
                                    MontoPagado, Estado, DiasVencimiento, MoraAcumulada
                                    FROM PagoPrestamo
                                    ORDER BY FechaVencimiento DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new PagoPrestamo
                            {
                                PagoID = dr.IsDBNull(0) ? 0 : dr.GetInt32(0),
                                PrestamoID = dr.IsDBNull(1) ? 0 : dr.GetInt32(1),
                                NumeroCuota = dr.IsDBNull(2) ? 0 : dr.GetInt32(2),
                                FechaVencimiento = dr.IsDBNull(3) ? DateTime.Now : dr.GetDateTime(3),
                                MontoCapital = dr.IsDBNull(4) ? 0 : dr.GetDecimal(4),
                                MontoInteres = dr.IsDBNull(5) ? 0 : dr.GetDecimal(5),
                                MontoTotal = dr.IsDBNull(6) ? 0 : dr.GetDecimal(6),
                                FechaPago = dr.IsDBNull(7) ? (DateTime?)null : dr.GetDateTime(7),
                                MontoPagado = dr.IsDBNull(8) ? 0 : dr.GetDecimal(8),
                                Estado = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                DiasVencimiento = dr.IsDBNull(10) ? 0 : dr.GetInt32(10),
                                MoraAcumulada = dr.IsDBNull(11) ? 0 : dr.GetDecimal(11)
                            });
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return lista;
        }
    
     public PagoPrestamo ObtenerCuotaPorID(int pagoID)
        {
            try
            {
                if (pagoID <= 0)
                    throw new ArgumentException("ID de cuota inválido");

                return PagoPrestamoCD.ObtenerCuotaPorID(pagoID);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al obtener cuota: " + ex.Message, ex);
            }
        }
       

        public bool InsertarCuota(Entidades.Prestamos.PagoPrestamo cuota)
        {
            try
            {
                ValidarCuota(cuota);
                PagoPrestamoCD.InsertarCuota(cuota);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al insertar cuota: " + ex.Message, ex);
            }
        }

        public bool PagarCuota(int pagoID, int cuentaOrigenID, decimal montoPagado, DateTime fechaPago)
        {
            try
            {
                if (pagoID <= 0) throw new ArgumentException("ID de cuota inválido");
                if (montoPagado <= 0) throw new ArgumentException("Monto inválido");
                if (cuentaOrigenID <= 0) throw new ArgumentException("ID de cuenta inválido");

                PagoPrestamoCD.PagarCuota(pagoID, cuentaOrigenID, montoPagado, fechaPago);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al pagar cuota: " + ex.Message, ex);
            }
        }

        public bool ActualizarCuota(PagoPrestamo cuota)
        {
            try
            {
                ValidarCuota(cuota);
                PagoPrestamoCD.ActualizarCuota(cuota);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al actualizar cuota: " + ex.Message, ex);
            }
        }

        public bool EliminarCuota(int pagoID)
        {
            try
            {
                if (pagoID <= 0)
                    throw new ArgumentException("ID de cuota inválido");

                PagoPrestamoCD.EliminarCuota(pagoID);
                return true;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al eliminar cuota: " + ex.Message, ex);
            }
        }

        public List<PagoPrestamo> ListarCuotasVencidas(int? prestamoID = null)
        {
            try
            {
                return PagoPrestamoCD.ListarCuotasVencidas(prestamoID);
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar cuotas vencidas: " + ex.Message, ex);
            }
        }

        private void ValidarCuota(PagoPrestamo cuota)
        {
            if (cuota.PrestamoID <= 0)
                throw new ArgumentException("ID de préstamo inválido");
            if (cuota.NumeroCuota <= 0)
                throw new ArgumentException("Número de cuota inválido");
            if (cuota.MontoCapital < 0)
                throw new ArgumentException("Monto de capital inválido");
            if (cuota.MontoInteres < 0)
                throw new ArgumentException("Monto de interés inválido");
        }
    }
}