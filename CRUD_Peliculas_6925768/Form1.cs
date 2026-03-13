using System;
using System.Data.OleDb;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;   
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_Peliculas_6925768
{
    public partial class Form1 : Form
    {
        // Variables principales
       OleDbConnection conBD = new OleDbConnection();
        String sAccion = "";
        public void abrirConexion()
        {
            try
            {
                if (conBD.State != ConnectionState.Open)
                {
                    string rutaBD = Application.StartupPath + @"\Peliculas.accdb";
                    conBD.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + rutaBD + ";Persist Security Info=False;";
                    conBD.Open();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexion a la base de datos" + ex.Message);
            }
        }

        public void cerrarConexion()
        {
            // Se chequea si esta la conexión abierta
            if (conBD.State == ConnectionState.Open)
            {
                // Se cierra la conexión
                conBD.Close();
            }
        }
        private void desactivarAcciones()
        {
            butConsulta.Enabled = false;
            butAlta.Enabled = false;
            butBaja.Enabled = false;
            butModificacion.Enabled = false;
            butAceptar.Enabled = true;
            butCancelar.Enabled = true;
        }

        private void activarAcciones()
        {
            butConsulta.Enabled = true;
            butAlta.Enabled = true;
            butBaja.Enabled = true;
            butModificacion.Enabled = true;
            butAceptar.Enabled = false;
            butCancelar.Enabled = false;
            // Se cancela la acción que hay que realizar
            sAccion = "";
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            abrirConexion();
        }

        private void butSalir_Click(object sender, EventArgs e)
        {
            // Se cierra la conexión antes de terminar
            cerrarConexion();
            // Se finaliza el programa
            this.Close();
        }

        private void butConsulta_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Consulta";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void butAlta_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Alta";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void butBaja_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Baja";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void butModificacion_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Modificacion";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void butCancelar_Click(object sender, EventArgs e)
        {
            // Se activan y desactivan los botones correspondientes
            activarAcciones();
        }

        private void butAceptar_Click(object sender, EventArgs e)
        {
            abrirConexion();

            try
            {
                if (sAccion == "Consulta")
                {
                    string sql = "SELECT * FROM Peliculas WHERE Codigo=?";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);
                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);

                    OleDbDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtTitulo.Text = dr["Titulo"].ToString();
                        txtMinutos.Text = dr["Duracion"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No existe ese registro");
                    }
                }

                if (sAccion == "Alta")
                {
                    string sql = "INSERT INTO Peliculas (Titulo, Duracion) VALUES (?,?)";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);

                    cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                    cmd.Parameters.AddWithValue("@Duracion", txtMinutos.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registro insertado");
                }

                if (sAccion == "Modificacion")
                {
                    string sql = "UPDATE Peliculas SET Titulo=?, Duracion=? WHERE Codigo=?";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);

                    cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                    cmd.Parameters.AddWithValue("@Duracion", txtMinutos.Text);
                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registro modificado");
                }

                if (sAccion == "Baja")
                {
                    string sql = "DELETE FROM Peliculas WHERE Codigo=?";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);

                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registro eliminado");
                }

                activarAcciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }
    }
}
