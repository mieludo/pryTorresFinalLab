using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;

namespace pryTorresFinalLab
{
    internal class clsReportes
    {
        public int Cantidad { get; private set; }
        public decimal Mayor { get; private set; }
        public decimal Menor { get; private set; }
        public decimal Promedio { get; private set; }
        public decimal Total { get; private set; }

        private int filaImpresion;

        public decimal LeerDeuda(DataSet datos, int posicion)
        {
            if (datos.Tables["Socio"].Rows[posicion]["Deuda"] == DBNull.Value)
            {
                return 0;
            }

            return Convert.ToDecimal(datos.Tables["Socio"].Rows[posicion]["Deuda"]);
        }

        public void CalcularEstadisticas(DataSet datos)
        {
            Cantidad = datos.Tables["Socio"].Rows.Count;
            Mayor = 0;
            Menor = 0;
            Promedio = 0;
            Total = 0;

            if (Cantidad == 0)
            {
                return;
            }

            Mayor = LeerDeuda(datos, 0);
            Menor = Mayor;

            for (int i = 0; i < Cantidad; i++)
            {
                decimal deuda = LeerDeuda(datos, i);
                Total = Total + deuda;

                if (deuda > Mayor)
                {
                    Mayor = deuda;
                }

                if (deuda < Menor)
                {
                    Menor = deuda;
                }
            }

            Promedio = Total / Cantidad;
        }

        public void ReiniciarImpresion()
        {
            filaImpresion = 0;
        }

        public void ImprimirPagina(PrintPageEventArgs e, DataSet datos,
                                   string titulo, string[] resultados)
        {
            Font letra = SystemFonts.DefaultFont;
            int x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            int ancho = e.MarginBounds.Width;
            int limite = e.MarginBounds.Bottom - resultados.Length * 20 - 10;

            e.Graphics.DrawString(titulo, letra, Brushes.Black, x, y);
            y = y + 25;
            e.Graphics.DrawString("DNI - Nombre - Deuda", letra, Brushes.Black, x, y);
            y = y + 20;

            int cantidad = datos.Tables["Socio"].Rows.Count;
            int primeraFila = filaImpresion;

            while (filaImpresion < cantidad)
            {
                string dni = datos.Tables["Socio"].Rows[filaImpresion]["IdSocio"].ToString();
                string nombre = datos.Tables["Socio"].Rows[filaImpresion]["Nombre"].ToString();
                string deuda = LeerDeuda(datos, filaImpresion).ToString("0.00##");
                string linea = dni + " - " + nombre + " - " + deuda;

                float alto = e.Graphics.MeasureString(linea, letra, ancho).Height + 4;

                if (y + alto > limite)
                {
                    break;
                }

                e.Graphics.DrawString(linea, letra, Brushes.Black,
                    new RectangleF(x, y, ancho, alto));

                y = y + alto;
                filaImpresion++;
            }

            if (filaImpresion == primeraFila && filaImpresion < cantidad)
            {
                e.Cancel = true;
                return;
            }

            e.HasMorePages = filaImpresion < cantidad;

            if (e.HasMorePages == false)
            {
                y = y + 10;

                for (int i = 0; i < resultados.Length; i++)
                {
                    e.Graphics.DrawString(resultados[i], letra, Brushes.Black, x, y);
                    y = y + 20;
                }
            }
        }

        public void ExportarCsv(string ruta, DataSet datos, string[] resultados)
        {
            using (StreamWriter archivo = new StreamWriter(ruta, false, Encoding.UTF8))
            {
                archivo.WriteLine("DNI;Nombre;Deuda");

                for (int i = 0; i < datos.Tables["Socio"].Rows.Count; i++)
                {
                    string dni = datos.Tables["Socio"].Rows[i]["IdSocio"].ToString();
                    string nombre = datos.Tables["Socio"].Rows[i]["Nombre"].ToString();
                    string deuda = LeerDeuda(datos, i).ToString("0.00##");

                    archivo.Write(dni + ";");
                    archivo.Write('"');

                    for (int j = 0; j < nombre.Length; j++)
                    {
                        if (nombre[j] == '"')
                        {
                            archivo.Write('"');
                        }

                        archivo.Write(nombre[j]);
                    }

                    archivo.Write('"');
                    archivo.WriteLine(";" + deuda);
                }

                archivo.WriteLine();

                for (int i = 0; i < resultados.Length; i++)
                {
                    archivo.WriteLine(resultados[i]);
                }
            }
        }
    }
}