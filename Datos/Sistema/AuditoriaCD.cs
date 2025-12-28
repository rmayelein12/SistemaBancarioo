using System;
using System.Collections.Generic;
using System.Linq;
using Entidades.Sistema;

namespace Datos.Sistema
{
    public class AuditoriaCD
    {
       
        public static void InsertarAuditoria(Entidades.Sistema.Auditoria auditoria)
        {
            using (var DB = new SistemaBancarioDataContext())
            {
                DB.CP_InsertarAuditoria(
                    auditoria.TablaAfectada,
                    auditoria.Operacion,
                    auditoria.UsuarioSistema,
                    auditoria.EmpleadoID,
                    auditoria.FechaOperacion ?? DateTime.Now, 
                    auditoria.ValoresAnteriores,
                    auditoria.ValoresNuevos,
                    auditoria.DireccionIP,
                    auditoria.Observaciones
                );
             
            }
        }

     
        public static List<Entidades.Sistema.Auditoria> ListarAuditoriaFiltro(string valorBusqueda, DateTime? fechaInicio, DateTime? fechaFin)
        {
            List<Entidades.Sistema.Auditoria> lista = new List<Entidades.Sistema.Auditoria>();

            using (var DB = new SistemaBancarioDataContext())
            {
                var resultado = DB.CP_ListarAuditoria_Filtro(valorBusqueda, fechaInicio, fechaFin);
                foreach (var item in resultado)
                {
                    lista.Add(new Entidades.Sistema.Auditoria
                    {
                        AuditoriaID = item.AuditoriaID,
                        TablaAfectada = item.TablaAfectada,
                        Operacion = item.Operacion,
                        UsuarioSistema = item.UsuarioSistema,
                        EmpleadoID = item.EmpleadoID,
                        FechaOperacion = item.FechaOperacion,
                        ValoresAnteriores = item.ValoresAnteriores,
                        ValoresNuevos = item.ValoresNuevos,
                        DireccionIP = item.DireccionIP,
                        Observaciones = item.Observaciones
                    });
                }
            }

            return lista;
        }
    }
}