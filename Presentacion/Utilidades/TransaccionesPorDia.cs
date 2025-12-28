using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentacion.Utilidades
{
    public class TransaccionesPorDia
    {
        public DateTime Fecha { get; set; }
        public int Cantidad { get; set; }
        public decimal MontoTotal { get; set; }
    }
}