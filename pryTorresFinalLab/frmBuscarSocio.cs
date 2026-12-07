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
    public partial class frmBuscarSocio : Form
    {
        private clsSocios socios = new clsSocios();
        private DataSet barrios;
        private DataSet actividades;
        public frmBuscarSocio()
        {
            InitializeComponent();
        }

        private void frmBuscarSocio_Load(object sender, EventArgs e)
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

            LimpiarDatos();
        }

        private void LimpiarDatos()
        {
            txtDni.Clear();
            txtNombre.Clear();
            txtDireccion.Clear();
            txtDeuda.Clear();
            cbxBarrio.SelectedIndex = -1;
            cbxActividad.SelectedIndex = -1;
            gbDatos.Enabled = false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            LimpiarDatos();

            int dni;

            try
            {
                dni = Convert.ToInt32(txtBuscarDni.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Ingresá un DNI entero.");
                txtBuscarDni.Focus();
                return;
            }

            if (dni <= 0)
            {
                MessageBox.Show("El DNI debe ser mayor que cero.");
                txtBuscarDni.Focus();
                return;
            }

            try
            {
                DataSet datos = socios.Listar("Socio");
                int posicion = socios.BuscarSocio(datos, dni);

                if (posicion == -1)
                {
                    MessageBox.Show("No se encontró un socio con ese DNI.");
                    return;
                }

                txtDni.Text = datos.Tables["Socio"].Rows[posicion]["IdSocio"].ToString();
                txtNombre.Text = datos.Tables["Socio"].Rows[posicion]["Nombre"].ToString();
                txtDireccion.Text = datos.Tables["Socio"].Rows[posicion]["Direccion"].ToString();
                txtDeuda.Text = datos.Tables["Socio"].Rows[posicion]["Deuda"].ToString();

                string idBarrio =
                    datos.Tables["Socio"].Rows[posicion]["idBarrio"].ToString();

                string idActividad =
                    datos.Tables["Socio"].Rows[posicion]["idActividad"].ToString();

                for (int i = 0; i < barrios.Tables["Barrio"].Rows.Count; i++)
                {
                    if (barrios.Tables["Barrio"].Rows[i]["idBarrio"].ToString() == idBarrio)
                    {
                        cbxBarrio.SelectedIndex = i;
                        break;
                    }
                }

                for (int i = 0; i < actividades.Tables["Actividad"].Rows.Count; i++)
                {
                    if (actividades.Tables["Actividad"].Rows[i]["idActividad"].ToString() == idActividad)
                    {
                        cbxActividad.SelectedIndex = i;
                        break;
                    }
                }

                gbDatos.Enabled = true;
            }
            catch (Exception error)
            {
                LimpiarDatos();
                MessageBox.Show("No se pudo buscar el socio. " + error.Message);
            }
        }

        private void txtDni_TextChanged(object sender, EventArgs e)
        {
            LimpiarDatos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string direccion = txtDireccion.Text.Trim();

            if (nombre == "" || direccion == "" || txtDeuda.Text.Trim() == "")
            {
                MessageBox.Show("Completá el nombre, la dirección y la deuda.");
                return;
            }

            if (cbxBarrio.SelectedIndex == -1 || cbxActividad.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccioná el barrio y la actividad.");
                return;
            }

            decimal deuda;

            try
            {
                deuda = Convert.ToDecimal(txtDeuda.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Ingresá una deuda válida.");
                txtDeuda.Focus();
                return;
            }

            if (deuda < 0)
            {
                MessageBox.Show("La deuda debe ser cero o mayor.");
                return;
            }

            int dni = Convert.ToInt32(txtDni.Text);

            int idBarrio = Convert.ToInt32(
                barrios.Tables["Barrio"].Rows[cbxBarrio.SelectedIndex]["idBarrio"]);

            int idActividad = Convert.ToInt32(
                actividades.Tables["Actividad"].Rows[cbxActividad.SelectedIndex]["idActividad"]);

            try
            {
                bool modificado = socios.ModificarSocio(
                    dni, nombre, direccion, idBarrio, idActividad, deuda);

                if (modificado == true)
                {
                    MessageBox.Show("Socio modificado correctamente.");
                }
                else
                {
                    LimpiarDatos();
                    MessageBox.Show("No se pudo aplicar la modificación.");
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("No se pudo modificar el socio. " + error.Message);
            }
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            int dni = Convert.ToInt32(txtDni.Text);

            DialogResult respuesta = MessageBox.Show(
                "¿Querés dar de baja al socio con DNI " + dni + "?",
                "Confirmar baja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    bool eliminado = socios.DarDeBajaSocio(dni);

                    LimpiarDatos();
                    txtBuscarDni.Clear();
                    txtBuscarDni.Focus();

                    if (eliminado == true)
                    {
                        MessageBox.Show("Socio dado de baja.");
                    }
                    else
                    {
                        MessageBox.Show("El socio ya no está en la base.");
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show("No se pudo dar de baja al socio. " + error.Message);
                }
            }
        }
    }
    }

