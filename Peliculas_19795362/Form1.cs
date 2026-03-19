using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data.OleDb;

namespace Peliculas_19795362
{

    public partial class Form1 : Form
    {

        System.Data.OleDb.OleDbConnection conDB = new OleDbConnection();
        string sAccion = "";
        public Form1()
        {
            InitializeComponent();
            abrirConexion();
        }

        public void abrirConexion()
        {
            conDB.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\rodri\OneDrive\Documentos\Peliculas19795362.accdb;Persist Security Info=False;";

            try
            {
                conDB.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión" + ex);

            }
        }

        public void cerrarConexion()
        {
            if (conDB.State == ConnectionState.Open)
            {
                conDB.Close();
            }

        }


        private void desactivarAcciones()
        {
            btnConsulta.Enabled = false;
            btnAlta.Enabled = false;
            btnBaja.Enabled = false;
            btnModificar.Enabled = false;
            btnAceptar.Enabled = true;
            btnCancelar.Enabled = true;
        }

        private void activarAcciones()
        {
            btnConsulta.Enabled = true;
            btnAlta.Enabled = true;
            btnBaja.Enabled = true;
            btnModificar.Enabled = true;
            btnAceptar.Enabled = false;
            btnCancelar.Enabled = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            cerrarConexion();

            this.Close();
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            sAccion = "Consulta";

            desactivarAcciones();
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            sAccion = "Alta";

            desactivarAcciones();
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            sAccion = "Baja";

            desactivarAcciones();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            sAccion = "Modificacion";

            desactivarAcciones();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            activarAcciones();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Se chequea la acción que hay que ejecutar
            if (sAccion == "Consulta")
            {
                // Se chequea si hay algún código metido
                try
                {
                    if (Convert.ToInt32(txtCodigo.Text) > 0)
                    {
                        // Se realiza la consulta
                        String sConsulta = "SELECT * "
                                         + "FROM Peliculas "
                                         + "WHERE Código=" + txtCodigo.Text;

                        OleDbCommand oleComando = new OleDbCommand(sConsulta, conDB);
                        OleDbDataReader oleReader = oleComando.ExecuteReader();

                        // Se lee el resultado para ver si hay alguno
                        if (oleReader.Read())
                        {
                            // Se modifican las cajas de texto con los datos del registro leído
                            txtTitulo.Text = Convert.ToString(oleReader["Titulo"]);
                            txtDuracion.Text = Convert.ToString(oleReader["Duracion"]);
                        }
                        else
                        {
                            // Si no hay ningún registro, se indica con un mensaje
                            MessageBox.Show("El código introducido no existe");
                        }
                    }
                    else
                    {
                        // Si se ha metido un código negativo, se solicita otro
                        MessageBox.Show("Introducir un código válido antes de consultar");
                    }
                }
                catch (Exception ex)
                {
                    // Si se ha introducido un código no numérico
                    MessageBox.Show("Introducir un código antes de consultar");
                }
            }
            else
            {
                if (sAccion == "Alta")
                {
                    try
                    {
                        // Se realiza la inserción
                        String sConsulta =
                            "INSERT INTO Peliculas (Título, Duración) "
                            + "VALUES ('" + txtTitulo.Text + "', "
                            + txtDuracion.Text + ")";

                        OleDbCommand oleComando = new OleDbCommand();
                        oleComando.CommandType = CommandType.Text;
                        oleComando.CommandText = sConsulta;
                        oleComando.Connection = conDB;

                        // Se ejecuta el comando de inserción
                        oleComando.ExecuteNonQuery();

                        // Se borran las cajas de texto
                        txtCodigo.Text = "";
                        txtTitulo.Text = "";
                        txtDuracion.Text = "";
                    }
                    catch (Exception ex)
                    {
                        // Si se ha producido un error
                        MessageBox.Show("Error en la inserción");
                    }
                }
                else
                {
                    if (sAccion == "Baja")
                    {
                        try
                        {
                            // Se realiza la eliminación
                            String sConsulta = "DELETE FROM Peliculas "
                                             + "WHERE Código=" + txtCodigo.Text;

                            OleDbCommand oleComando = new OleDbCommand();
                            oleComando.CommandType = CommandType.Text;
                            oleComando.CommandText = sConsulta;
                            oleComando.Connection = conDB;

                            // Se ejecuta el comando de eliminación
                            oleComando.ExecuteNonQuery();

                            // Se borran las cajas de texto
                            txtCodigo.Text = "";
                            txtTitulo.Text = "";
                            txtDuracion.Text = "";
                        }
                        catch (Exception ex)
                        {
                            // Si se ha producido un error
                            MessageBox.Show("Error en el borrado");
                        }
                    }
                    else
                    {
                        try
                        {
                            // Se realiza la modificación
                            String sConsulta = "UPDATE Peliculas "
                                             + "SET Título='" + txtTitulo.Text + "', "
                                             + "Duración=" + txtDuracion.Text + " "
                                             + "WHERE Código=" + txtCodigo.Text;

                            OleDbCommand oleComando = new OleDbCommand();
                            oleComando.CommandType = CommandType.Text;
                            oleComando.CommandText = sConsulta;
                            oleComando.Connection = conDB;

                            // Se ejecuta el comando de modificación
                            oleComando.ExecuteNonQuery();

                            // Se borran las cajas de texto
                            txtCodigo.Text = "";
                            txtTitulo.Text = "";
                            txtDuracion.Text = "";
                        }
                        catch (Exception ex)
                        {
                            // Si se ha producido un error
                            MessageBox.Show("Error al modificar");
                        }
                    }
                }
            }

            // Se termina la acción realizada
            sAccion = "";

            // Se activan y desactivan los botones correspondientes
            activarAcciones();
        }
    }
}