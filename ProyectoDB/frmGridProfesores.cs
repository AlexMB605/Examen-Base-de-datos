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
    public partial class frmGridProfesores : Form
    {
        private SqlConnection Conexionsql = new SqlConnection("Data Source=ALEX-MB;Initial Catalog=ProyectoDB;;Integrated Security=True;TrustServerCertificate=True;");

        public bool Agregando { get; set; } = true;

        public string Codigo { get; set; } = "";

        public frmGridProfesores()
        {
            InitializeComponent();
            llenaProfesores();
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuAñadir_Click(object sender, EventArgs e)
        {
            Agregando = true;
            Codigo = "";
            frmMantProfesores formulario = new frmMantProfesores(this);
            formulario.ShowDialog();
            llenaProfesores();
        }

        public void llenaProfesores()
        {
            SqlCommand Comando = new SqlCommand();
            SqlDataAdapter adaptador = new SqlDataAdapter();
            DataTable mdatos = new DataTable();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_MostrarProfesores";
            Comando.Parameters.AddWithValue("@Id_Profesor", DBNull.Value);
            adaptador.SelectCommand = Comando;
            adaptador.Fill(mdatos);
            dgvProfesores.DataSource = mdatos;
            Conexionsql.Close();
        }

        private void mnuModificar_Click(object sender, EventArgs e)
        {
            Agregando = false;
            Codigo = dgvProfesores.Rows[dgvProfesores.SelectedRows[0].Index].Cells["Id_Profesor"].Value.ToString();
            frmMantProfesores formulario = new frmMantProfesores(this);
            formulario.ShowDialog();
            llenaProfesores();
        }

        private void mnuBorrar_Click(object sender, EventArgs e)
        {
            Codigo = dgvProfesores.Rows[dgvProfesores.SelectedRows[0].Index].Cells["Id_Profesor"].Value.ToString();
            SqlCommand objcomando = new SqlCommand();
            Conexionsql.Open();
            objcomando.Connection = Conexionsql;
            objcomando.CommandType = CommandType.StoredProcedure;
            objcomando.CommandText = "sp_EliminarProfesor";
            objcomando.Parameters.AddWithValue("@Id_Profesor", Codigo);
            objcomando.ExecuteNonQuery();
            Conexionsql.Close();
            MessageBox.Show("PROFESOR BORRADO CORRECTAMENTE");
            llenaProfesores();
        }
    }
}
