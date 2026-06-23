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
    public partial class frmGridCalificaciones : Form
    {
        private SqlConnection Conexionsql = new SqlConnection("Data Source=ALEX-MB;Initial Catalog=ProyectoDB;;Integrated Security=True;TrustServerCertificate=True;");

        public bool Agregando { get; set; } = true;

        public string Codigo { get; set; } = "";

        public frmGridCalificaciones()
        {
            InitializeComponent();
            llenaCalificaciones();
        }

        private void mnuAñadir_Click(object sender, EventArgs e)
        {
            Agregando = true;
            Codigo = "";
            frmMantCalificaciones formulario = new frmMantCalificaciones(this);
            formulario.ShowDialog();
            llenaCalificaciones();
        }

        public void llenaCalificaciones()
        {
            SqlCommand Comando = new SqlCommand();
            SqlDataAdapter adaptador = new SqlDataAdapter();
            DataTable mdatos = new DataTable();
            Conexionsql.Open();
            Comando.Connection = Conexionsql;
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.CommandText = "sp_MostrarCalificaciones";
            Comando.Parameters.AddWithValue("@Id_Calificaciones", DBNull.Value);
            adaptador.SelectCommand = Comando;
            adaptador.Fill(mdatos);
            dgvCalificaciones.DataSource = mdatos;
            Conexionsql.Close();
        }

        private void mnuModificar_Click(object sender, EventArgs e)
        {
            Agregando = false;
            Codigo = dgvCalificaciones.Rows[dgvCalificaciones.SelectedRows[0].Index].Cells["Id_Calificaciones"].Value.ToString();
            frmMantCalificaciones formulario = new frmMantCalificaciones(this);
            formulario.ShowDialog();
            llenaCalificaciones();
        }

        private void mnuBorrar_Click(object sender, EventArgs e)
        {
            Codigo = dgvCalificaciones.Rows[dgvCalificaciones.SelectedRows[0].Index].Cells["Id_Calificaciones"].Value.ToString();
            SqlCommand objcomando = new SqlCommand();
            Conexionsql.Open();
            objcomando.Connection = Conexionsql;
            objcomando.CommandType = CommandType.StoredProcedure;
            objcomando.CommandText = "sp_EliminarCalificacion";
            objcomando.Parameters.AddWithValue("@Id_Calificaciones", Codigo);
            objcomando.ExecuteNonQuery();
            Conexionsql.Close();
            MessageBox.Show("CALIFICACIÓN BORRADA CORRECTAMENTE");
            llenaCalificaciones();
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
