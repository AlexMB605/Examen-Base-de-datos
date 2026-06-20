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
    public partial class frmMantProfesores : Form
    {
        private SqlConnection Conexionsql = new SqlConnection("Data Source=ALEX-MB;Initial Catalog=ProyectoDB;;Integrated Security=True;TrustServerCertificate=True;");

        public bool EstaAgregando = false;

        public string Codigo = "";

        public frmMantProfesores(frmGridProfesores formulario)
        {
            InitializeComponent();
            EstaAgregando = formulario.Agregando;
            if (!EstaAgregando)
            {
                Codigo = formulario.Codigo;
                llenaProfesores();
            }
        }

        private void llenaProfesores()
        {
            SqlCommand Comando = new SqlCommand();
            SqlDataAdapter adaptador = new SqlDataAdapter();
            DataTable mdatos = new DataTable();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_MostrarProfesores";
            Comando.Parameters.AddWithValue("@Id_Profesor", Codigo);
            adaptador.SelectCommand = Comando;
            adaptador.Fill(mdatos);
            txtIdProfesor.Text = mdatos.Rows[0]["Id_Profesor"].ToString();
            txtMateria.Text = mdatos.Rows[0]["Materia"].ToString();
            txtApellido.Text = mdatos.Rows[0]["Apellido"].ToString();
            txtEspecialidad.Text = mdatos.Rows[0]["Especialidad"].ToString();
            Conexionsql.Close();
        }

        private void Nuevo()
        {
            SqlCommand Comando = new SqlCommand();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_AgregarProfesor";
            Comando.Parameters.AddWithValue("@Id_Profesor", txtIdProfesor.Text);
            Comando.Parameters.AddWithValue("@Materia", txtMateria.Text);
            Comando.Parameters.AddWithValue("@Apellido", txtApellido.Text);
            Comando.Parameters.AddWithValue("@Especialidad", txtEspecialidad.Text);
            Comando.ExecuteNonQuery();
            Conexionsql.Close();
            MessageBox.Show("PROFESOR AGREGADO CORRECTAMENTE");
            txtMateria.Clear();
            txtIdProfesor.Clear();
            txtApellido.Clear();
            txtEspecialidad.Clear();
        }

        private void Modificar()
        {
            SqlCommand Comando = new SqlCommand();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_ModificarProfesor";
            Comando.Parameters.AddWithValue("@Id_Profesor", txtIdProfesor.Text);
            Comando.Parameters.AddWithValue("@Materia", txtMateria.Text);
            Comando.Parameters.AddWithValue("@Apellido", txtApellido.Text);
            Comando.Parameters.AddWithValue("@Especialidad", txtEspecialidad.Text);
            Comando.ExecuteNonQuery();
            Conexionsql.Close();
            MessageBox.Show("PROFESOR MODIFICADO CORRECTAMENTE");
            txtMateria.Clear();
            txtIdProfesor.Clear();
            txtApellido.Clear();
            txtEspecialidad.Clear();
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

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
