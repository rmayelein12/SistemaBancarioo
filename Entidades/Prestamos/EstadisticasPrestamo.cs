using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    namespace Entidades.Prestamos
    {
        public class EstadisticasPrestamo
        {
            public int TotalPrestamos { get; set; }
            public int Pendientes { get; set; }
            public int Aprobados { get; set; }
            public decimal MontoTotal { get; set; }

            public EstadisticasPrestamo()
            {
                TotalPrestamos = 0;
                Pendientes = 0;
                Aprobados = 0;
                MontoTotal = 0;
            }
        }
    }