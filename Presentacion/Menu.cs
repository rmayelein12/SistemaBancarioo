using Presentacion.cuenta;

using Presentacion.Transacciones;
using Presentacion.usuarios;
using Presentacion.Usuarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tu.Namespace.Formularios;

namespace Presentacion
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void tipoTransaccionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAdmin_TipoTransaccion frm = new FrmAdmin_TipoTransaccion();
            frm.Visible = true;
        }

        private void cuentaToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Frm_GestionCuentas frm = new Frm_GestionCuentas();
            frm.Visible = true;
        }

        private void sucursalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAdmin_Sucursal frm = new FrmAdmin_Sucursal();
            frm.Visible = true;
        }

        private void transaccionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAdminTransacciones frm = new FrmAdminTransacciones();
            frm.Visible = true;
        }

        private void beneficiciarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdminBeneficiario frm = new frmAdminBeneficiario();
            frm.Visible = true;
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdminCliente frm = new frmAdminCliente();
            frm.Visible = true;
        }

        private void empleadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdminEmpleado frm = new frmAdminEmpleado();
            frm.Visible = true;
        }

        private void servicioPagoToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void servicioPagoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
          //  Frm_ServicioPago frm = new Frm_ServicioPago();
           
        }

        private void tipoCuenatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_TipoCuenta frm = new Frm_TipoCuenta();
            frm.Visible = true;
        }
    }
}
