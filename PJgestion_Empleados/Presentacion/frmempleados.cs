using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PJgestion_Empleados.Presentacion
{
    public partial class frmempleados : Form
    {
        public frmempleados()
        {
            InitializeComponent();

    }
        #region "metodos"

         private void cargarempleados(string cbusqueda)
        {
        d_empleados datos = new d_empleados();
            dgvlista.DataSource = datos.listar_empleados(cbusqueda);
        }

        private void formatolistaempleados()
        {
            dgvlista.colums[0]width = 45;
            dgvlista.colums[0]width = 150;
        }
        #endregion
         






        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmempleados_Load(object sender, EventArgs e)
        {
            cargarempleados("%")
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnreporte_Click(object sender, EventArgs e)
        {

        }

        private void btncancelar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click_1(object sender, EventArgs e)
        {

        }

        private void btnnuevo_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btncancela_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnguardar_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void dtpnac_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btneliinar_Click(object sender, EventArgs e)
        {

        }
    }
}
