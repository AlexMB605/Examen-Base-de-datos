using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoDB
{
    public partial class frmMantMaterias : Form
    {
        private SqlConnection Conexionsql = new SqlConnection("Data Source=ALEX-MB;Initial Catalog=ProyectoDB;;Integrated Security=True;TrustServerCertificate=True;");

        public bool EstaAgregando = false;

        public string Codigo = "";

        public frmMantMaterias(frmGridMaterias formulario)
        {
            InitializeComponent();
            EstaAgregando = formulario.Agregando;
            if (!EstaAgregando)
            {
                Codigo = formulario.Codigo;
                llenaMaterias();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llenaMaterias()
        {
            SqlCommand Comando = new SqlCommand();
            SqlDataAdapter adaptador = new SqlDataAdapter();
            DataTable mdatos = new DataTable();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_MostrarMaterias";
            Comando.Parameters.AddWithValue("@Id_Materia", Codigo);
            adaptador.SelectCommand = Comando;
            adaptador.Fill(mdatos);
            txtIdMateria.Text = mdatos.Rows[0]["Id_Materia"].ToString();
            txtIdProfesor.Text = mdatos.Rows[0]["Id_Profesor"].ToString();
            txtMateria.Text = mdatos.Rows[0]["Materia"].ToString();
            Conexionsql.Close();
        }

        private void Nuevo()
        {
            SqlCommand Comando = new SqlCommand();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_AgregarMateria";
            Comando.Parameters.AddWithValue("@Id_Materia", txtIdMateria.Text);
            Comando.Parameters.AddWithValue("@Id_Profesor", txtIdProfesor.Text);
            Comando.Parameters.AddWithValue("@Materia", txtMateria.Text);
            Comando.ExecuteNonQuery();
            Conexionsql.Close();
            MessageBox.Show("MATERIA AGREGADA CORRECTAMENTE");
            txtIdMateria.Clear();
            txtIdProfesor.Clear();
            txtMateria.Clear();
        }

        private void Modificar()
        {
            SqlCommand Comando = new SqlCommand();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_ModificarMateria";
            Comando.Parameters.AddWithValue("@Id_Materia", txtIdMateria.Text);
            Comando.Parameters.AddWithValue("@Id_Profesor", txtIdProfesor.Text);
            Comando.Parameters.AddWithValue("@Materia", txtMateria.Text);
            Comando.ExecuteNonQuery();
            Conexionsql.Close();
            MessageBox.Show("MATERIA MODIFICADA CORRECTAMENTE");
            txtIdMateria.Clear();
            txtIdProfesor.Clear();
            txtMateria.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (EstaAgregando)
            {
                Nuevo();
            }
            else
            {
                Modificar();
                Close();
            }
        }
    }
}
