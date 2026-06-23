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
    public partial class frmMantCalificaciones : Form
    {
        private SqlConnection Conexionsql = new SqlConnection("Data Source=ALEX-MB;Initial Catalog=ProyectoDB;;Integrated Security=True;TrustServerCertificate=True;");

        public bool EstaAgregando = false;

        public string Codigo = "";

        public frmMantCalificaciones(frmGridCalificaciones formulario)
        {
            InitializeComponent();
            EstaAgregando = formulario.Agregando;
            if (!EstaAgregando)
            {
                Codigo = formulario.Codigo;
                llenaCalificaciones();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llenaCalificaciones()
        {
            SqlCommand Comando = new SqlCommand();
            SqlDataAdapter adaptador = new SqlDataAdapter();
            DataTable mdatos = new DataTable();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_MostrarCalificaciones";
            Comando.Parameters.AddWithValue("@Id_Calificaciones", Codigo);
            adaptador.SelectCommand = Comando;
            adaptador.Fill(mdatos);
            txtIdCalificacion.Text = mdatos.Rows[0]["Id_Calificaciones"].ToString();
            txtIdAlumno.Text = mdatos.Rows[0]["Id_Alumno"].ToString();
            txtIdMateria.Text = mdatos.Rows[0]["Id_Materia"].ToString();
            txtCalificaciones.Text = mdatos.Rows[0]["Calificacion"].ToString();
            txtPeriodo.Text = mdatos.Rows[0]["Periodo"].ToString();
            dtpFechaRegistro.Value = Convert.ToDateTime(mdatos.Rows[0]["Fecha_Registro"].ToString());
            Conexionsql.Close();
        }

        private void Nuevo()
        {
            SqlCommand Comando = new SqlCommand();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_AgregarCalificacion";
            Comando.Parameters.AddWithValue("@Id_Calificaciones", txtIdCalificacion.Text);
            Comando.Parameters.AddWithValue("@Id_Alumno", txtIdAlumno.Text);
            Comando.Parameters.AddWithValue("@Id_Materia", txtIdMateria.Text);
            Comando.Parameters.AddWithValue("@Calificacion", txtCalificaciones.Text);
            Comando.Parameters.AddWithValue("@Periodo", txtPeriodo.Text);
            Comando.Parameters.AddWithValue("@Fecha_Registro", dtpFechaRegistro.Value);
            Comando.ExecuteNonQuery();
            Conexionsql.Close();
            MessageBox.Show("CALIFICACIÓN AGREGADA CORRECTAMENTE");
            txtIdCalificacion.Clear();
            txtIdAlumno.Clear();
            txtIdMateria.Clear();
            txtCalificaciones.Clear();
            txtPeriodo.SelectedIndex = -1;
            dtpFechaRegistro.Value = DateTime.Now;
        }

        private void Modificar()
        {
            SqlCommand Comando = new SqlCommand();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_ModificarCalificacion";
            Comando.Parameters.AddWithValue("@Id_Calificaciones", txtIdCalificacion.Text);
            Comando.Parameters.AddWithValue("@Id_Alumno", txtIdAlumno.Text);
            Comando.Parameters.AddWithValue("@Id_Materia", txtIdMateria.Text);
            Comando.Parameters.AddWithValue("@Calificacion", txtCalificaciones.Text);
            Comando.Parameters.AddWithValue("@Periodo", txtPeriodo.Text);
            Comando.Parameters.AddWithValue("@Fecha_Registro", dtpFechaRegistro.Value);
            Comando.ExecuteNonQuery();
            Conexionsql.Close();
            MessageBox.Show("CALIFICACIÓN MODIFICADA CORRECTAMENTE");
            txtIdCalificacion.Clear();
            txtIdAlumno.Clear();
            txtIdMateria.Clear();
            txtCalificaciones.Clear();
            txtPeriodo.SelectedIndex = -1;
            dtpFechaRegistro.Value = DateTime.Now;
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
