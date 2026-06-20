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
    public partial class frmGridAlumnos : Form
    {
        private SqlConnection Conexionsql = new SqlConnection("Data Source=ALEX-MB;Initial Catalog=ProyectoDB;;Integrated Security=True;TrustServerCertificate=True;");

        public bool Agregando { get; set; } = true;

        public string Codigo { get; set; } = "";

        public frmGridAlumnos()
        {
            InitializeComponent();
            llenaAlumnos();
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuAñadir_Click(object sender, EventArgs e)
        {
            Agregando = true;
            Codigo = "";
            frmMantAlumnos formullario = new frmMantAlumnos(this);
            formullario.ShowDialog();
            llenaAlumnos();    
        }

        public void llenaAlumnos() 
        {
            SqlCommand Comando = new SqlCommand();
            SqlDataAdapter adaptador = new SqlDataAdapter();
            DataTable mdatos = new DataTable();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_MostrarAlumnos";
            Comando.Parameters.AddWithValue("@Id_Alumno", DBNull.Value);
            adaptador.SelectCommand = Comando;
            adaptador.Fill(mdatos);
            dgvAlumnos.DataSource = mdatos;
            Conexionsql.Close();
        }

        private void mnuModificar_Click(object sender, EventArgs e)
        {
            Agregando = false;
            Codigo = dgvAlumnos.Rows[dgvAlumnos.SelectedRows[0].Index].Cells["Id_Alumno"].Value.ToString();
            frmMantAlumnos formulario = new frmMantAlumnos(this);
            formulario.ShowDialog();
            llenaAlumnos();
        }

        private void mnuBorrar_Click(object sender, EventArgs e)
        {
            Codigo = dgvAlumnos.Rows[dgvAlumnos.SelectedRows[0].Index].Cells["Id_Alumno"].Value.ToString();
            SqlCommand objcomando = new SqlCommand();
            Conexionsql.Open();
            objcomando.Connection = Conexionsql;
            objcomando.CommandType = CommandType.StoredProcedure;
            objcomando.CommandText = "sp_EliminarAlumno";
            objcomando.Parameters.AddWithValue("@Id_Alumno", Codigo);
            objcomando.ExecuteNonQuery();
            Conexionsql.Close();

            MessageBox.Show("ALUMNO BORRADO CORRECTAMENTE");
            llenaAlumnos();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
