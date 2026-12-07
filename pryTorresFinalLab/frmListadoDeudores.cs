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
    public partial class frmListadoDeudores : Form
    {
        private clsSocios socios = new clsSocios();
        private clsReportes reportes = new clsReportes();
        private DataSet datosListado;
        public frmListadoDeudores()
        {
            InitializeComponent();
        }

        private void frmListadoDeudores_Load(object sender, EventArgs e)
        {

        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            dgvSocios.Rows.Clear();
            datosListado = null;

            lblMayor.Text = "Deuda mayor: -";
            lblMenor.Text = "Deuda menor: -";
            lblPromedio.Text = "Deuda promedio: -";
            lblTotal.Text = "Deuda total: -";

            btnImprimir.Enabled = false;
            btnExportar.Enabled = false;

            try
            {
                DataSet datos = socios.ListarDeudores();
                reportes.CalcularEstadisticas(datos);

                if (reportes.Cantidad == 0)
                {
                    MessageBox.Show("No hay socios deudores para listar.");
                    return;
                }

                for (int i = 0; i < reportes.Cantidad; i++)
                {
                    string dni = datos.Tables["Socio"].Rows[i]["IdSocio"].ToString();
                    string nombre = datos.Tables["Socio"].Rows[i]["Nombre"].ToString();
                    string deuda = reportes.LeerDeuda(datos, i).ToString("0.00##");

                    dgvSocios.Rows.Add(dni, nombre, deuda);
                }

                lblMayor.Text = "Deuda mayor: " + reportes.Mayor.ToString("0.00##");
                lblMenor.Text = "Deuda menor: " + reportes.Menor.ToString("0.00##");
                lblPromedio.Text = "Deuda promedio: " + reportes.Promedio.ToString("0.00##");
                lblTotal.Text = "Deuda total: " + reportes.Total.ToString("0.00##");

                datosListado = datos;
                btnImprimir.Enabled = true;
                btnExportar.Enabled = true;
            }
            catch (Exception error)
            {
                dgvSocios.Rows.Clear();
                MessageBox.Show("No se pudo cargar el listado. " + error.Message);
            }
        }

        private string[] ObtenerResultados()
        {
            string[] resultados =
            {
                lblMayor.Text,
                lblMenor.Text,
                lblPromedio.Text,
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

        private void pdSocios_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            reportes.ImprimirPagina(e, datosListado, Text, ObtenerResultados());
        }

        private void pdSocios_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            reportes.ReiniciarImpresion();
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
