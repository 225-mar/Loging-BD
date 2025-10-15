using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Loging_BD
{
    public partial class ver : Form
    {
        public ver()
        {
            InitializeComponent();
        }

        private void ver_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            bd bd = new bd();
            DataTable dt = bd.ObtenerUsuarios();

            dataGridViewUsuarios.DataSource = dt;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
