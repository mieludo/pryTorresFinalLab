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
    public partial class frmListadoBarrio : Form
    {
        private clsSocios socios = new clsSocios();
        private clsReportes reportes = new clsReportes();
        private DataSet barrios;
        private DataSet datosListado;
        public frmListadoBarrio()
        {
            InitializeComponent();
        }

        private void frmListadoBarrio_Load(object sender, EventArgs e)
        {
            LimpiarListado();

            try
            {
                barrios = socios.Listar("Barrio");
                cbxBarrio.Items.Clear();

                for (int i = 0; i < barrios.Tables["Barrio"].Rows.Count; i++)
                {
                    cbxBarrio.Items.Add(
                        barrios.Tables["Barrio"].Rows[i]["Nombre"].ToString());
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("No se pudieron cargar los barrios. " + error.Message);
            }
        }

        private void LimpiarListado()
        {
            dgvSocios.Rows.Clear();
            datosListado = null;

            lblCantidad.Text = "Cantidad de clientes: -";
            lblTotal.Text = "Deuda total: -";

            btnImprimir.Enabled = false;
            btnExportar.Enabled = false;
        }

        private void cbxBarrio_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimpiarListado();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            LimpiarListado();

            if (cbxBarrio.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccioná un barrio.");
                return;
            }

            try
            {
                int posicion = cbxBarrio.SelectedIndex;
                int idBarrio = Convert.ToInt32(
                    barrios.Tables["Barrio"].Rows[posicion]["idBarrio"]);

                DataSet datos = socios.ListarPorBarrio(idBarrio);
                reportes.CalcularEstadisticas(datos);

                lblCantidad.Text = "Cantidad de clientes: " + reportes.Cantidad;
                lblTotal.Text = "Deuda total: " + reportes.Total.ToString("0.00##");

                if (reportes.Cantidad == 0)
                {
                    MessageBox.Show("No hay socios para ese barrio.");
                    return;
                }

                for (int i = 0; i < reportes.Cantidad; i++)
                {
                    string dni = datos.Tables["Socio"].Rows[i]["IdSocio"].ToString();
                    string nombre = datos.Tables["Socio"].Rows[i]["Nombre"].ToString();
                    string deuda = reportes.LeerDeuda(datos, i).ToString("0.00##");

                    dgvSocios.Rows.Add(dni, nombre, deuda);
                }

                datosListado = datos;
                btnImprimir.Enabled = true;
                btnExportar.Enabled = true;
            }
            catch (Exception error)
            {
                LimpiarListado();
                MessageBox.Show("No se pudo cargar el listado. " + error.Message);
            }
        }

        private string[] ObtenerResultados()
        {
            string[] resultados =
            {
                "Barrio: " + cbxBarrio.Text,
                lblCantidad.Text,
                lblTotal.Text
            };

            return resultados;
        
    }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                if (dlgImprimir.ShowDialog() == DialogResult.OK)
                {
                    pdSocios.Print();
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("No se pudo imprimir el listado. " + error.Message);
            }
        }

        private void pdSocios_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            reportes.ReiniciarImpresion();
        }

        private void pdSocios_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            reportes.ImprimirPagina(e, datosListado, Text, ObtenerResultados());
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dlgExportar.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    reportes.ExportarCsv(dlgExportar.FileName, datosListado,
                                         ObtenerResultados());

                    MessageBox.Show("Listado exportado correctamente.");
                }
                catch (Exception error)
                {
                    MessageBox.Show("No se pudo exportar el listado. " + error.Message);
                }
            }
        }
    }
}
