using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ProyectoDB
{
    public partial class frmGridMaterias : Form
    {
        private SqlConnection Conexionsql = new SqlConnection("Data Source=ALEX-MB;Initial Catalog=ProyectoDB;;Integrated Security=True;TrustServerCertificate=True;");

        public bool Agregando { get; set; } = true;

        public string Codigo { get; set; } = "";

        public frmGridMaterias()
        {
            InitializeComponent();
            llenaMaterias();
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuAñadir_Click(object sender, EventArgs e)
        {
            Agregando = true;
            Codigo = "";
            frmMantMaterias formulario = new frmMantMaterias(this);
            formulario.ShowDialog();
            llenaMaterias();
        }

        public void llenaMaterias()
        {
            SqlCommand Comando = new SqlCommand();
            SqlDataAdapter adaptador = new SqlDataAdapter();
            DataTable mdatos = new DataTable();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_MostrarMaterias";
            Comando.Parameters.AddWithValue("@Id_Materia", DBNull.Value);
            adaptador.SelectCommand = Comando;
            adaptador.Fill(mdatos);
            dgvMaterias.DataSource = mdatos;
            Conexionsql.Close();
        }

        private void mnuModificar_Click(object sender, EventArgs e)
        {
            Agregando = false;
            Codigo = dgvMaterias.Rows[dgvMaterias.SelectedRows[0].Index].Cells["Id_Materia"].Value.ToString();
            frmMantMaterias formulario = new frmMantMaterias(this);
            formulario.ShowDialog();
            llenaMaterias();
        }

        private void mnuBorrar_Click(object sender, EventArgs e)
        {
            Codigo = dgvMaterias.Rows[dgvMaterias.SelectedRows[0].Index].Cells["Id_Materia"].Value.ToString();
            SqlCommand objcomando = new SqlCommand();
            Conexionsql.Open();
            objcomando.Connection = Conexionsql;
            objcomando.CommandType = CommandType.StoredProcedure;
            objcomando.CommandText = "sp_EliminarMateria";
            objcomando.Parameters.AddWithValue("@Id_Materia", Codigo);
            objcomando.ExecuteNonQuery();
            Conexionsql.Close();
            MessageBox.Show("MATERIA BORRADA CORRECTAMENTE");
            llenaMaterias();
        }
    }
}
