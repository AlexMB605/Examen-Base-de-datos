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
    public partial class frmGridAsistencia : Form
    {
        private SqlConnection Conexionsql = new SqlConnection("Data Source=ALEX-MB;Initial Catalog=ProyectoDB;;Integrated Security=True;TrustServerCertificate=True;");

        public bool Agregando = true;

        public string Codigo { get; set; } = "";


        public frmGridAsistencia()
        {
            InitializeComponent();
            llenaAsistencia();
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void mnuAñadir_Click(object sender, EventArgs e)
        {
            Agregando = true;
            Codigo = "";
            frmMantAsistencia formulario = new frmMantAsistencia(this);
            formulario.ShowDialog();
            llenaAsistencia();
        }

        public void llenaAsistencia()
        {
            SqlCommand Comando = new SqlCommand();
            SqlDataAdapter adaptador = new SqlDataAdapter();
            DataTable mdatos = new DataTable();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_MostrarAsistencias";
            Comando.Parameters.AddWithValue("@Id_Asistencia", DBNull.Value);
            adaptador.SelectCommand = Comando;
            adaptador.Fill(mdatos);
            dgvAsistencia.DataSource = mdatos;
            Conexionsql.Close();
        }

        private void mnuModificar_Click(object sender, EventArgs e)
        {
            Agregando = false;
            Codigo = dgvAsistencia.Rows[dgvAsistencia.SelectedRows[0].Index].Cells["Id_Asistencia"].Value.ToString();
            frmMantAsistencia formulario = new frmMantAsistencia(this);
            formulario.ShowDialog();
            llenaAsistencia();
        }

        private void mnuBorrar_Click(object sender, EventArgs e)
        {
            Codigo = dgvAsistencia.Rows[dgvAsistencia.SelectedRows[0].Index].Cells["Id_Asistencia"].Value.ToString();
            SqlCommand objcomando = new SqlCommand();
            Conexionsql.Open();
            objcomando.Connection = Conexionsql;
            objcomando.CommandType = CommandType.StoredProcedure;
            objcomando.CommandText = "sp_EliminarAsistencia";
            objcomando.Parameters.AddWithValue("@Id_Asistencia", Codigo);
            objcomando.ExecuteNonQuery();
            Conexionsql.Close();

            MessageBox.Show("ASISTENCIA BORRADA CORRECTAMENTE");
            llenaAsistencia();
        }

    }
}
