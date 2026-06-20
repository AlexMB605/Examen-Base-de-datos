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
    public partial class frmMantAsistencia : Form
    {
        private SqlConnection Conexionsql = new SqlConnection("Data Source=ALEX-MB;Initial Catalog=ProyectoDB;;Integrated Security=True;TrustServerCertificate=True;");

        public bool EstaAgregando = false;

        public string Codigo = "";

        public frmMantAsistencia(frmGridAsistencia formulario)
        {
            InitializeComponent();
            EstaAgregando = formulario.Agregando;
            if (!EstaAgregando)
            {
                Codigo = formulario.Codigo;
                llenaAsistencia();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llenaAsistencia()
        {
            SqlCommand Comando = new SqlCommand();
            SqlDataAdapter adaptador = new SqlDataAdapter();
            DataTable mdatos = new DataTable();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_MostrarAsistencias";
            Comando.Parameters.AddWithValue("@Id_Asistencia", Codigo);
            adaptador.SelectCommand = Comando;
            adaptador.Fill(mdatos);

            txtIdAlumno.Text = mdatos.Rows[0]["Id_Alumno"].ToString();
            txtIdAsistencia.Text = mdatos.Rows[0]["Id_Asistencia"].ToString();
            txtIdAlumno.Text = mdatos.Rows[0]["Id_Alumno"].ToString();
            txtIdMateria.Text = mdatos.Rows[0]["Id_Materia"].ToString();
            txtFecha.Text = mdatos.Rows[0]["Fecha"].ToString();
            txtEstado.Text = mdatos.Rows[0]["Estado"].ToString();
            Conexionsql.Close();
        }

        private void Nuevo()
        {
            SqlCommand Comando = new SqlCommand();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_AgregarAsistencia";
            Comando.Parameters.AddWithValue("@Id_Asistencia", txtIdAsistencia.Text);
            Comando.Parameters.AddWithValue("@Id_Alumno", txtIdAlumno.Text);
            Comando.Parameters.AddWithValue("@Id_Materia", txtIdMateria.Text);
            Comando.Parameters.AddWithValue("@Fecha", Convert.ToDateTime(txtFecha.Text));
            Comando.Parameters.AddWithValue("@Estado", txtEstado.Text);
            Comando.ExecuteNonQuery();
            Conexionsql.Close();

            MessageBox.Show("ASISTENCIA AGREGADA CORRECTAMENTE");
            txtIdAsistencia.Clear();
            txtIdAlumno.Clear();
            txtIdMateria.Clear();
            txtFecha.Value = DateTime.Now;
            txtEstado.SelectedIndex = -1;
        }

        private void Modificar()
        {
            SqlCommand Comando = new SqlCommand();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_ModificarAsistencia";
            Comando.Parameters.AddWithValue("@Id_Asistencia", txtIdAsistencia.Text);
            Comando.Parameters.AddWithValue("@Id_Alumno", txtIdAlumno.Text);
            Comando.Parameters.AddWithValue("@Id_Materia", txtIdMateria.Text);
            Comando.Parameters.AddWithValue("@Fecha", Convert.ToDateTime(txtFecha.Text));
            Comando.Parameters.AddWithValue("@Estado", txtEstado.Text);
            Comando.ExecuteNonQuery();
            Conexionsql.Close();

            MessageBox.Show("ASISTENCIA MODIFICADA CORRECTAMENTE");
            txtIdAsistencia.Clear();
            txtIdAlumno.Clear();
            txtIdMateria.Clear();
            txtFecha.Value = DateTime.Now;
            txtEstado.SelectedIndex = -1;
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
