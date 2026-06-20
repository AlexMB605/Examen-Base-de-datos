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
    public partial class frmMantAlumnos : Form
    {
        private SqlConnection Conexionsql = new SqlConnection("Data Source=ALEX-MB;Initial Catalog=ProyectoDB;;Integrated Security=True;TrustServerCertificate=True;");

        public bool EstaAgregando = false;

        public string Codigo = "";

        public frmMantAlumnos(frmGridAlumnos formulario)
        {
            InitializeComponent();
            EstaAgregando = formulario.Agregando;
            if (!EstaAgregando)
            {
                Codigo = formulario.Codigo;
                llenaAlumnos();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llenaAlumnos()
        {
            SqlCommand Comando = new SqlCommand();
            SqlDataAdapter adaptador = new SqlDataAdapter();
            DataTable mdatos = new DataTable();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_MostrarAlumnos";
            Comando.Parameters.AddWithValue("@Id_Alumno", Codigo);
            adaptador.SelectCommand = Comando;
            adaptador.Fill(mdatos);
            txtIdAlumno.Text = mdatos.Rows[0]["Id_Alumno"].ToString();
            txtNombre.Text = mdatos.Rows[0]["Nombre"].ToString();
            txtMateria.Text = mdatos.Rows[0]["Materia"].ToString();
            txtApellido.Text = mdatos.Rows[0]["Apellido"].ToString();
            txtFechaNacimiento.Text = mdatos.Rows[0]["Fecha_Nacimiento"].ToString();
            txtCorreo.Text = mdatos.Rows[0]["Correo"].ToString();
            Conexionsql.Close();
        }
        private void Nuevo()
        {
            SqlCommand Comando = new SqlCommand();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_AgregarAlumno";
            Comando.Parameters.AddWithValue("@Id_Alumno", txtIdAlumno.Text);
            Comando.Parameters.AddWithValue("@Nombre", txtNombre.Text);
            Comando.Parameters.AddWithValue("@Materia", txtMateria.Text);
            Comando.Parameters.AddWithValue("@Apellido", txtApellido.Text);
            Comando.Parameters.AddWithValue("@Fecha_Nacimiento", Convert.ToDateTime(txtFechaNacimiento.Text));
            Comando.Parameters.AddWithValue("@Correo", txtCorreo.Text);
            Comando.ExecuteNonQuery();
            Conexionsql.Close();

            MessageBox.Show("ALUMNO AGREGADO CORRECTAMENTE");
            txtNombre.Clear();
            txtMateria.SelectedIndex = -1;
            txtApellido.Clear();
            txtFechaNacimiento.Value = DateTime.Now;
            txtCorreo.Clear();
        }

        private void Modificar()
        {
            SqlCommand Comando = new SqlCommand();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_ModificarAlumno";
            Comando.Parameters.AddWithValue("@Id_Alumno", Convert.ToInt32(txtIdAlumno.Text));
            Comando.Parameters.AddWithValue("@Nombre", txtNombre.Text);
            Comando.Parameters.AddWithValue("@Materia", txtMateria.Text);
            Comando.Parameters.AddWithValue("@Apellido", txtApellido.Text);
            Comando.Parameters.AddWithValue("@Fecha_Nacimiento", Convert.ToDateTime(txtFechaNacimiento.Text));
            Comando.Parameters.AddWithValue("@Correo", txtCorreo.Text);
            Comando.ExecuteNonQuery();
            Conexionsql.Close();

            MessageBox.Show("ALUMNO MODIFICADO CORRECTAMENTE");
            txtIdAlumno.Clear();
            txtNombre.Clear();
            txtMateria.SelectedIndex = -1;
            txtApellido.Clear();
            txtFechaNacimiento.Value = DateTime.Now;
            txtCorreo.Clear();
        }
        private void btnAceptar_Click(object sender, EventArgs e)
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
