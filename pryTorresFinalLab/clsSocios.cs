using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OleDb;

namespace pryTorresFinalLab
{
    internal class clsSocios
    {
        private string cadenaConexion = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=..\\..\\BD_Clientes.mdb;";

        private string consultaSocios =
            "SELECT [IdSocio], [Nombre], [Direccion], [idBarrio], " +
            "[idActividad], [Deuda] FROM [Socio]";

        public DataSet Listar(string tabla)
        {
            DataSet ds = new DataSet();

            using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
            using (OleDbCommand comando = new OleDbCommand(tabla, conexion))
            {
                comando.CommandType = CommandType.TableDirect;

                using (OleDbDataAdapter adaptador = new OleDbDataAdapter(comando))
                {
                    conexion.Open();
                    adaptador.Fill(ds, tabla);
                }
            }

            return ds;
        }
        public DataSet ListarSociosParaConsulta()
        {
            string consulta =
                "SELECT S.[IdSocio], S.[Nombre], S.[Direccion], S.[Deuda], " +
                "B.[Nombre] AS [NombreBarrio], A.[Nombre] AS [NombreActividad] " +
                "FROM ([Socio] AS S LEFT JOIN [Barrio] AS B " +
                "ON S.[idBarrio] = B.[idBarrio]) " +
                "LEFT JOIN [Actividad] AS A ON S.[idActividad] = A.[idActividad] " +
                "ORDER BY S.[Nombre], S.[IdSocio]";

            DataSet ds = new DataSet();

            using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
            using (OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion))
            {
                conexion.Open();
                adaptador.Fill(ds, "Socio");
            }

            return ds;
        }

        public DataSet ListarDeudores()
        {
            string consulta = "SELECT [IdSocio], [Nombre], [Deuda] FROM [Socio] " +
                              "WHERE [Deuda] > 0 ORDER BY [IdSocio]";

            DataSet ds = new DataSet();

            using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
            using (OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion))
            {
                conexion.Open();
                adaptador.Fill(ds, "Socio");
            }

            return ds;
        }
        public DataSet ListarPorActividad(int idActividad)
        {
            string consulta = "SELECT [IdSocio], [Nombre], [Deuda] FROM [Socio] " +
                              "WHERE [idActividad] = " + idActividad + " ORDER BY [IdSocio]";

            DataSet ds = new DataSet();

            using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
            using (OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion))
            {
                conexion.Open();
                adaptador.Fill(ds, "Socio");
            }

            return ds;
        }
        public DataSet ListarPorBarrio(int idBarrio)
        {
            string consulta = "SELECT [IdSocio], [Nombre], [Deuda] FROM [Socio] " +
                              "WHERE [idBarrio] = " + idBarrio + " ORDER BY [IdSocio]";

            DataSet ds = new DataSet();

            using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
            using (OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion))
            {
                conexion.Open();
                adaptador.Fill(ds, "Socio");
            }

            return ds;
        }
        public int BuscarSocio(DataSet ds, int dni)
        {
            for (int i = 0; i < ds.Tables["Socio"].Rows.Count; i++)
            {
                int dniFila = Convert.ToInt32(ds.Tables["Socio"].Rows[i]["IdSocio"]);

                if (dniFila == dni)
                {
                    return i;
                }
            }

            return -1;
        }

        public bool AgregarSocio(int dni, string nombre, string direccion,
                                 int idBarrio, int idActividad, decimal deuda)
        {
            using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
            using (OleDbDataAdapter adaptador = new OleDbDataAdapter(consultaSocios, conexion))
            {
                DataSet ds = new DataSet();
                conexion.Open();
                adaptador.Fill(ds, "Socio");

                if (BuscarSocio(ds, dni) >= 0)
                {
                    return false;
                }

                ds.Tables["Socio"].Rows.Add(
                    dni, nombre, direccion, idBarrio, idActividad, deuda);

                return GuardarCambios(adaptador, ds);
            }
        }

        public bool ModificarSocio(int dni, string nombre, string direccion,
                                   int idBarrio, int idActividad, decimal deuda)
        {
            using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
            using (OleDbDataAdapter adaptador = new OleDbDataAdapter(consultaSocios, conexion))
            {
                DataSet ds = new DataSet();
                conexion.Open();
                adaptador.Fill(ds, "Socio");

                int posicion = BuscarSocio(ds, dni);

                if (posicion == -1)
                {
                    return false;
                }

                ds.Tables["Socio"].Rows[posicion]["Nombre"] = nombre;
                ds.Tables["Socio"].Rows[posicion]["Direccion"] = direccion;
                ds.Tables["Socio"].Rows[posicion]["idBarrio"] = idBarrio;
                ds.Tables["Socio"].Rows[posicion]["idActividad"] = idActividad;
                ds.Tables["Socio"].Rows[posicion]["Deuda"] = deuda;

                return GuardarCambios(adaptador, ds);
            }
        }

        public bool DarDeBajaSocio(int dni)
        {
            using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
            using (OleDbDataAdapter adaptador = new OleDbDataAdapter(consultaSocios, conexion))
            {
                DataSet ds = new DataSet();
                conexion.Open();
                adaptador.Fill(ds, "Socio");

                int posicion = BuscarSocio(ds, dni);

                if (posicion == -1)
                {
                    return false;
                }

                ds.Tables["Socio"].Rows[posicion].Delete();

                return GuardarCambios(adaptador, ds);
            }
        }

        private bool GuardarCambios(OleDbDataAdapter adaptador, DataSet ds)
        {
            using (OleDbCommandBuilder constructor = new OleDbCommandBuilder(adaptador))
            {
                return adaptador.Update(ds, "Socio") == 1;
            }
        }
    }
}

