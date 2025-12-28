using System;
using System.Collections.Generic;
using Datos;
using Datos.Sistema;
using Entidades.Sistema;

namespace Logica.Sistema
{
    public class AuditoriaLN
    {
        
        public bool RegistrarAuditoria(Entidades.Sistema.Auditoria auditoria)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(auditoria.TablaAfectada))
                {
                    throw new LogicaExcepciones("El campo 'Tabla Afectada' es obligatorio.");
                }

                if (string.IsNullOrWhiteSpace(auditoria.Operacion))
                {
                    throw new LogicaExcepciones("El campo 'Operación' es obligatorio.");
                }

                if (auditoria.FechaOperacion == null)
                {
                    auditoria.FechaOperacion = DateTime.Now;
                }

                AuditoriaCD.InsertarAuditoria(auditoria);
                return true;
            }
            catch (LogicaExcepciones)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al registrar auditoría: " + ex.Message, ex);
            }
        }

      
        public List<Entidades.Sistema.Auditoria> ShowAuditoria(string valorBusqueda, DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                if (fechaInicio.HasValue && fechaFin.HasValue && fechaFin < fechaInicio)
                {
                    throw new LogicaExcepciones("La fecha fin no puede ser menor a la fecha inicio.");
                }

                return AuditoriaCD.ListarAuditoriaFiltro(valorBusqueda, fechaInicio, fechaFin);
            }
            catch (LogicaExcepciones)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new LogicaExcepciones("Error al listar registros de auditoría: " + ex.Message, ex);
            }
        }

       
    }
}