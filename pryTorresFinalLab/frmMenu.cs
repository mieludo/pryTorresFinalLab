using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTorresFinalLab
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mnuAgregarSocio_Click(object sender, EventArgs e)
        {
            frmAltaSocio formulario = new frmAltaSocio();
            formulario.ShowDialog();
            formulario.Dispose();
        }

        private void mnuBuscarSocio_Click(object sender, EventArgs e)
        {
            frmBuscarSocio formulario = new frmBuscarSocio();
            formulario.ShowDialog();
            formulario.Dispose();
        }

        private void mnuConsultaSocio_Click(object sender, EventArgs e)
        {
            frmConsultaSocio formulario = new frmConsultaSocio();
            formulario.ShowDialog();
            formulario.Dispose();
        }

        private void mnuListadoSocios_Click(object sender, EventArgs e)
        {
            frmListadoSocios formulario = new frmListadoSocios();
            formulario.ShowDialog();
            formulario.Dispose();
        }

        private void mnuListadoDeudores_Click(object sender, EventArgs e)
        {
            frmListadoDeudores formulario = new frmListadoDeudores();
            formulario.ShowDialog();
            formulario.Dispose();
        }

        private void mnuListadoActividad_Click(object sender, EventArgs e)
        {
            frmListadoActividad formulario = new frmListadoActividad();
            formulario.ShowDialog();
            formulario.Dispose();
        }

        private void mnuListadoBarrio_Click(object sender, EventArgs e)
        {
            frmListadoBarrio formulario = new frmListadoBarrio();
            formulario.ShowDialog();
            formulario.Dispose();
        }
    }
}
