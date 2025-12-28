using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Transacciones
{
    public class ServicioPago
    {
        private int id;
        private string nombreServicio;
        private string categoria;
        private string empresa;
        private string codigoservicio;
        private decimal comisin;
        private bool activo;

        public int Id { get => id; set => id = value; }
        public string NombreServicio { get => nombreServicio; set => nombreServicio = value; }
        public string Categoria { get => categoria; set => categoria = value; }
        public string Empresa { get => empresa; set => empresa = value; }
        public string Codigoservicio { get => codigoservicio; set => codigoservicio = value; }
        public decimal Comisin { get => comisin; set => comisin = value; }
        public bool Activo { get => activo; set => activo = value; }

        public ServicioPago(int id, string nombreServicio, string categoria,
            string empresa, string codigoservicio, decimal comisin, bool activo)
        {
            this.Id = id;
            this.NombreServicio = nombreServicio;
            this.Categoria = categoria;
            this.Empresa = empresa;
            this.Codigoservicio = codigoservicio;
            this.Comisin = comisin;
            this.Activo = activo;
        }
        public ServicioPago()
        {
        }
    }
}
