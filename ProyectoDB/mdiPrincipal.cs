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
    public partial class mdiPrincipal : Form
    {
        public mdiPrincipal()
        {
            InitializeComponent();
        }

        private void Salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuAlumnos_Click(object sender, EventArgs e)
        {
           frmGridAlumnos formulario = new frmGridAlumnos();
           formulario.MdiParent = this;
           formulario.Show();
        }

        private void mnuAsistencias_Click(object sender, EventArgs e)
        {
            frmGridAsistencia formulario = new frmGridAsistencia();
            formulario.MdiParent = this;
            formulario.Show();
        }

        private void mnuMaterias_Click(object sender, EventArgs e)
        {
            frmGridMaterias formulario = new frmGridMaterias();
            formulario.MdiParent = this;
            formulario.Show();
        }

        private void mnuProfesores_Click(object sender, EventArgs e)
        {
            frmGridProfesores formulario = new frmGridProfesores();
            formulario.MdiParent = this;
            formulario.Show();
        }
    }
}
