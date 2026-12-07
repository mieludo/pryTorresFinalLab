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
    public partial class frmConsultaSocio : Form
    {
        private clsSocios socios = new clsSocios();
        private DataSet datos;
        public frmConsultaSocio()
        {
            InitializeComponent();
        }

        private void frmConsultaSocio_Load(object sender, EventArgs e)
        {
            try
            {
                datos = socios.ListarSociosParaConsulta();

                cbxSocio.Items.Clear();

                for (int i = 0; i < datos.Tables["Socio"].Rows.Count; i++)
                {
                    string nombre = datos.Tables["Socio"].Rows[i]["Nombre"].ToString();
                    string dni = datos.Tables["Socio"].Rows[i]["IdSocio"].ToString();

                    cbxSocio.Items.Add(nombre + " - DNI " + dni);
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("No se pudieron cargar los socios. " + error.Message);
            }
        }

        private void cbxSocio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (datos == null || cbxSocio.SelectedIndex == -1)
            {
                return;
            }

            int indice = cbxSocio.SelectedIndex;
            int dni = Convert.ToInt32(datos.Tables["Socio"].Rows[indice]["IdSocio"]);
            int posicion = socios.BuscarSocio(datos, dni);

            if (posicion == -1)
            {
                return;
            }

            lblValorDni.Text = datos.Tables["Socio"].Rows[posicion]["IdSocio"].ToString();
            lblValorDomicilio.Text = datos.Tables["Socio"].Rows[posicion]["Direccion"].ToString();
            lblValorBarrio.Text = datos.Tables["Socio"].Rows[posicion]["NombreBarrio"].ToString();
            lblValorActividad.Text = datos.Tables["Socio"].Rows[posicion]["NombreActividad"].ToString();
            lblValorDeuda.Text = datos.Tables["Socio"].Rows[posicion]["Deuda"].ToString();
        }
    }

    }

