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
    public partial class frmAltaSocio : Form
    {
        private clsSocios socios = new clsSocios();
        private DataSet barrios;
        private DataSet actividades;
        public frmAltaSocio()
        {
            InitializeComponent();
        }

        private void frmAltaSocio_Load(object sender, EventArgs e)
        {
            barrios = socios.Listar("Barrio");
            actividades = socios.Listar("Actividad");

            cbxBarrio.Items.Clear();
            cbxActividad.Items.Clear();

            for (int i = 0; i < barrios.Tables["Barrio"].Rows.Count; i++)
            {
                cbxBarrio.Items.Add(
                    barrios.Tables["Barrio"].Rows[i]["Nombre"].ToString());
            }

            for (int i = 0; i < actividades.Tables["Actividad"].Rows.Count; i++)
            {
                cbxActividad.Items.Add(
                    actividades.Tables["Actividad"].Rows[i]["Nombre"].ToString());
            }

            cbxBarrio.SelectedIndex = -1;
            cbxActividad.SelectedIndex = -1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string direccion = txtDireccion.Text.Trim();

            if (txtDni.Text.Trim() == "" || nombre == "" ||
                direccion == "" || txtDeuda.Text.Trim() == "")
            {
                MessageBox.Show("Completá el DNI, el nombre, la dirección y la deuda.");
                return;
            }

            if (cbxBarrio.SelectedIndex == -1 || cbxActividad.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccioná el barrio y la actividad.");
                return;
            }

            int dni;
            decimal deuda;

            try
            {
                dni = Convert.ToInt32(txtDni.Text);
                deuda = Convert.ToDecimal(txtDeuda.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Ingresá un DNI entero y una deuda válida.");
                return;
            }

            if (dni <= 0 || deuda < 0)
            {
                MessageBox.Show("Ingresá un DNI mayor que cero y una deuda de cero o más.");
                return;
            }

            int idBarrio = Convert.ToInt32(
                barrios.Tables["Barrio"].Rows[cbxBarrio.SelectedIndex]["idBarrio"]);

            int idActividad = Convert.ToInt32(
                actividades.Tables["Actividad"].Rows[cbxActividad.SelectedIndex]["idActividad"]);

            try
            {
                bool guardado = socios.AgregarSocio(
                    dni, nombre, direccion, idBarrio, idActividad, deuda);

                if (guardado == false)
                {
                    MessageBox.Show("Ya existe un socio con ese DNI.");
                    txtDni.Focus();
                    return;
                }

                MessageBox.Show("Socio guardado correctamente.");

                txtDni.Clear();
                txtNombre.Clear();
                txtDireccion.Clear();
                txtDeuda.Text = "0";
                cbxBarrio.SelectedIndex = -1;
                cbxActividad.SelectedIndex = -1;
                txtDni.Focus();
            }
            catch (Exception error)
            {
                MessageBox.Show("No se pudo guardar el socio. " + error.Message);
            }
        }
    }
}
    

